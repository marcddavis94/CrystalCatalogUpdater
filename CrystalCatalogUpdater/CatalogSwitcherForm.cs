using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CatalogSwitcher
{
    public partial class CatalogSwitcherForm : Form
    {
        private string selectedServer = null;
        private string selectedDatabase = null;

        public CatalogSwitcherForm()
        {
            InitializeComponent();

            filesList.AllowDrop = true;
            filesList.DragEnter += (s, e) =>
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                    e.Effect = DragDropEffects.Copy;
            };
            filesList.DragDrop += (s, e) =>
            {
                var files = (string[])e.Data.GetData(DataFormats.FileDrop);
                foreach (var f in files.Where(x => x.EndsWith(".rpt", StringComparison.OrdinalIgnoreCase)))
                {
                    if (!filesList.Items.Contains(f))
                        filesList.Items.Add(f);
                }
                RefreshChangesList();
            };

            filesList.SelectedIndexChanged += (s, e) => RefreshChangesList();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            string newServer = renameServer.Text.Trim();
            string newDb = renameDatabase.Text.Trim();

            if (string.IsNullOrWhiteSpace(newServer) && string.IsNullOrWhiteSpace(newDb))
            {
                MessageBox.Show("No changes entered.");
                return;
            }

            foreach (string rptPath in filesList.Items)
            {
                try
                {
                    var rpt = new ReportDocument();
                    try
                    {
                        rpt.Load(rptPath);

                        // Helper to update a table if it matches the selected pair
                        void UpdateIfMatch(Table t)
                        {
                            var ci = t.LogOnInfo.ConnectionInfo;
                            string curServer = ci.ServerName ?? "(null)";
                            string curDb = ci.DatabaseName ?? "(null)";

                            if (curServer.Equals(selectedServer, StringComparison.OrdinalIgnoreCase) &&
                                curDb.Equals(selectedDatabase, StringComparison.OrdinalIgnoreCase))
                            {
                                var logon = t.LogOnInfo;
                                if (!string.IsNullOrWhiteSpace(newServer))
                                    logon.ConnectionInfo.ServerName = newServer;
                                if (!string.IsNullOrWhiteSpace(newDb))
                                    logon.ConnectionInfo.DatabaseName = newDb;

                                t.ApplyLogOnInfo(logon);
                            }
                        }

                        // Main tables
                        foreach (Table t in rpt.Database.Tables)
                            UpdateIfMatch(t);

                        // Subreport tables
                        foreach (ReportDocument sub in rpt.Subreports)
                            foreach (Table t in sub.Database.Tables)
                                UpdateIfMatch(t);

                        rpt.SaveAs(rptPath);
                    }
                    finally
                    {
                        rpt.Close();
                        rpt.Dispose();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error on {rptPath}:\n{ex.Message}");
                }
            }

            RefreshChangesList();
            MessageBox.Show("Done.");
        }

        private void RefreshChangesList()
        {
            changesList.BeginUpdate();
            try
            {
                changesList.Items.Clear();

                var pairs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (string rptPath in filesList.Items)
                {
                    if (!File.Exists(rptPath)) continue;

                    var rpt = new ReportDocument();
                    try
                    {
                        rpt.Load(rptPath);

                        // Main report
                        foreach (Table t in rpt.Database.Tables)
                        {
                            var ci = t.LogOnInfo.ConnectionInfo;
                            string key = $"{ci.ServerName ?? "(null)"}||{ci.DatabaseName ?? "(null)"}";
                            pairs.Add(key);
                        }

                        // Subreports
                        foreach (ReportDocument sub in rpt.Subreports)
                        {
                            foreach (Table t in sub.Database.Tables)
                            {
                                var ci = t.LogOnInfo.ConnectionInfo;
                                string key = $"{ci.ServerName ?? "(null)"}||{ci.DatabaseName ?? "(null)"}";
                                pairs.Add(key);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        changesList.Items.Add($"[ERROR] {ex.Message}");
                    }
                    finally
                    {
                        rpt.Close();
                        rpt.Dispose();
                    }
                }

                // Display distinct pairs only
                foreach (var p in pairs)
                {
                    var parts = p.Split(new[] { "||" }, StringSplitOptions.None);
                    string server = parts[0];
                    string db = parts[1];
                    changesList.Items.Add($"Server: {server} | DB: {db}");
                }
            }
            finally
            {
                changesList.EndUpdate();
            }
        }

        private string FormatEntry(string rptPath, string subreportName, string tableName, string server, string db)
        {
            string file = Path.GetFileName(rptPath);
            string scope = subreportName == null ? "Main" : $"Sub:{subreportName}";
            server = string.IsNullOrEmpty(server) ? "(null)" : server;
            db = string.IsNullOrEmpty(db) ? "(null)" : db;
            return $"{file} | {scope} | Table:{tableName} | Server:{server} | DB:{db}";
        }
        private void ChangesList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (changesList.SelectedItem == null)
                return;

            string line = changesList.SelectedItem.ToString();

            // Expected format: "Server: X | DB: Y"
            var parts = line.Split('|');
            if (parts.Length < 2) return;

            string serverPart = parts[0].Trim().Replace("Server:", "").Trim();
            string dbPart = parts[1].Trim().Replace("DB:", "").Trim();

            selectedServer = serverPart;
            selectedDatabase = dbPart;

            renameServer.Text = serverPart;
            renameDatabase.Text = dbPart;
        }

        private void aboutLabel_Click(object sender, EventArgs e)
        {
            string msg =
        @"How to Use This Tool

            1. Drag and drop Crystal Reports (.rpt) files into the file list.
            2. The program will scan each report and list all distinct Server / Database pairs.
            3. Click a pair in the list to autofill the rename boxes.
            4. Enter new Server and/or Database names.
            5. Click Apply to update all reports that use that selected pair.

            Only matching Server/DB combinations will be changed.

            ------------------------------------
            Written by Marcus Davis";

            MessageBox.Show(msg, "About Catalog Switcher",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

    }
}