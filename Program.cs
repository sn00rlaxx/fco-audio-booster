using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FO4AudioBooster
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    public class MainForm : Form
    {
        private CheckBox chkEnabled;
        private CheckBox chkFocusMode;
        private TrackBar tbOtherApps;
        private Label lblOtherAppsVal;
        private CheckBox chkBoostMaster;
        private TrackBar tbMaster;
        private Label lblMasterVal;
        private TrackBar tbPreamp;
        private Label lblPreampVal;
        private Label lblEpoStatus;
        private TextBox txtProcessNames;
        private ListBox lstSessions;
        private Label lblStatus;
        private Timer monitorTimer;

        private const string EpoConfigPath = @"C:\Program Files\EqualizerAPO\config\config.txt";
        private const string EpoMarkerStart = "# --- FCO_AUDIO_BOOSTER_START ---";
        private const string EpoMarkerEnd = "# --- FCO_AUDIO_BOOSTER_END ---";

        public MainForm()
        {
            Text = "FC Online Audio Booster - Tang Am Luong FC Online";
            Size = new Size(520, 560);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);

            BuildUI();
            CheckEqualizerApo();

            monitorTimer = new Timer();
            monitorTimer.Interval = 1000;
            monitorTimer.Tick += MonitorTimer_Tick;
            monitorTimer.Start();

            RefreshSessions();
        }

        private void BuildUI()
        {
            int y = 15;

            chkEnabled = new CheckBox
            {
                Text = "Bat che do giu am luong FC Online luon 100% (Chong tu dong giam am)",
                Location = new Point(15, y),
                Size = new Size(475, 24),
                Checked = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            Controls.Add(chkEnabled);
            y += 32;

            var lblProc = new Label
            {
                Text = "Ten tien trinh game (cach nhau boi dau phay):",
                Location = new Point(15, y),
                Size = new Size(475, 20)
            };
            Controls.Add(lblProc);
            y += 22;

            txtProcessNames = new TextBox
            {
                Text = "fifa4zf, fconline, fifa4, fc_online",
                Location = new Point(15, y),
                Size = new Size(475, 24)
            };
            Controls.Add(txtProcessNames);
            y += 34;

            chkFocusMode = new CheckBox
            {
                Text = "Che do Tap Trung: Giam am cac app khac de tieng game noi bat hon",
                Location = new Point(15, y),
                Size = new Size(475, 24),
                Checked = false
            };
            Controls.Add(chkFocusMode);
            y += 26;

            lblOtherAppsVal = new Label
            {
                Text = "Am luong app khac: 30%",
                Location = new Point(35, y + 4),
                Size = new Size(170, 20)
            };
            Controls.Add(lblOtherAppsVal);

            tbOtherApps = new TrackBar
            {
                Location = new Point(210, y),
                Size = new Size(280, 35),
                Minimum = 0,
                Maximum = 100,
                Value = 30,
                TickFrequency = 10
            };
            tbOtherApps.ValueChanged += (s, e) => lblOtherAppsVal.Text = "Am luong app khac: " + tbOtherApps.Value + "%";
            Controls.Add(tbOtherApps);
            y += 42;

            chkBoostMaster = new CheckBox
            {
                Text = "Tu dong dat Am luong Tong (Master Volume) khi choi game:",
                Location = new Point(15, y),
                Size = new Size(475, 24),
                Checked = false
            };
            Controls.Add(chkBoostMaster);
            y += 26;

            lblMasterVal = new Label
            {
                Text = "Master Volume: 100%",
                Location = new Point(35, y + 4),
                Size = new Size(170, 20)
            };
            Controls.Add(lblMasterVal);

            tbMaster = new TrackBar
            {
                Location = new Point(210, y),
                Size = new Size(280, 35),
                Minimum = 10,
                Maximum = 100,
                Value = 100,
                TickFrequency = 10
            };
            tbMaster.ValueChanged += (s, e) => lblMasterVal.Text = "Master Volume: " + tbMaster.Value + "%";
            Controls.Add(tbMaster);
            y += 45;

            var grpPreamp = new GroupBox
            {
                Text = "Khuếch đại vượt 100% (Yêu cầu Equalizer APO)",
                Location = new Point(15, y),
                Size = new Size(475, 100)
            };

            lblEpoStatus = new Label
            {
                Location = new Point(12, 22),
                Size = new Size(450, 22),
                Text = "Dang kiem tra Equalizer APO..."
            };
            grpPreamp.Controls.Add(lblEpoStatus);

            lblPreampVal = new Label
            {
                Text = "Tang them: +0 dB",
                Location = new Point(12, 54),
                Size = new Size(140, 20)
            };
            grpPreamp.Controls.Add(lblPreampVal);

            tbPreamp = new TrackBar
            {
                Location = new Point(155, 48),
                Size = new Size(230, 35),
                Minimum = 0,
                Maximum = 15,
                Value = 0,
                TickFrequency = 3
            };
            tbPreamp.ValueChanged += (s, e) => lblPreampVal.Text = "Tang them: +" + tbPreamp.Value + " dB";
            grpPreamp.Controls.Add(tbPreamp);

            var btnApplyPreamp = new Button
            {
                Text = "Ap dung",
                Location = new Point(392, 50),
                Size = new Size(72, 28)
            };
            btnApplyPreamp.Click += BtnApplyPreamp_Click;
            grpPreamp.Controls.Add(btnApplyPreamp);

            Controls.Add(grpPreamp);
            y += 110;

            var lblList = new Label
            {
                Text = "Cac ung dung dang phat am thanh (Volume Mixer):",
                Location = new Point(15, y),
                Size = new Size(320, 20)
            };
            Controls.Add(lblList);

            var btnSoundSettings = new Button
            {
                Text = "Mo Sound Settings",
                Location = new Point(350, y - 4),
                Size = new Size(140, 26)
            };
            btnSoundSettings.Click += (s, e) =>
            {
                try { Process.Start("ms-settings:apps-volume"); } catch { }
            };
            Controls.Add(btnSoundSettings);
            y += 24;

            lstSessions = new ListBox
            {
                Location = new Point(15, y),
                Size = new Size(475, 110)
            };
            Controls.Add(lstSessions);
            y += 118;

            lblStatus = new Label
            {
                Text = "Trang thai: Dang theo doi...",
                Location = new Point(15, y),
                Size = new Size(475, 22),
                ForeColor = Color.DarkGreen
            };
            Controls.Add(lblStatus);
        }

        private void CheckEqualizerApo()
        {
            if (File.Exists(EpoConfigPath))
            {
                lblEpoStatus.Text = "Equalizer APO: Da cai dat (San sang tang >100%)";
                lblEpoStatus.ForeColor = Color.DarkGreen;
                tbPreamp.Enabled = true;
            }
            else
            {
                lblEpoStatus.Text = "Chua cai Equalizer APO (Chi giu 100% & giam app khac)";
                lblEpoStatus.ForeColor = Color.DarkGoldenrod;
                tbPreamp.Enabled = false;
            }
        }

        private void BtnApplyPreamp_Click(object sender, EventArgs e)
        {
            if (!File.Exists(EpoConfigPath))
            {
                MessageBox.Show(
                    "De khuech dai am thanh vuot nguong 100% cua Windows, ban can cai dat Equalizer APO (mien phi).\n" +
                    "Hoac bat 'Loudness Equalization' trong Sound Settings -> Properties -> Enhancements.",
                    "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string content = File.ReadAllText(EpoConfigPath);
                int startIdx = content.IndexOf(EpoMarkerStart);
                int endIdx = content.IndexOf(EpoMarkerEnd);
                if (startIdx >= 0 && endIdx > startIdx)
                {
                    content = content.Remove(startIdx, (endIdx + EpoMarkerEnd.Length) - startIdx).TrimEnd();
                }

                if (tbPreamp.Value > 0)
                {
                    string block = string.Format("\r\n{0}\r\nPreamp: +{1} dB\r\n{2}\r\n",
                        EpoMarkerStart, tbPreamp.Value, EpoMarkerEnd);
                    content = content + block;
                }

                File.WriteAllText(EpoConfigPath, content);
                lblStatus.Text = "Trang thai: Da ap dung Preamp +" + tbPreamp.Value + " dB qua Equalizer APO";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Khong the ghi file cau hinh Equalizer APO (thu chay bang quyen Admin):\n" + ex.Message,
                    "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MonitorTimer_Tick(object sender, EventArgs e)
        {
            RefreshSessions();
        }

        private void RefreshSessions()
        {
            if (!chkEnabled.Checked)
            {
                lblStatus.Text = "Trang thai: Tam dung";
                lblStatus.ForeColor = Color.Gray;
                return;
            }

            var targets = new List<string>();
            foreach (var part in txtProcessNames.Text.Split(','))
            {
                string trimmed = part.Trim().ToLowerInvariant();
                if (!string.IsNullOrEmpty(trimmed))
                    targets.Add(trimmed);
            }

            bool foundGame = false;
            var displayItems = new List<string>();

            try
            {
                var enumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
                IMMDevice device;
                enumerator.GetDefaultAudioEndpoint(EDataFlow.eRender, ERole.eMultimedia, out device);

                if (chkBoostMaster.Checked)
                {
                    Guid iidEndpointVol = typeof(IAudioEndpointVolume).GUID;
                    object epVolObj;
                    device.Activate(ref iidEndpointVol, 23, IntPtr.Zero, out epVolObj);
                    var epVol = (IAudioEndpointVolume)epVolObj;
                    epVol.SetMute(false, Guid.Empty);
                    epVol.SetMasterVolumeLevelScalar(tbMaster.Value / 100f, Guid.Empty);
                    Marshal.ReleaseComObject(epVol);
                }

                Guid iidSessionMgr = typeof(IAudioSessionManager2).GUID;
                object mgrObj;
                device.Activate(ref iidSessionMgr, 23, IntPtr.Zero, out mgrObj);
                var mgr = (IAudioSessionManager2)mgrObj;

                IAudioSessionEnumerator sessionEnum;
                mgr.GetSessionEnumerator(out sessionEnum);
                int count;
                sessionEnum.GetCount(out count);

                for (int i = 0; i < count; i++)
                {
                    IAudioSessionControl ctl;
                    sessionEnum.GetSession(i, out ctl);
                    var ctl2 = ctl as IAudioSessionControl2;
                    var simpleVol = ctl as ISimpleAudioVolume;

                    if (ctl2 != null && simpleVol != null)
                    {
                        uint pid;
                        ctl2.GetProcessId(out pid);
                        string procName = "System";
                        if (pid != 0)
                        {
                            try { procName = Process.GetProcessById((int)pid).ProcessName; }
                            catch { procName = "PID:" + pid; }
                        }

                        string lower = procName.ToLowerInvariant();
                        bool isGame = false;
                        foreach (var t in targets)
                        {
                            if (lower.Contains(t))
                            {
                                isGame = true;
                                break;
                            }
                        }

                        float currentVol;
                        simpleVol.GetMasterVolume(out currentVol);
                        bool isMuted;
                        simpleVol.GetMute(out isMuted);

                        if (isGame)
                        {
                            foundGame = true;
                            if (currentVol < 0.99f || isMuted)
                            {
                                simpleVol.SetMute(false, Guid.Empty);
                                simpleVol.SetMasterVolume(1.0f, Guid.Empty);
                                currentVol = 1.0f;
                            }
                            displayItems.Add(string.Format("[GAME - 100%] {0} (PID {1})", procName, pid));
                        }
                        else
                        {
                            if (chkFocusMode.Checked && pid != 0)
                            {
                                float targetOther = tbOtherApps.Value / 100f;
                                if (Math.Abs(currentVol - targetOther) > 0.02f)
                                {
                                    simpleVol.SetMasterVolume(targetOther, Guid.Empty);
                                    currentVol = targetOther;
                                }
                            }
                            displayItems.Add(string.Format("[{0}%] {1} (PID {2})", Math.Round(currentVol * 100), procName, pid));
                        }
                    }
                    Marshal.ReleaseComObject(ctl);
                }

                Marshal.ReleaseComObject(sessionEnum);
                Marshal.ReleaseComObject(mgr);
                Marshal.ReleaseComObject(device);
                Marshal.ReleaseComObject(enumerator);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Loi am thanh: " + ex.Message;
                lblStatus.ForeColor = Color.Red;
                return;
            }

            lstSessions.BeginUpdate();
            lstSessions.Items.Clear();
            foreach (var item in displayItems)
                lstSessions.Items.Add(item);
            lstSessions.EndUpdate();

            if (foundGame)
            {
                lblStatus.Text = "Trang thai: Da khoa am luong FC Online o muc 100%!";
                lblStatus.ForeColor = Color.DarkGreen;
            }
            else
            {
                lblStatus.Text = "Trang thai: Dang cho game FC Online chay...";
                lblStatus.ForeColor = Color.DarkBlue;
            }
        }
    }

    internal enum EDataFlow { eRender = 0, eCapture = 1, eAll = 2 }
    internal enum ERole { eConsole = 0, eMultimedia = 1, eCommunications = 2 }

    [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
    internal class MMDeviceEnumeratorComObject { }

    [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IMMDeviceEnumerator
    {
        int NotImpl1();
        [PreserveSig]
        int GetDefaultAudioEndpoint(EDataFlow dataFlow, ERole role, out IMMDevice ppDevice);
    }

    [Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IMMDevice
    {
        [PreserveSig]
        int Activate(ref Guid iid, int dwClsCtx, IntPtr pActivationParams, [MarshalAs(UnmanagedType.IUnknown)] out object ppInterface);
    }

    [Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IAudioSessionManager2
    {
        int NotImpl1();
        int NotImpl2();
        [PreserveSig]
        int GetSessionEnumerator(out IAudioSessionEnumerator SessionEnum);
    }

    [Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IAudioSessionEnumerator
    {
        [PreserveSig]
        int GetCount(out int SessionCount);
        [PreserveSig]
        int GetSession(int SessionCount, out IAudioSessionControl Session);
    }

    [Guid("F4B1A599-7266-4319-A8CA-E70ACB11E8CD"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IAudioSessionControl
    {
        int NotImpl1();
    }

    [Guid("bfb7ff88-7239-4fc9-8fa2-07c950be9c6d"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IAudioSessionControl2
    {
        int NotImpl1(); int NotImpl2(); int NotImpl3(); int NotImpl4(); int NotImpl5();
        int NotImpl6(); int NotImpl7(); int NotImpl8(); int NotImpl9();
        [PreserveSig] int GetSessionIdentifier([MarshalAs(UnmanagedType.LPWStr)] out string pRetVal);
        [PreserveSig] int GetSessionInstanceIdentifier([MarshalAs(UnmanagedType.LPWStr)] out string pRetVal);
        [PreserveSig] int GetProcessId(out uint pRetVal);
    }

    [Guid("87CE5498-68D6-44E5-9215-6DA47EF883D8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface ISimpleAudioVolume
    {
        [PreserveSig] int SetMasterVolume(float fLevel, Guid EventContext);
        [PreserveSig] int GetMasterVolume(out float pfLevel);
        [PreserveSig] int SetMute(bool bMute, Guid EventContext);
        [PreserveSig] int GetMute(out bool pbMute);
    }

    [Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IAudioEndpointVolume
    {
        int NotImpl1(); int NotImpl2(); int NotImpl3(); int NotImpl4();
        [PreserveSig] int SetMasterVolumeLevelScalar(float fLevel, Guid pguidEventContext);
        int NotImpl5();
        [PreserveSig] int GetMasterVolumeLevelScalar(out float pfLevel);
        int NotImpl6(); int NotImpl7(); int NotImpl8(); int NotImpl9();
        [PreserveSig] int SetMute([MarshalAs(UnmanagedType.Bool)] bool bMute, Guid pguidEventContext);
    }
}
