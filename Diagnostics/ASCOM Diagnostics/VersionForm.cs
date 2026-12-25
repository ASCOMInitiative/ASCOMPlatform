using System;
using System.Diagnostics;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using static ASCOM.Utilities.Global;
using static ASCOM.Utilities.RegistryAccess;

namespace ASCOM.Utilities
{
    /// <summary>
    /// VersionForm class
    /// </summary>
    public partial class VersionForm
    {
        /// <summary>
        /// VersionForm initiator
        /// </summary>
        public VersionForm()
        {
            InitializeComponent();
        }

        private void VersionForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (var Profile = new RegistryAccess())
                {
                    using (RegistryKey ProfileKey = Profile.OpenSubKey3264(Registry.LocalMachine, @"SOFTWARE\ASCOM\Platform", false, RegistryAccess.RegistryAccessRights.Wow64_32Key))
                    {
                        NameLbl.Text = Conversions.ToString(ProfileKey.GetValue("Platform Name", "Unknown Name"));
                        Version.Text = Conversions.ToString(ProfileKey.GetValue("Platform Version", "Unknown Version"));
                        BuildSha.Text = Application.ProductVersion;
                    }
                }
            }

            catch (Exception ex)
            {
                Utilities.Global.LogEvent("DiagnosticsVersionForm", "Exception", EventLogEntryType.Error, EventLogErrors.DiagnosticsLoadException, ex.ToString());
                Interaction.MsgBox("Unexpected exception loading Version Form: " + ex.ToString(), MsgBoxStyle.Critical, "Version load error");
            }

        }
    }
}