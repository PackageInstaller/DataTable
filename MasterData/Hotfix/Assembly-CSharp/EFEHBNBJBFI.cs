using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using CommonFrameWork;
using DG.Tweening;
using Framework.Runtime;
using GF2.Logic.Oversea;
using GF2.Message;
using GF2.SDK;
using GameAOTMain.Framework.HDiffPath;
using Ionic.Zip;
using LitJson;
using LogEngine;
using MICASDK;
using Playstation.SDKBridge;
using StaticTable;
using UnityEngine;
using UnityEngine.Networking;

public class EFEHBNBJBFI
{
	private class NHNOKJAOKPA : global::EGPLJDNJKAD<EFEHBNBJBFI>
	{
		public void GADGPIKLDGC(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object KLEKEKBHFIK, int EBIKBKEKOHI, object LCHDHKPOFMB)
		{
			if (EBIKBKEKOHI == 33006)
			{
				FFFGAJGEOLP.OBOONDNMPED<IGHGIOLPFNC>();
			}
		}

		public NHNOKJAOKPA()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private class BKHEJNDCIGJ : global::LKIEDBJHDOG<EFEHBNBJBFI>
	{
		private global::HNKLHDJFJJL<EFEHBNBJBFI> JDMEEOAMAEI;

		private int LIOPGADLLDH = 3;

		private int CFCPJGNEOAB;

		private bool IFKNLDIAHPK;

		private float HFCNDALFBBK;

		private void CGCFEGAGNJK()
		{
			CFCPJGNEOAB++;
			if (CFCPJGNEOAB > LIOPGADLLDH)
			{
				MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(105L), null, (object BLBAOLKJKLI) =>
				{
					CFCPJGNEOAB = 1;
					IFKNLDIAHPK = true;
					HFCNDALFBBK = 0f;
					Singlet<PlatformLoginManager>.Instance.ChangeSDKServer(NKEPHIMPAMG);
				}, null, -100, showCancelButton: false);
			}
			else
			{
				IFKNLDIAHPK = true;
				HFCNDALFBBK = 0f;
				Singlet<PlatformLoginManager>.Instance.ChangeSDKServer(NKEPHIMPAMG);
			}
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			JDMEEOAMAEI = FFFGAJGEOLP;
			Singleton<MessageSystemEx>.Instance.SendMessage(35004u, LanguageDataManager.Instance.GetLanguageStringContent(15L));
			CFCPJGNEOAB = 1;
			IFKNLDIAHPK = true;
			HFCNDALFBBK = 0f;
			Singlet<PlatformLoginManager>.Instance.ChangeSDKServer(NKEPHIMPAMG);
		}

		[CompilerGenerated]
		private void LNIFONKIHCB(object BLBAOLKJKLI)
		{
			CFCPJGNEOAB = 1;
			IFKNLDIAHPK = true;
			HFCNDALFBBK = 0f;
			Singlet<PlatformLoginManager>.Instance.ChangeSDKServer(NKEPHIMPAMG);
		}

		private void NKEPHIMPAMG(object BPNAMLNEDMJ)
		{
			IFKNLDIAHPK = false;
			HFCNDALFBBK = 0f;
			if (BPNAMLNEDMJ == null)
			{
				LoggerHelper.Error(" ChangeSDKServer === null; ");
				CGCFEGAGNJK();
			}
			else if (string.IsNullOrEmpty(BPNAMLNEDMJ as string))
			{
				LoggerHelper.Error(" ChangeSDKServer Is Empty ");
				CGCFEGAGNJK();
			}
			else
			{
				JDMEEOAMAEI.OBOONDNMPED<PENIEDPDLCD>();
			}
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, global::LKIEDBJHDOG<EFEHBNBJBFI> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			CFCPJGNEOAB = 0;
			IFKNLDIAHPK = false;
			HFCNDALFBBK = 0f;
		}

		public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
		{
			base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
			if (IFKNLDIAHPK)
			{
				HFCNDALFBBK += LPEDLCHNPJK;
				if (HFCNDALFBBK > 10f)
				{
					IFKNLDIAHPK = false;
					HFCNDALFBBK = 0f;
					CGCFEGAGNJK();
				}
			}
		}
	}

	private class MDONALLLDBB : global::LKIEDBJHDOG<EFEHBNBJBFI>
	{
		private global::HNKLHDJFJJL<EFEHBNBJBFI> JDMEEOAMAEI;

		private int AODNFAENJLO;

		private string FNCPBHNJOGO;

		private COJIDHABEIF GCDNBIMGPIM;

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			bool flag = false;
			if (!PKGFMGDOGIK() | flag)
			{
				DJJAPBCFOKB();
				return;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(35017u, 0f);
			if (ResUtils.LPFGDLLICLH == ResUtils.EKOAHJMFEOO.Custom_Compatible)
			{
				GEKAFJACJAG();
			}
			else
			{
				DBPFFEIDJAA();
			}
		}

		private void NGEHDDFHPIM(object KLEKEKBHFIK, KKLHGHOHIFL ILCDDLDDHCM)
		{
			if (AODNFAENJLO == ILCDDLDDHCM.ADKKCCMNPCJ)
			{
				Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI -= NGEHDDFHPIM;
				Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH -= FMKOMPIHILK;
				AODNFAENJLO = -1;
				GEKAFJACJAG();
			}
		}

		[CompilerGenerated]
		private void OLPOFLHMPMO(object BLBAOLKJKLI)
		{
			DBPFFEIDJAA();
		}

		private void MOCBLBLMFOB()
		{
			GameSettingConfig.SetString("CopyStreamingAsset2", IKCKCEKMIBG());
		}

		private bool PKGFMGDOGIK()
		{
			if (!ResUtils.JKNJNCPPHFL)
			{
				return false;
			}
			if (GameSettingConfig.GetString("CopyStreamingAsset2").Equals(IKCKCEKMIBG()))
			{
				return false;
			}
			return true;
		}

		private void GEKAFJACJAG()
		{
			if (GCDNBIMGPIM != null)
			{
				GCDNBIMGPIM.GCOIBHGFMOC();
			}
			GCDNBIMGPIM = new COJIDHABEIF();
			GCDNBIMGPIM.LPGHBBNLIFA(FNCPBHNJOGO);
			GCDNBIMGPIM.Start();
		}

		private void DJJAPBCFOKB()
		{
			OBOONDNMPED<PIMMFDLJJOB>(JDMEEOAMAEI);
		}

		private string IKCKCEKMIBG()
		{
			return $"{ClientConfig.ClientVersion.Major}.{ClientConfig.ClientVersion.Minor}.{ClientConfig.ClientVersion.Client}.{ResUtils.CEILOCIKAFC}";
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, global::LKIEDBJHDOG<EFEHBNBJBFI> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI -= NGEHDDFHPIM;
			Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH -= FMKOMPIHILK;
			if (GCDNBIMGPIM != null)
			{
				GCDNBIMGPIM.GCOIBHGFMOC();
				GCDNBIMGPIM = null;
			}
		}

		private void OGAOHPACPFG()
		{
			ResUtils.OFPOMFIEMHO = true;
		}

		private void DBPFFEIDJAA()
		{
			FNCPBHNJOGO = Path.Combine(FFHMEDHDOCG.AFCJHBHEIOE(), "Version_CopyAsset.txt");
			if (File.Exists(FNCPBHNJOGO))
			{
				File.Delete(FNCPBHNJOGO);
			}
			string text = $"{FFHMEDHDOCG.BHGBKIDALJL()}{FFHMEDHDOCG.MKPLGHLIBOA}{ClientConfig.ResVersion.Res}";
			string text2 = "Version.txt";
			string bACMMHGFDBC = text + "/" + text2;
			Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI += NGEHDDFHPIM;
			Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH += FMKOMPIHILK;
			AODNFAENJLO = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(FNCPBHNJOGO, bACMMHGFDBC);
		}

		public override void FAGHHFMMNLH(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP)
		{
			base.FAGHHFMMNLH(FFFGAJGEOLP);
			JDMEEOAMAEI = FFFGAJGEOLP;
		}

		public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
		{
			base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
			if (GCDNBIMGPIM != null)
			{
				if (GCDNBIMGPIM.EJDNGDNKGOK())
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(35017u, 100f);
					MOCBLBLMFOB();
					OGAOHPACPFG();
					DJJAPBCFOKB();
				}
				else
				{
					float num = GCDNBIMGPIM.KIHBECLLEMO() * 100f;
					Singleton<MessageSystemEx>.Instance.SendMessage(35017u, num);
				}
			}
		}

		private void FMKOMPIHILK(object KLEKEKBHFIK, ADFCBOHJHDB ILCDDLDDHCM)
		{
			Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI -= NGEHDDFHPIM;
			Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH -= FMKOMPIHILK;
			MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(107L), null, (object BLBAOLKJKLI) =>
			{
				DBPFFEIDJAA();
			}, null, -100, showCancelButton: false);
		}
	}

	private class ALODEPPPBLL : global::LKIEDBJHDOG<EFEHBNBJBFI>
	{
		private global::HNKLHDJFJJL<EFEHBNBJBFI> JDMEEOAMAEI;

		private bool IFKNLDIAHPK;

		private float HFCNDALFBBK;

		[CompilerGenerated]
		private void BBHDJLFAPEH(object BLBAOLKJKLI)
		{
			IFKNLDIAHPK = true;
			HFCNDALFBBK = 0f;
			Singlet<PlatformLoginManager>.Instance.ReqGateInfo(FNHGBMDOKOE);
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			JDMEEOAMAEI = FFFGAJGEOLP;
			IFKNLDIAHPK = true;
			HFCNDALFBBK = 0f;
			Singlet<PlatformLoginManager>.Instance.ReqGateInfo(FNHGBMDOKOE);
			Singleton<MessageSystemEx>.Instance.SendMessage(35004u, LanguageDataManager.Instance.GetLanguageStringContent(15L));
		}

		private void FNHGBMDOKOE(object BPHHALPPCME)
		{
			IFKNLDIAHPK = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(35002u, null);
			JDMEEOAMAEI.OBOONDNMPED<BNLLICBPLBK>();
		}

		private void FBOGMFFODIP()
		{
			MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(105L), null, (object BLBAOLKJKLI) =>
			{
				IFKNLDIAHPK = true;
				HFCNDALFBBK = 0f;
				Singlet<PlatformLoginManager>.Instance.ReqGateInfo(FNHGBMDOKOE);
			}, null, -100, showCancelButton: false);
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, global::LKIEDBJHDOG<EFEHBNBJBFI> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			IFKNLDIAHPK = false;
			HFCNDALFBBK = 0f;
		}

		public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
		{
			base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
			if (IFKNLDIAHPK)
			{
				HFCNDALFBBK += LPEDLCHNPJK;
				if (HFCNDALFBBK > 10f)
				{
					FBOGMFFODIP();
				}
			}
		}
	}

	private class MNHDGEILLAC : global::LKIEDBJHDOG<EFEHBNBJBFI>
	{
		private global::HNKLHDJFJJL<EFEHBNBJBFI> JDMEEOAMAEI;

		private int LIOPGADLLDH = 3;

		private int CFCPJGNEOAB;

		private bool IFKNLDIAHPK;

		private float HFCNDALFBBK;

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, global::LKIEDBJHDOG<EFEHBNBJBFI> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			CFCPJGNEOAB = 0;
			IFKNLDIAHPK = false;
			HFCNDALFBBK = 0f;
			if (KBEBLHEANKM.JMCMDBIOGOP())
			{
				HGJBCKELKPO(33005, HNEOCICHKGP);
				HGJBCKELKPO(33010, HOHBDBKOENA);
			}
		}

		[CompilerGenerated]
		private void LNIFONKIHCB(object BLBAOLKJKLI)
		{
			CFCPJGNEOAB = 1;
			IFKNLDIAHPK = true;
			HFCNDALFBBK = 0f;
			Singlet<PlatformLoginManager>.Instance.ReqMainUrl(JCIKEDEFEHI);
		}

		private bool HNEOCICHKGP(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
		{
			LGJAPIJEIPB();
			return true;
		}

		private void CGCFEGAGNJK()
		{
			CFCPJGNEOAB++;
			if (CFCPJGNEOAB > LIOPGADLLDH)
			{
				MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(105L), null, (object BLBAOLKJKLI) =>
				{
					CFCPJGNEOAB = 1;
					IFKNLDIAHPK = true;
					HFCNDALFBBK = 0f;
					Singlet<PlatformLoginManager>.Instance.ReqMainUrl(JCIKEDEFEHI);
				}, null, -100, showCancelButton: false);
			}
			else
			{
				IFKNLDIAHPK = true;
				HFCNDALFBBK = 0f;
				Singlet<PlatformLoginManager>.Instance.ReqMainUrl(JCIKEDEFEHI);
			}
		}

		private bool HOHBDBKOENA(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
		{
			MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(153L), null, (object BLBAOLKJKLI) =>
			{
				JIEKFDAOPMK();
			}, null, -100, showCancelButton: false);
			return true;
		}

		private void JCIKEDEFEHI(object BPNAMLNEDMJ)
		{
			IFKNLDIAHPK = false;
			HFCNDALFBBK = 0f;
			if (BPNAMLNEDMJ == null)
			{
				LoggerHelper.Error(" OnGetMainUrl === null; ");
				CGCFEGAGNJK();
				return;
			}
			if (string.IsNullOrEmpty(BPNAMLNEDMJ as string))
			{
				LoggerHelper.Error(" OnGetMainUrl Is Empty ");
				CGCFEGAGNJK();
				return;
			}
			if (!HHAPOIFGEMN.NCICHELCNFC())
			{
				GameRoot.Instance.KEOFHCPAJHM(CPKOIADFCIL: true);
			}
			if (!KBEBLHEANKM.JMCMDBIOGOP())
			{
				JDMEEOAMAEI.OBOONDNMPED<ALODEPPPBLL>();
			}
			else
			{
				JIEKFDAOPMK();
			}
		}

		private void EINLOHBPEGO()
		{
			JDMEEOAMAEI.OBOONDNMPED<ALODEPPPBLL>();
		}

		[CompilerGenerated]
		private void IPLPGFEBLGH(object BLBAOLKJKLI)
		{
			JIEKFDAOPMK();
		}

		public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
		{
			base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
			if (IFKNLDIAHPK)
			{
				HFCNDALFBBK += LPEDLCHNPJK;
				if (HFCNDALFBBK > 10f)
				{
					IFKNLDIAHPK = false;
					HFCNDALFBBK = 0f;
					CGCFEGAGNJK();
				}
			}
		}

		private void LGJAPIJEIPB()
		{
			EINLOHBPEGO();
			if (!KBEBLHEANKM.JMCMDBIOGOP())
			{
				return;
			}
			try
			{
				string text = "";
				if (MFOJJCADFLK.FNGCCMMKDEK(text))
				{
					UnityEngine.Debug.LogError("PlaystationSDKBridge Initialize Failed: userId is nil");
				}
				else
				{
					PlaystationSDKBridge.IMEHFOJFKKB.NPDMGKJOMDO(int.Parse(text));
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("PlaystationSDKBridge Initialize Failed: " + ex.ToString());
			}
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			JDMEEOAMAEI = FFFGAJGEOLP;
			Singleton<MessageSystemEx>.Instance.SendMessage(35004u, LanguageDataManager.Instance.GetLanguageStringContent(15L));
			CFCPJGNEOAB = 1;
			IFKNLDIAHPK = true;
			HFCNDALFBBK = 0f;
			if (KBEBLHEANKM.JMCMDBIOGOP())
			{
				POKNMPLHGLK(33005, HNEOCICHKGP);
				POKNMPLHGLK(33010, HOHBDBKOENA);
			}
			Singlet<PlatformLoginManager>.Instance.ReqMainUrl(JCIKEDEFEHI);
			if (KBEBLHEANKM.LHPJEEKKJCE() && GameSettingConfig.GetInt("FirstOpenKey", -1) == -1)
			{
				GameSettingConfig.SetInt("FirstOpenKey", 1);
				if (KBEBLHEANKM.OKNPILEHHAG())
				{
					string[] param = new string[1] { "" };
					Singlet<PlatformLoginManager>.Instance.StatsEvent("gamestart", param);
				}
				else
				{
					Singlet<PlatformLoginManager>.Instance.StatsEvent("open");
				}
			}
		}

		private void JIEKFDAOPMK()
		{
			string text = "";
			if (Singlet<PlatformLoginManager>.Instance.AccountAgent.GetType() == typeof(DevelopmentAccountAgent) && PlayerPrefs.HasKey("uid"))
			{
				text = PlayerPrefs.GetString("uid");
			}
			Singlet<PlatformLoginManager>.Instance.Login(text, null);
		}
	}

	private class PENIEDPDLCD : global::LKIEDBJHDOG<EFEHBNBJBFI>
	{
		private global::HNKLHDJFJJL<EFEHBNBJBFI> JDMEEOAMAEI;

		private int LIOPGADLLDH = 3;

		private int CFCPJGNEOAB;

		private bool IFKNLDIAHPK;

		private float HFCNDALFBBK;

		private bool OEDMGEPGIDH;

		private float CICLBPJMOOO;

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			JDMEEOAMAEI = FFFGAJGEOLP;
			CFCPJGNEOAB = 1;
			IFKNLDIAHPK = true;
			HFCNDALFBBK = 0f;
			Singleton<MessageSystemEx>.Instance.SendMessage(35004u, LanguageDataManager.Instance.GetLanguageStringContent(15L));
			Singlet<PlatformLoginManager>.Instance.ReqServerList(OOPJEFIGPBN);
			KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.StartGame, 0, 1, "0", 0L, 0L);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
		}

		[CompilerGenerated]
		private void DLEIPAHMKMO(object BLBAOLKJKLI)
		{
			CFCPJGNEOAB = 1;
			IFKNLDIAHPK = true;
			HFCNDALFBBK = 0f;
			Singlet<PlatformLoginManager>.Instance.ReqServerList(OOPJEFIGPBN);
		}

		private void OBMNPFCDPOK()
		{
			if (!KBEBLHEANKM.JMCMDBIOGOP())
			{
				JDMEEOAMAEI.OBOONDNMPED<HIDPMNNMBIP>();
			}
			else if (KBEBLHEANKM.BMFEIGNDHHH() && KBEBLHEANKM.OKNPILEHHAG())
			{
				JDMEEOAMAEI.OBOONDNMPED<HIDPMNNMBIP>();
			}
		}

		public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
		{
			base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
			if (IFKNLDIAHPK)
			{
				HFCNDALFBBK += LPEDLCHNPJK;
				if (HFCNDALFBBK > 10f)
				{
					IFKNLDIAHPK = false;
					HFCNDALFBBK = 0f;
					CGCFEGAGNJK();
				}
			}
			if (OEDMGEPGIDH)
			{
				CICLBPJMOOO += LPEDLCHNPJK;
				if (CICLBPJMOOO > 5f)
				{
					OEDMGEPGIDH = false;
					CICLBPJMOOO = 0f;
					LLCPBEMEJPI();
				}
			}
		}

		private string CKEMJBPGNIP(string GDDCJOCOFOF)
		{
			string text = null;
			if (string.IsNullOrEmpty(GDDCJOCOFOF))
			{
				return "intl";
			}
			try
			{
				JsonData jsonData = JsonMapper.ToObject(GDDCJOCOFOF);
				string text2 = (string)jsonData.get_Item("countryCode");
				if ((string)jsonData.get_Item("continent") == "Asia")
				{
					if (text2 == "JP")
					{
						text = "jp";
					}
					else
					{
						text = ((!(text2 == "KR")) ? "tw" : "kr");
					}
				}
				else
				{
					text = "intl";
				}
			}
			catch (Exception)
			{
			}
			if (string.IsNullOrEmpty(text))
			{
				text = "intl";
			}
			return text;
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, global::LKIEDBJHDOG<EFEHBNBJBFI> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			CFCPJGNEOAB = 0;
			IFKNLDIAHPK = false;
			HFCNDALFBBK = 0f;
		}

		[CompilerGenerated]
		private void EGIMHHPJHFL(object ILNNHDBMNMF)
		{
			IBJAOFALHLO();
			KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.StartGame, 0, 2, "0", 0L, 0L);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
		}

		private void EINLOHBPEGO()
		{
			JDMEEOAMAEI.OBOONDNMPED<MNHDGEILLAC>();
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.PlatformLoginManagerInitialized, null, null);
			if (DeviceInfoHelper.PJNICFICPHG() >= 12)
			{
				PIAPIPJJJCG pIAPIPJJJCG = new PIAPIPJJJCG(GEJEOGHHPOB.Relaunch, -1, 0, 0L);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.DownloadFunnelLog, null, pIAPIPJJJCG);
			}
			else
			{
				PIAPIPJJJCG pIAPIPJJJCG2 = new PIAPIPJJJCG(GEJEOGHHPOB.OpenGame, -1, 0, 0L);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.DownloadFunnelLog, null, pIAPIPJJJCG2);
			}
		}

		private void NOMNJEBKMGJ(string PLDNADKNAIA)
		{
			if (OEDMGEPGIDH)
			{
				OEDMGEPGIDH = false;
				CICLBPJMOOO = 0f;
				string value = (ClientConfig.CurrentServerName = CKEMJBPGNIP(PLDNADKNAIA));
				GameSettingConfig.SetString("SelectedServerName", value);
				DJJAPBCFOKB();
			}
		}

		private void CGCFEGAGNJK()
		{
			CFCPJGNEOAB++;
			if (CFCPJGNEOAB > LIOPGADLLDH)
			{
				MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(105L), null, (object BLBAOLKJKLI) =>
				{
					CFCPJGNEOAB = 1;
					IFKNLDIAHPK = true;
					HFCNDALFBBK = 0f;
					Singlet<PlatformLoginManager>.Instance.ReqServerList(OOPJEFIGPBN);
				}, null, -100, showCancelButton: false);
			}
			else
			{
				IFKNLDIAHPK = true;
				HFCNDALFBBK = 0f;
				Singlet<PlatformLoginManager>.Instance.ReqServerList(OOPJEFIGPBN);
			}
		}

		[CompilerGenerated]
		private void JCAAKBNMFIP(object ILNNHDBMNMF)
		{
			OBMNPFCDPOK();
			KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.StartGame, 0, 3, "0", 0L, 0L);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
		}

		private void DJJAPBCFOKB()
		{
			NDLPBGGFIIO.LMOMABHBDPI();
			Singleton<MessageSystemEx>.Instance.SendMessage(35004u, LanguageDataManager.Instance.GetLanguageStringContent(15L));
			Singleton<MessageSystemEx>.Instance.SendMessage(33027u, null);
			MethodInfo method = typeof(PlatformLoginManager).GetMethod("Initialize");
			Action<object> action = (object ILNNHDBMNMF) =>
			{
				IBJAOFALHLO();
				KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.StartGame, 0, 2, "0", 0L, 0L);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
			};
			Action<object> action2 = (object ILNNHDBMNMF) =>
			{
				OBMNPFCDPOK();
				KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.StartGame, 0, 3, "0", 0L, 0L);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
			};
			method.Invoke(Singlet<PlatformLoginManager>.Instance, new object[2] { action, action2 });
		}

		private void CFDGMOIMOHE()
		{
			OEDMGEPGIDH = true;
			CICLBPJMOOO = 0f;
			GameRoot.Instance.StartCoroutineSys(CNBEDDMEGPA.AKHNNFLIHCK(NOMNJEBKMGJ));
		}

		private void OOPJEFIGPBN(object BPNAMLNEDMJ)
		{
			IFKNLDIAHPK = false;
			HFCNDALFBBK = 0f;
			if (BPNAMLNEDMJ == null)
			{
				LoggerHelper.Error(" ReqServerList === null; ");
				CGCFEGAGNJK();
			}
			else if (string.IsNullOrEmpty(BPNAMLNEDMJ as string))
			{
				LoggerHelper.Error(" ReqServerList Is Empty ");
				CGCFEGAGNJK();
			}
			else if (KBEBLHEANKM.LHPJEEKKJCE() && GameRoot.Instance.ChannelType == PlatformSetting.ChannelType.HaoPlay)
			{
				string text = GameSettingConfig.GetString("SelectedServerName");
				if (string.IsNullOrEmpty(text))
				{
					CFDGMOIMOHE();
					return;
				}
				ClientConfig.CurrentServerName = text;
				DJJAPBCFOKB();
			}
			else
			{
				DJJAPBCFOKB();
			}
		}

		private void LLCPBEMEJPI()
		{
			string value = (ClientConfig.CurrentServerName = CKEMJBPGNIP(""));
			GameSettingConfig.SetString("SelectedServerName", value);
			DJJAPBCFOKB();
		}

		private void IBJAOFALHLO()
		{
			EINLOHBPEGO();
		}
	}

	private class BNLLICBPLBK : global::LKIEDBJHDOG<EFEHBNBJBFI>
	{
		private global::HNKLHDJFJJL<EFEHBNBJBFI> JDMEEOAMAEI;

		private bool IFKNLDIAHPK;

		private float HFCNDALFBBK;

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, global::LKIEDBJHDOG<EFEHBNBJBFI> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			IFKNLDIAHPK = false;
			HFCNDALFBBK = 0f;
		}

		private void DJJAPBCFOKB()
		{
			JDMEEOAMAEI.OBOONDNMPED<FCODILHNPLF>();
		}

		[CompilerGenerated]
		private void BBHDJLFAPEH(object BLBAOLKJKLI)
		{
			IFKNLDIAHPK = true;
			HFCNDALFBBK = 0f;
			Singlet<PlatformLoginManager>.Instance.ReqVersionInfo(HMDNDFECHLJ);
		}

		private void FBOGMFFODIP()
		{
			MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(105L), null, (object BLBAOLKJKLI) =>
			{
				IFKNLDIAHPK = true;
				HFCNDALFBBK = 0f;
				Singlet<PlatformLoginManager>.Instance.ReqVersionInfo(HMDNDFECHLJ);
			}, null, -100, showCancelButton: false);
		}

		private void HMDNDFECHLJ(object BPNAMLNEDMJ)
		{
			IFKNLDIAHPK = false;
			try
			{
				switch ((int)BPNAMLNEDMJ)
				{
				case 0:
					FBOGMFFODIP();
					break;
				case 1:
					DJJAPBCFOKB();
					break;
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("ReqVersionCallBackError " + ex.Message);
				DJJAPBCFOKB();
			}
		}

		public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
		{
			base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
			if (IFKNLDIAHPK)
			{
				HFCNDALFBBK += LPEDLCHNPJK;
				if (HFCNDALFBBK > 10f)
				{
					IFKNLDIAHPK = false;
					HFCNDALFBBK = 0f;
					FBOGMFFODIP();
				}
			}
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			JDMEEOAMAEI = FFFGAJGEOLP;
			IFKNLDIAHPK = true;
			HFCNDALFBBK = 0f;
			Singleton<MessageSystemEx>.Instance.SendMessage(35004u, LanguageDataManager.Instance.GetLanguageStringContent(16L));
			Singlet<PlatformLoginManager>.Instance.ReqVersionInfo(HMDNDFECHLJ);
		}
	}

	public class BEMMGEJEPGL : global::LKIEDBJHDOG<EFEHBNBJBFI>
	{
		private class DLLFGDDOPFD : global::EGPLJDNJKAD<BEMMGEJEPGL>
		{
			public DLLFGDDOPFD()
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			public void GADGPIKLDGC(global::HNKLHDJFJJL<BEMMGEJEPGL> FFFGAJGEOLP, object KLEKEKBHFIK, int EBIKBKEKOHI, object LCHDHKPOFMB)
			{
			}
		}

		private class MKBNEAKFCKI : global::LKIEDBJHDOG<BEMMGEJEPGL>
		{
			[CompilerGenerated]
			private sealed class CLIGBCIHLHF : IEnumerator<object>, IEnumerator, IDisposable
			{
				private int _003C_003E1__state;

				private object _003C_003E2__current;

				public Action<object> callback;

				private UnityWebRequest _003Cwww_003E5__2;

				object IEnumerator<object>.Current
				{
					[DebuggerHidden]
					get
					{
						if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_0007: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error: End of method reached without returning.*/;
					}
				}

				object IEnumerator.Current
				{
					[DebuggerHidden]
					get
					{
						if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_0007: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error: End of method reached without returning.*/;
					}
				}

				[DebuggerHidden]
				public CLIGBCIHLHF(int _003C_003E1__state)
				{
					this._003C_003E1__state = _003C_003E1__state;
				}

				[DebuggerHidden]
				void IDisposable.Dispose()
				{
				}

				private bool MoveNext()
				{
					switch (_003C_003E1__state)
					{
					default:
						return false;
					case 0:
						_003C_003E1__state = -1;
						_003C_003E2__current = null;
						_003C_003E1__state = 1;
						return true;
					case 1:
					{
						_003C_003E1__state = -1;
						string uri = ClientConfig.ReqResUrl + "&t=" + DateTime.Now.Ticks;
						_003Cwww_003E5__2 = UnityWebRequest.Get(uri);
						_003Cwww_003E5__2.SendWebRequest();
						break;
					}
					case 2:
						_003C_003E1__state = -1;
						break;
					}
					if (!_003Cwww_003E5__2.isDone && string.IsNullOrEmpty(_003Cwww_003E5__2.error))
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 2;
						return true;
					}
					if (!string.IsNullOrEmpty(_003Cwww_003E5__2.error) || _003Cwww_003E5__2.downloadHandler.data.Length == 0)
					{
						_003Cwww_003E5__2.Dispose();
						callback?.Invoke(null);
						return false;
					}
					string text = _003Cwww_003E5__2.downloadHandler.text;
					_003Cwww_003E5__2.Dispose();
					callback?.Invoke(text);
					return false;
				}

				bool IEnumerator.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					return this.MoveNext();
				}

				[DebuggerHidden]
				void IEnumerator.Reset()
				{
					throw new NotSupportedException();
				}
			}

			private bool EKPEDGJEFOC;

			private bool KPJGPIIFHND;

			private Coroutine PMOCOOEKAFN;

			[IteratorStateMachine(typeof(CLIGBCIHLHF))]
			private IEnumerator PHEABIOIEOK(Action<object> JJKNCOLEFOO)
			{
				//yield-return decompiler failed: Could not find currentField
				return new CLIGBCIHLHF(0)
				{
					callback = JJKNCOLEFOO
				};
			}

			public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<BEMMGEJEPGL> FFFGAJGEOLP, global::LKIEDBJHDOG<BEMMGEJEPGL> PPDCFMMNJGJ)
			{
				base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
				KPJGPIIFHND = true;
				EKPEDGJEFOC = false;
				ResUtils.PNNALBIAHDM = false;
				ResUtils.MKCFABHIPHI = false;
				Singleton<MessageSystemEx>.Instance.RemoveListener(1148u, AIIEGBFPCOI);
				if (PMOCOOEKAFN != null)
				{
					GameRoot.Instance.OFDOEHKHDFF(PMOCOOEKAFN);
				}
			}

			private bool GOPJPJLKAHM(string MJILPPOCJNG)
			{
				if (string.IsNullOrEmpty(MJILPPOCJNG))
				{
					return false;
				}
				GFVersion.Parse(MJILPPOCJNG);
				string[] array = MJILPPOCJNG.Split('.');
				if (array.Length != 2)
				{
					return false;
				}
				int num = int.Parse(array[0]);
				int num2 = int.Parse(array[1]);
				if (num > ClientConfig.ResVersion.Code || num2 > ClientConfig.ResVersion.Res)
				{
					return true;
				}
				return false;
			}

			public override void GDFIIIIBNKO(global::HNKLHDJFJJL<BEMMGEJEPGL> FFFGAJGEOLP, object LCHDHKPOFMB = null)
			{
				base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
				KPJGPIIFHND = false;
				EKPEDGJEFOC = false;
				Singleton<MessageSystemEx>.Instance.AddListener(1148u, AIIEGBFPCOI);
			}

			private bool KNFJNCMDADG(string MJILPPOCJNG)
			{
				if (string.IsNullOrEmpty(MJILPPOCJNG))
				{
					return false;
				}
				if (ClientConfig.BinaryVersion == null)
				{
					return false;
				}
				string text = "";
				text = ((!ClientConfig.BinaryVersion.Binary.Contains("_")) ? ClientConfig.BinaryVersion.Binary : ClientConfig.BinaryVersion.Binary.Split('_')[0]);
				int.TryParse(text, out var result);
				int num = int.Parse(MJILPPOCJNG);
				if (result == 0 || num == 0)
				{
					return false;
				}
				if (result < num)
				{
					return true;
				}
				return false;
			}

			private void JPPMBNLGDIK()
			{
				if (PMOCOOEKAFN != null)
				{
					GameRoot.Instance.OFDOEHKHDFF(PMOCOOEKAFN);
				}
				PMOCOOEKAFN = GameRoot.Instance.StartCoroutineSys(PHEABIOIEOK(ECFBNHLDEBG));
			}

			private void AIIEGBFPCOI(DNJBEJGCEKM DKMPBDOFJNA)
			{
				JPPMBNLGDIK();
			}

			private void ECFBNHLDEBG(object BPHHALPPCME)
			{
				try
				{
					if (BPHHALPPCME == null)
					{
						EKPEDGJEFOC = false;
						return;
					}
					if (KPJGPIIFHND)
					{
						return;
					}
					JsonData jsonData = JsonMapper.ToObject(BPHHALPPCME as string).get_Item("data");
					string mJILPPOCJNG = jsonData.get_Item("MustUpdateVersionClient").String;
					string mJILPPOCJNG2 = jsonData.get_Item("MustUpdateVersionStc").String;
					string mJILPPOCJNG3 = jsonData.get_Item("MustUpdateVersionBin").String;
					JsonData jsonData2 = jsonData.get_Item("IsCloseBattle");
					bool flag = false;
					if (jsonData2 != null)
					{
						flag = jsonData2.Int != 0;
					}
					if (GOPJPJLKAHM(mJILPPOCJNG) || MOJBDBDLGCL(mJILPPOCJNG2) || KNFJNCMDADG(mJILPPOCJNG3))
					{
						if (ResUtils.NPEHJKNKKEA(flag))
						{
							ResUtils.BOODEJGGHLB();
						}
						else
						{
							ResUtils.MKCFABHIPHI = true;
							ResUtils.PNNALBIAHDM = flag;
						}
					}
				}
				catch (Exception)
				{
				}
				EKPEDGJEFOC = false;
			}

			private bool MOJBDBDLGCL(string MJILPPOCJNG)
			{
				if (string.IsNullOrEmpty(MJILPPOCJNG))
				{
					return false;
				}
				if (!int.TryParse(MJILPPOCJNG, out var result))
				{
					return false;
				}
				if (!int.TryParse(ClientConfig.StcTableVersion, out var result2))
				{
					return false;
				}
				if (result > result2)
				{
					return true;
				}
				return false;
			}

			public override void LKOLLIOIEBI(global::HNKLHDJFJJL<BEMMGEJEPGL> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
			{
				base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
				if (!ClientConfig.IsAudit && ResUtils.MKCFABHIPHI && ResUtils.NPEHJKNKKEA(ResUtils.PNNALBIAHDM))
				{
					ResUtils.BOODEJGGHLB();
					ResUtils.MKCFABHIPHI = false;
				}
			}
		}

		private class IGMHEJNEDLP : global::LKIEDBJHDOG<BEMMGEJEPGL>
		{
		}

		private class LAMOFBNHAMK : global::LKIEDBJHDOG<BEMMGEJEPGL>
		{
			private global::HNKLHDJFJJL<BEMMGEJEPGL> INEKKKBCCKI;

			private void CHPLBNMNKEE()
			{
				foreach (CNIHEGJDDHA item in Singleton<ANLAMDLLMCM>.Instance.KKAOKJFIOCA())
				{
					if (!Singleton<ANLAMDLLMCM>.Instance.EGPBMIHPMAH(item.IHCHOJFOAAJ))
					{
						continue;
					}
					HNOIJIAPLAD dMLAAAJAFLL = HOMJKCMHFCE.AFEFBLCNOHI(item.AKLDKDNDKIP);
					OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(item.AKLDKDNDKIP);
					if (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0)
					{
						if (Singleton<AccountNetCmdHandler>.Instance.AJNIKHOFMBG == JKOOCLMHKOP.StatusBattle)
						{
							Singleton<AccountNetCmdHandler>.Instance.LLBKPOMGMKF(JKOOCLMHKOP.StatusNormal);
						}
						if (item.PAPJDGEPNMB == 2)
						{
							Singleton<FBMILMFLJFI>.Instance.CGPFHCFLGKE(OPAIOHOAACK.GameNewbie);
						}
						else
						{
							Singleton<FBMILMFLJFI>.Instance.LIKKNABGLED(dMLAAAJAFLL, oJKLJBHFLLF, item.IHCHOJFOAAJ);
						}
						return;
					}
				}
				Singleton<FBMILMFLJFI>.Instance.CPJMIPAOJBJ();
			}

			private void CFHKCAAIPCA(int FBALCCPOKGO)
			{
				if (FBALCCPOKGO == -1000001)
				{
					Singleton<NODBLCLNAJG>.Instance.LKHEEEJAMNP();
					CHPLBNMNKEE();
				}
			}

			public override void GDFIIIIBNKO(global::HNKLHDJFJJL<BEMMGEJEPGL> FFFGAJGEOLP, object LCHDHKPOFMB = null)
			{
				base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
				INEKKKBCCKI = FFFGAJGEOLP;
				Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.SequenceStage);
				Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.NormalStage, CFHKCAAIPCA);
			}
		}

		private class HPGNOPCLFBF : global::LKIEDBJHDOG<BEMMGEJEPGL>
		{
			private global::HNKLHDJFJJL<BEMMGEJEPGL> JDMEEOAMAEI;

			private bool GDNAHAMPMLO;

			private void NLLJJEENPMK(DNJBEJGCEKM DKMPBDOFJNA)
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0009: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000b: Stack underflow*/ != (sbyte)(/*Error near IL_0008: Stack underflow*/ - /*Error near IL_0008: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 3;
				_ = null;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}

			private void NJNFNAILBHG(ODLADGBCMBL IHIJNGMLPPK)
			{
				if (IHIJNGMLPPK.DGOCBGIPNOG)
				{
					JDMEEOAMAEI.OBOONDNMPED<NCJAECEDKHH>();
				}
				else
				{
					FKDGNKNMKLB();
				}
			}

			public override void FAGHHFMMNLH(global::HNKLHDJFJJL<BEMMGEJEPGL> FFFGAJGEOLP)
			{
				base.FAGHHFMMNLH(FFFGAJGEOLP);
				JDMEEOAMAEI = FFFGAJGEOLP;
			}

			private void AKKKAIOIHPA(DNJBEJGCEKM JENJHNLHGFO)
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0009: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000b: Stack underflow*/ != (sbyte)(/*Error near IL_0008: Stack underflow*/ - /*Error near IL_0008: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 3;
				_ = null;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}

			private void MODICEEOPPK()
			{
				Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ODLADGBCMBL>(AFKDMDMGOAJ.MsgScGetPrefaceRecord, NJNFNAILBHG);
				Singleton<MessageSystemEx>.Instance.RemoveListener(1375u, BDIEBHICHFP);
				Singleton<MessageSystemEx>.Instance.RemoveListener(1376u, AKKKAIOIHPA);
				Singleton<MessageSystemEx>.Instance.RemoveListener(1377u, NLLJJEENPMK);
			}

			private void LGHFPIJBEKF()
			{
				JDAJIOOMBGG dKMPBDOFJNA = new JDAJIOOMBGG();
				Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
			}

			private void BDIEBHICHFP(DNJBEJGCEKM JENJHNLHGFO)
			{
				GLGEHFLKGHH();
			}

			public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<BEMMGEJEPGL> FFFGAJGEOLP, global::LKIEDBJHDOG<BEMMGEJEPGL> PPDCFMMNJGJ)
			{
				base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
				MODICEEOPPK();
			}

			private void GLGEHFLKGHH()
			{
				HMHMCBGKKPN dKMPBDOFJNA = new HMHMCBGKKPN();
				Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
			}

			private void FKDGNKNMKLB()
			{
				Singleton<AccountNetCmdHandler>.Instance.MIPPGGPNJKH();
				Singleton<JIOGEJPBIEP>.Instance.HMCHLCOPJCB();
				HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(LKPKEOCIFAI.NFHGNKKDPII.LKMHABAAAAG);
				Singleton<FBMILMFLJFI>.Instance.NEKNNKFCHEE(dataById);
			}

			private void BKLNOBHICGJ()
			{
				Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ODLADGBCMBL>(AFKDMDMGOAJ.MsgScGetPrefaceRecord, NJNFNAILBHG);
				Singleton<MessageSystemEx>.Instance.AddListener(1375u, BDIEBHICHFP);
				Singleton<MessageSystemEx>.Instance.AddListener(1376u, AKKKAIOIHPA);
				Singleton<MessageSystemEx>.Instance.AddListener(1377u, NLLJJEENPMK);
			}

			public override void GDFIIIIBNKO(global::HNKLHDJFJJL<BEMMGEJEPGL> FFFGAJGEOLP, object LCHDHKPOFMB = null)
			{
				base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
				BKLNOBHICGJ();
				if (Singleton<AccountNetCmdHandler>.Instance.FMKLGGOPFMO)
				{
					FKDGNKNMKLB();
				}
				else
				{
					LGHFPIJBEKF();
				}
			}
		}

		private class NCJAECEDKHH : global::LKIEDBJHDOG<BEMMGEJEPGL>
		{
			[CompilerGenerated]
			private sealed class GEKGMIHEECE
			{
				public OFFJEHPJNCP battleScene;

				public NCJAECEDKHH _003C_003E4__this;

				internal void MNACKHGJNKC()
				{
					_003C_003E4__this.PCJHJNPHIAA(battleScene);
				}

				public GEKGMIHEECE()
				{
					//IL_0003: Invalid comparison between Unknown and I
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				}
			}

			[CompilerGenerated]
			private sealed class KCLCCLACKID
			{
				public CanvasGroup canvasGroup;

				internal float GFPHGDIDKFO()
				{
					return canvasGroup.alpha;
				}

				internal void DAKNDANOGAF(float value)
				{
					canvasGroup.alpha = value;
				}

				public KCLCCLACKID()
				{
					//IL_0003: Invalid comparison between Unknown and I
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				}
			}

			private global::HNKLHDJFJJL<BEMMGEJEPGL> JDMEEOAMAEI;

			private void MMBFMCLGCHF()
			{
				if (Singleton<AccountNetCmdHandler>.Instance.GBKJBBCKIDI(1))
				{
					JDMEEOAMAEI.OBOONDNMPED<LAMOFBNHAMK>();
					return;
				}
				GEKGMIHEECE CS_0024_003C_003E8__locals11 = new GEKGMIHEECE();
				CS_0024_003C_003E8__locals11._003C_003E4__this = this;
				if ((CS_0024_003C_003E8__locals11.battleScene = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB as OFFJEHPJNCP) != null)
				{
					KCLCCLACKID CS_0024_003C_003E8__locals9 = new KCLCCLACKID();
					CS_0024_003C_003E8__locals9.canvasGroup = PBFFJGGCJIH.IDGKBOKBBJC();
					if (CS_0024_003C_003E8__locals9.canvasGroup == null)
					{
						PCJHJNPHIAA(CS_0024_003C_003E8__locals11.battleScene);
						return;
					}
					CS_0024_003C_003E8__locals9.canvasGroup.alpha = 0f;
					DOTween.To(() => CS_0024_003C_003E8__locals9.canvasGroup.alpha, (float value) =>
					{
						CS_0024_003C_003E8__locals9.canvasGroup.alpha = value;
					}, 1f, 2f).SetEase(Ease.Linear).OnStepComplete(() =>
					{
						CS_0024_003C_003E8__locals11._003C_003E4__this.PCJHJNPHIAA(CS_0024_003C_003E8__locals11.battleScene);
					});
				}
				else
				{
					Singleton<FBMILMFLJFI>.Instance.MMBFMCLGCHF();
				}
			}

			public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<BEMMGEJEPGL> FFFGAJGEOLP, global::LKIEDBJHDOG<BEMMGEJEPGL> PPDCFMMNJGJ)
			{
				base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
				MODICEEOPPK();
			}

			private void MODICEEOPPK()
			{
				Singleton<MessageSystemEx>.Instance.RemoveListener(1373u, ECBCHEKMHKH);
				Singleton<MessageSystemEx>.Instance.RemoveListener(1377u, NLLJJEENPMK);
			}

			public override void GDFIIIIBNKO(global::HNKLHDJFJJL<BEMMGEJEPGL> FFFGAJGEOLP, object LCHDHKPOFMB = null)
			{
				base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
				BKLNOBHICGJ();
				MMBFMCLGCHF();
			}

			public override void FAGHHFMMNLH(global::HNKLHDJFJJL<BEMMGEJEPGL> FFFGAJGEOLP)
			{
				base.FAGHHFMMNLH(FFFGAJGEOLP);
				JDMEEOAMAEI = FFFGAJGEOLP;
			}

			private void ECBCHEKMHKH(DNJBEJGCEKM DKMPBDOFJNA)
			{
				JDMEEOAMAEI.OBOONDNMPED<LAMOFBNHAMK>();
			}

			private void PCJHJNPHIAA(OFFJEHPJNCP NFGFDENMIJK)
			{
				Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<IONHDDLBOPP>()?.ECGNALNEGOJ();
				foreach (KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF item in Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI).DBALCHDINCE())
				{
					item.MLLNNPOCEDM.SetActive(value: false);
				}
				NFGFDENMIJK?.GAJDPLDFJCA();
			}

			private void BKLNOBHICGJ()
			{
				Singleton<MessageSystemEx>.Instance.AddListener(1373u, ECBCHEKMHKH);
				Singleton<MessageSystemEx>.Instance.AddListener(1377u, NLLJJEENPMK);
			}

			private void NLLJJEENPMK(DNJBEJGCEKM DKMPBDOFJNA)
			{
			}
		}

		[CompilerGenerated]
		private global::HNKLHDJFJJL<EFEHBNBJBFI> JPOBBJGLAKA__BackingField;

		private global::KNKMJFCBJNF<BEMMGEJEPGL> AMDENPJBNDF;

		private MKBNEAKFCKI PAKCNKKLGLB;

		private bool OMDGPKBJAAF;

		private float CJPEGCGHAMB;

		private bool MCJKECMBJGM;

		private bool BFHDLKJNODM;

		public global::HNKLHDJFJJL<EFEHBNBJBFI> BOPNCMBBFII
		{
			[CompilerGenerated]
			get
			{
				return JPOBBJGLAKA__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				JPOBBJGLAKA__BackingField = value;
			}
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			BOPNCMBBFII = FFFGAJGEOLP;
			FontUtils.OJEFODFLEEO();
			DHOMNDFKOME();
			PAKCNKKLGLB.GDFIIIIBNKO(null);
			OMDGPKBJAAF = false;
			MCJKECMBJGM = false;
			Singleton<MessageSystemEx>.Instance.AddListener(CDFFBNJNBBC.OnRecordDataUpdate, JLMCJMKJGBJ);
			Singleton<MessageSystemEx>.Instance.AddListener(1214u, BACCBDJLKKN);
		}

		public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
		{
			base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
			AMDENPJBNDF?.Update(LPEDLCHNPJK, AANEOANGHGB);
			PAKCNKKLGLB?.LKOLLIOIEBI(null, LPEDLCHNPJK, AANEOANGHGB);
			DHLHJBCNFGG.NLADDKDIPKN();
			if (!OMDGPKBJAAF && MCJKECMBJGM)
			{
				CJPEGCGHAMB += LPEDLCHNPJK;
				if (CJPEGCGHAMB >= 3f)
				{
					CIADBCEFMLL();
				}
			}
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, global::LKIEDBJHDOG<EFEHBNBJBFI> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			PAKCNKKLGLB?.FAHBAIGEDHJ(null, null);
			OMDGPKBJAAF = false;
			Singleton<MessageSystemEx>.Instance.RemoveListener(CDFFBNJNBBC.OnRecordDataUpdate, JLMCJMKJGBJ);
			Singleton<MessageSystemEx>.Instance.RemoveListener(1214u, BACCBDJLKKN);
			AMDENPJBNDF.OBOONDNMPED<IGMHEJNEDLP>();
			BFHDLKJNODM = false;
		}

		public override void FAGHHFMMNLH(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP)
		{
			base.FAGHHFMMNLH(FFFGAJGEOLP);
			AMDENPJBNDF = global::KNKMJFCBJNF<BEMMGEJEPGL>.CPHAJOBJLKL("GameProcess_InGame", this, new DLLFGDDOPFD(), new HPGNOPCLFBF(), new NCJAECEDKHH(), new LAMOFBNHAMK(), new IGMHEJNEDLP());
			AMDENPJBNDF.Start<IGMHEJNEDLP>();
			PAKCNKKLGLB = new MKBNEAKFCKI();
		}

		private void DHOMNDFKOME()
		{
			AMDENPJBNDF.OBOONDNMPED<HPGNOPCLFBF>();
		}

		private void CIADBCEFMLL()
		{
			if (OMDGPKBJAAF || Singleton<GLPNLDJOLPF>.Instance.HGNJNOBCBDL())
			{
				return;
			}
			OMDGPKBJAAF = true;
			LKPKEOCIFAI.OOBIKNFMOIL.ForcePreLoadAll();
			List<OKEHCODINGJ> list = LKPKEOCIFAI.OOBIKNFMOIL.GetList();
			List<OKEHCODINGJ> list2 = new List<OKEHCODINGJ>();
			List<OKEHCODINGJ> list3 = new List<OKEHCODINGJ>();
			foreach (OKEHCODINGJ item in list)
			{
				foreach (uint item2 in item.KHGIFNELEKF)
				{
					int num = Singleton<ANLAMDLLMCM>.Instance.CNFOJIADBDA(item2).Count * HLKODPCMKNO.OGJEJOEIJCB;
					if (Singleton<ANLAMDLLMCM>.Instance.KBBJNLFKJOG(item2) == num)
					{
						list2.Add(item);
						if (item.PAPJDGEPNMB == 4)
						{
							list3.Add(item);
						}
					}
				}
			}
			if (ResUtils.ICDAKPLEGLB() == 1)
			{
				Singleton<GLPNLDJOLPF>.Instance.ICBAFEPAPAP(list2, null, HOCFLLMOHIJ: false);
			}
		}

		[CompilerGenerated]
		private void MNBCHADPPFB(JKABNNJDGBI PLDNADKNAIA)
		{
			if (!(BFHDLKJNODM = PLDNADKNAIA.OCJLDFIPPNN && DIELJCFGOMJ.AANOMJOAADJ(PLDNADKNAIA.GFEKNIHPIAA, ABJOBFFEDIH.OBEOMPAHBIM)))
			{
				LoggerHelper.Error($"[CriWare Audio][Login][Request={PLDNADKNAIA.JHOFKPPGHHH}] ACF切换失败，" + $"status={PLDNADKNAIA.OFCHBADIANN}, target={PLDNADKNAIA.HAALDLJNEAK}, " + "effective=" + PLDNADKNAIA.GFEKNIHPIAA + ", message=" + PLDNADKNAIA.FDGEILFLDCM);
			}
		}

		private void BACCBDJLKKN(DNJBEJGCEKM IHIJNGMLPPK)
		{
			try
			{
				if (BFHDLKJNODM)
				{
					return;
				}
				CriWareAudioController.ICHILDFNFIP(ABJOBFFEDIH.OBEOMPAHBIM, (JKABNNJDGBI PLDNADKNAIA) =>
				{
					if (!(BFHDLKJNODM = PLDNADKNAIA.OCJLDFIPPNN && DIELJCFGOMJ.AANOMJOAADJ(PLDNADKNAIA.GFEKNIHPIAA, ABJOBFFEDIH.OBEOMPAHBIM)))
					{
						LoggerHelper.Error($"[CriWare Audio][Login][Request={PLDNADKNAIA.JHOFKPPGHHH}] ACF切换失败，" + $"status={PLDNADKNAIA.OFCHBADIANN}, target={PLDNADKNAIA.HAALDLJNEAK}, " + "effective=" + PLDNADKNAIA.GFEKNIHPIAA + ", message=" + PLDNADKNAIA.FDGEILFLDCM);
					}
				}, "LoginLoading");
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex.Message);
			}
		}

		private void JLMCJMKJGBJ(DNJBEJGCEKM IHIJNGMLPPK)
		{
			if (!KBEBLHEANKM.JMCMDBIOGOP())
			{
				MCJKECMBJGM = true;
				CJPEGCGHAMB = 0f;
			}
		}
	}

	private class HIDPMNNMBIP : global::LKIEDBJHDOG<EFEHBNBJBFI>
	{
		[CompilerGenerated]
		private sealed class GFAJPCOKEJD
		{
			public Action<bool> action;

			public HIDPMNNMBIP _003C_003E4__this;

			public GFAJPCOKEJD()
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			internal void LDAJPJINPHM(object ret)
			{
				try
				{
					if ((int)ret == 1)
					{
						bool obj = ResUtils.GKKNBNCDMJP();
						action?.Invoke(obj);
					}
					else
					{
						_003C_003E4__this.BNOFDINDCDO();
					}
				}
				catch (Exception)
				{
					_003C_003E4__this.BNOFDINDCDO();
				}
			}
		}

		[CompilerGenerated]
		private sealed class LGOMBEJJJGM
		{
			public DNJBEJGCEKM message;

			public HIDPMNNMBIP _003C_003E4__this;

			public LGOMBEJJJGM()
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			internal void GAOBKMFGMCA(bool ret)
			{
				if (ret)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(33028u, null);
					return;
				}
				if (Singlet<PlatformLoginManager>.Instance.AccountAgent.GetType() == typeof(DevelopmentAccountAgent))
				{
					string id = message.NGKDJOAJPGD as string;
					Singleton<AccountNetCmdHandler>.Instance.SetLoginInfo(id, null);
				}
				_003C_003E4__this.FLJKNHFNKLL();
			}
		}

		private global::HNKLHDJFJJL<EFEHBNBJBFI> INEKKKBCCKI;

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			POKNMPLHGLK(33005, HNEOCICHKGP);
			POKNMPLHGLK(33011, GAKLKPEOCPO);
			FFFGAJGEOLP.GIHKAGKCKEL.IKEKLNIMMEP = false;
			Singleton<MessageSystemEx>.Instance.AddListener(35012u, IJPODGDABOP);
			Singleton<MessageSystemEx>.Instance.AddListener(35021u, NHDDLBPEPHK);
			Singleton<MessageSystemEx>.Instance.AddListener(35013u, IDEEOFFCBEK);
			Singleton<MessageSystemEx>.Instance.AddListener(35024u, NKEPHIMPAMG);
			if (KBEBLHEANKM.JMCMDBIOGOP())
			{
				Singleton<MessageSystemEx>.Instance.AddListener(35030u, EHMKIDEKHBN);
			}
			if (KBEBLHEANKM.BMFEIGNDHHH() && KBEBLHEANKM.OKNPILEHHAG())
			{
				bool flag = (bool)typeof(PlatformLoginManager).GetMethod("IsInitilized").Invoke(Singlet<PlatformLoginManager>.Instance, null);
				bool flag2 = (bool)typeof(PlatformLoginManager).GetMethod("IsChangeSDkServerFailed").Invoke(Singlet<PlatformLoginManager>.Instance, null);
				if (!flag | flag2)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(33025u, null);
				}
				else
				{
					Singleton<OverseaManager>.Instance.GFIGAHFPJON();
				}
			}
			else if (KBEBLHEANKM.JMCMDBIOGOP() || KBEBLHEANKM.BAJCCPMCAIN())
			{
				Singleton<OverseaManager>.Instance.GFIGAHFPJON();
			}
		}

		private void NKEPHIMPAMG(DNJBEJGCEKM DKMPBDOFJNA)
		{
			ClientConfigTypeClass.GetInstance().setStaticProperty("CurrentServerConfig", (string)DKMPBDOFJNA.PGLIFEADPLM);
			OBOONDNMPED<BKHEJNDCIGJ>(INEKKKBCCKI);
		}

		private void BNOFDINDCDO()
		{
			LoggerHelper.Info(" Check ResVersion  Error");
			string languageStringContent = LanguageDataManager.Instance.GetLanguageStringContent(112L);
			string languageStringContent2 = LanguageDataManager.Instance.GetLanguageStringContent(105L);
			MessageBox.ShowTopMessageBox(languageStringContent, languageStringContent2, MessageBox.MNHIMMPCGOE.eMidBtn, (object o) =>
			{
			}, (object o) =>
			{
			}, -100, showCancelButton: false);
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, global::LKIEDBJHDOG<EFEHBNBJBFI> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			HGJBCKELKPO(33005, HNEOCICHKGP);
			HGJBCKELKPO(33011, GAKLKPEOCPO);
			Singleton<MessageSystemEx>.Instance.RemoveListener(35012u, IJPODGDABOP);
			Singleton<MessageSystemEx>.Instance.RemoveListener(35021u, NHDDLBPEPHK);
			Singleton<MessageSystemEx>.Instance.RemoveListener(35013u, IDEEOFFCBEK);
			Singleton<MessageSystemEx>.Instance.RemoveListener(35024u, NKEPHIMPAMG);
			if (KBEBLHEANKM.JMCMDBIOGOP())
			{
				Singleton<MessageSystemEx>.Instance.RemoveListener(35030u, EHMKIDEKHBN);
			}
		}

		private void IJPODGDABOP(DNJBEJGCEKM DKMPBDOFJNA)
		{
			Singleton<NCKLJKNEGLD>.Instance.DMBAOHKJFFF();
			LoggerHelper.Info("AbilityWrapper.Wrap");
			JFPHANECBIP.DINPBADKNJN();
			Singleton<MessageSystemEx>.Instance.RemoveListener(35012u, IJPODGDABOP);
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(2, (object BPHHALPPCME) =>
			{
				OBOONDNMPED<BEMMGEJEPGL>(INEKKKBCCKI);
			});
			Singlet<PlatformLoginManager>.Instance.RequireOssResUrl();
			ClientConfig.TryRequireOssResUrl();
			KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.LoginSuccess, 0, 1, "0", 0L, 0L);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
			ONBHCLCNKEA.MMJJOPPDKMN();
		}

		[CompilerGenerated]
		private void BBKJNHEJNOK(object BPHHALPPCME)
		{
			OBOONDNMPED<BEMMGEJEPGL>(INEKKKBCCKI);
		}

		private void EHMKIDEKHBN(DNJBEJGCEKM DKMPBDOFJNA)
		{
			LGOMBEJJJGM CS_0024_003C_003E8__locals4 = new LGOMBEJJJGM();
			CS_0024_003C_003E8__locals4.message = DKMPBDOFJNA;
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			BGBHAAJNONG((bool ret) =>
			{
				if (ret)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(33028u, null);
				}
				else
				{
					if (Singlet<PlatformLoginManager>.Instance.AccountAgent.GetType() == typeof(DevelopmentAccountAgent))
					{
						string id = CS_0024_003C_003E8__locals4.message.NGKDJOAJPGD as string;
						Singleton<AccountNetCmdHandler>.Instance.SetLoginInfo(id, null);
					}
					CS_0024_003C_003E8__locals4._003C_003E4__this.FLJKNHFNKLL();
				}
			});
		}

		[CompilerGenerated]
		private void KICMAHDPGLN(bool FBALCCPOKGO)
		{
			if (FBALCCPOKGO)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(33028u, null);
			}
			else
			{
				FLJKNHFNKLL();
			}
		}

		public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
		{
			base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		}

		private bool GAKLKPEOCPO(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
		{
			OBOONDNMPED<PBMJKFCFEDE>(INEKKKBCCKI);
			return true;
		}

		private void NHDDLBPEPHK(DNJBEJGCEKM DKMPBDOFJNA)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(35021u, NHDDLBPEPHK);
			KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.LoginSuccess, 0, 2, "0", 0L, 0L);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
		}

		private void IDEEOFFCBEK(DNJBEJGCEKM DKMPBDOFJNA)
		{
			OBOONDNMPED<AJMDLLLMFCC>(INEKKKBCCKI);
		}

		private bool HNEOCICHKGP(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
		{
			BGBHAAJNONG((bool FBALCCPOKGO) =>
			{
				if (FBALCCPOKGO)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(33028u, null);
				}
				else
				{
					FLJKNHFNKLL();
				}
			});
			if (KBEBLHEANKM.BAJCCPMCAIN())
			{
				Singleton<OverseaManager>.Instance.GFIGAHFPJON();
			}
			return true;
		}

		public override void FAGHHFMMNLH(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP)
		{
			base.FAGHHFMMNLH(FFFGAJGEOLP);
			INEKKKBCCKI = FFFGAJGEOLP;
		}

		private void FLJKNHFNKLL()
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(35022u, null);
			Singleton<OLOPEGPBALI>.Instance.DGLJBNPAMDH(TCPConfig.NET_SERVER_IP_ADDR, TCPConfig.NET_SERVER_PORT);
		}

		private void BGBHAAJNONG(Action<bool> EKKHGACDHMG)
		{
			GFAJPCOKEJD CS_0024_003C_003E8__locals5 = new GFAJPCOKEJD();
			CS_0024_003C_003E8__locals5.action = EKKHGACDHMG;
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			Singlet<PlatformLoginManager>.Instance.ReqVersionInfo((object ret) =>
			{
				try
				{
					if ((int)ret == 1)
					{
						bool obj = ResUtils.GKKNBNCDMJP();
						CS_0024_003C_003E8__locals5.action?.Invoke(obj);
					}
					else
					{
						CS_0024_003C_003E8__locals5._003C_003E4__this.BNOFDINDCDO();
					}
				}
				catch (Exception)
				{
					CS_0024_003C_003E8__locals5._003C_003E4__this.BNOFDINDCDO();
				}
			});
		}

		private void NCHBFILCAFP(DNJBEJGCEKM DKMPBDOFJNA)
		{
			OBOONDNMPED<MNHDGEILLAC>(INEKKKBCCKI);
		}
	}

	private class IGHGIOLPFNC : global::LKIEDBJHDOG<EFEHBNBJBFI>
	{
		public override void FAGHHFMMNLH(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP)
		{
			base.FAGHHFMMNLH(FFFGAJGEOLP);
			POKNMPLHGLK(33001, HEDCNIKFCDC);
		}

		private bool HEDCNIKFCDC(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(35004u, LanguageDataManager.Instance.GetLanguageStringContent(15L));
			FFFGAJGEOLP.OBOONDNMPED<PENIEDPDLCD>();
			return true;
		}
	}

	private class PBMJKFCFEDE : global::LKIEDBJHDOG<EFEHBNBJBFI>
	{
		private enum JACECNPPGOG
		{
			NONE,
			REQ_VERSION,
			COLLECT_RES,
			SHOW_SIZE,
			DOWNLOAD_RES,
			FINISH
		}

		private global::HNKLHDJFJJL<EFEHBNBJBFI> JDMEEOAMAEI;

		private string LANGJOPLPPE;

		private string FECPOGMBBIK;

		private string OKEKBCHPKAL;

		private string INDIIKJDNKN;

		private Dictionary<int, bool> PBLMGDLEIEP = new Dictionary<int, bool>();

		private string MOHDBNGJDJN;

		private string LHMKPBFNBDG;

		private JAFMCNODKNP KCNMMAAICAN;

		private FDOHHJKKPMO BHDKJIDMDJB;

		private DJIPPEDBKPN FNJAOKHGLBB;

		private Dictionary<string, string> OBHEDDBLAGF = new Dictionary<string, string>();

		private JACECNPPGOG MKMKAOPIDOD;

		private int BBHNAIEALAD;

		private void PCJFDBBECFH()
		{
			List<OBOJLHAINBO> pALAPFHOJCA = BHDKJIDMDJB.PALAPFHOJCA;
			FNJAOKHGLBB = new DJIPPEDBKPN();
			FNJAOKHGLBB.Start(pALAPFHOJCA);
			MKMKAOPIDOD = JACECNPPGOG.DOWNLOAD_RES;
			ResUtils.LDFLAPFAGKJ(BBHNAIEALAD, ResUtils.KMEPOBHIEGG.Downloading);
		}

		private void NCBDFMIELIG()
		{
			BBHNAIEALAD = KCNMMAAICAN.BBHNAIEALAD;
			if (BHDKJIDMDJB == null)
			{
				BHDKJIDMDJB = new FDOHHJKKPMO();
			}
			BHDKJIDMDJB.BBHNAIEALAD = BBHNAIEALAD;
			BHDKJIDMDJB.LPGHBBNLIFA();
			BHDKJIDMDJB.Start();
			MKMKAOPIDOD = JACECNPPGOG.COLLECT_RES;
		}

		private void OGKHFONEHBD()
		{
			if (OBHEDDBLAGF.Count == 0)
			{
				string languageStringContent = LanguageDataManager.Instance.GetLanguageStringContent(19L);
				OBHEDDBLAGF.Add("msg", languageStringContent);
				OBHEDDBLAGF.Add("percent", "0");
				OBHEDDBLAGF.Add("size", "0");
				OBHEDDBLAGF.Add("speed", "0");
			}
			long num = FNJAOKHGLBB.MHJCBJMOKAC;
			if (num != 0L)
			{
				float num2 = Singleton<ILGCDGNEIGJ>.Instance.BLNIDDBNDBF;
				long num3 = FNJAOKHGLBB.PBHJOKJHEIF;
				OBHEDDBLAGF.set_Item("percent", ((float)num3 * 100f / (float)num).ToString());
				OBHEDDBLAGF.set_Item("size", ((float)num * 1f).ToString());
				OBHEDDBLAGF.set_Item("speed", num2.ToString());
				Singleton<MessageSystemEx>.Instance.SendMessage(35006u, OBHEDDBLAGF);
			}
		}

		public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
		{
			base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
			switch (MKMKAOPIDOD)
			{
			case JACECNPPGOG.REQ_VERSION:
				if (KCNMMAAICAN != null)
				{
					if (KCNMMAAICAN.EJDNGDNKGOK())
					{
						NCBDFMIELIG();
					}
					if (KCNMMAAICAN.BEHJPHMPDJJ())
					{
						FFMHHLJHKMI();
						KCNMMAAICAN.GCOIBHGFMOC();
					}
				}
				break;
			case JACECNPPGOG.COLLECT_RES:
				if (BHDKJIDMDJB != null && BHDKJIDMDJB.EJDNGDNKGOK())
				{
					LCOALOJADLF();
				}
				break;
			case JACECNPPGOG.DOWNLOAD_RES:
				if (FNJAOKHGLBB != null)
				{
					FNJAOKHGLBB.Update();
					OGKHFONEHBD();
					if (FNJAOKHGLBB.EJDNGDNKGOK())
					{
						PGPNONCNKDN();
					}
					else if (FNJAOKHGLBB.PMJDMEGEPDK())
					{
						EINLOHBPEGO();
					}
				}
				break;
			case JACECNPPGOG.NONE:
			case JACECNPPGOG.SHOW_SIZE:
				break;
			}
		}

		[CompilerGenerated]
		private void DDNKBKNKECN(object BPHHALPPCME)
		{
			PCJFDBBECFH();
		}

		private void PGPNONCNKDN()
		{
			MKMKAOPIDOD = JACECNPPGOG.FINISH;
			ResUtils.LDFLAPFAGKJ(BBHNAIEALAD, ResUtils.KMEPOBHIEGG.Finish);
			EINLOHBPEGO();
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, global::LKIEDBJHDOG<EFEHBNBJBFI> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			KCNMMAAICAN?.GCOIBHGFMOC();
			KCNMMAAICAN = null;
			BHDKJIDMDJB?.GCOIBHGFMOC();
			BHDKJIDMDJB = null;
			FNJAOKHGLBB?.GCOIBHGFMOC();
			FNJAOKHGLBB = null;
			MKMKAOPIDOD = JACECNPPGOG.NONE;
		}

		[CompilerGenerated]
		private void LCPGBDKHFKJ(object BLBAOLKJKLI)
		{
			if (KCNMMAAICAN != null)
			{
				KCNMMAAICAN.Start();
			}
		}

		[CompilerGenerated]
		private void LDCANEAHCFK(object BPHHALPPCME)
		{
			EINLOHBPEGO();
		}

		private void ELBHGBOLHIF(List<OBOJLHAINBO> KONBIEMMDPB)
		{
			long num = 0L;
			foreach (OBOJLHAINBO item in KONBIEMMDPB)
			{
				num += item.EPFEHJOOPNG;
			}
			string arg = ResUtils.PAPCJAMLOBH((ulong)num);
			string text = "";
			string content = string.Format(arg1: (!GameRoot.Instance.LPMGLFGDADJ()) ? ResUtils.PAPCJAMLOBH((ulong)Singlet<PlatformLoginManager>.Instance.GetFreeDiskSpace()) : ResUtils.PAPCJAMLOBH((ulong)ClientTools.GetPCDiskFreeSpace()), format: HOMJKCMHFCE.OEFJKLGKDEC(80418), arg0: arg);
			MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), content, null, (object BPHHALPPCME) =>
			{
				PCJFDBBECFH();
			}, (object BPHHALPPCME) =>
			{
				EINLOHBPEGO();
			});
		}

		private void LCOALOJADLF()
		{
			List<OBOJLHAINBO> pALAPFHOJCA = BHDKJIDMDJB.PALAPFHOJCA;
			MKMKAOPIDOD = JACECNPPGOG.SHOW_SIZE;
			ELBHGBOLHIF(pALAPFHOJCA);
		}

		private void EINLOHBPEGO()
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(33013u, null);
			OBOONDNMPED<HIDPMNNMBIP>(JDMEEOAMAEI);
		}

		public override void FAGHHFMMNLH(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP)
		{
			base.FAGHHFMMNLH(FFFGAJGEOLP);
			LANGJOPLPPE = FFHMEDHDOCG.AFCJHBHEIOE();
			JDMEEOAMAEI = FFFGAJGEOLP;
		}

		private void FFMHHLJHKMI()
		{
			MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(107L), null, (object BLBAOLKJKLI) =>
			{
				if (KCNMMAAICAN != null)
				{
					KCNMMAAICAN.Start();
				}
			}, null, -100, showCancelButton: false);
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			if (KCNMMAAICAN == null)
			{
				KCNMMAAICAN = new JAFMCNODKNP();
			}
			KCNMMAAICAN.Start();
			Singleton<MessageSystemEx>.Instance.SendMessage(35005u, LanguageDataManager.Instance.GetLanguageStringContent(19L));
			MKMKAOPIDOD = JACECNPPGOG.REQ_VERSION;
		}
	}

	private class IFJKDHJCJCH : global::LKIEDBJHDOG<EFEHBNBJBFI>
	{
		[CompilerGenerated]
		private sealed class JKAGPKCBNFG : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public IFJKDHJCJCH _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					//IL_0004: Invalid comparison between Unknown and I4
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*OpCode not supported: DebugBreak*/;
					if ((int)/*Error near IL_0006: Stack underflow*/ > 3)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					//IL_0004: Invalid comparison between Unknown and I4
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*OpCode not supported: DebugBreak*/;
					if ((int)/*Error near IL_0006: Stack underflow*/ > 3)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}

			[DebuggerHidden]
			public JKAGPKCBNFG(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = _003C_003E1__state;
				IFJKDHJCJCH iFJKDHJCJCH = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E2__current = Singleton<AHLDGDCHIPA>.Instance.ANFBOMEDNPK();
					_003C_003E1__state = 1;
					return true;
				case 1:
					_003C_003E1__state = -1;
					iFJKDHJCJCH.ODILIJKJHEO = true;
					return false;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		private bool ODILIJKJHEO;

		private Stack<IEnumerator> OKBBAPFDELF = new Stack<IEnumerator>();

		private void JGFHLJCGDAF()
		{
			if (OKBBAPFDELF.Count == 0)
			{
				return;
			}
			IEnumerator enumerator = OKBBAPFDELF.Peek();
			if (enumerator.MoveNext())
			{
				if (enumerator.Current is IEnumerator item)
				{
					OKBBAPFDELF.Push(item);
				}
			}
			else
			{
				OKBBAPFDELF.Pop();
			}
		}

		private void OBPCBBCLPKL(object BLBAOLKJKLI)
		{
			if (KBEBLHEANKM.JMCMDBIOGOP())
			{
				PlaystationSDKBridge.IMEHFOJFKKB.GIEPJKEJDDG();
			}
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, global::LKIEDBJHDOG<EFEHBNBJBFI> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			ODILIJKJHEO = false;
		}

		public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
		{
			base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
			JGFHLJCGDAF();
			if (ODILIJKJHEO)
			{
				ODILIJKJHEO = false;
				Singleton<MessageSystemEx>.Instance.SendMessage(33004u, null);
				OBOONDNMPED<HIDPMNNMBIP>(FFFGAJGEOLP);
			}
		}

		private void KMMBFOJMMIL(object BLBAOLKJKLI)
		{
			KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.RestartRequired, 0, 2, "0", 0L, 0L);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
			if (KBEBLHEANKM.JMCMDBIOGOP())
			{
				OBPCBBCLPKL(BLBAOLKJKLI);
			}
			else
			{
				Singlet<PlatformLoginManager>.Instance.Reboot();
			}
		}

		[IteratorStateMachine(typeof(JKAGPKCBNFG))]
		private IEnumerator KKPKOOAFIAH()
		{
			//yield-return decompiler failed: Could not find currentField
			return new JKAGPKCBNFG(0)
			{
				_003C_003E4__this = this
			};
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			if (FFFGAJGEOLP.GIHKAGKCKEL.LCDONIPIMKF)
			{
				DDIDLDLJGFC();
				return;
			}
			ODILIJKJHEO = false;
			OKBBAPFDELF.Push(KKPKOOAFIAH());
		}

		private void DDIDLDLJGFC()
		{
			MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(115L), null, KMMBFOJMMIL, null, -100, showCancelButton: false);
			KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.RestartRequired, 0, 1, "0", 0L, 0L);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
		}

		public override void FAGHHFMMNLH(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP)
		{
			base.FAGHHFMMNLH(FFFGAJGEOLP);
		}
	}

	private class AJMDLLLMFCC : global::LKIEDBJHDOG<EFEHBNBJBFI>
	{
		private enum GNBNFCKHMPJ
		{
			Repaire_Node,
			Repaire_Res,
			Repaire_Table,
			Repaire_Code,
			Repaire_Finish
		}

		private class GHFJMLALCBF
		{
			protected JBMGDGGGIDD GLEBEHOCLFB;

			protected JBMGDGGGIDD CAMGPECNIFC;

			protected string DHECEKAAOHK;

			protected string PEGBGEHNMEM;

			protected int IGHKGMCDLHH;

			protected uint OGFEHLOMKOE;

			protected bool OPPPCKOAEAO;

			protected bool IIANEMDPMFD;

			protected FileSystemComponent BEFOIJEOCPB;

			protected CancellationTokenSource FFHGDKFMBKG;

			protected string NPDPEGOOKHD;

			protected DDDLCOPCDDI JMJAHCFHCCI;

			protected virtual void LHEPDCOPMAN(object BPHHALPPCME)
			{
			}

			public virtual void LPGHBBNLIFA(FileSystemComponent PHKFAKKOIND, string FBIHLBMACFJ)
			{
				BEFOIJEOCPB = PHKFAKKOIND;
				DHECEKAAOHK = FBIHLBMACFJ;
				NPDPEGOOKHD = FFHMEDHDOCG.MKPLGHLIBOA;
			}

			public GHFJMLALCBF()
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			public bool EJDNGDNKGOK()
			{
				if (OGFEHLOMKOE == IGHKGMCDLHH)
				{
					return OPPPCKOAEAO;
				}
				return false;
			}

			public void Start()
			{
				FFHGDKFMBKG = new CancellationTokenSource();
				ThreadPool.QueueUserWorkItem(GDCGKFDMEHJ, FFHGDKFMBKG.Token);
			}

			protected virtual void GDCGKFDMEHJ(object BPHHALPPCME)
			{
				CHNGNFIBBGG(BPHHALPPCME);
				if (!IIANEMDPMFD)
				{
					LHEPDCOPMAN(BPHHALPPCME);
				}
			}

			protected virtual void CHNGNFIBBGG(object BPHHALPPCME)
			{
				lock (BEFOIJEOCPB)
				{
					try
					{
						string text = Path.Combine(DHECEKAAOHK, PEGBGEHNMEM);
						if (File.Exists(text))
						{
							GLEBEHOCLFB = BEFOIJEOCPB.CHNGNFIBBGG(text, EGBIDPMOOIH.ReadWrite);
						}
						else
						{
							IIANEMDPMFD = true;
							OPPPCKOAEAO = true;
						}
					}
					catch (Exception ex)
					{
						IIANEMDPMFD = true;
						OPPPCKOAEAO = true;
						UnityEngine.Debug.LogError("LoadFileSystemError:" + ex.Message);
					}
					try
					{
						string path = $"builtin_{ClientConfig.ClientVersion.Client}_{ResUtils.CEILOCIKAFC}_{PEGBGEHNMEM}";
						string text2 = Path.Combine(DHECEKAAOHK, path);
						if (File.Exists(text2))
						{
							CAMGPECNIFC = BEFOIJEOCPB.CHNGNFIBBGG(text2, EGBIDPMOOIH.ReadWrite);
						}
					}
					catch (Exception ex2)
					{
						UnityEngine.Debug.LogError("LoadBuiltInError:" + ex2.Message);
					}
				}
			}

			public virtual void NIJCKENBIHJ()
			{
				FFHGDKFMBKG?.Cancel();
				DHECEKAAOHK = string.Empty;
				IIANEMDPMFD = false;
				OPPPCKOAEAO = false;
			}

			public float ALOPDJDECOA()
			{
				if (IGHKGMCDLHH != 0)
				{
					return (float)OGFEHLOMKOE * 1f / (float)IGHKGMCDLHH;
				}
				return 0f;
			}

			public void ADLDIBAGEKP(DDDLCOPCDDI PNJCKEPIINO)
			{
				JMJAHCFHCCI = PNJCKEPIINO;
			}

			public bool FBNLLEOCMGD()
			{
				return IIANEMDPMFD;
			}
		}

		private class EHEPDCLKHCL : GHFJMLALCBF
		{
			private bool EGCBHBPJJCG;

			protected override void LHEPDCOPMAN(object BPHHALPPCME)
			{
				if (GLEBEHOCLFB == null)
				{
					return;
				}
				lock (GLEBEHOCLFB)
				{
					CancellationToken cancellationToken = (CancellationToken)BPHHALPPCME;
					OPPPCKOAEAO = false;
					IIANEMDPMFD = false;
					EGCBHBPJJCG = false;
					LOLGDHBNENP[] array = GLEBEHOCLFB.DOEAJJMPADO();
					List<LOLGDHBNENP> list = new List<LOLGDHBNENP>();
					IGHKGMCDLHH = array.Length;
					OGFEHLOMKOE = 0u;
					MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					if (CAMGPECNIFC != null)
					{
						string[] files = BetterStreamingAssets.GetFiles(NPDPEGOOKHD, "*", SearchOption.AllDirectories);
						foreach (string text in files)
						{
							dictionary.Add(text, text);
						}
					}
					LOLGDHBNENP[] array2 = array;
					for (int i = 0; i < array2.Length; i++)
					{
						LOLGDHBNENP lOLGDHBNENP = array2[i];
						if (cancellationToken.IsCancellationRequested)
						{
							return;
						}
						OGFEHLOMKOE++;
						if (JKHMBOKMDLH(lOLGDHBNENP))
						{
							continue;
						}
						string text2 = string.Format(lOLGDHBNENP.MOLMKCBPIAH, DHECEKAAOHK);
						byte[] bytes = GLEBEHOCLFB.HMDHHDCNIGE(lOLGDHBNENP.MOLMKCBPIAH);
						string text3 = Encoding.ASCII.GetString(bytes);
						if (!File.Exists(text2))
						{
							if (CAMGPECNIFC != null && CAMGPECNIFC.CJDLCFCCHMN(lOLGDHBNENP.MOLMKCBPIAH))
							{
								string key = string.Format(lOLGDHBNENP.MOLMKCBPIAH, NPDPEGOOKHD.TrimEnd('/'));
								if (dictionary.ContainsKey(key))
								{
									IIANEMDPMFD = true;
									continue;
								}
								if (ResUtils.LPFGDLLICLH == ResUtils.EKOAHJMFEOO.USE_LeBian)
								{
									byte[] bytes2 = CAMGPECNIFC.HMDHHDCNIGE(lOLGDHBNENP.MOLMKCBPIAH);
									if (Encoding.ASCII.GetString(bytes2) == text3)
									{
										continue;
									}
								}
							}
							LoggerHelper.Error(" File not Exits: FileName " + text2 + " File ");
							IIANEMDPMFD = true;
							list.Add(lOLGDHBNENP);
							continue;
						}
						try
						{
							bool flag = true;
							using (FileStream inputStream = File.OpenRead(text2))
							{
								string text4 = BitConverter.ToString(mD5CryptoServiceProvider.ComputeHash(inputStream));
								text4 = text4.Replace("-", "");
								if (text4 != text3)
								{
									LoggerHelper.Error(" Check Md5 Not Equal: FileName " + text2 + " File Md5 :  " + text4 + "  Cache Md5: " + text3 + " ");
									IIANEMDPMFD = true;
									list.Add(lOLGDHBNENP);
									flag = false;
								}
							}
							if (!flag)
							{
								File.Delete(text2);
							}
						}
						catch (Exception ex)
						{
							UnityEngine.Debug.LogError(" CheckAssetBundle Error:  " + ex.Message);
						}
					}
					foreach (LOLGDHBNENP item in list)
					{
						if (cancellationToken.IsCancellationRequested)
						{
							return;
						}
						LoggerHelper.Error(" Error AssetBundle Files Not Equal: FileName " + item.MOLMKCBPIAH);
						GLEBEHOCLFB.GACHOMNKFBC(item.MOLMKCBPIAH);
					}
					OPPPCKOAEAO = true;
				}
			}

			private bool JKHMBOKMDLH(LOLGDHBNENP EAEPGOEEHOH)
			{
				return ResUtils.FAIJBBDDMPC(EAEPGOEEHOH.MOLMKCBPIAH, JMJAHCFHCCI);
			}

			public override void NIJCKENBIHJ()
			{
				lock (BEFOIJEOCPB)
				{
					if (GLEBEHOCLFB != null)
					{
						lock (GLEBEHOCLFB)
						{
							BEFOIJEOCPB.EHELIGCLBBL(GLEBEHOCLFB, JPBKGJINIHD: false);
							if (CAMGPECNIFC != null)
							{
								BEFOIJEOCPB.EHELIGCLBBL(CAMGPECNIFC, JPBKGJINIHD: false);
							}
						}
						GLEBEHOCLFB = null;
						CAMGPECNIFC = null;
					}
					else
					{
						if (CAMGPECNIFC != null)
						{
							BEFOIJEOCPB.EHELIGCLBBL(CAMGPECNIFC, JPBKGJINIHD: false);
						}
						CAMGPECNIFC = null;
					}
				}
				base.NIJCKENBIHJ();
			}

			protected override void CHNGNFIBBGG(object BPHHALPPCME)
			{
				MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
				mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("AssetBundleVersion"));
				PEGBGEHNMEM = Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d");
				base.CHNGNFIBBGG(BPHHALPPCME);
				EGCBHBPJJCG = IIANEMDPMFD;
			}

			public EHEPDCLKHCL()
			{
				//IL_0004: Invalid comparison between F4 and Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (((float[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] > (float)/*Error near IL_0003: ldarg 2 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		private class EDNFPBBPGMB : GHFJMLALCBF
		{
			protected JBMGDGGGIDD NCPFHFIJGHK;

			protected override void LHEPDCOPMAN(object BPHHALPPCME)
			{
				if (NCPFHFIJGHK == null)
				{
					return;
				}
				lock (NCPFHFIJGHK)
				{
					OGFEHLOMKOE = 0u;
					IGHKGMCDLHH = NCPFHFIJGHK.DOEAJJMPADO().Length;
					OPPPCKOAEAO = false;
					IIANEMDPMFD = false;
					CancellationToken cancellationToken = (CancellationToken)BPHHALPPCME;
					int num = 0;
					LOLGDHBNENP[] array = NCPFHFIJGHK.DOEAJJMPADO();
					for (int i = 0; i < array.Length; i++)
					{
						LOLGDHBNENP lOLGDHBNENP = array[i];
						if (lOLGDHBNENP.LFBGOBBCKDE > num)
						{
							num = lOLGDHBNENP.LFBGOBBCKDE;
						}
					}
					byte[] array2 = new byte[num];
					List<LOLGDHBNENP> list = new List<LOLGDHBNENP>();
					array = NCPFHFIJGHK.DOEAJJMPADO();
					for (int i = 0; i < array.Length; i++)
					{
						LOLGDHBNENP lOLGDHBNENP2 = array[i];
						OGFEHLOMKOE++;
						if (JKHMBOKMDLH(lOLGDHBNENP2))
						{
							continue;
						}
						NCPFHFIJGHK.HMDHHDCNIGE(lOLGDHBNENP2.MOLMKCBPIAH, array2);
						string[] array3 = Encoding.UTF8.GetString(array2, 0, lOLGDHBNENP2.LFBGOBBCKDE).Split(FOLNGIKNDAM.AMCLHIDDLND);
						foreach (string text in array3)
						{
							if (cancellationToken.IsCancellationRequested)
							{
								return;
							}
							if (string.IsNullOrEmpty(text))
							{
								continue;
							}
							if (text.Contains("08dfe7d89b6fe56375d6dfec87ffcc8a"))
							{
								if (!ResUtils.GIDIEEGAFIH(text, DHECEKAAOHK))
								{
									UnityEngine.Debug.LogError("  Error CirwareFiles 08dfe7d89b6fe56375d6dfec87ffcc8a  : " + text + "  ");
									IIANEMDPMFD = true;
									list.Add(lOLGDHBNENP2);
								}
								continue;
							}
							string text2 = Path.Combine(DHECEKAAOHK, text);
							if (File.Exists(text2))
							{
								continue;
							}
							if (CAMGPECNIFC != null && CAMGPECNIFC.CJDLCFCCHMN(lOLGDHBNENP2.MOLMKCBPIAH) && GLEBEHOCLFB != null && GLEBEHOCLFB.CJDLCFCCHMN(lOLGDHBNENP2.MOLMKCBPIAH))
							{
								byte[] bytes = GLEBEHOCLFB.HMDHHDCNIGE(lOLGDHBNENP2.MOLMKCBPIAH);
								string text3 = Encoding.ASCII.GetString(bytes);
								byte[] bytes2 = CAMGPECNIFC.HMDHHDCNIGE(lOLGDHBNENP2.MOLMKCBPIAH);
								if (Encoding.ASCII.GetString(bytes2) == text3 && (ResUtils.LPFGDLLICLH == ResUtils.EKOAHJMFEOO.USE_LeBian || BetterStreamingAssets.FileExists(Path.Combine(NPDPEGOOKHD, text))))
								{
									continue;
								}
							}
							IIANEMDPMFD = true;
							UnityEngine.Debug.LogError("  Error CirwareFiles Unzip File Not Exist : " + text2 + "  ");
							list.Add(lOLGDHBNENP2);
						}
					}
					foreach (LOLGDHBNENP item in list)
					{
						if (cancellationToken.IsCancellationRequested)
						{
							return;
						}
						UnityEngine.Debug.LogError("  Error CirwareFiles: " + item.MOLMKCBPIAH + "  ");
						NCPFHFIJGHK.GACHOMNKFBC(item.MOLMKCBPIAH);
					}
					OPPPCKOAEAO = true;
				}
			}

			public EDNFPBBPGMB()
			{
				//IL_0004: Invalid comparison between F4 and Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (((float[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] > (float)/*Error near IL_0003: ldarg 2 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}

			public override void LPGHBBNLIFA(FileSystemComponent PHKFAKKOIND, string FBIHLBMACFJ)
			{
				base.LPGHBBNLIFA(PHKFAKKOIND, FBIHLBMACFJ);
			}

			protected override void CHNGNFIBBGG(object BPHHALPPCME)
			{
				MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
				mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("CriWareResourceVersion"));
				PEGBGEHNMEM = Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d");
				base.CHNGNFIBBGG(BPHHALPPCME);
				if (IIANEMDPMFD)
				{
					return;
				}
				mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("CriWareResourceUnzipVersion"));
				string fileName = Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d");
				string text = Path.Combine(DHECEKAAOHK, fileName);
				if (File.Exists(text))
				{
					lock (BEFOIJEOCPB)
					{
						try
						{
							NCPFHFIJGHK = BEFOIJEOCPB.CHNGNFIBBGG(text, EGBIDPMOOIH.ReadWrite);
							return;
						}
						catch (Exception ex)
						{
							IIANEMDPMFD = true;
							OPPPCKOAEAO = true;
							UnityEngine.Debug.LogError(" LoadUnZipFullPath Error Path: " + text + " Message: " + ex.Message + " ");
							return;
						}
					}
				}
				IIANEMDPMFD = true;
				OPPPCKOAEAO = true;
			}

			private bool JKHMBOKMDLH(LOLGDHBNENP EAEPGOEEHOH)
			{
				if (JMJAHCFHCCI == null)
				{
					return false;
				}
				string[] array = EAEPGOEEHOH.MOLMKCBPIAH.Split('/');
				if (array.Length != 2)
				{
					return false;
				}
				string text = array[1];
				if (ResUtils.OEDEGHBNDHD(text))
				{
					return true;
				}
				if (ResUtils.FDFCDIPGPNF(text))
				{
					return true;
				}
				return false;
			}

			public override void NIJCKENBIHJ()
			{
				lock (BEFOIJEOCPB)
				{
					if (NCPFHFIJGHK != null)
					{
						lock (NCPFHFIJGHK)
						{
							BEFOIJEOCPB.EHELIGCLBBL(NCPFHFIJGHK, JPBKGJINIHD: false);
							if (CAMGPECNIFC != null)
							{
								BEFOIJEOCPB.EHELIGCLBBL(CAMGPECNIFC, JPBKGJINIHD: false);
							}
							if (GLEBEHOCLFB != null)
							{
								BEFOIJEOCPB.EHELIGCLBBL(GLEBEHOCLFB, JPBKGJINIHD: false);
							}
						}
						NCPFHFIJGHK = null;
						CAMGPECNIFC = null;
						GLEBEHOCLFB = null;
					}
					else
					{
						if (CAMGPECNIFC != null)
						{
							BEFOIJEOCPB.EHELIGCLBBL(CAMGPECNIFC, JPBKGJINIHD: false);
						}
						if (GLEBEHOCLFB != null)
						{
							BEFOIJEOCPB.EHELIGCLBBL(GLEBEHOCLFB, JPBKGJINIHD: false);
						}
						CAMGPECNIFC = null;
						GLEBEHOCLFB = null;
					}
				}
				base.NIJCKENBIHJ();
			}
		}

		private class ABAAFABFDPC
		{
			private GHFJMLALCBF DMEPLFHCCNL;

			private GHFJMLALCBF BIBJBOJLOLD;

			private GGDLPHDOJLF ACIDEIHEGAA;

			public void NIJCKENBIHJ()
			{
				ACIDEIHEGAA?.GCOIBHGFMOC();
				DMEPLFHCCNL?.NIJCKENBIHJ();
				BIBJBOJLOLD?.NIJCKENBIHJ();
			}

			public void Start()
			{
				ACIDEIHEGAA = new GGDLPHDOJLF(null);
				ACIDEIHEGAA.Start();
			}

			public bool EJDNGDNKGOK()
			{
				GHFJMLALCBF dMEPLFHCCNL = DMEPLFHCCNL;
				if (dMEPLFHCCNL == null || dMEPLFHCCNL.EJDNGDNKGOK())
				{
					return BIBJBOJLOLD?.EJDNGDNKGOK() ?? true;
				}
				return false;
			}

			public void LPGHBBNLIFA()
			{
				FileSystemComponent pHKFAKKOIND = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
				string fBIHLBMACFJ = Path.Combine(FFHMEDHDOCG.AFCJHBHEIOE(), FFHMEDHDOCG.MKPLGHLIBOA).TrimEnd('/');
				DMEPLFHCCNL = new EHEPDCLKHCL();
				DMEPLFHCCNL.LPGHBBNLIFA(pHKFAKKOIND, fBIHLBMACFJ);
				BIBJBOJLOLD = new EDNFPBBPGMB();
				BIBJBOJLOLD.LPGHBBNLIFA(pHKFAKKOIND, fBIHLBMACFJ);
			}

			public void Update()
			{
				if (ACIDEIHEGAA != null && ACIDEIHEGAA.EJDNGDNKGOK())
				{
					ACIDEIHEGAA.GCOIBHGFMOC();
					ACIDEIHEGAA = null;
					NCKDOOGFGHJ();
				}
			}

			public ABAAFABFDPC()
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			public bool JECOCEFIGIE()
			{
				GHFJMLALCBF dMEPLFHCCNL = DMEPLFHCCNL;
				if (dMEPLFHCCNL == null || !dMEPLFHCCNL.FBNLLEOCMGD())
				{
					return BIBJBOJLOLD?.FBNLLEOCMGD() ?? false;
				}
				return true;
			}

			public float ALOPDJDECOA()
			{
				if (DMEPLFHCCNL == null || BIBJBOJLOLD == null)
				{
					return 1f;
				}
				return DMEPLFHCCNL.ALOPDJDECOA() * 0.9f + BIBJBOJLOLD.ALOPDJDECOA() * 0.1f;
			}

			private void NCKDOOGFGHJ()
			{
				string lJOKKHADJFE = Path.Combine(FFHMEDHDOCG.AFCJHBHEIOE(), FFHMEDHDOCG.MKPLGHLIBOA).TrimEnd('/');
				DDDLCOPCDDI dDDLCOPCDDI = new DDDLCOPCDDI();
				dDDLCOPCDDI.MPCNKJNKGOL(lJOKKHADJFE, ResUtils.CGCMFKDBFJI);
				DMEPLFHCCNL.ADLDIBAGEKP(dDDLCOPCDDI);
				BIBJBOJLOLD.ADLDIBAGEKP(dDDLCOPCDDI);
				DMEPLFHCCNL?.Start();
				BIBJBOJLOLD.Start();
			}
		}

		private global::HNKLHDJFJJL<EFEHBNBJBFI> JDMEEOAMAEI;

		private EventComponent KKKFKGHONJE;

		private float CLPHENEGBFO;

		private GNBNFCKHMPJ LIONEGGIBIM;

		private ABAAFABFDPC NNOOCFNBHKM;

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			FFFGAJGEOLP.GIHKAGKCKEL.IKEKLNIMMEP = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(35016u, this);
			Singleton<AHLDGDCHIPA>.Instance.GGMBBFPLMHH();
			HFLOOBJOCKG();
		}

		public override void FAGHHFMMNLH(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP)
		{
			base.FAGHHFMMNLH(FFFGAJGEOLP);
			JDMEEOAMAEI = FFFGAJGEOLP;
			LIONEGGIBIM = GNBNFCKHMPJ.Repaire_Node;
		}

		public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
		{
			base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
			switch (LIONEGGIBIM)
			{
			case GNBNFCKHMPJ.Repaire_Res:
				if (NNOOCFNBHKM.EJDNGDNKGOK())
				{
					if (NNOOCFNBHKM.JECOCEFIGIE())
					{
						string value = $"{ClientConfig.ClientVersion.Major}.{ClientConfig.ClientVersion.Minor}.{ClientConfig.ClientVersion.Client}.{0}";
						GameSettingConfig.SetString("CacheResVersion", value);
						GameSettingConfig.SetString("CopyStreamingAsset", "");
					}
					NNOOCFNBHKM.NIJCKENBIHJ();
					NNOOCFNBHKM = null;
					CLPHENEGBFO = 98f;
					LIONEGGIBIM = GNBNFCKHMPJ.Repaire_Table;
				}
				else
				{
					NNOOCFNBHKM.Update();
					CLPHENEGBFO = 98f * NNOOCFNBHKM.ALOPDJDECOA();
				}
				break;
			case GNBNFCKHMPJ.Repaire_Table:
				LIONEGGIBIM = GNBNFCKHMPJ.Repaire_Code;
				GameSettingConfig.SetString("StcTableVersion", "0");
				CLPHENEGBFO++;
				break;
			case GNBNFCKHMPJ.Repaire_Code:
			{
				string text = $"{ClientConfig.ClientVersion.Major}.{ClientConfig.ClientVersion.Minor}.{ClientConfig.ClientVersion.Client}.{0}";
				GameSettingConfig.SetString("CodeResVersion", text + ".0");
				GameSettingConfig.SetString("DownlodBinaryData", text);
				CLPHENEGBFO++;
				LIONEGGIBIM = GNBNFCKHMPJ.Repaire_Finish;
				break;
			}
			case GNBNFCKHMPJ.Repaire_Finish:
				CLPHENEGBFO = 100f;
				DJJAPBCFOKB();
				break;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(35014u, CLPHENEGBFO);
		}

		private void HFLOOBJOCKG()
		{
			NNOOCFNBHKM = new ABAAFABFDPC();
			NNOOCFNBHKM.LPGHBBNLIFA();
			NNOOCFNBHKM.Start();
			LIONEGGIBIM = GNBNFCKHMPJ.Repaire_Res;
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, global::LKIEDBJHDOG<EFEHBNBJBFI> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			NNOOCFNBHKM?.NIJCKENBIHJ();
			NNOOCFNBHKM = null;
		}

		private void DJJAPBCFOKB()
		{
			OBOONDNMPED<DCDACEEPBOG>(JDMEEOAMAEI);
		}
	}

	private class FCODILHNPLF : global::LKIEDBJHDOG<EFEHBNBJBFI>
	{
		private enum JNFNEHLMNLC
		{
			Collect,
			Show
		}

		[CompilerGenerated]
		private sealed class LIMIEGPJPOH
		{
			public FCODILHNPLF _003C_003E4__this;

			public bool isNoWifi;

			public LIMIEGPJPOH()
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			internal void LKJJOCJEIBJ(object obj)
			{
				_003C_003E4__this.PNBKEKBEALL(isNoWifi);
			}

			internal void HHGBHKMAODC(object o)
			{
				_003C_003E4__this.FLKHFKCODLD();
			}
		}

		private global::HNKLHDJFJJL<EFEHBNBJBFI> JDMEEOAMAEI;

		private List<OLFPBHFIKGB> CJCDBIAHDFK = new List<OLFPBHFIKGB>();

		private List<OLFPBHFIKGB>.Enumerator DPMLBMAAPJJ;

		private ulong HFEAMFEJHCJ;

		private string DNIOOANDNDA = "HadDownloadRes";

		private JNFNEHLMNLC AMDENPJBNDF;

		private void DJJAPBCFOKB()
		{
			JDMEEOAMAEI.OBOONDNMPED<DCDACEEPBOG>();
		}

		public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
		{
			base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
			if (AMDENPJBNDF != JNFNEHLMNLC.Collect)
			{
				return;
			}
			if (DPMLBMAAPJJ.Current != null)
			{
				DPMLBMAAPJJ.Current.Update();
				if (DPMLBMAAPJJ.Current.EJDNGDNKGOK())
				{
					HFEAMFEJHCJ += DPMLBMAAPJJ.Current.PGCMAAPABCK();
					UnityEngine.Debug.Log(DPMLBMAAPJJ.Current.GetType().ToString() + "  Size:" + ResUtils.PAPCJAMLOBH(DPMLBMAAPJJ.Current.PGCMAAPABCK()));
					DPMLBMAAPJJ.Current.DGIHJOCHHPA();
					if (!DPMLBMAAPJJ.MoveNext())
					{
						GGODHILBGFC();
					}
					else
					{
						DPMLBMAAPJJ.Current.Start();
					}
				}
			}
			else
			{
				GGODHILBGFC();
			}
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, global::LKIEDBJHDOG<EFEHBNBJBFI> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			CJCDBIAHDFK.Clear();
		}

		private void ELBHGBOLHIF()
		{
			LIMIEGPJPOH CS_0024_003C_003E8__locals6 = new LIMIEGPJPOH();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			string arg = ResUtils.PAPCJAMLOBH(HFEAMFEJHCJ);
			CS_0024_003C_003E8__locals6.isNoWifi = ResUtils.PGMMPLOMAHH();
			int num = (CS_0024_003C_003E8__locals6.isNoWifi ? 118 : 134);
			string content = string.Format(LanguageDataManager.Instance.GetLanguageStringContent(num), arg);
			MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), content, null, (object obj) =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.PNBKEKBEALL(CS_0024_003C_003E8__locals6.isNoWifi);
			}, (object o) =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.FLKHFKCODLD();
			});
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			if (!DNNGADMMLDK())
			{
				DJJAPBCFOKB();
				return;
			}
			ResUtils.HEMKCAPNJHH();
			CGEFAEMCAKI();
			DPMLBMAAPJJ = CJCDBIAHDFK.GetEnumerator();
			DPMLBMAAPJJ.MoveNext();
			DPMLBMAAPJJ.Current?.Start();
			HFEAMFEJHCJ = 0uL;
			AMDENPJBNDF = JNFNEHLMNLC.Collect;
		}

		private bool DNNGADMMLDK()
		{
			if (!ResUtils.OOMNFNAKDCN())
			{
				return false;
			}
			if (KBEBLHEANKM.JMCMDBIOGOP())
			{
				return false;
			}
			if (!KBEBLHEANKM.LHPJEEKKJCE())
			{
				return false;
			}
			if (HHAPOIFGEMN.NCICHELCNFC())
			{
				return true;
			}
			if (string.IsNullOrEmpty(GameSettingConfig.GetString(DNIOOANDNDA)))
			{
				return true;
			}
			return false;
		}

		public override void FAGHHFMMNLH(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP)
		{
			base.FAGHHFMMNLH(FFFGAJGEOLP);
			JDMEEOAMAEI = FFFGAJGEOLP;
		}

		private void CGEFAEMCAKI()
		{
			CJCDBIAHDFK.Clear();
			CJCDBIAHDFK.Add(new NJIJJBFMNPB());
			CJCDBIAHDFK.Add(new FBEMHGJJCMJ());
			CJCDBIAHDFK.Add(new GEBMINOJKMJ());
			CJCDBIAHDFK.Add(new BAKEAJEDBCN());
		}

		private void PNBKEKBEALL(bool GHEIAKGIJBH)
		{
			GameSettingConfig.SetString(DNIOOANDNDA, "true");
			if (GHEIAKGIJBH)
			{
				ResUtils.JOANPPBCFOH = true;
			}
			DJJAPBCFOKB();
		}

		private void FLKHFKCODLD()
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xAC*/;
		}

		private void GGODHILBGFC()
		{
			AMDENPJBNDF = JNFNEHLMNLC.Show;
			if (HFEAMFEJHCJ == 0L)
			{
				DJJAPBCFOKB();
			}
			else
			{
				ELBHGBOLHIF();
			}
		}
	}

	private class OPJEMFAGLFN : global::LKIEDBJHDOG<EFEHBNBJBFI>
	{
		private class KFOPOJHBIAF : GGJMIFKPGLE
		{
			public unsafe KFOPOJHBIAF()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				Unsafe.Read<object>((void*)(nint)/*Error near IL_0003: Stack underflow*/);
				/*Error near IL_0003: Read out of bounds.*/;
			}

			protected override void EFILILOMKPN()
			{
				base.EFILILOMKPN();
				string text = FFHMEDHDOCG.ANHHPHPAJGJ().TrimEnd('/');
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				LANGJOPLPPE = Path.Combine(text, PEGBGEHNMEM);
				if (File.Exists(LANGJOPLPPE))
				{
					File.Delete(LANGJOPLPPE);
				}
			}

			protected override void HOPGDLMIIJH()
			{
				base.HOPGDLMIIJH();
				string text = ClientConfig.BinaryVersion.Binary;
				if (text.Contains("_"))
				{
					text = text.Split('_')[0];
				}
				PEGBGEHNMEM = "BT.zip";
				string text2 = ClientConfig.RootResUrl + "/BinFile/" + text;
				BJIDFOCNEHH = text2 + "/" + PEGBGEHNMEM;
			}
		}

		private class NCHOJIKKJJC : GBFCHKHICMF
		{
			public override void Start()
			{
				//IL_001b: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000c: Stack underflow*/ == /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000e: starg 57 (out-of-bounds)*/;
				((sbyte[])/*Error near IL_0011: Stack underflow*/)[/*Error near IL_0011: Stack underflow*/] = (sbyte)/*Error near IL_0011: Stack underflow*/;
				if (/*Error near IL_0013: Stack underflow*/ < /*Error near IL_0013: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0018: Stack underflow*/ < /*Error near IL_0018: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001a: Stack underflow*/ >= /*Error near IL_001a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_001d: Stack underflow*/ >= (int)((sbyte[])/*Error near IL_001b: Stack underflow*/)[/*Error near IL_001b: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001f: Stack underflow*/ <= /*Error near IL_001f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0024: Stack underflow*/ < /*Error near IL_0024: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			protected override void MFJGDPAALHL()
			{
				base.MFJGDPAALHL();
				MGFNCHBJGED = "BT.zip";
				LANGJOPLPPE = FFHMEDHDOCG.ANHHPHPAJGJ().TrimEnd('/');
				ECHBENHAIOB = Path.Combine(LANGJOPLPPE, MGFNCHBJGED);
				if (!File.Exists(ECHBENHAIOB))
				{
					CBGABHNGGDJ = 0L;
					ALNOFFAFHID = 100f;
					AMDENPJBNDF = MPINABGAPPD.Error;
				}
			}
		}

		private class FIDDFJGPHAI : DMCMBGEIIDH
		{
			private OPJEMFAGLFN OGAHJJLDFAI;

			private new HAIBEIBFFHP AMDENPJBNDF;

			private KFOPOJHBIAF JGFKMJDMKKB;

			private NCHOJIKKJJC DPKPCLGOLLP;

			private bool IICALMOEFKG;

			private Dictionary<string, string> OBHEDDBLAGF = new Dictionary<string, string>();

			private void MOAPBPBHLDL()
			{
				AMDENPJBNDF = HAIBEIBFFHP.None;
				JGFKMJDMKKB?.GCOIBHGFMOC();
				CCKPNDHDCNJ(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(107L));
			}

			public new void Start()
			{
				CKEEPGPPJAK();
			}

			[CompilerGenerated]
			private void FEIDANIKOIF(object BLBAOLKJKLI)
			{
				OGAHJJLDFAI.OBOONDNMPED<OPJEMFAGLFN>(OGAHJJLDFAI.JDMEEOAMAEI);
			}

			public new void GCOIBHGFMOC()
			{
				IICALMOEFKG = false;
				AMDENPJBNDF = HAIBEIBFFHP.None;
				JGFKMJDMKKB?.GCOIBHGFMOC();
				DPKPCLGOLLP?.GCOIBHGFMOC();
			}

			public new bool EJDNGDNKGOK()
			{
				return AMDENPJBNDF == HAIBEIBFFHP.Finish;
			}

			private void OGKHFONEHBD()
			{
				if (OBHEDDBLAGF.Count == 0)
				{
					string languageStringContent = LanguageDataManager.Instance.GetLanguageStringContent(19L);
					OBHEDDBLAGF.Add("msg", languageStringContent);
					OBHEDDBLAGF.Add("percent", "0");
					OBHEDDBLAGF.Add("size", "0");
					OBHEDDBLAGF.Add("speed", "0");
				}
				OBHEDDBLAGF.set_Item("percent", JGFKMJDMKKB.ALOPDJDECOA().ToString());
				OBHEDDBLAGF.set_Item("size", ((float)JGFKMJDMKKB.EKLEGKFHHJK() * 1f).ToString());
				OBHEDDBLAGF.set_Item("speed", JGFKMJDMKKB.KPHLGPELAPL().ToString());
				Singleton<MessageSystemEx>.Instance.SendMessage(35006u, OBHEDDBLAGF);
			}

			public FIDDFJGPHAI(OPJEMFAGLFN AGFOOEIJDHF)
			{
				OGAHJJLDFAI = AGFOOEIJDHF;
			}

			public new float ALOPDJDECOA()
			{
				if (AMDENPJBNDF == HAIBEIBFFHP.Down)
				{
					if (JGFKMJDMKKB != null && JGFKMJDMKKB.EPHBNOHLNLO())
					{
						return JGFKMJDMKKB.ALOPDJDECOA();
					}
					return 0f;
				}
				if (AMDENPJBNDF == HAIBEIBFFHP.Unzip)
				{
					if (DPKPCLGOLLP != null)
					{
						return DPKPCLGOLLP.ALOPDJDECOA();
					}
					return 0f;
				}
				return 100f;
			}

			private void CKEEPGPPJAK()
			{
				JGFKMJDMKKB = new KFOPOJHBIAF();
				JGFKMJDMKKB.LPGHBBNLIFA();
				JGFKMJDMKKB.Start();
				AMDENPJBNDF = HAIBEIBFFHP.Down;
			}

			private void EKPFIPACOHH()
			{
				DPKPCLGOLLP = new NCHOJIKKJJC();
				DPKPCLGOLLP.LPGHBBNLIFA();
				DPKPCLGOLLP.Start();
				AMDENPJBNDF = HAIBEIBFFHP.Unzip;
				Singleton<MessageSystemEx>.Instance.SendMessage(35008u, LanguageDataManager.Instance.GetLanguageStringContent(20L));
			}

			private void CCKPNDHDCNJ(string FGEANDDHBBM, string DKMPBDOFJNA)
			{
				MessageBox.ShowTopMessageBox(FGEANDDHBBM, DKMPBDOFJNA, null, (object BLBAOLKJKLI) =>
				{
					OGAHJJLDFAI.OBOONDNMPED<OPJEMFAGLFN>(OGAHJJLDFAI.JDMEEOAMAEI);
				}, null, -100, showCancelButton: false);
			}

			private void NPLLAIBGDLA()
			{
				EKPFIPACOHH();
			}

			private void KBNHFFPCIBB()
			{
				AMDENPJBNDF = HAIBEIBFFHP.None;
				DPKPCLGOLLP?.GCOIBHGFMOC();
				DPKPCLGOLLP = null;
				CCKPNDHDCNJ(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(116L));
			}

			private void JNGPCAOEIFJ()
			{
				AMDENPJBNDF = HAIBEIBFFHP.Finish;
			}

			public void Update()
			{
				if (AMDENPJBNDF == HAIBEIBFFHP.Down)
				{
					if (JGFKMJDMKKB != null)
					{
						OGKHFONEHBD();
						if (JGFKMJDMKKB.EJDNGDNKGOK())
						{
							NPLLAIBGDLA();
						}
						else if (JGFKMJDMKKB.OAGAIHHCNLB())
						{
							MOAPBPBHLDL();
						}
					}
				}
				else if (AMDENPJBNDF == HAIBEIBFFHP.Unzip && DPKPCLGOLLP != null)
				{
					DPKPCLGOLLP.Update();
					Singleton<MessageSystemEx>.Instance.SendMessage(35009u, DPKPCLGOLLP.ALOPDJDECOA() * 100f);
					if (DPKPCLGOLLP.EJDNGDNKGOK())
					{
						JNGPCAOEIFJ();
					}
					else if (JGFKMJDMKKB.OAGAIHHCNLB())
					{
						KBNHFFPCIBB();
					}
				}
			}

			public new float KPHLGPELAPL()
			{
				return Singleton<ILGCDGNEIGJ>.Instance.BLNIDDBNDBF;
			}

			public new ulong EKLEGKFHHJK()
			{
				if (JGFKMJDMKKB != null && JGFKMJDMKKB.EPHBNOHLNLO())
				{
					return JGFKMJDMKKB.EKLEGKFHHJK();
				}
				return 0uL;
			}
		}

		private global::HNKLHDJFJJL<EFEHBNBJBFI> JDMEEOAMAEI;

		private FIDDFJGPHAI AONHPOPLIEI;

		private int CPFHIMFHOOK;

		private bool PGLCGGGHGMB;

		private void LDDFDCFBBCM()
		{
			ResUtils.MMJKOOIKFBA(ResUtils.HMHJCNKKCLJ.Binary, DCNCKLOKFJM: false);
			if (AONHPOPLIEI == null)
			{
				AONHPOPLIEI = new FIDDFJGPHAI(this);
			}
			AONHPOPLIEI.Start();
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			if (ResUtils.OOMNFNAKDCN() && ClientConfig.BinaryVersion == null)
			{
				MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(103L), null, LHEMJAPJPEP, null, -100, showCancelButton: false);
			}
			else if (!ResUtils.FAGCAHAMJMP())
			{
				DJJAPBCFOKB();
			}
			else
			{
				LDDFDCFBBCM();
			}
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, global::LKIEDBJHDOG<EFEHBNBJBFI> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			AONHPOPLIEI?.GCOIBHGFMOC();
			AONHPOPLIEI = null;
			CPFHIMFHOOK = 0;
			PGLCGGGHGMB = false;
		}

		private void ONDDPGEDMLM()
		{
			if (KBEBLHEANKM.JMCMDBIOGOP())
			{
				PlaystationSDKBridge.IMEHFOJFKKB.GIEPJKEJDDG();
			}
		}

		public override void FAGHHFMMNLH(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP)
		{
			base.FAGHHFMMNLH(FFFGAJGEOLP);
			JDMEEOAMAEI = FFFGAJGEOLP;
		}

		private void LHEMJAPJPEP(object BLBAOLKJKLI)
		{
			if (KBEBLHEANKM.JMCMDBIOGOP())
			{
				ONDDPGEDMLM();
			}
			else
			{
				Singlet<PlatformLoginManager>.Instance.CloseApplication();
			}
		}

		private void HCMFNPJBGBA()
		{
			if (ClientConfig.BinaryVersion != null)
			{
				string value = ClientConfig.BinaryVersion.ToString();
				GameSettingConfig.SetString("DownlodBinaryData", value);
				ResUtils.MMJKOOIKFBA(ResUtils.HMHJCNKKCLJ.Binary, DCNCKLOKFJM: true);
			}
		}

		public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
		{
			base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
			if (AONHPOPLIEI == null)
			{
				return;
			}
			AONHPOPLIEI.Update();
			if (AONHPOPLIEI.EJDNGDNKGOK())
			{
				string binary = ClientConfig.BinaryVersion.Binary;
				ulong hAFKHOIKLHH = AONHPOPLIEI.EKLEGKFHHJK();
				KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.ResourceDownload, 4, 3, binary, (long)hAFKHOIKLHH, 0L, 100);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
				HCMFNPJBGBA();
				DJJAPBCFOKB();
				return;
			}
			if (!PGLCGGGHGMB && AONHPOPLIEI.EKLEGKFHHJK() != 0)
			{
				PGLCGGGHGMB = true;
				string binary2 = ClientConfig.BinaryVersion.Binary;
				ulong hAFKHOIKLHH2 = AONHPOPLIEI.EKLEGKFHHJK();
				KFKAAODFDAO kFKAAODFDAO2 = new KFKAAODFDAO(PHLOHBPOEOA.ResourceDownload, 4, 1, binary2, (long)hAFKHOIKLHH2, 0L);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO2);
			}
			if (PGLCGGGHGMB)
			{
				float num = AONHPOPLIEI.ALOPDJDECOA();
				if (num > (float)CPFHIMFHOOK)
				{
					string binary3 = ClientConfig.BinaryVersion.Binary;
					ulong hAFKHOIKLHH3 = AONHPOPLIEI.EKLEGKFHHJK();
					KFKAAODFDAO kFKAAODFDAO3 = new KFKAAODFDAO(PHLOHBPOEOA.ResourceDownload, 4, 2, binary3, (long)hAFKHOIKLHH3, 0L, Mathf.CeilToInt(num));
					Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO3);
					CPFHIMFHOOK += 10;
				}
			}
		}

		private void DJJAPBCFOKB()
		{
			OBOONDNMPED<IFJKDHJCJCH>(JDMEEOAMAEI);
		}
	}

	private class DCDACEEPBOG : global::LKIEDBJHDOG<EFEHBNBJBFI>
	{
		private class EHELGOGJJKP : DMAMFJNHMOA
		{
			private bool PDLIDEDKGFL;

			public override void LPGHBBNLIFA()
			{
				PEGBGEHNMEM = "Codes.zip";
				PDLIDEDKGFL = false;
				base.LPGHBBNLIFA();
			}

			protected override void PBHBHIMOGBP(object KLEKEKBHFIK, KKLHGHOHIFL ILCDDLDDHCM)
			{
				if (JPNFHNICIIC == ILCDDLDDHCM.ADKKCCMNPCJ)
				{
					base.PBHBHIMOGBP(KLEKEKBHFIK, ILCDDLDDHCM);
					PDLIDEDKGFL = true;
				}
			}

			protected override string OFFFMOOEPJD()
			{
				return FFHMEDHDOCG.ECNGMFHBMIB();
			}

			protected override void AGAPOKPAKLB(object KLEKEKBHFIK, ADFCBOHJHDB ILCDDLDDHCM)
			{
				if (JPNFHNICIIC != ILCDDLDDHCM.ADKKCCMNPCJ)
				{
					return;
				}
				if (ILCDDLDDHCM.HLJNMHALGDL.Contains("Timeout"))
				{
					FGBOFNCBGGD++;
					if (FGBOFNCBGGD > 10)
					{
						AMDENPJBNDF = BDEOECKAMHA.Failed;
						return;
					}
					AMDENPJBNDF = BDEOECKAMHA.WillRestart;
					EKIPKKHEMGB = 30;
				}
				else
				{
					AMDENPJBNDF = (ILCDDLDDHCM.HLJNMHALGDL.Contains("404") ? BDEOECKAMHA.Success : BDEOECKAMHA.Failed);
				}
			}

			public bool DOOGJHMLANB()
			{
				return PDLIDEDKGFL;
			}
		}

		private class POAFFPFHNAI
		{
			public enum AFILPGHHBPE
			{
				Success,
				Error,
				Running,
				None
			}

			protected string MGFNCHBJGED;

			protected string ECHBENHAIOB;

			protected string AGDJNPINFAP;

			protected string JHHOPFPNOOE;

			protected FDAEKMLKGOD MOKGDOCAHLF;

			protected AFILPGHHBPE AMDENPJBNDF;

			protected long CBGABHNGGDJ;

			private float ALNOFFAFHID;

			private void CHFBHFABIHG()
			{
				FileInfo fileInfo = new FileInfo(ECHBENHAIOB);
				if (fileInfo.Exists)
				{
					CBGABHNGGDJ = fileInfo.Length;
				}
				else
				{
					CBGABHNGGDJ = 0L;
				}
			}

			public virtual void LPGHBBNLIFA()
			{
				AGDJNPINFAP = FFHMEDHDOCG.APFKDLODLOC().TrimEnd('/');
				JHHOPFPNOOE = AGDJNPINFAP + "_temp";
				ECHBENHAIOB = Path.Combine(JHHOPFPNOOE, MGFNCHBJGED);
				if (!File.Exists(ECHBENHAIOB))
				{
					CBGABHNGGDJ = 0L;
					ALNOFFAFHID = 100f;
					AMDENPJBNDF = AFILPGHHBPE.Error;
				}
				else
				{
					CHFBHFABIHG();
					AMDENPJBNDF = AFILPGHHBPE.None;
				}
			}

			public float ALOPDJDECOA()
			{
				return ALNOFFAFHID;
			}

			public bool BEHJPHMPDJJ()
			{
				return AMDENPJBNDF == AFILPGHHBPE.Error;
			}

			protected void GMCLLBHDDGA()
			{
				ALNOFFAFHID = 1f;
				AMDENPJBNDF = AFILPGHHBPE.Success;
			}

			public virtual void Update()
			{
				if (MOKGDOCAHLF != null)
				{
					if (MOKGDOCAHLF.BFNMHCFDELN == FDAEKMLKGOD.ONHKAFMNPJM.Success)
					{
						JHPOLMNHGHJ();
					}
					else if (MOKGDOCAHLF.BFNMHCFDELN == FDAEKMLKGOD.ONHKAFMNPJM.Error)
					{
						AMDENPJBNDF = AFILPGHHBPE.Error;
						MOKGDOCAHLF.OFCHJEBIIKP();
					}
					else
					{
						ALNOFFAFHID = MOKGDOCAHLF.ALOPDJDECOA();
					}
				}
			}

			public ulong PIOODAIFBDN()
			{
				return (ulong)CBGABHNGGDJ;
			}

			protected virtual void JHPOLMNHGHJ()
			{
				if (File.Exists(ECHBENHAIOB))
				{
					File.Delete(ECHBENHAIOB);
				}
				MOKGDOCAHLF?.OFCHJEBIIKP();
				MOKGDOCAHLF = null;
			}

			public virtual void GCOIBHGFMOC()
			{
				AMDENPJBNDF = AFILPGHHBPE.None;
				MOKGDOCAHLF?.OFCHJEBIIKP();
				MOKGDOCAHLF = null;
			}

			public POAFFPFHNAI()
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			public virtual void Start()
			{
			}

			public ulong ELCLPODPHID()
			{
				return (ulong)((float)CBGABHNGGDJ * ALNOFFAFHID);
			}

			public bool EJDNGDNKGOK()
			{
				return AMDENPJBNDF == AFILPGHHBPE.Success;
			}
		}

		private class BOPEDAPKIEM : POAFFPFHNAI
		{
			private BCNFKBMLDDA FPDOCJNFGCC;

			public BOPEDAPKIEM()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 440349957;
				/*Error: End of method reached without returning.*/;
			}

			public override void LPGHBBNLIFA()
			{
				MGFNCHBJGED = "Codes.zip";
				base.LPGHBBNLIFA();
			}

			protected override void JHPOLMNHGHJ()
			{
				base.JHPOLMNHGHJ();
				if (FPDOCJNFGCC != null)
				{
					FPDOCJNFGCC.GCOIBHGFMOC();
				}
				FPDOCJNFGCC = new BCNFKBMLDDA();
				string oIBDBCDEAOI = Path.Combine(JHHOPFPNOOE, "Codes");
				string hJLOLBKCMOJ = Path.Combine(AGDJNPINFAP, "Codes");
				FPDOCJNFGCC.LPGHBBNLIFA(oIBDBCDEAOI, hJLOLBKCMOJ, OEEPFFJLGBK: false);
				FPDOCJNFGCC.Start();
			}

			public override void Update()
			{
				base.Update();
				if (FPDOCJNFGCC != null)
				{
					if (FPDOCJNFGCC.EJDNGDNKGOK())
					{
						GMCLLBHDDGA();
					}
					else if (FPDOCJNFGCC.BEHJPHMPDJJ())
					{
						AMDENPJBNDF = AFILPGHHBPE.Error;
					}
				}
			}

			public override void Start()
			{
				if (CBGABHNGGDJ == 0L)
				{
					AMDENPJBNDF = AFILPGHHBPE.Success;
					return;
				}
				MOKGDOCAHLF = FDAEKMLKGOD.CPHAJOBJLKL(ECHBENHAIOB, JHHOPFPNOOE);
				MOKGDOCAHLF.Start();
			}

			public override void GCOIBHGFMOC()
			{
				base.GCOIBHGFMOC();
				FPDOCJNFGCC?.GCOIBHGFMOC();
				FPDOCJNFGCC = null;
			}
		}

		private class DMAMFJNHMOA : ANDNEEEHJGC
		{
			public enum BDEOECKAMHA
			{
				None,
				Downing,
				Failed,
				WillRestart,
				Success
			}

			protected int JPNFHNICIIC = -1;

			protected string BJIDFOCNEHH;

			protected string AGDJNPINFAP;

			protected string PEGBGEHNMEM;

			protected BDEOECKAMHA AMDENPJBNDF;

			private float ALNOFFAFHID;

			private ulong OEBNPEKMOBN;

			private float CKDKCAGGOGF;

			private bool MAFNGPIAAPG;

			protected int FGBOFNCBGGD;

			protected int EKIPKKHEMGB;

			public void Update()
			{
				if (AMDENPJBNDF == BDEOECKAMHA.WillRestart)
				{
					EKIPKKHEMGB--;
					if (EKIPKKHEMGB <= 0)
					{
						AMDENPJBNDF = BDEOECKAMHA.None;
						Start();
					}
				}
			}

			private void IPDGMHEOPHO()
			{
				Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI -= PBHBHIMOGBP;
				Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH -= AGAPOKPAKLB;
				Singleton<ILGCDGNEIGJ>.Instance.JLJIONOJOGA -= PIMOHFGMGNE;
				Singleton<ILGCDGNEIGJ>.Instance.HACEEOIOGIE -= HOKIDPGGJMI;
				Singleton<ILGCDGNEIGJ>.Instance.DNMJDHLJMCL -= KIBKBIPGCAC;
			}

			public virtual void GCOIBHGFMOC()
			{
				AMDENPJBNDF = BDEOECKAMHA.None;
				IPDGMHEOPHO();
				if (JPNFHNICIIC != -1)
				{
					Singleton<ILGCDGNEIGJ>.Instance.DAFGLBMLMBJ(JPNFHNICIIC);
				}
				JPNFHNICIIC = -1;
				MAFNGPIAAPG = false;
				FGBOFNCBGGD = 0;
			}

			public HAIBEIBFFHP LKKNMJPKDPF()
			{
				return HAIBEIBFFHP.Down;
			}

			public virtual void LPGHBBNLIFA()
			{
				string text = ClientConfig.ResVersion.Code.ToString();
				string text2 = OFFFMOOEPJD() + FFHMEDHDOCG.EGOJKKECPAL + text;
				BJIDFOCNEHH = text2 + "/" + PEGBGEHNMEM;
				string text3 = FFHMEDHDOCG.APFKDLODLOC().TrimEnd('/') + "_temp";
				if (!Directory.Exists(text3))
				{
					Directory.CreateDirectory(text3);
				}
				AGDJNPINFAP = Path.Combine(text3, PEGBGEHNMEM);
				if (File.Exists(AGDJNPINFAP))
				{
					File.Delete(AGDJNPINFAP);
				}
				AMDENPJBNDF = BDEOECKAMHA.None;
				FGBOFNCBGGD = 0;
				CEBHCGJDAHG();
			}

			public bool EPHBNOHLNLO()
			{
				return MAFNGPIAAPG;
			}

			private void PIMOHFGMGNE(object KLEKEKBHFIK, OKFFFBBGEJI ILCDDLDDHCM)
			{
				if (JPNFHNICIIC == ILCDDLDDHCM.ADKKCCMNPCJ)
				{
					ALNOFFAFHID = ILCDDLDDHCM.KIHBECLLEMO;
				}
			}

			protected virtual void AGAPOKPAKLB(object KLEKEKBHFIK, ADFCBOHJHDB ILCDDLDDHCM)
			{
				if (JPNFHNICIIC == ILCDDLDDHCM.ADKKCCMNPCJ)
				{
					AMDENPJBNDF = BDEOECKAMHA.Failed;
				}
			}

			public ulong MOBFMGIMIOI()
			{
				return (ulong)((float)OEBNPEKMOBN * ALNOFFAFHID / 100f);
			}

			private void HOKIDPGGJMI(object KLEKEKBHFIK, CDJHLGGEBIP ILCDDLDDHCM)
			{
				if (JPNFHNICIIC == ILCDDLDDHCM.ADKKCCMNPCJ)
				{
					AMDENPJBNDF = BDEOECKAMHA.Downing;
				}
			}

			private void CEBHCGJDAHG()
			{
				Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI += PBHBHIMOGBP;
				Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH += AGAPOKPAKLB;
				Singleton<ILGCDGNEIGJ>.Instance.JLJIONOJOGA += PIMOHFGMGNE;
				Singleton<ILGCDGNEIGJ>.Instance.HACEEOIOGIE += HOKIDPGGJMI;
				Singleton<ILGCDGNEIGJ>.Instance.DNMJDHLJMCL += KIBKBIPGCAC;
			}

			protected virtual void PBHBHIMOGBP(object KLEKEKBHFIK, KKLHGHOHIFL ILCDDLDDHCM)
			{
				if (JPNFHNICIIC == ILCDDLDDHCM.ADKKCCMNPCJ)
				{
					AMDENPJBNDF = BDEOECKAMHA.Success;
				}
			}

			public float KPHLGPELAPL()
			{
				/*Error: stloc 48 (out-of-bounds)*/;
				if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			public float ALOPDJDECOA()
			{
				return ALNOFFAFHID;
			}

			public ulong EKLEGKFHHJK()
			{
				return OEBNPEKMOBN;
			}

			private void KIBKBIPGCAC(object KLEKEKBHFIK, CMJHCBNFFAF ILCDDLDDHCM)
			{
				if (JPNFHNICIIC == ILCDDLDDHCM.ADKKCCMNPCJ)
				{
					OEBNPEKMOBN = ILCDDLDDHCM.EEMEEELJBMN;
					MAFNGPIAAPG = true;
				}
			}

			public bool OAGAIHHCNLB()
			{
				return AMDENPJBNDF == BDEOECKAMHA.Failed;
			}

			public virtual void Start()
			{
				JPNFHNICIIC = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(AGDJNPINFAP, BJIDFOCNEHH);
			}

			protected virtual string OFFFMOOEPJD()
			{
				return "";
			}

			public bool EJDNGDNKGOK()
			{
				return AMDENPJBNDF == BDEOECKAMHA.Success;
			}
		}

		private class PLHNJNIJAAJ : ANDNEEEHJGC
		{
			private KAOCBJANOBI MDOILOHFNHO;

			private EHELGOGJJKP DBHJPDFAAPK;

			private AHCLLHDLKCP NBEBDAAOAJM;

			private BOPEDAPKIEM NMPPPPMKKLA;

			private DCDACEEPBOG OGAHJJLDFAI;

			private HAIBEIBFFHP AMDENPJBNDF;

			private bool OKNJDPPMMBA;

			private bool IICALMOEFKG;

			public void Update()
			{
				if (AMDENPJBNDF == HAIBEIBFFHP.Down)
				{
					if (!IICALMOEFKG && MDOILOHFNHO.EPHBNOHLNLO() && DBHJPDFAAPK.EPHBNOHLNLO())
					{
						IICALMOEFKG = true;
						Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.UpdateCodeStart, this, null);
					}
					if (MDOILOHFNHO.EJDNGDNKGOK() && DBHJPDFAAPK.EJDNGDNKGOK())
					{
						PHBBKCBLAPM();
						return;
					}
					if (MDOILOHFNHO.OAGAIHHCNLB() || DBHJPDFAAPK.OAGAIHHCNLB())
					{
						FHLDGJDLMMB();
						return;
					}
					MDOILOHFNHO.Update();
					DBHJPDFAAPK.Update();
				}
				else if (AMDENPJBNDF == HAIBEIBFFHP.Unzip)
				{
					if (NBEBDAAOAJM.EJDNGDNKGOK() && NMPPPPMKKLA.EJDNGDNKGOK())
					{
						JNGPCAOEIFJ();
						return;
					}
					if (NBEBDAAOAJM.BEHJPHMPDJJ() || NMPPPPMKKLA.BEHJPHMPDJJ())
					{
						KBNHFFPCIBB();
						return;
					}
					NBEBDAAOAJM.Update();
					NMPPPPMKKLA.Update();
				}
			}

			public HAIBEIBFFHP LKKNMJPKDPF()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xBD*/;
			}

			private void FIFFFLIFAKE()
			{
				try
				{
					string path = FFHMEDHDOCG.APFKDLODLOC().TrimEnd('/') + "_temp";
					if (Directory.Exists(path))
					{
						Directory.Delete(path, recursive: true);
					}
					string value = $"{ClientConfig.ClientVersion.Major}.{ClientConfig.ClientVersion.Minor}.{ClientConfig.ClientVersion.Client}";
					string path2 = FFHMEDHDOCG.AFCJHBHEIOE() + FFHMEDHDOCG.EGOJKKECPAL;
					if (!Directory.Exists(path2))
					{
						return;
					}
					string[] directories = Directory.GetDirectories(path2);
					foreach (string text in directories)
					{
						if (!text.Contains(value) && Directory.Exists(text))
						{
							Directory.Delete(text, recursive: true);
						}
					}
				}
				catch (Exception)
				{
				}
			}

			public ulong EKLEGKFHHJK()
			{
				ulong result = 0uL;
				if (AMDENPJBNDF == HAIBEIBFFHP.Down)
				{
					if (MDOILOHFNHO.EPHBNOHLNLO() && DBHJPDFAAPK.EPHBNOHLNLO())
					{
						result = MDOILOHFNHO.EKLEGKFHHJK();
						result += DBHJPDFAAPK.EKLEGKFHHJK();
					}
				}
				else if (AMDENPJBNDF == HAIBEIBFFHP.Unzip)
				{
					result = NBEBDAAOAJM.PIOODAIFBDN();
					result += NMPPPPMKKLA.PIOODAIFBDN();
				}
				else if (AMDENPJBNDF == HAIBEIBFFHP.Finish)
				{
					result = NBEBDAAOAJM.PIOODAIFBDN();
					result += NMPPPPMKKLA.PIOODAIFBDN();
				}
				return result;
			}

			private void OFKLDGCHCGF()
			{
				string text = FFHMEDHDOCG.APFKDLODLOC().TrimEnd('/');
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				string path = text + "_temp";
				if (!Directory.Exists(path))
				{
					Directory.CreateDirectory(path);
				}
				MDOILOHFNHO = new KAOCBJANOBI();
				MDOILOHFNHO.LPGHBBNLIFA();
				MDOILOHFNHO.Start();
				DBHJPDFAAPK = new EHELGOGJJKP();
				DBHJPDFAAPK.LPGHBBNLIFA();
				DBHJPDFAAPK.Start();
				OKNJDPPMMBA = false;
				AMDENPJBNDF = HAIBEIBFFHP.Down;
				Singleton<MessageSystemEx>.Instance.SendMessage(33007u, this);
			}

			public PLHNJNIJAAJ(DCDACEEPBOG AGFOOEIJDHF)
			{
				OGAHJJLDFAI = AGFOOEIJDHF;
			}

			[CompilerGenerated]
			private void MCHDBBPCCHB(object BLBAOLKJKLI)
			{
				OGAHJJLDFAI.OBOONDNMPED<DCDACEEPBOG>(OGAHJJLDFAI.JDMEEOAMAEI);
			}

			public float ALOPDJDECOA()
			{
				if (AMDENPJBNDF == HAIBEIBFFHP.Down)
				{
					if (!MDOILOHFNHO.EPHBNOHLNLO() || !DBHJPDFAAPK.EPHBNOHLNLO())
					{
						return 0f;
					}
					ulong num = MDOILOHFNHO.EKLEGKFHHJK();
					ulong num2 = MDOILOHFNHO.MOBFMGIMIOI();
					ulong num3 = DBHJPDFAAPK.EKLEGKFHHJK();
					ulong num4 = DBHJPDFAAPK.MOBFMGIMIOI();
					if (num + num3 == 0L)
					{
						return 0f;
					}
					return (float)(num4 + num2) * 100f / (float)(num + num3);
				}
				if (AMDENPJBNDF == HAIBEIBFFHP.Unzip)
				{
					ulong num5 = NBEBDAAOAJM.PIOODAIFBDN();
					ulong num6 = NMPPPPMKKLA.PIOODAIFBDN();
					float num7 = NBEBDAAOAJM.ELCLPODPHID();
					float num8 = NMPPPPMKKLA.ELCLPODPHID();
					if (num5 + num6 == 0L)
					{
						return 0f;
					}
					return (num7 + num8) * 100f / (float)(num5 + num6);
				}
				return 100f;
			}

			public float KPHLGPELAPL()
			{
				return Singleton<ILGCDGNEIGJ>.Instance.BLNIDDBNDBF;
			}

			public bool LCDONIPIMKF()
			{
				_ = ClientConfig.IsAudit;
				return OKNJDPPMMBA;
			}

			public void Start()
			{
				OFKLDGCHCGF();
			}

			private void KBNHFFPCIBB()
			{
				AMDENPJBNDF = HAIBEIBFFHP.None;
				NMPPPPMKKLA.GCOIBHGFMOC();
				NMPPPPMKKLA = null;
				NBEBDAAOAJM.GCOIBHGFMOC();
				NBEBDAAOAJM = null;
				IICALMOEFKG = false;
				CCKPNDHDCNJ(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(116L));
			}

			public bool EJDNGDNKGOK()
			{
				return AMDENPJBNDF == HAIBEIBFFHP.Finish;
			}

			public void GCOIBHGFMOC()
			{
				MDOILOHFNHO?.GCOIBHGFMOC();
				MDOILOHFNHO = null;
				DBHJPDFAAPK?.GCOIBHGFMOC();
				DBHJPDFAAPK = null;
				NMPPPPMKKLA?.GCOIBHGFMOC();
				NMPPPPMKKLA = null;
				NBEBDAAOAJM?.GCOIBHGFMOC();
				NBEBDAAOAJM = null;
				IICALMOEFKG = false;
				AMDENPJBNDF = HAIBEIBFFHP.None;
			}

			public HAIBEIBFFHP JJJALFFELEN()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xBD*/;
			}

			private void EKPFIPACOHH()
			{
				AMDENPJBNDF = HAIBEIBFFHP.Unzip;
				NBEBDAAOAJM = new AHCLLHDLKCP();
				NBEBDAAOAJM.LPGHBBNLIFA();
				NBEBDAAOAJM.Start();
				NMPPPPMKKLA = new BOPEDAPKIEM();
				NMPPPPMKKLA.LPGHBBNLIFA();
				NMPPPPMKKLA.Start();
			}

			private void FHLDGJDLMMB()
			{
				UnityEngine.Debug.LogError("LuaPack DownLoadFailed!");
				AMDENPJBNDF = HAIBEIBFFHP.None;
				MDOILOHFNHO.GCOIBHGFMOC();
				MDOILOHFNHO = null;
				DBHJPDFAAPK.GCOIBHGFMOC();
				DBHJPDFAAPK = null;
				CCKPNDHDCNJ(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(107L));
			}

			private void CCKPNDHDCNJ(string FGEANDDHBBM, string DKMPBDOFJNA)
			{
				MessageBox.ShowTopMessageBox(FGEANDDHBBM, DKMPBDOFJNA, null, (object BLBAOLKJKLI) =>
				{
					OGAHJJLDFAI.OBOONDNMPED<DCDACEEPBOG>(OGAHJJLDFAI.JDMEEOAMAEI);
				}, null, -100, showCancelButton: false);
			}

			private void JNGPCAOEIFJ()
			{
				AMDENPJBNDF = HAIBEIBFFHP.Finish;
				FIFFFLIFAKE();
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.UpdateCodeEnd, this, null);
			}

			private void PHBBKCBLAPM()
			{
				OKNJDPPMMBA = DBHJPDFAAPK.DOOGJHMLANB();
				MDOILOHFNHO.GCOIBHGFMOC();
				DBHJPDFAAPK.GCOIBHGFMOC();
				EKPFIPACOHH();
			}
		}

		private class KAOCBJANOBI : DMAMFJNHMOA
		{
			private int GLEEAOJIKCA = -1;

			protected override void AGAPOKPAKLB(object KLEKEKBHFIK, ADFCBOHJHDB ILCDDLDDHCM)
			{
				if (JPNFHNICIIC != ILCDDLDDHCM.ADKKCCMNPCJ)
				{
					return;
				}
				if (ILCDDLDDHCM.HLJNMHALGDL.Contains("Timeout"))
				{
					FGBOFNCBGGD++;
					if (FGBOFNCBGGD > 10)
					{
						AMDENPJBNDF = BDEOECKAMHA.Failed;
						return;
					}
					AMDENPJBNDF = BDEOECKAMHA.WillRestart;
					EKIPKKHEMGB = 30;
				}
				else
				{
					AMDENPJBNDF = BDEOECKAMHA.Failed;
				}
			}

			protected override string OFFFMOOEPJD()
			{
				return FFHMEDHDOCG.LEMACKALFEK();
			}

			public override void LPGHBBNLIFA()
			{
				PEGBGEHNMEM = CIFOAHCMNPI.GPPADECFEFH("LuaScripts") + ".zip";
				base.LPGHBBNLIFA();
			}
		}

		private class AHCLLHDLKCP : POAFFPFHNAI
		{
			private DPOLDACLAPD CONCEPMBGMO;

			private string CEAEAPAIMCF;

			public override void GCOIBHGFMOC()
			{
				base.GCOIBHGFMOC();
				CONCEPMBGMO?.GCOIBHGFMOC();
				CONCEPMBGMO = null;
			}

			public override void Update()
			{
				if (CONCEPMBGMO != null && (CONCEPMBGMO.EJDNGDNKGOK() || CONCEPMBGMO.BEHJPHMPDJJ()))
				{
					CONCEPMBGMO.GCOIBHGFMOC();
					CONCEPMBGMO = null;
					KHEJEKMFFJN();
				}
				base.Update();
			}

			public AHCLLHDLKCP()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 440349957;
				/*Error: End of method reached without returning.*/;
			}

			public override void Start()
			{
				if (CONCEPMBGMO != null)
				{
					CONCEPMBGMO.GCOIBHGFMOC();
				}
				if (MOKGDOCAHLF != null)
				{
					MOKGDOCAHLF.OFCHJEBIIKP();
					MOKGDOCAHLF = null;
				}
				CONCEPMBGMO = new DPOLDACLAPD();
				string hJLOLBKCMOJ = Path.Combine(AGDJNPINFAP, CEAEAPAIMCF);
				CONCEPMBGMO.LPGHBBNLIFA(hJLOLBKCMOJ, null);
				CONCEPMBGMO.Start();
			}

			public override void LPGHBBNLIFA()
			{
				MGFNCHBJGED = (CEAEAPAIMCF = CIFOAHCMNPI.GPPADECFEFH("LuaScripts")) + ".zip";
				base.LPGHBBNLIFA();
			}

			private void KHEJEKMFFJN()
			{
				MOKGDOCAHLF = FDAEKMLKGOD.CPHAJOBJLKL(ECHBENHAIOB, AGDJNPINFAP);
				MOKGDOCAHLF.Start();
			}

			protected override void JHPOLMNHGHJ()
			{
				base.JHPOLMNHGHJ();
				GMCLLBHDDGA();
			}
		}

		private global::HNKLHDJFJJL<EFEHBNBJBFI> JDMEEOAMAEI;

		private PLHNJNIJAAJ GCEGJBLBOAD;

		private int AOECEBCDOBF;

		private bool OHJOEIDLOIF;

		private void KMMBFOJMMIL(object BLBAOLKJKLI)
		{
			Singlet<PlatformLoginManager>.Instance.CloseApplication();
			Singlet<PlatformLoginManager>.Instance.Reboot();
		}

		private void DDIDLDLJGFC()
		{
			MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(115L), null, KMMBFOJMMIL, null, -100, showCancelButton: false);
		}

		public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
		{
			base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
			if (GCEGJBLBOAD == null)
			{
				return;
			}
			if (GCEGJBLBOAD.EJDNGDNKGOK())
			{
				string lHEJKNAMILE = ClientConfig.ResVersion.Code.ToString();
				ulong hAFKHOIKLHH = GCEGJBLBOAD.EKLEGKFHHJK();
				KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.ResourceDownload, 1, 3, lHEJKNAMILE, (long)hAFKHOIKLHH, 0L, 100);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
				HCMFNPJBGBA();
				return;
			}
			GCEGJBLBOAD.Update();
			if (!OHJOEIDLOIF && GCEGJBLBOAD.EKLEGKFHHJK() != 0)
			{
				OHJOEIDLOIF = true;
				string lHEJKNAMILE2 = ClientConfig.ResVersion.Code.ToString();
				ulong hAFKHOIKLHH2 = GCEGJBLBOAD.EKLEGKFHHJK();
				KFKAAODFDAO kFKAAODFDAO2 = new KFKAAODFDAO(PHLOHBPOEOA.ResourceDownload, 1, 1, lHEJKNAMILE2, (long)hAFKHOIKLHH2, 0L);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO2);
			}
			if (OHJOEIDLOIF)
			{
				float num = GCEGJBLBOAD.ALOPDJDECOA();
				if (num > (float)AOECEBCDOBF)
				{
					string lHEJKNAMILE3 = ClientConfig.ResVersion.Code.ToString();
					ulong hAFKHOIKLHH3 = GCEGJBLBOAD.EKLEGKFHHJK();
					KFKAAODFDAO kFKAAODFDAO3 = new KFKAAODFDAO(PHLOHBPOEOA.ResourceDownload, 1, 2, lHEJKNAMILE3, (long)hAFKHOIKLHH3, 0L, Mathf.CeilToInt(num));
					Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO3);
					AOECEBCDOBF += 10;
				}
			}
		}

		public override void FAGHHFMMNLH(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP)
		{
			base.FAGHHFMMNLH(FFFGAJGEOLP);
			JDMEEOAMAEI = FFFGAJGEOLP;
		}

		private void HCMFNPJBGBA()
		{
			ResUtils.MMJKOOIKFBA(ResUtils.HMHJCNKKCLJ.Code, DCNCKLOKFJM: true);
			string value = ResUtils.IAMMFOCFIFE();
			GameSettingConfig.SetString("CodeResVersion", value);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.OverSeaUpdateCode, null, null);
			if (GCEGJBLBOAD.LCDONIPIMKF())
			{
				JDMEEOAMAEI.GIHKAGKCKEL.LCDONIPIMKF = true;
			}
			GOGMBJLMJPH();
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			ResUtils.HEMKCAPNJHH();
			PHACKOLBJDA();
		}

		private void CLECCIPKAPP()
		{
			if (GCEGJBLBOAD == null)
			{
				GCEGJBLBOAD = new PLHNJNIJAAJ(this);
			}
			GCEGJBLBOAD.Start();
		}

		private void GOGMBJLMJPH()
		{
			OBOONDNMPED<MDONALLLDBB>(JDMEEOAMAEI);
		}

		private void PHACKOLBJDA()
		{
			if (!ResUtils.BIJMABGGMLO())
			{
				GOGMBJLMJPH();
				return;
			}
			ResUtils.MMJKOOIKFBA(ResUtils.HMHJCNKKCLJ.Code, DCNCKLOKFJM: false);
			CLECCIPKAPP();
		}

		private string IAMMFOCFIFE()
		{
			int major = ClientConfig.ClientVersion.Major;
			int minor = ClientConfig.ClientVersion.Minor;
			int client = ClientConfig.ClientVersion.Client;
			int code = ClientConfig.ResVersion.Code;
			return $"{major}.{minor}.{client}.{code}";
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, global::LKIEDBJHDOG<EFEHBNBJBFI> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			if (GCEGJBLBOAD != null)
			{
				GCEGJBLBOAD.GCOIBHGFMOC();
				GCEGJBLBOAD = null;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(35019u, "");
			AOECEBCDOBF = 0;
			OHJOEIDLOIF = false;
		}
	}

	public interface ANDNEEEHJGC
	{
		float ALOPDJDECOA();

		ulong EKLEGKFHHJK();

		void Start();

		HAIBEIBFFHP LKKNMJPKDPF();

		bool EJDNGDNKGOK();

		float KPHLGPELAPL();
	}

	public enum HAIBEIBFFHP
	{
		None,
		Down,
		Unzip,
		Finish
	}

	private class PIMMFDLJJOB : global::LKIEDBJHDOG<EFEHBNBJBFI>
	{
		private class NOBFKDHHKBA : EJIJNGACGFK
		{
			public NOBFKDHHKBA()
			{
				MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
				mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("AssetBundleVersion"));
				PAONPEBKCLO = Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d");
			}

			protected override bool HKCFPMJIDCH(OBOJLHAINBO ABPEFOGDPBE)
			{
				if (File.Exists(ABPEFOGDPBE.ILGALCAHIDL) && ALHHMHBGPNG.CJDLCFCCHMN(ABPEFOGDPBE.BPOBEPCMNIC))
				{
					ALHHMHBGPNG.HMDHHDCNIGE(ABPEFOGDPBE.BPOBEPCMNIC, FDABHAKCBBL);
					return Encoding.ASCII.GetString(FDABHAKCBBL) == ABPEFOGDPBE.DHJJFJMHEAJ;
				}
				return base.HKCFPMJIDCH(ABPEFOGDPBE);
			}

			protected override bool DJECHKACFII(string OICLNGFHCKK)
			{
				if (!base.DJECHKACFII(OICLNGFHCKK))
				{
					return false;
				}
				if (ResUtils.LPFGDLLICLH != ResUtils.EKOAHJMFEOO.USE_LeBian && !BetterStreamingAssets.FileExists(string.Format(OICLNGFHCKK, FFHMEDHDOCG.MKPLGHLIBOA.TrimEnd('/'))))
				{
					return false;
				}
				return true;
			}
		}

		private class EJIJNGACGFK : OLLBPPGBNME, EAKMMDLGCNE
		{
			protected struct JGDFMMFPEEO
			{
				public long CPBCCELOMJJ;

				public long JNMBCMFDCOD;

				public float KIHBECLLEMO
				{
					get
					{
						if (JNMBCMFDCOD != 0L)
						{
							return (float)CPBCCELOMJJ * 1f / (float)JNMBCMFDCOD;
						}
						return 1f;
					}
				}
			}

			[CompilerGenerated]
			private NGAAJDHGPCK GANKLIEGDCM__BackingField;

			protected JGDFMMFPEEO[] NJNNPBGEKMM = new JGDFMMFPEEO[2];

			private List<OEMCABCGLPG> FCKPPMBLJME = new List<OEMCABCGLPG>();

			private EventHandler<List<OEMCABCGLPG>> FFOHOCHAMCL;

			protected Dictionary<string, OBOJLHAINBO> PFKMEOOAHCM = new Dictionary<string, OBOJLHAINBO>();

			private Dictionary<int, MPMPHOOPMFP> ADCBAGAGDPJ = new Dictionary<int, MPMPHOOPMFP>();

			private bool DDODHJMPFKB;

			private Dictionary<int, OBOJLHAINBO> CFEKKFKCCMA = new Dictionary<int, OBOJLHAINBO>();

			private bool JKHCHNPJIIM;

			private Queue<OBOJLHAINBO> CDAMOFNMLGG = new Queue<OBOJLHAINBO>();

			private Dictionary<string, int> LDMNBGDONHI = new Dictionary<string, int>();

			private int NIKNJAILNAC = 2;

			protected readonly byte[] FDABHAKCBBL = new byte[32];

			private readonly CFOOAFGGPCA JKENNFEHHCF = new CFOOAFGGPCA();

			private readonly List<MPMPHOOPMFP> ELOOIIFAJJL = new List<MPMPHOOPMFP>();

			private readonly JAJJEJOAEBJ MGGBBAOGCJC = new JAJJEJOAEBJ();

			private readonly List<MPMPHOOPMFP> AMLBFFBGEHJ = new List<MPMPHOOPMFP>();

			protected JBMGDGGGIDD ALHHMHBGPNG;

			protected string PAONPEBKCLO;

			protected string HKJABDNMBNG;

			protected JBMGDGGGIDD NBAPBMEJFKP;

			protected bool LCDCJGGPKIN;

			public NGAAJDHGPCK DAICJNFOHJJ
			{
				[CompilerGenerated]
				get
				{
					return GANKLIEGDCM__BackingField;
				}
				[CompilerGenerated]
				private set
				{
					GANKLIEGDCM__BackingField = value;
				}
			}

			public event EventHandler<List<OEMCABCGLPG>> ELHOJEHFJHP
			{
				add
				{
					FFOHOCHAMCL = (EventHandler<List<OEMCABCGLPG>>)Delegate.Combine(FFOHOCHAMCL, value);
				}
				remove
				{
					FFOHOCHAMCL = (EventHandler<List<OEMCABCGLPG>>)Delegate.Remove(FFOHOCHAMCL, value);
				}
			}

			public virtual void OFCHJEBIIKP()
			{
				foreach (KeyValuePair<int, OBOJLHAINBO> item in CFEKKFKCCMA)
				{
					Singleton<ILGCDGNEIGJ>.Instance.DAFGLBMLMBJ(item.Key);
				}
				foreach (KeyValuePair<int, MPMPHOOPMFP> item2 in ADCBAGAGDPJ)
				{
					Singleton<ILGCDGNEIGJ>.Instance.DAFGLBMLMBJ(item2.Key);
				}
				for (int i = 0; i < NJNNPBGEKMM.Length; i++)
				{
					JGDFMMFPEEO jGDFMMFPEEO = NJNNPBGEKMM[1];
					jGDFMMFPEEO.JNMBCMFDCOD = 0L;
					jGDFMMFPEEO.CPBCCELOMJJ = 0L;
					NJNNPBGEKMM[i] = jGDFMMFPEEO;
				}
				PFKMEOOAHCM.Clear();
				ADCBAGAGDPJ.Clear();
				CFEKKFKCCMA.Clear();
				JKENNFEHHCF.NIJCKENBIHJ();
				ELOOIIFAJJL.Clear();
				MGGBBAOGCJC.NIJCKENBIHJ();
				AMLBFFBGEHJ.Clear();
				CDAMOFNMLGG.Clear();
				LDMNBGDONHI.Clear();
				DAICJNFOHJJ = NGAAJDHGPCK.None;
				LCDCJGGPKIN = false;
				Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI -= EFKKJILNHHJ;
				Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH -= LOPJPBNANGG;
				Singleton<ILGCDGNEIGJ>.Instance.HACEEOIOGIE -= EEBILBAFPJM;
				Singleton<ILGCDGNEIGJ>.Instance.JLJIONOJOGA -= PIMOHFGMGNE;
				FileSystemComponent fileSystemComponent = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
				if (ALHHMHBGPNG != null)
				{
					fileSystemComponent.EHELIGCLBBL(ALHHMHBGPNG, JPBKGJINIHD: false);
				}
				if (NBAPBMEJFKP != null)
				{
					fileSystemComponent.EHELIGCLBBL(NBAPBMEJFKP, JPBKGJINIHD: false);
				}
			}

			protected virtual void KFOKHMLKPKJ(MPMPHOOPMFP ABPEFOGDPBE)
			{
			}

			protected virtual void MOLKFCENMBA(OBOJLHAINBO ABPEFOGDPBE)
			{
			}

			private void KKPHIGDIFCP(OBOJLHAINBO ABPEFOGDPBE)
			{
				if (HKCFPMJIDCH(ABPEFOGDPBE))
				{
					MOLKFCENMBA(ABPEFOGDPBE);
				}
				else if (CFEKKFKCCMA.Count < NIKNJAILNAC)
				{
					int key = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(ABPEFOGDPBE.GOKPNPOEGEA, ABPEFOGDPBE.AEBLALNFAHP);
					CFEKKFKCCMA.Add(key, ABPEFOGDPBE);
					DDODHJMPFKB = true;
				}
				else
				{
					CDAMOFNMLGG.Enqueue(ABPEFOGDPBE);
				}
			}

			protected virtual bool FKKCGPIGDOF()
			{
				return true;
			}

			private void EEBILBAFPJM(object KLEKEKBHFIK, CDJHLGGEBIP FJOHFBDLKDH)
			{
				if (CFEKKFKCCMA.TryGetValue(FJOHFBDLKDH.ADKKCCMNPCJ, out var value))
				{
					CFEKKFKCCMA.Remove(FJOHFBDLKDH.ADKKCCMNPCJ);
					DDODHJMPFKB = true;
					ADCBAGAGDPJ.Add(FJOHFBDLKDH.ADKKCCMNPCJ, new MPMPHOOPMFP(FJOHFBDLKDH.ADKKCCMNPCJ, value));
				}
			}

			private void BEPBIBFBOHC()
			{
				if (!JKHCHNPJIIM && !LCDCJGGPKIN && CDAMOFNMLGG.Count > 0)
				{
					OBOJLHAINBO value = CDAMOFNMLGG.Dequeue();
					int key = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(value.GOKPNPOEGEA, value.AEBLALNFAHP);
					CFEKKFKCCMA.Add(key, value);
					DDODHJMPFKB = true;
				}
			}

			private void JBIDCKANNNH(long MICLJJNHJEA)
			{
				NJNNPBGEKMM[0].JNMBCMFDCOD = MICLJJNHJEA;
			}

			private void MNBLKGPLHKI()
			{
				ELOOIIFAJJL.Clear();
				JKENNFEHHCF.KOBMOFCIPGB(ELOOIIFAJJL);
				foreach (MPMPHOOPMFP item in ELOOIIFAJJL)
				{
					OBOJLHAINBO cLHLDHJBMIK = item.CLHLDHJBMIK;
					if (cLHLDHJBMIK.EGENFPPNOPC)
					{
						MGGBBAOGCJC.HELKFDBANBP(item);
						continue;
					}
					ALHHMHBGPNG.BCIONBEEPJC(item.CLHLDHJBMIK.BPOBEPCMNIC, Encoding.ASCII.GetBytes(item.DHJJFJMHEAJ));
					KKPHIGDIFCP(item.CLHLDHJBMIK);
				}
				AMLBFFBGEHJ.Clear();
				MGGBBAOGCJC.KOBMOFCIPGB(AMLBFFBGEHJ);
				foreach (MPMPHOOPMFP item2 in AMLBFFBGEHJ)
				{
					OBOJLHAINBO cLHLDHJBMIK2 = item2.CLHLDHJBMIK;
					if (item2.DHJJFJMHEAJ == "PatchFailed")
					{
						NJNNPBGEKMM[0].JNMBCMFDCOD += cLHLDHJBMIK2.LAFMMFKCGPP - cLHLDHJBMIK2.NEIDNKFENOL.EPFEHJOOPNG;
						cLHLDHJBMIK2.NEIDNKFENOL = default;
					}
					else
					{
						ALHHMHBGPNG.BCIONBEEPJC(item2.CLHLDHJBMIK.BPOBEPCMNIC, Encoding.ASCII.GetBytes(item2.DHJJFJMHEAJ));
					}
					KKPHIGDIFCP(cLHLDHJBMIK2);
				}
			}

			private void EFKKJILNHHJ(object KLEKEKBHFIK, KKLHGHOHIFL FJOHFBDLKDH)
			{
				if (ADCBAGAGDPJ.TryGetValue(FJOHFBDLKDH.ADKKCCMNPCJ, out var value))
				{
					JKENNFEHHCF.ADGGLKKKMBD(value);
					ADCBAGAGDPJ.Remove(FJOHFBDLKDH.ADKKCCMNPCJ);
					BEPBIBFBOHC();
					KFOKHMLKPKJ(value);
				}
			}

			public virtual void EKELMLFAEFL()
			{
				LCDCJGGPKIN = false;
				FDPDAKJBCLF();
			}

			public virtual void FANBMNGPLKC()
			{
				LCDCJGGPKIN = true;
				foreach (KeyValuePair<int, OBOJLHAINBO> item in CFEKKFKCCMA)
				{
					Singleton<ILGCDGNEIGJ>.Instance.DAFGLBMLMBJ(item.Key);
					CDAMOFNMLGG.Enqueue(item.Value);
				}
				CFEKKFKCCMA.Clear();
				foreach (KeyValuePair<int, MPMPHOOPMFP> item2 in ADCBAGAGDPJ)
				{
					Singleton<ILGCDGNEIGJ>.Instance.DAFGLBMLMBJ(item2.Key);
					CDAMOFNMLGG.Enqueue(item2.Value.CLHLDHJBMIK);
				}
				ADCBAGAGDPJ.Clear();
				foreach (OEMCABCGLPG item3 in FCKPPMBLJME)
				{
					CDAMOFNMLGG.Enqueue(item3.CLHLDHJBMIK);
				}
				FCKPPMBLJME.Clear();
				LDMNBGDONHI.Clear();
				GJECFHGLPND();
			}

			private bool KKKJOGCGHNH(string EEGDMEMKDAB, string OICLNGFHCKK)
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCD*/;
			}

			protected virtual bool HJCMOIDECJJ()
			{
				if (ADCBAGAGDPJ.Count == 0 && CFEKKFKCCMA.Count == 0 && CDAMOFNMLGG.Count == 0 && !JKHCHNPJIIM && FCKPPMBLJME.Count == 0 && JKENNFEHHCF.ACICCCDGLIF() && MGGBBAOGCJC.ACICCCDGLIF())
				{
					return true;
				}
				return false;
			}

			protected virtual bool DJECHKACFII(string OICLNGFHCKK)
			{
				if (NBAPBMEJFKP == null)
				{
					return false;
				}
				if (!NBAPBMEJFKP.CJDLCFCCHMN(OICLNGFHCKK))
				{
					return false;
				}
				return true;
			}

			protected virtual bool HKCFPMJIDCH(OBOJLHAINBO ABPEFOGDPBE)
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}

			protected virtual void GJECFHGLPND()
			{
				MNBLKGPLHKI();
				FIALMPJOFDD(out var GGEIBGMBOEP, out var OBDNEAGGGKE, out var APHDLEHJKAN);
				EFEIILFDGON(GGEIBGMBOEP + APHDLEHJKAN - OBDNEAGGGKE);
			}

			protected void DLFPGCDMLNA(ref JBMGDGGGIDD KLNHMEDOAFO, string LJOKKHADJFE)
			{
				try
				{
					KLNHMEDOAFO = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>()?.CHNGNFIBBGG(LJOKKHADJFE, EGBIDPMOOIH.ReadWrite);
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogError(" LoadFileSystem Exception : FilePath: " + LJOKKHADJFE + ",  ErrorMessage: " + ex.Message);
					File.Delete(LJOKKHADJFE);
				}
			}

			private void IHOCPNJPALG(OBOJLHAINBO EAEPGOEEHOH)
			{
				int key = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(EAEPGOEEHOH.GOKPNPOEGEA, EAEPGOEEHOH.AEBLALNFAHP);
				CFEKKFKCCMA.Add(key, EAEPGOEEHOH);
				DDODHJMPFKB = true;
			}

			protected virtual void FDPDAKJBCLF()
			{
				LDMNBGDONHI.Clear();
				int num = ((CDAMOFNMLGG.Count > NIKNJAILNAC) ? NIKNJAILNAC : CDAMOFNMLGG.Count);
				for (int i = 0; i < num; i++)
				{
					OBOJLHAINBO value = CDAMOFNMLGG.Dequeue();
					int key = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(value.GOKPNPOEGEA, value.AEBLALNFAHP);
					CFEKKFKCCMA.Add(key, value);
					DDODHJMPFKB = true;
				}
			}

			private void KEEAIACMKIJ(ref JBMGDGGGIDD KLNHMEDOAFO)
			{
				if (KLNHMEDOAFO != null && KLNHMEDOAFO.KAPLLDIHGPL <= 10240)
				{
					FileSystemComponent fileSystemComponent = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
					string text = KLNHMEDOAFO.LFHINKPFKOH;
					LOLGDHBNENP[] array = KLNHMEDOAFO.DOEAJJMPADO();
					string text2 = text + ".bin";
					JBMGDGGGIDD jBMGDGGGIDD = fileSystemComponent.PGGGLEJCDLD(text2, EGBIDPMOOIH.ReadWrite, 30720, 30720);
					LOLGDHBNENP[] array2 = array;
					for (int i = 0; i < array2.Length; i++)
					{
						LOLGDHBNENP lOLGDHBNENP = array2[i];
						byte[] eJAPKFKLGAL = KLNHMEDOAFO.HMDHHDCNIGE(lOLGDHBNENP.MOLMKCBPIAH);
						jBMGDGGGIDD.BCIONBEEPJC(lOLGDHBNENP.MOLMKCBPIAH, eJAPKFKLGAL);
					}
					fileSystemComponent.EHELIGCLBBL(KLNHMEDOAFO, JPBKGJINIHD: true);
					fileSystemComponent.EHELIGCLBBL(jBMGDGGGIDD, JPBKGJINIHD: false);
					File.Move(text2, text);
					DLFPGCDMLNA(ref KLNHMEDOAFO, text);
				}
			}

			private void LOPJPBNANGG(object KLEKEKBHFIK, ADFCBOHJHDB FJOHFBDLKDH)
			{
				if (!ADCBAGAGDPJ.TryGetValue(FJOHFBDLKDH.ADKKCCMNPCJ, out var value))
				{
					return;
				}
				ADCBAGAGDPJ.Remove(FJOHFBDLKDH.ADKKCCMNPCJ);
				NJNNPBGEKMM[0].CPBCCELOMJJ -= value.EPFEINIJADM;
				DDODHJMPFKB = true;
				if (LDMNBGDONHI.TryGetValue(value.CLHLDHJBMIK.BPOBEPCMNIC, out var value2))
				{
					value2++;
					if (value2 <= 3 || (FJOHFBDLKDH.HLJNMHALGDL.Contains("Timeout") && value2 < 10))
					{
						IHOCPNJPALG(value.CLHLDHJBMIK);
						LDMNBGDONHI.set_Item(value.CLHLDHJBMIK.BPOBEPCMNIC, value2);
					}
					else
					{
						FCKPPMBLJME.Add(new OEMCABCGLPG(value.CLHLDHJBMIK, FJOHFBDLKDH.HLJNMHALGDL));
						LDMNBGDONHI.set_Item(value.CLHLDHJBMIK.BPOBEPCMNIC, 0);
					}
				}
				else
				{
					LDMNBGDONHI.Add(value.CLHLDHJBMIK.BPOBEPCMNIC, 1);
					IHOCPNJPALG(value.CLHLDHJBMIK);
				}
			}

			public float ALOPDJDECOA(AMLCLADHJAF DKHJAOMOBJK)
			{
				return NJNNPBGEKMM[(int)DKHJAOMOBJK].KIHBECLLEMO;
			}

			protected void FPKABGAFJEP(string MOHMGMGAFEL, string CEFAHODDIEC)
			{
				JBMGDGGGIDD KLNHMEDOAFO = null;
				DLFPGCDMLNA(ref KLNHMEDOAFO, MOHMGMGAFEL);
				if (KLNHMEDOAFO == null)
				{
					return;
				}
				JBMGDGGGIDD KLNHMEDOAFO2 = null;
				DLFPGCDMLNA(ref KLNHMEDOAFO2, CEFAHODDIEC);
				if (KLNHMEDOAFO2 == null)
				{
					return;
				}
				try
				{
					LOLGDHBNENP[] array = KLNHMEDOAFO.DOEAJJMPADO();
					for (int i = 0; i < array.Length; i++)
					{
						LOLGDHBNENP lOLGDHBNENP = array[i];
						byte[] eJAPKFKLGAL = KLNHMEDOAFO.HMDHHDCNIGE(lOLGDHBNENP.MOLMKCBPIAH);
						KLNHMEDOAFO2.BCIONBEEPJC(lOLGDHBNENP.MOLMKCBPIAH, eJAPKFKLGAL);
					}
					FileSystemComponent fileSystemComponent = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
					fileSystemComponent.EHELIGCLBBL(KLNHMEDOAFO, JPBKGJINIHD: false);
					fileSystemComponent.EHELIGCLBBL(KLNHMEDOAFO2, JPBKGJINIHD: false);
				}
				catch (Exception)
				{
				}
			}

			private void FIALMPJOFDD(out long GGEIBGMBOEP, out long OBDNEAGGGKE, out long APHDLEHJKAN)
			{
				GGEIBGMBOEP = 0L;
				OBDNEAGGGKE = 0L;
				APHDLEHJKAN = 0L;
				if (DDODHJMPFKB)
				{
					foreach (KeyValuePair<int, OBOJLHAINBO> item in CFEKKFKCCMA)
					{
						GGEIBGMBOEP += item.Value.EPFEHJOOPNG;
					}
					foreach (OEMCABCGLPG item2 in FCKPPMBLJME)
					{
						GGEIBGMBOEP += item2.CLHLDHJBMIK.EPFEHJOOPNG;
					}
					foreach (OBOJLHAINBO item3 in CDAMOFNMLGG)
					{
						GGEIBGMBOEP += item3.EPFEHJOOPNG;
					}
				}
				foreach (KeyValuePair<int, MPMPHOOPMFP> item4 in ADCBAGAGDPJ)
				{
					APHDLEHJKAN += item4.Value.CLHLDHJBMIK.EPFEHJOOPNG;
					OBDNEAGGGKE += item4.Value.EPFEINIJADM;
				}
			}

			public void CBPMINHCBFE(Queue<OBOJLHAINBO> MKEECPDDJHD)
			{
				CDAMOFNMLGG = MKEECPDDJHD;
				long num = 0L;
				foreach (OBOJLHAINBO item in CDAMOFNMLGG)
				{
					num += item.EPFEHJOOPNG;
				}
				JBIDCKANNNH(num);
			}

			public void Update()
			{
				if (!JKHCHNPJIIM && FCKPPMBLJME.Count > 0)
				{
					JKHCHNPJIIM = true;
					FFOHOCHAMCL(this, FCKPPMBLJME);
					return;
				}
				switch (DAICJNFOHJJ)
				{
				case NGAAJDHGPCK.DownloadFile:
					FDPDAKJBCLF();
					DAICJNFOHJJ = NGAAJDHGPCK.WaitingDownloading;
					break;
				case NGAAJDHGPCK.WaitingDownloading:
					if (HJCMOIDECJJ())
					{
						DAICJNFOHJJ = NGAAJDHGPCK.DownloadingFinish;
					}
					else
					{
						GJECFHGLPND();
					}
					break;
				case NGAAJDHGPCK.DownloadingFinish:
					if (FKKCGPIGDOF())
					{
						DAICJNFOHJJ = NGAAJDHGPCK.Finish;
					}
					break;
				}
			}

			public virtual void AFLJODDLOMB(string CLGOIOEBBPA)
			{
				HKJABDNMBNG = CLGOIOEBBPA;
				string text = Path.Combine(HKJABDNMBNG, PAONPEBKCLO);
				string path = $"builtin_{ClientConfig.ClientVersion.Client}_{ResUtils.CEILOCIKAFC}_{PAONPEBKCLO}";
				string text2 = Path.Combine(HKJABDNMBNG, path);
				string path2 = Path.Combine(FFHMEDHDOCG.MKPLGHLIBOA, PAONPEBKCLO);
				if (!BetterStreamingAssets.FileExists(path2) || File.Exists(text2))
				{
					return;
				}
				using (FileStream destination = File.Create(text2))
				{
					using Stream stream = BetterStreamingAssets.OpenRead(path2);
					stream.CopyTo(destination);
				}
				if (!File.Exists(text))
				{
					LoggerHelper.Info(" FileCopy localCacheVersionDBPath  " + text2 + "  " + text);
					File.Copy(text2, text, overwrite: true);
				}
			}

			public virtual void Start()
			{
				DAICJNFOHJJ = NGAAJDHGPCK.DownloadFile;
				Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI += EFKKJILNHHJ;
				Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH += LOPJPBNANGG;
				Singleton<ILGCDGNEIGJ>.Instance.HACEEOIOGIE += EEBILBAFPJM;
				Singleton<ILGCDGNEIGJ>.Instance.JLJIONOJOGA += PIMOHFGMGNE;
			}

			private void PIMOHFGMGNE(object KLEKEKBHFIK, OKFFFBBGEJI FJOHFBDLKDH)
			{
				if (ADCBAGAGDPJ.TryGetValue(FJOHFBDLKDH.ADKKCCMNPCJ, out var value))
				{
					MPMPHOOPMFP value2 = value;
					value2.EPFEINIJADM = FJOHFBDLKDH.IKEMJHFGGOA;
					ADCBAGAGDPJ.set_Item(FJOHFBDLKDH.ADKKCCMNPCJ, value2);
				}
			}

			public void BKLJLGLOGDL()
			{
				foreach (OEMCABCGLPG item in FCKPPMBLJME)
				{
					KKPHIGDIFCP(item.CLHLDHJBMIK);
				}
				FCKPPMBLJME.Clear();
				JKHCHNPJIIM = false;
			}

			public long HDNNGHEFKGP(AMLCLADHJAF DKHJAOMOBJK)
			{
				return NJNNPBGEKMM[(int)DKHJAOMOBJK].JNMBCMFDCOD;
			}

			public long LJKJOPPPOIP(AMLCLADHJAF DKHJAOMOBJK)
			{
				return NJNNPBGEKMM[(int)DKHJAOMOBJK].CPBCCELOMJJ;
			}

			public virtual void LPGHBBNLIFA(string CLGOIOEBBPA)
			{
				HKJABDNMBNG = CLGOIOEBBPA;
				string text = Path.Combine(HKJABDNMBNG, PAONPEBKCLO);
				string path = $"builtin_{ClientConfig.ClientVersion.Client}_{ResUtils.CEILOCIKAFC}_{PAONPEBKCLO}";
				string text2 = Path.Combine(HKJABDNMBNG, path);
				if (File.Exists(text2))
				{
					DLFPGCDMLNA(ref NBAPBMEJFKP, text2);
				}
				if (File.Exists(text))
				{
					DLFPGCDMLNA(ref ALHHMHBGPNG, text);
					KEEAIACMKIJ(ref ALHHMHBGPNG);
				}
				if (!File.Exists(text))
				{
					FileSystemComponent fileSystemComponent = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
					ALHHMHBGPNG = fileSystemComponent.PGGGLEJCDLD(text, EGBIDPMOOIH.ReadWrite, 30720, 30720);
				}
			}

			private void EFEIILFDGON(long PPLJEMEMHJC)
			{
				JGDFMMFPEEO jGDFMMFPEEO = NJNNPBGEKMM[0];
				jGDFMMFPEEO.CPBCCELOMJJ = jGDFMMFPEEO.JNMBCMFDCOD - PPLJEMEMHJC;
				NJNNPBGEKMM[0] = jGDFMMFPEEO;
			}

			public virtual void PGLAIPHJMIG()
			{
				FileSystemComponent fileSystemComponent = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
				if (ALHHMHBGPNG != null)
				{
					lock (fileSystemComponent)
					{
						fileSystemComponent.EHELIGCLBBL(ALHHMHBGPNG, JPBKGJINIHD: false);
						ALHHMHBGPNG = null;
					}
				}
				if (NBAPBMEJFKP != null)
				{
					lock (fileSystemComponent)
					{
						fileSystemComponent.EHELIGCLBBL(NBAPBMEJFKP, JPBKGJINIHD: false);
						NBAPBMEJFKP = null;
					}
				}
			}
		}

		public class LOFNEEHMBME
		{
			private volatile bool NJGKICPJIHN;

			private string PIALFFKKAFD;

			private string MDKGHIFNNOA;

			private CancellationTokenSource DHMIKGOMCNN;

			private string OKEKBCHPKAL;

			private string INDIIKJDNKN;

			private MD5CryptoServiceProvider FOGHBFAFAPJ;

			private JBMGDGGGIDD HCADPOLOELB;

			private JBMGDGGGIDD PJLBAMCBJIH;

			private JBMGDGGGIDD PLANLLKOECN;

			private AOPBDEFLPPC MILLLINGGND = new AOPBDEFLPPC();

			private float KFBGMJDEGOO;

			private float AIKHNPLAHPM;

			private float PMHBANBLHDG;

			private bool HCNMLFGJJIC(OBOJLHAINBO ABPEFOGDPBE)
			{
				if (ABPEFOGDPBE.BPOBEPCMNIC.EndsWith(".gf", StringComparison.Ordinal))
				{
					return true;
				}
				return false;
			}

			protected void DLFPGCDMLNA(ref JBMGDGGGIDD KLNHMEDOAFO, string LJOKKHADJFE)
			{
				try
				{
					if (File.Exists(LJOKKHADJFE))
					{
						KLNHMEDOAFO = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>()?.CHNGNFIBBGG(LJOKKHADJFE, EGBIDPMOOIH.ReadWrite);
					}
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogError(" LoadFileSystem Exception : FilePath: " + LJOKKHADJFE + ",  ErrorMessage: " + ex.Message);
				}
			}

			private void OPKKFLKHFNJ(object BPHHALPPCME)
			{
				CancellationToken fLJLLILPOHI = (CancellationToken)BPHHALPPCME;
				try
				{
					Dictionary<string, OBOJLHAINBO> dictionary = PCJKLGJHLLK(fLJLLILPOHI);
					DKHLKBOCNKA(fLJLLILPOHI, dictionary);
					KFBGMJDEGOO = 0.4f;
					DEGJLBNOEEO(fLJLLILPOHI, dictionary);
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogError("CombinePreDownloadResTask InnerStart Exception: " + ex.Message + " ");
				}
				GMCLLBHDDGA();
			}

			public bool EJDNGDNKGOK()
			{
				return NJGKICPJIHN;
			}

			private void BBACOIJODHK(ref JBMGDGGGIDD KLNHMEDOAFO)
			{
				try
				{
					if (KLNHMEDOAFO != null)
					{
						EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>().EHELIGCLBBL(KLNHMEDOAFO, JPBKGJINIHD: false);
						KLNHMEDOAFO = null;
					}
				}
				catch (Exception ex)
				{
					LoggerHelper.Error(" TryReleaseFileSystem Exception : ErrorMessage: " + ex.Message);
				}
			}

			public void GCOIBHGFMOC()
			{
				DHMIKGOMCNN?.Cancel();
				DHMIKGOMCNN = null;
				BBACOIJODHK(ref HCADPOLOELB);
				BBACOIJODHK(ref PJLBAMCBJIH);
				BBACOIJODHK(ref PLANLLKOECN);
				if (MILLLINGGND != null)
				{
					MILLLINGGND.NIJCKENBIHJ();
				}
			}

			private void DKHLKBOCNKA(CancellationToken FLJLLILPOHI, Dictionary<string, OBOJLHAINBO> ELIFALKCLDC)
			{
				List<string> list = new List<string>();
				string[] fileSystemEntries = Directory.GetFileSystemEntries(PIALFFKKAFD, "*", SearchOption.AllDirectories);
				foreach (string text in fileSystemEntries)
				{
					if (FLJLLILPOHI.IsCancellationRequested)
					{
						return;
					}
					if (text.EndsWith("_diff", StringComparison.Ordinal))
					{
						list.Add(text);
					}
				}
				if (list.Count == 0)
				{
					return;
				}
				KFBGMJDEGOO = 0f;
				int num = 0;
				foreach (string item in list)
				{
					if (FLJLLILPOHI.IsCancellationRequested)
					{
						break;
					}
					try
					{
						string fileName = Path.GetFileName(item);
						string path = fileName.Replace("_diff", "");
						int num2 = -1;
						string text2 = Path.Combine(PIALFFKKAFD, path);
						string text3 = Path.Combine(MDKGHIFNNOA, path);
						string text4 = Path.Combine(PIALFFKKAFD, fileName);
						if (File.Exists(text2))
						{
							File.Delete(text2);
						}
						num2 = HDiffPatchUtils.hpatchz(text3, text4, text2, 65536);
						LoggerHelper.Info($"CombineHDiffFiles resultCode {num2}  oldFilePath {text3} diffFilePath {text4} tempPath {text2}");
						if (File.Exists(text4))
						{
							File.Delete(text4);
						}
						num++;
						KFBGMJDEGOO = (float)num * 0.4f / (float)list.Count;
					}
					catch (Exception ex)
					{
						LoggerHelper.Error("CombinePreDownloadResTask CombineHDiffFiles Error:  FileName " + item + " ErrorMsg " + ex.Message);
					}
				}
			}

			private void DEGJLBNOEEO(CancellationToken FLJLLILPOHI, Dictionary<string, OBOJLHAINBO> LCJJANGCNBF)
			{
				string pIALFFKKAFD = PIALFFKKAFD;
				string[] fileSystemEntries = Directory.GetFileSystemEntries(pIALFFKKAFD, "*", SearchOption.AllDirectories);
				if (fileSystemEntries.Length == 0)
				{
					return;
				}
				int num = 0;
				string[] array = fileSystemEntries;
				foreach (string text in array)
				{
					if (FLJLLILPOHI.IsCancellationRequested)
					{
						return;
					}
					try
					{
						if (!File.Exists(text))
						{
							goto IL_013f;
						}
						if (text.EndsWith(".d", StringComparison.Ordinal))
						{
							continue;
						}
						string fileName = Path.GetFileName(text);
						if (LCJJANGCNBF.TryGetValue("{0}/" + fileName, out var value) && FMGFMDKHAHC(value, text))
						{
							string text2 = text.Replace(pIALFFKKAFD, MDKGHIFNNOA);
							string directoryName = Path.GetDirectoryName(text2);
							if (!Directory.Exists(directoryName))
							{
								Directory.CreateDirectory(directoryName);
							}
							if (MNECFMHHKEC(value))
							{
								UnityEngine.Debug.Log("[CombineFile]  FileMove FileName:  " + value.BPOBEPCMNIC + "  ");
								KBEBLHEANKM.NPLHDJANGAI(value.GOKPNPOEGEA, text2);
								if (HCADPOLOELB != null)
								{
									HCADPOLOELB.BCIONBEEPJC(value.BPOBEPCMNIC, Encoding.ASCII.GetBytes(value.DHJJFJMHEAJ));
								}
							}
							else if (HCNMLFGJJIC(value) && File.Exists(value.GOKPNPOEGEA))
							{
								MILLLINGGND.ECPEIJDGKPE(value, MDKGHIFNNOA);
							}
						}
						goto IL_013f;
						IL_013f:
						num++;
						AIKHNPLAHPM = (float)num * 0.6f / (float)fileSystemEntries.Length;
					}
					catch (Exception ex)
					{
						UnityEngine.Debug.LogError("CombinePreDownloadResTask CombineFiles Error:  FileName " + text + " ErrorMsg " + ex.Message);
					}
				}
				List<OBOJLHAINBO> list = new List<OBOJLHAINBO>();
				while (!MILLLINGGND.ACICCCDGLIF())
				{
					list.Clear();
					MILLLINGGND.KOBMOFCIPGB(list);
					if (list.Count != 0)
					{
						foreach (OBOJLHAINBO item in list)
						{
							UnityEngine.Debug.Log("[CombineFile]  UnZipFiles FileName:  " + item.BPOBEPCMNIC + "   UnzipFile: " + item.ABABDMGCIJF + " ");
							PJLBAMCBJIH?.BCIONBEEPJC(item.BPOBEPCMNIC, Encoding.ASCII.GetBytes(item.DHJJFJMHEAJ));
							PLANLLKOECN?.BCIONBEEPJC(item.BPOBEPCMNIC, Encoding.ASCII.GetBytes(item.ABABDMGCIJF));
						}
					}
					if (MILLLINGGND.ALOPECPOKEJ() && MILLLINGGND.DEPFBGHANDD())
					{
						break;
					}
				}
			}

			public void LPGHBBNLIFA()
			{
				string path = FFHMEDHDOCG.AFCJHBHEIOE();
				MDKGHIFNNOA = Path.Combine(path, FFHMEDHDOCG.MKPLGHLIBOA).TrimEnd('/');
				PIALFFKKAFD = ResUtils.CJKFDPLKFIL();
				INDIIKJDNKN = Path.Combine(path, "Version_D1.txt");
				OKEKBCHPKAL = Path.Combine(path, "Version_D.txt");
				FOGHBFAFAPJ = new MD5CryptoServiceProvider();
				FOGHBFAFAPJ.ComputeHash(Encoding.UTF8.GetBytes("AssetBundleVersion"));
				string fileName = Path.GetFileName(Convert.ToBase64String(FOGHBFAFAPJ.Hash) + ".d");
				DLFPGCDMLNA(ref HCADPOLOELB, Path.Combine(MDKGHIFNNOA, fileName));
				FOGHBFAFAPJ.ComputeHash(Encoding.UTF8.GetBytes("CriWareResourceVersion"));
				string fileName2 = Path.GetFileName(Convert.ToBase64String(FOGHBFAFAPJ.Hash) + ".d");
				DLFPGCDMLNA(ref PJLBAMCBJIH, Path.Combine(MDKGHIFNNOA, fileName2));
				FOGHBFAFAPJ.ComputeHash(Encoding.UTF8.GetBytes("CriWareResourceUnzipVersion"));
				string fileName3 = Path.GetFileName(Convert.ToBase64String(FOGHBFAFAPJ.Hash) + ".d");
				DLFPGCDMLNA(ref PLANLLKOECN, Path.Combine(MDKGHIFNNOA, fileName3));
				MILLLINGGND.LPGHBBNLIFA(MDKGHIFNNOA);
			}

			private bool MNECFMHHKEC(OBOJLHAINBO ABPEFOGDPBE)
			{
				if (ABPEFOGDPBE.BPOBEPCMNIC.EndsWith(".bundle", StringComparison.Ordinal))
				{
					return true;
				}
				if (ABPEFOGDPBE.BPOBEPCMNIC.EndsWith(".json", StringComparison.Ordinal))
				{
					return true;
				}
				if (ABPEFOGDPBE.BPOBEPCMNIC.EndsWith(".bin", StringComparison.Ordinal))
				{
					return true;
				}
				if (ABPEFOGDPBE.BPOBEPCMNIC.EndsWith(".hash", StringComparison.Ordinal))
				{
					return true;
				}
				if (ABPEFOGDPBE.BPOBEPCMNIC.EndsWith(".cfg", StringComparison.Ordinal))
				{
					return true;
				}
				return false;
			}

			private Dictionary<string, OBOJLHAINBO> PCJKLGJHLLK(CancellationToken FLJLLILPOHI)
			{
				Dictionary<string, OBOJLHAINBO> dictionary = new Dictionary<string, OBOJLHAINBO>(2048);
				if (FLJLLILPOHI.IsCancellationRequested)
				{
					return null;
				}
				foreach (string item in File.ReadLines(OKEKBCHPKAL))
				{
					if (FLJLLILPOHI.IsCancellationRequested)
					{
						break;
					}
					string[] array = item.Split(FOLNGIKNDAM.MGNBHHBDMLM);
					string text = array[0];
					dictionary.Add(text, new OBOJLHAINBO
					{
						BPOBEPCMNIC = text,
						DHJJFJMHEAJ = array[1],
						ILGALCAHIDL = string.Format(text, PIALFFKKAFD)
					});
				}
				if (File.Exists(INDIIKJDNKN))
				{
					foreach (string item2 in File.ReadLines(INDIIKJDNKN))
					{
						if (FLJLLILPOHI.IsCancellationRequested)
						{
							break;
						}
						string[] array2 = item2.Split(FOLNGIKNDAM.MGNBHHBDMLM);
						if (array2.Length >= 3)
						{
							OBOJLHAINBO.COPIBFDNLLC nEIDNKFENOL = default;
							string path = (nEIDNKFENOL.BPOBEPCMNIC = array2[0]);
							nEIDNKFENOL.DHJJFJMHEAJ = array2[1];
							string fileName = Path.GetFileName(path);
							if (dictionary.TryGetValue(fileName, out var value))
							{
								value.NEIDNKFENOL = nEIDNKFENOL;
								dictionary.set_Item(fileName, value);
							}
						}
					}
				}
				return dictionary;
			}

			public void Start()
			{
				NJGKICPJIHN = false;
				PMHBANBLHDG = 0f;
				DHMIKGOMCNN = new CancellationTokenSource();
				ThreadPool.QueueUserWorkItem(OPKKFLKHFNJ, DHMIKGOMCNN.Token);
			}

			private bool FMGFMDKHAHC(OBOJLHAINBO FHOJDMCONPC, string EEGDMEMKDAB)
			{
				if (FOGHBFAFAPJ == null)
				{
					FOGHBFAFAPJ = new MD5CryptoServiceProvider();
				}
				using (FileStream inputStream = File.OpenRead(EEGDMEMKDAB))
				{
					string text = BitConverter.ToString(FOGHBFAFAPJ.ComputeHash(inputStream)).Replace("-", "");
					if (FHOJDMCONPC.DHJJFJMHEAJ == text)
					{
						return true;
					}
				}
				return false;
			}

			public float OIKKCBJGPPP()
			{
				if (NJGKICPJIHN)
				{
					return 1f;
				}
				PMHBANBLHDG = KFBGMJDEGOO + AIKHNPLAHPM;
				return PMHBANBLHDG;
			}

			private void GMCLLBHDDGA()
			{
				if (DHMIKGOMCNN == null || DHMIKGOMCNN.IsCancellationRequested)
				{
					return;
				}
				try
				{
					if (Directory.Exists(PIALFFKKAFD))
					{
						Directory.Delete(PIALFFKKAFD, recursive: true);
					}
				}
				catch (Exception ex)
				{
					LoggerHelper.Error("CombinePreDownloadResTask OnFinish Exception:  ErrorMsg " + ex.Message);
				}
				NJGKICPJIHN = true;
			}
		}

		private class AOPBDEFLPPC
		{
			private class IMLEOHKKKDG : MHENBDMLMAE
			{
				public string KMJFHKHIHJC;

				private readonly byte[] NOEFAMMNMFD = new byte[1024];

				private OBOJLHAINBO KIOHHMACDFC;

				private AOPBDEFLPPC MILLLINGGND;

				private string MAONLOJCJOJ = "";

				public void Clear()
				{
					KMJFHKHIHJC = null;
					KIOHHMACDFC = default;
					MILLLINGGND = null;
					MAONLOJCJOJ = null;
					Array.Clear(NOEFAMMNMFD, 0, NOEFAMMNMFD.Length);
				}

				public void DMGINPEHEGH(object DCNCKLOKFJM)
				{
					bool flag = false;
					string text = KIOHHMACDFC.GOKPNPOEGEA;
					string text2 = text;
					string text3 = MAONLOJCJOJ;
					if (KIOHHMACDFC.GOKPNPOEGEA.Length > 240)
					{
						flag = true;
					}
					if (!flag)
					{
						using ZipFile zipFile = new ZipFile(text);
						foreach (string entryFileName in zipFile.EntryFileNames)
						{
							if ((MAONLOJCJOJ + "/" + entryFileName).Length > 240)
							{
								flag = true;
								break;
							}
						}
					}
					if (flag)
					{
						string fileName = Path.GetFileName(text);
						text3 = Path.GetPathRoot(text) + "/gftemp";
						if (!Directory.Exists(text3))
						{
							Directory.CreateDirectory(text3);
						}
						text2 = Path.Combine(text3, fileName);
						new FileInfo("\\\\?\\" + text).CopyTo("\\\\?\\" + text2, overwrite: true);
					}
					KIOHHMACDFC.ABABDMGCIJF = string.Empty;
					try
					{
						using (ZipFile zipFile2 = new ZipFile(text2))
						{
							foreach (ZipEntry entry in zipFile2.Entries)
							{
								string text4 = entry.FileName;
								if (entry.FileName.Contains("08dfe7d89b6fe56375d6dfec87ffcc8a"))
								{
									text4 = text4 + ":" + entry.UncompressedSize;
									LoggerHelper.Info(" saveFileName " + text4);
								}
								if (string.IsNullOrEmpty(KIOHHMACDFC.ABABDMGCIJF))
								{
									KIOHHMACDFC.ABABDMGCIJF = text4;
									continue;
								}
								ref string aBABDMGCIJF = ref KIOHHMACDFC.ABABDMGCIJF;
								aBABDMGCIJF = aBABDMGCIJF + "\n" + text4;
							}
							zipFile2.ExtractProgress += GPLPDGOJGLH;
							zipFile2.ExtractAll(text3, ExtractExistingFileAction.OverwriteSilently);
							if (flag)
							{
								foreach (string entryFileName2 in zipFile2.EntryFileNames)
								{
									string iMJEPJKHLDA = Path.Combine(text3, entryFileName2);
									string iHGGDAAAJIO = Path.Combine(MAONLOJCJOJ, entryFileName2);
									BMGACFOFHMJ.NPLHDJANGAI(iMJEPJKHLDA, iHGGDAAAJIO);
								}
							}
						}
						BMGACFOFHMJ.MJDJGCKFIPP(text2);
						if (text != text2)
						{
							BMGACFOFHMJ.MJDJGCKFIPP(text);
						}
						MILLLINGGND.HCPBACGFJIA(this, KIOHHMACDFC);
					}
					catch (Exception ex)
					{
						UnityEngine.Debug.LogError(" UnzipError " + ex.Message);
						if (ex.Message.Contains("Sharing violation"))
						{
							string fileName2 = Path.GetFileName(KIOHHMACDFC.ABABDMGCIJF);
							if (!string.IsNullOrEmpty(fileName2) && fileName2.StartsWith("Loading_Movie") && fileName2.EndsWith(".usm"))
							{
								MILLLINGGND.HCPBACGFJIA(this, KIOHHMACDFC);
							}
						}
						MILLLINGGND.KBNHFFPCIBB(KIOHHMACDFC);
					}
				}

				public void LPGHBBNLIFA(AOPBDEFLPPC OFGNONAHJIK, OBOJLHAINBO ABPEFOGDPBE, string CJJNMIGJJCD)
				{
					KIOHHMACDFC = ABPEFOGDPBE;
					MILLLINGGND = OFGNONAHJIK;
					MAONLOJCJOJ = CJJNMIGJJCD;
				}

				private void GPLPDGOJGLH(object KLEKEKBHFIK, ExtractProgressEventArgs CJJBMMHGLCC)
				{
				}
			}

			private readonly Dictionary<string, OBOJLHAINBO> DBIJMAEPELL = new Dictionary<string, OBOJLHAINBO>();

			private readonly List<OBOJLHAINBO> MBFHLOMIIPJ = new List<OBOJLHAINBO>();

			private readonly List<OBOJLHAINBO> GEDGHHIEFLM = new List<OBOJLHAINBO>();

			private readonly global::CBJBMMNFNCJ<IMLEOHKKKDG> KBCHMPNNCGD = new global::CBJBMMNFNCJ<IMLEOHKKKDG>(8);

			private const string OLMFICOIBJB = "gftemp";

			private bool LDCNDFHFJEI;

			private string HCMNGMLHENF = "";

			public void ECPEIJDGKPE(OBOJLHAINBO ABPEFOGDPBE, string CJJNMIGJJCD)
			{
				lock (DBIJMAEPELL)
				{
					DBIJMAEPELL.Add(ABPEFOGDPBE.BPOBEPCMNIC, ABPEFOGDPBE);
					if (LDCNDFHFJEI)
					{
						IMLEOHKKKDG iMLEOHKKKDG = KBCHMPNNCGD.KIOMHMGBHLJ();
						iMLEOHKKKDG.LPGHBBNLIFA(this, ABPEFOGDPBE, CJJNMIGJJCD);
						ThreadPool.QueueUserWorkItem(iMLEOHKKKDG.DMGINPEHEGH);
					}
				}
			}

			private void PPOPKKCLPBP(object DCNCKLOKFJM)
			{
				string hCMNGMLHENF = HCMNGMLHENF;
				if (Directory.Exists(hCMNGMLHENF))
				{
					string[] fileSystemEntries = Directory.GetFileSystemEntries(hCMNGMLHENF, "*", SearchOption.AllDirectories);
					foreach (string text in fileSystemEntries)
					{
						if ((text.EndsWith(".tmp") || text.EndsWith(".PendingOverwrite")) && File.Exists(text))
						{
							try
							{
								File.Delete(text);
							}
							catch (Exception)
							{
							}
						}
					}
				}
				BMGACFOFHMJ.LGDDEBMJAOD(Path.GetPathRoot(HCMNGMLHENF) + "/gftemp");
				LDCNDFHFJEI = true;
				BGAMGBHKJPA();
			}

			public bool ACICCCDGLIF()
			{
				lock (DBIJMAEPELL)
				{
					lock (GEDGHHIEFLM)
					{
						return DBIJMAEPELL.Count == 0 && GEDGHHIEFLM.Count == 0;
					}
				}
			}

			public void LPGHBBNLIFA(string EJPGHAJGCPP)
			{
				LDCNDFHFJEI = false;
				HCMNGMLHENF = EJPGHAJGCPP;
				ThreadPool.QueueUserWorkItem(PPOPKKCLPBP);
			}

			public bool ALOPECPOKEJ()
			{
				lock (MBFHLOMIIPJ)
				{
					return MBFHLOMIIPJ.Count > 0;
				}
			}

			public void KOBMOFCIPGB(List<OBOJLHAINBO> FKGHHEFKOEN)
			{
				lock (DBIJMAEPELL)
				{
					lock (GEDGHHIEFLM)
					{
						FKGHHEFKOEN.AddRange(GEDGHHIEFLM);
						GEDGHHIEFLM.Clear();
					}
				}
			}

			public void NIJCKENBIHJ()
			{
				lock (DBIJMAEPELL)
				{
					lock (GEDGHHIEFLM)
					{
						DBIJMAEPELL.Clear();
						GEDGHHIEFLM.Clear();
					}
				}
			}

			private void KBNHFFPCIBB(OBOJLHAINBO ABPEFOGDPBE)
			{
				lock (MBFHLOMIIPJ)
				{
					MBFHLOMIIPJ.Add(ABPEFOGDPBE);
				}
			}

			private void HCPBACGFJIA(MHENBDMLMAE KPIIFNPNNOD, OBOJLHAINBO ABPEFOGDPBE)
			{
				lock (DBIJMAEPELL)
				{
					lock (GEDGHHIEFLM)
					{
						DBIJMAEPELL.Remove(ABPEFOGDPBE.BPOBEPCMNIC);
						GEDGHHIEFLM.Add(ABPEFOGDPBE);
						IMLEOHKKKDG bPNAMLNEDMJ = (IMLEOHKKKDG)KPIIFNPNNOD;
						KBCHMPNNCGD.GCOIBHGFMOC(bPNAMLNEDMJ);
					}
				}
			}

			public bool DEPFBGHANDD()
			{
				lock (MBFHLOMIIPJ)
				{
					if (MBFHLOMIIPJ.Count > 0)
					{
						lock (DBIJMAEPELL)
						{
							bool result = true;
							foreach (KeyValuePair<string, OBOJLHAINBO> item in DBIJMAEPELL)
							{
								bool flag = false;
								foreach (OBOJLHAINBO item2 in MBFHLOMIIPJ)
								{
									if (item.Value.BPOBEPCMNIC == item2.BPOBEPCMNIC)
									{
										flag = true;
									}
								}
								if (!flag)
								{
									result = false;
									break;
								}
							}
							return result;
						}
					}
				}
				return false;
			}

			private void BGAMGBHKJPA()
			{
				lock (DBIJMAEPELL)
				{
					if (DBIJMAEPELL.Count <= 0)
					{
						return;
					}
					foreach (KeyValuePair<string, OBOJLHAINBO> item in DBIJMAEPELL)
					{
						IMLEOHKKKDG iMLEOHKKKDG = KBCHMPNNCGD.KIOMHMGBHLJ();
						iMLEOHKKKDG.LPGHBBNLIFA(this, item.Value, HCMNGMLHENF);
						ThreadPool.QueueUserWorkItem(iMLEOHKKKDG.DMGINPEHEGH);
					}
				}
			}
		}

		private class CFOOAFGGPCA
		{
			private class DFFBPKMFHGH : MHENBDMLMAE
			{
				public string KMJFHKHIHJC;

				private readonly byte[] NOEFAMMNMFD = new byte[1024];

				private MPMPHOOPMFP KIOHHMACDFC;

				private MD5CryptoServiceProvider KADDIPDMLEG = new MD5CryptoServiceProvider();

				private CFOOAFGGPCA JKENNFEHHCF;

				public void Clear()
				{
					KMJFHKHIHJC = null;
					KIOHHMACDFC = default;
					JKENNFEHHCF = null;
					Array.Clear(NOEFAMMNMFD, 0, NOEFAMMNMFD.Length);
				}

				public void LPGHBBNLIFA(CFOOAFGGPCA BEINECJEPML, MPMPHOOPMFP ABPEFOGDPBE)
				{
					KIOHHMACDFC = ABPEFOGDPBE;
					JKENNFEHHCF = BEINECJEPML;
				}

				public void HEDCMEFGMLE(object DCNCKLOKFJM)
				{
					using FileStream inputStream = File.OpenRead(KIOHHMACDFC.CLHLDHJBMIK.GOKPNPOEGEA);
					string text = BitConverter.ToString(KADDIPDMLEG.ComputeHash(inputStream));
					KMJFHKHIHJC = text.Replace("-", "");
					JKENNFEHHCF.JMEHBPKAECB(this, KIOHHMACDFC);
				}
			}

			private readonly Dictionary<string, MPMPHOOPMFP> CHCMHIOIOBD = new Dictionary<string, MPMPHOOPMFP>();

			private readonly List<MPMPHOOPMFP> GEDGHHIEFLM = new List<MPMPHOOPMFP>();

			private readonly global::CBJBMMNFNCJ<DFFBPKMFHGH> GAAKNFDDCID = new global::CBJBMMNFNCJ<DFFBPKMFHGH>(8);

			private void JMEHBPKAECB(MHENBDMLMAE KPIIFNPNNOD, MPMPHOOPMFP ABPEFOGDPBE)
			{
				lock (CHCMHIOIOBD)
				{
					lock (GEDGHHIEFLM)
					{
						DFFBPKMFHGH dFFBPKMFHGH = (DFFBPKMFHGH)KPIIFNPNNOD;
						CHCMHIOIOBD.Remove(ABPEFOGDPBE.CLHLDHJBMIK.BPOBEPCMNIC);
						MPMPHOOPMFP item = ABPEFOGDPBE;
						item.DHJJFJMHEAJ = dFFBPKMFHGH.KMJFHKHIHJC;
						GEDGHHIEFLM.Add(item);
						GAAKNFDDCID.GCOIBHGFMOC(dFFBPKMFHGH);
					}
				}
			}

			public bool ACICCCDGLIF()
			{
				lock (CHCMHIOIOBD)
				{
					lock (GEDGHHIEFLM)
					{
						return CHCMHIOIOBD.Count == 0 && GEDGHHIEFLM.Count == 0;
					}
				}
			}

			public void KOBMOFCIPGB(List<MPMPHOOPMFP> EKHEGHBFPLO)
			{
				lock (CHCMHIOIOBD)
				{
					lock (GEDGHHIEFLM)
					{
						EKHEGHBFPLO.AddRange(GEDGHHIEFLM);
						GEDGHHIEFLM.Clear();
					}
				}
			}

			public void NIJCKENBIHJ()
			{
				lock (CHCMHIOIOBD)
				{
					lock (GEDGHHIEFLM)
					{
						CHCMHIOIOBD.Clear();
						GEDGHHIEFLM.Clear();
					}
				}
			}

			public void ADGGLKKKMBD(MPMPHOOPMFP ABPEFOGDPBE)
			{
				lock (CHCMHIOIOBD)
				{
					CHCMHIOIOBD.Add(ABPEFOGDPBE.CLHLDHJBMIK.BPOBEPCMNIC, ABPEFOGDPBE);
					DFFBPKMFHGH dFFBPKMFHGH = GAAKNFDDCID.KIOMHMGBHLJ();
					dFFBPKMFHGH.LPGHBBNLIFA(this, ABPEFOGDPBE);
					ThreadPool.QueueUserWorkItem(dFFBPKMFHGH.HEDCMEFGMLE);
				}
			}
		}

		private class JAJJEJOAEBJ
		{
			private class CFHNKCEGNJA : MHENBDMLMAE
			{
				public string KMJFHKHIHJC;

				private MPMPHOOPMFP KIOHHMACDFC;

				private MD5CryptoServiceProvider KADDIPDMLEG = new MD5CryptoServiceProvider();

				private JAJJEJOAEBJ MGGBBAOGCJC;

				public void LPGHBBNLIFA(JAJJEJOAEBJ NOGDLFHKMPP, MPMPHOOPMFP ABPEFOGDPBE)
				{
					KIOHHMACDFC = ABPEFOGDPBE;
					MGGBBAOGCJC = NOGDLFHKMPP;
				}

				public void DMGINPEHEGH(object DCNCKLOKFJM)
				{
					int num = -1;
					string text = KIOHHMACDFC.CLHLDHJBMIK.ILGALCAHIDL + "_patched";
					if (KIOHHMACDFC.DHJJFJMHEAJ == KIOHHMACDFC.CLHLDHJBMIK.NEIDNKFENOL.DHJJFJMHEAJ)
					{
						num = HDiffPatchUtils.hpatchz(KIOHHMACDFC.CLHLDHJBMIK.ILGALCAHIDL, KIOHHMACDFC.CLHLDHJBMIK.NEIDNKFENOL.GOKPNPOEGEA, text, 65536);
					}
					if (num == 0)
					{
						KBEBLHEANKM.NPLHDJANGAI(text, KIOHHMACDFC.CLHLDHJBMIK.ILGALCAHIDL);
						using FileStream inputStream = File.OpenRead(KIOHHMACDFC.CLHLDHJBMIK.ILGALCAHIDL);
						string text2 = BitConverter.ToString(KADDIPDMLEG.ComputeHash(inputStream));
						KMJFHKHIHJC = text2.Replace("-", "");
						if (KMJFHKHIHJC != KIOHHMACDFC.CLHLDHJBMIK.DHJJFJMHEAJ)
						{
							KMJFHKHIHJC = "PatchFailed";
						}
					}
					else
					{
						KMJFHKHIHJC = "PatchFailed";
					}
					KBEBLHEANKM.MJDJGCKFIPP(KIOHHMACDFC.CLHLDHJBMIK.NEIDNKFENOL.GOKPNPOEGEA);
					MGGBBAOGCJC.BKBJEAIKDHC(this, KIOHHMACDFC);
				}

				public void Clear()
				{
					KMJFHKHIHJC = null;
					KIOHHMACDFC = default;
					MGGBBAOGCJC = null;
				}
			}

			private readonly Dictionary<string, MPMPHOOPMFP> MKFBBDGMFOJ = new Dictionary<string, MPMPHOOPMFP>();

			private readonly List<MPMPHOOPMFP> GPHMPFKGPFA = new List<MPMPHOOPMFP>();

			private readonly global::CBJBMMNFNCJ<CFHNKCEGNJA> JIPHAEKOLMK = new global::CBJBMMNFNCJ<CFHNKCEGNJA>(8);

			public void HELKFDBANBP(MPMPHOOPMFP ABPEFOGDPBE)
			{
				lock (MKFBBDGMFOJ)
				{
					MKFBBDGMFOJ.Add(ABPEFOGDPBE.CLHLDHJBMIK.BPOBEPCMNIC, ABPEFOGDPBE);
					CFHNKCEGNJA cFHNKCEGNJA = JIPHAEKOLMK.KIOMHMGBHLJ();
					cFHNKCEGNJA.LPGHBBNLIFA(this, ABPEFOGDPBE);
					ThreadPool.QueueUserWorkItem(cFHNKCEGNJA.DMGINPEHEGH);
				}
			}

			public void NIJCKENBIHJ()
			{
				lock (MKFBBDGMFOJ)
				{
					lock (GPHMPFKGPFA)
					{
						MKFBBDGMFOJ.Clear();
						GPHMPFKGPFA.Clear();
					}
				}
			}

			public void KOBMOFCIPGB(List<MPMPHOOPMFP> NOEAKGOLLDG)
			{
				lock (MKFBBDGMFOJ)
				{
					lock (GPHMPFKGPFA)
					{
						NOEAKGOLLDG.AddRange(GPHMPFKGPFA);
						GPHMPFKGPFA.Clear();
					}
				}
			}

			public bool ACICCCDGLIF()
			{
				lock (MKFBBDGMFOJ)
				{
					lock (GPHMPFKGPFA)
					{
						return MKFBBDGMFOJ.Count == 0 && GPHMPFKGPFA.Count == 0;
					}
				}
			}

			private void BKBJEAIKDHC(MHENBDMLMAE KPIIFNPNNOD, MPMPHOOPMFP ABPEFOGDPBE)
			{
				lock (MKFBBDGMFOJ)
				{
					lock (GPHMPFKGPFA)
					{
						CFHNKCEGNJA cFHNKCEGNJA = (CFHNKCEGNJA)KPIIFNPNNOD;
						MKFBBDGMFOJ.Remove(ABPEFOGDPBE.CLHLDHJBMIK.BPOBEPCMNIC);
						MPMPHOOPMFP item = ABPEFOGDPBE;
						item.DHJJFJMHEAJ = cFHNKCEGNJA.KMJFHKHIHJC;
						GPHMPFKGPFA.Add(item);
						JIPHAEKOLMK.GCOIBHGFMOC(cFHNKCEGNJA);
					}
				}
			}
		}

		private class INDOGKOFAKB : EJIJNGACGFK
		{
			private JBMGDGGGIDD ABGEEHBEMPN;

			private AOPBDEFLPPC MILLLINGGND = new AOPBDEFLPPC();

			private List<OBOJLHAINBO> JHOBJHIFBHC = new List<OBOJLHAINBO>();

			private readonly List<OBOJLHAINBO> FNKDACHGDGB = new List<OBOJLHAINBO>();

			private JBMGDGGGIDD HELBOEABFPF;

			private string PMCCKGNPJIN;

			private JBMGDGGGIDD BHNHGOGGKIP;

			protected override void KFOKHMLKPKJ(MPMPHOOPMFP ABPEFOGDPBE)
			{
				base.KFOKHMLKPKJ(ABPEFOGDPBE);
				HELBOEABFPF?.GACHOMNKFBC(ABPEFOGDPBE.CLHLDHJBMIK.BPOBEPCMNIC);
			}

			public override void AFLJODDLOMB(string CLGOIOEBBPA)
			{
				base.AFLJODDLOMB(CLGOIOEBBPA);
				string text = Path.Combine(HKJABDNMBNG, PMCCKGNPJIN);
				string path = $"builtin_{ClientConfig.ClientVersion.Client}_{ResUtils.CEILOCIKAFC}_{PMCCKGNPJIN}";
				string text2 = Path.Combine(HKJABDNMBNG, path);
				string path2 = Path.Combine(FFHMEDHDOCG.MKPLGHLIBOA, PMCCKGNPJIN);
				if (!BetterStreamingAssets.FileExists(path2) || File.Exists(text2))
				{
					return;
				}
				using (FileStream destination = File.Create(text2))
				{
					using Stream stream = BetterStreamingAssets.OpenRead(path2);
					stream.CopyTo(destination);
				}
				if (!File.Exists(text))
				{
					LoggerHelper.Info(" FileCopy localCacheVersionDBPath  " + text2 + "  " + text);
					File.Copy(text2, text, overwrite: true);
				}
			}

			public INDOGKOFAKB()
			{
				MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
				mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("CriWareResourceVersion"));
				PAONPEBKCLO = Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d");
				mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("CriWareResourceUnzipVersion"));
				PMCCKGNPJIN = Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d");
			}

			protected override bool DJECHKACFII(string OICLNGFHCKK)
			{
				bool flag = base.DJECHKACFII(OICLNGFHCKK);
				if (!flag)
				{
					return false;
				}
				if (ResUtils.LPFGDLLICLH != ResUtils.EKOAHJMFEOO.USE_LeBian)
				{
					if (BHNHGOGGKIP == null)
					{
						return false;
					}
					if (!BHNHGOGGKIP.CJDLCFCCHMN(OICLNGFHCKK))
					{
						return false;
					}
					byte[] array = BHNHGOGGKIP.HMDHHDCNIGE(OICLNGFHCKK);
					string text = Encoding.UTF8.GetString(array, 0, array.Length);
					if (string.IsNullOrEmpty(text))
					{
						return false;
					}
					string[] array2 = text.Split('\n');
					foreach (string text2 in array2)
					{
						if (!string.IsNullOrEmpty(text2))
						{
							string path = text2.Replace("\\", "/");
							if (!BetterStreamingAssets.FileExists(Path.Combine(FFHMEDHDOCG.MKPLGHLIBOA, path)))
							{
								return false;
							}
						}
					}
				}
				return flag;
			}

			public override void LPGHBBNLIFA(string CLGOIOEBBPA)
			{
				base.LPGHBBNLIFA(CLGOIOEBBPA);
				string text = Path.Combine(HKJABDNMBNG, PMCCKGNPJIN);
				if (File.Exists(text))
				{
					DLFPGCDMLNA(ref HELBOEABFPF, text);
				}
				if (!File.Exists(text))
				{
					FileSystemComponent fileSystemComponent = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
					HELBOEABFPF = fileSystemComponent.PGGGLEJCDLD(text, EGBIDPMOOIH.ReadWrite, 30720, 30720);
				}
				string path = $"builtin_{ClientConfig.ClientVersion.Client}_{ResUtils.CEILOCIKAFC}_{PMCCKGNPJIN}";
				string text2 = Path.Combine(HKJABDNMBNG, path);
				if (File.Exists(text2))
				{
					DLFPGCDMLNA(ref BHNHGOGGKIP, text2);
				}
				MILLLINGGND.LPGHBBNLIFA(HKJABDNMBNG);
			}

			private void IJKKNMGNEDI()
			{
				FNKDACHGDGB.Clear();
				MILLLINGGND.KOBMOFCIPGB(FNKDACHGDGB);
				foreach (OBOJLHAINBO item in FNKDACHGDGB)
				{
					int num = -1;
					for (int i = 0; i < JHOBJHIFBHC.Count; i++)
					{
						if (JHOBJHIFBHC.get_Item(i).BPOBEPCMNIC == item.BPOBEPCMNIC)
						{
							num = i;
							break;
						}
					}
					if (num != -1)
					{
						JHOBJHIFBHC.RemoveAt(num);
					}
					HELBOEABFPF.BCIONBEEPJC(item.BPOBEPCMNIC, Encoding.ASCII.GetBytes(item.ABABDMGCIJF));
				}
				NJNNPBGEKMM[1].CPBCCELOMJJ = PFKMEOOAHCM.Count - JHOBJHIFBHC.Count;
				NJNNPBGEKMM[1].JNMBCMFDCOD = PFKMEOOAHCM.Count;
			}

			public override void OFCHJEBIIKP()
			{
				base.OFCHJEBIIKP();
				JHOBJHIFBHC.Clear();
				MILLLINGGND?.NIJCKENBIHJ();
				FileSystemComponent fileSystemComponent = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
				if (HELBOEABFPF != null)
				{
					lock (fileSystemComponent)
					{
						fileSystemComponent.EHELIGCLBBL(HELBOEABFPF, JPBKGJINIHD: false);
					}
				}
				if (BHNHGOGGKIP != null)
				{
					lock (fileSystemComponent)
					{
						fileSystemComponent.EHELIGCLBBL(BHNHGOGGKIP, JPBKGJINIHD: false);
						BHNHGOGGKIP = null;
					}
				}
			}

			protected override bool FKKCGPIGDOF()
			{
				base.FKKCGPIGDOF();
				if (JHOBJHIFBHC.Count == 0 && MILLLINGGND.ACICCCDGLIF())
				{
					return true;
				}
				IJKKNMGNEDI();
				return false;
			}

			public override void PGLAIPHJMIG()
			{
				base.PGLAIPHJMIG();
				FileSystemComponent fileSystemComponent = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
				if (HELBOEABFPF != null)
				{
					lock (fileSystemComponent)
					{
						fileSystemComponent.EHELIGCLBBL(HELBOEABFPF, JPBKGJINIHD: false);
						HELBOEABFPF = null;
					}
				}
				if (BHNHGOGGKIP != null)
				{
					lock (fileSystemComponent)
					{
						fileSystemComponent.EHELIGCLBBL(BHNHGOGGKIP, JPBKGJINIHD: false);
						BHNHGOGGKIP = null;
					}
				}
			}

			protected override void MOLKFCENMBA(OBOJLHAINBO ABPEFOGDPBE)
			{
				base.MOLKFCENMBA(ABPEFOGDPBE);
				if (File.Exists(ABPEFOGDPBE.GOKPNPOEGEA))
				{
					JHOBJHIFBHC.Add(ABPEFOGDPBE);
					MILLLINGGND.ECPEIJDGKPE(ABPEFOGDPBE, HKJABDNMBNG);
				}
			}

			protected override bool HKCFPMJIDCH(OBOJLHAINBO ABPEFOGDPBE)
			{
				if (File.Exists(ABPEFOGDPBE.GOKPNPOEGEA) && ALHHMHBGPNG.CJDLCFCCHMN(ABPEFOGDPBE.BPOBEPCMNIC))
				{
					ALHHMHBGPNG.HMDHHDCNIGE(ABPEFOGDPBE.BPOBEPCMNIC, FDABHAKCBBL);
					return Encoding.ASCII.GetString(FDABHAKCBBL) == ABPEFOGDPBE.DHJJFJMHEAJ;
				}
				return base.HKCFPMJIDCH(ABPEFOGDPBE);
			}

			protected override void GJECFHGLPND()
			{
				base.GJECFHGLPND();
				IJKKNMGNEDI();
			}
		}

		private class FELICINLGFH
		{
			protected Dictionary<string, string> HPBNHKNBMII = new Dictionary<string, string>();

			protected Dictionary<string, string> MIHGKNEINFE = new Dictionary<string, string>();

			private bool NJGKICPJIHN;

			protected string OPAGPJJLNPL;

			protected CancellationTokenSource NFMLNEMHCGB;

			protected FileSystemComponent DJHPIELCLFK;

			protected readonly object MDACPPMJBIG = new object();

			public void Start()
			{
				NFMLNEMHCGB = new CancellationTokenSource();
				ThreadPool.QueueUserWorkItem(EHBMDGHHGII, NFMLNEMHCGB.Token);
			}

			protected virtual void JKJGOBCAOHH(CancellationToken FLJLLILPOHI)
			{
			}

			private void EHBMDGHHGII(object BPHHALPPCME)
			{
				CancellationToken fLJLLILPOHI = (CancellationToken)BPHHALPPCME;
				if (fLJLLILPOHI.IsCancellationRequested)
				{
					NJGKICPJIHN = true;
					return;
				}
				NJOLJMLFPGF(fLJLLILPOHI);
				FBMJBPGLLFO(fLJLLILPOHI);
				NJGKICPJIHN = true;
			}

			public virtual void OHLDLCDNDMH(string OICLNGFHCKK)
			{
				if (!MIHGKNEINFE.ContainsKey(OICLNGFHCKK))
				{
					MIHGKNEINFE.Add(OICLNGFHCKK, OICLNGFHCKK);
				}
			}

			public virtual void GCOIBHGFMOC()
			{
				NFMLNEMHCGB?.Cancel();
			}

			public virtual void LPGHBBNLIFA()
			{
				HPBNHKNBMII.Clear();
				MIHGKNEINFE.Clear();
				DJHPIELCLFK = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
				OPAGPJJLNPL = Path.Combine(FFHMEDHDOCG.AFCJHBHEIOE(), FFHMEDHDOCG.MKPLGHLIBOA).TrimEnd('/');
			}

			public bool EJDNGDNKGOK()
			{
				return NJGKICPJIHN;
			}

			protected virtual void FBMJBPGLLFO(CancellationToken FLJLLILPOHI)
			{
			}

			protected virtual void NJOLJMLFPGF(CancellationToken FLJLLILPOHI)
			{
			}

			public virtual void OBEFPPOAGHO(string OICLNGFHCKK)
			{
				if (!HPBNHKNBMII.ContainsKey(OICLNGFHCKK))
				{
					HPBNHKNBMII.Add(OICLNGFHCKK, OICLNGFHCKK);
				}
			}

			protected void DLFPGCDMLNA(ref JBMGDGGGIDD KLNHMEDOAFO, string LJOKKHADJFE)
			{
				try
				{
					if (DJHPIELCLFK == null)
					{
						return;
					}
					lock (DJHPIELCLFK)
					{
						KLNHMEDOAFO = DJHPIELCLFK.CHNGNFIBBGG(LJOKKHADJFE, EGBIDPMOOIH.ReadWrite);
					}
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogError(" LoadFileSystem Exception : FilePath: " + LJOKKHADJFE + ",  ErrorMessage: " + ex.Message);
				}
			}

			protected void PGLAIPHJMIG(ref JBMGDGGGIDD KLNHMEDOAFO)
			{
				try
				{
					if (KLNHMEDOAFO == null || DJHPIELCLFK == null)
					{
						return;
					}
					lock (DJHPIELCLFK)
					{
						lock (MDACPPMJBIG)
						{
							DJHPIELCLFK.EHELIGCLBBL(KLNHMEDOAFO, JPBKGJINIHD: false);
							KLNHMEDOAFO = null;
						}
					}
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogError(" ReleaseFileSystem Exception  ErrorMessage: " + ex.Message);
				}
			}
		}

		private class EPOMNICHCEN : FELICINLGFH
		{
			private JBMGDGGGIDD ONMLNCLPDGJ;

			private string AEPMCCODEGH;

			private JBMGDGGGIDD KNNDOGFELOF;

			private string GJCGCIHHDNC;

			private Dictionary<string, string> HMIEDGNHJNA = new Dictionary<string, string>();

			public override void GCOIBHGFMOC()
			{
				base.GCOIBHGFMOC();
				PGLAIPHJMIG(ref ONMLNCLPDGJ);
				PGLAIPHJMIG(ref KNNDOGFELOF);
			}

			protected override void NJOLJMLFPGF(CancellationToken FLJLLILPOHI)
			{
				base.NJOLJMLFPGF(FLJLLILPOHI);
				if (FLJLLILPOHI.IsCancellationRequested)
				{
					return;
				}
				if (File.Exists(AEPMCCODEGH))
				{
					DLFPGCDMLNA(ref ONMLNCLPDGJ, AEPMCCODEGH);
				}
				if (File.Exists(GJCGCIHHDNC))
				{
					DLFPGCDMLNA(ref KNNDOGFELOF, GJCGCIHHDNC);
				}
				if (FLJLLILPOHI.IsCancellationRequested)
				{
					PGLAIPHJMIG(ref ONMLNCLPDGJ);
					PGLAIPHJMIG(ref KNNDOGFELOF);
					return;
				}
				lock (MDACPPMJBIG)
				{
					try
					{
						HMIEDGNHJNA.Clear();
						if (KNNDOGFELOF == null)
						{
							return;
						}
						LOLGDHBNENP[] array = KNNDOGFELOF.DOEAJJMPADO();
						for (int i = 0; i < array.Length; i++)
						{
							LOLGDHBNENP lOLGDHBNENP = array[i];
							if (!HMIEDGNHJNA.ContainsKey(lOLGDHBNENP.MOLMKCBPIAH))
							{
								HMIEDGNHJNA.Add(lOLGDHBNENP.MOLMKCBPIAH, lOLGDHBNENP.MOLMKCBPIAH);
							}
						}
					}
					catch (Exception)
					{
					}
				}
			}

			protected override void JKJGOBCAOHH(CancellationToken FLJLLILPOHI)
			{
				try
				{
					if (FLJLLILPOHI.IsCancellationRequested || ONMLNCLPDGJ == null)
					{
						return;
					}
					lock (MDACPPMJBIG)
					{
						LOLGDHBNENP[] array = ONMLNCLPDGJ.DOEAJJMPADO();
						List<string> list = new List<string>();
						LOLGDHBNENP[] array2 = array;
						for (int i = 0; i < array2.Length; i++)
						{
							LOLGDHBNENP lOLGDHBNENP = array2[i];
							if (FLJLLILPOHI.IsCancellationRequested)
							{
								return;
							}
							if (!MIHGKNEINFE.ContainsKey(lOLGDHBNENP.MOLMKCBPIAH) && !HMIEDGNHJNA.ContainsKey(lOLGDHBNENP.MOLMKCBPIAH))
							{
								list.Add(lOLGDHBNENP.MOLMKCBPIAH);
							}
						}
						foreach (string item in list)
						{
							if (FLJLLILPOHI.IsCancellationRequested)
							{
								break;
							}
							LoggerHelper.Info(" AssetDb DeleteFile: " + item + " isSuc " + ONMLNCLPDGJ.GACHOMNKFBC(item));
						}
					}
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogError("AssetBundle ProcessDBFile " + ex.Message);
				}
			}

			public override void LPGHBBNLIFA()
			{
				base.LPGHBBNLIFA();
				MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
				mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("AssetBundleVersion"));
				string fileName = Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d");
				AEPMCCODEGH = Path.Combine(OPAGPJJLNPL, fileName);
				string path = $"builtin_{ClientConfig.ClientVersion.Client}_{ResUtils.CEILOCIKAFC}_{fileName}";
				GJCGCIHHDNC = Path.Combine(OPAGPJJLNPL, path);
			}

			protected override void FBMJBPGLLFO(CancellationToken FLJLLILPOHI)
			{
				try
				{
					List<string> list = new List<string>();
					foreach (KeyValuePair<string, string> item in HPBNHKNBMII)
					{
						if (FLJLLILPOHI.IsCancellationRequested)
						{
							return;
						}
						if (!MIHGKNEINFE.ContainsKey(item.Key) && !HMIEDGNHJNA.ContainsKey(item.Key) && !(item.Key == "{0}/08dfe7d89b6fe56375d6dfec87ffcc8a.bundle") && !item.Key.StartsWith("{0}/builtin"))
						{
							list.Add(item.Key);
						}
					}
					foreach (string item2 in list)
					{
						if (FLJLLILPOHI.IsCancellationRequested)
						{
							break;
						}
						string text = string.Format(item2, OPAGPJJLNPL);
						if (File.Exists(text))
						{
							LoggerHelper.Info(" Asset DeleteFile Exits: " + text);
							File.Delete(text);
						}
					}
				}
				catch (Exception ex)
				{
					LoggerHelper.Info("AssetBundle ProcessAssetFiles Error: " + ex.Message);
				}
			}
		}

		private class AEIBBHBEANB : FELICINLGFH
		{
			private JBMGDGGGIDD ONMLNCLPDGJ;

			private string JKPABHCDFLA;

			private JBMGDGGGIDD KNNDOGFELOF;

			private string EMOHJLMPDOB;

			private JBMGDGGGIDD OBNJKPGLFNE;

			private string KFFDHNKEJPO;

			private JBMGDGGGIDD NPOLIMCBGAO;

			private string EDFHMHADKNC;

			public override void LPGHBBNLIFA()
			{
				base.LPGHBBNLIFA();
				MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
				mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("CriWareResourceVersion"));
				string fileName = Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d");
				mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("CriWareResourceUnzipVersion"));
				string fileName2 = Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d");
				JKPABHCDFLA = Path.Combine(OPAGPJJLNPL, fileName);
				string path = $"builtin_{ClientConfig.ClientVersion.Client}_{ResUtils.CEILOCIKAFC}_{fileName}";
				EMOHJLMPDOB = Path.Combine(OPAGPJJLNPL, path);
				KFFDHNKEJPO = Path.Combine(OPAGPJJLNPL, fileName2);
				string path2 = $"builtin_{ClientConfig.ClientVersion.Client}_{ResUtils.CEILOCIKAFC}_{fileName2}";
				EDFHMHADKNC = Path.Combine(OPAGPJJLNPL, path2);
			}

			protected override void JKJGOBCAOHH(CancellationToken FLJLLILPOHI)
			{
				try
				{
					base.JKJGOBCAOHH(FLJLLILPOHI);
					if (FLJLLILPOHI.IsCancellationRequested || ONMLNCLPDGJ == null)
					{
						return;
					}
					lock (MDACPPMJBIG)
					{
						LOLGDHBNENP[] array = ONMLNCLPDGJ.DOEAJJMPADO();
						List<string> list = new List<string>();
						LOLGDHBNENP[] array2 = array;
						for (int i = 0; i < array2.Length; i++)
						{
							LOLGDHBNENP lOLGDHBNENP = array2[i];
							if (FLJLLILPOHI.IsCancellationRequested)
							{
								return;
							}
							if (!MIHGKNEINFE.ContainsKey(lOLGDHBNENP.MOLMKCBPIAH) && (KNNDOGFELOF == null || !KNNDOGFELOF.CJDLCFCCHMN(lOLGDHBNENP.MOLMKCBPIAH)))
							{
								list.Add(lOLGDHBNENP.MOLMKCBPIAH);
							}
						}
						foreach (string item in list)
						{
							ONMLNCLPDGJ.GACHOMNKFBC(item);
						}
					}
					if (OBNJKPGLFNE == null)
					{
						return;
					}
					lock (MDACPPMJBIG)
					{
						LOLGDHBNENP[] array3 = OBNJKPGLFNE.DOEAJJMPADO();
						List<string> list2 = new List<string>();
						LOLGDHBNENP[] array2 = array3;
						for (int i = 0; i < array2.Length; i++)
						{
							LOLGDHBNENP lOLGDHBNENP2 = array2[i];
							if (FLJLLILPOHI.IsCancellationRequested)
							{
								return;
							}
							if (!MIHGKNEINFE.ContainsKey(lOLGDHBNENP2.MOLMKCBPIAH) && (NPOLIMCBGAO == null || !NPOLIMCBGAO.CJDLCFCCHMN(lOLGDHBNENP2.MOLMKCBPIAH)))
							{
								list2.Add(lOLGDHBNENP2.MOLMKCBPIAH);
							}
						}
						foreach (string item2 in list2)
						{
							if (FLJLLILPOHI.IsCancellationRequested)
							{
								break;
							}
							LoggerHelper.Info("---> criware unzip versionFile Delete " + item2);
							OBNJKPGLFNE.GACHOMNKFBC(item2);
						}
					}
				}
				catch (Exception ex)
				{
					LoggerHelper.Info("CriWare ProcessDBFile Error " + ex.Message);
				}
			}

			public override void GCOIBHGFMOC()
			{
				base.GCOIBHGFMOC();
				PGLAIPHJMIG(ref ONMLNCLPDGJ);
				PGLAIPHJMIG(ref OBNJKPGLFNE);
				PGLAIPHJMIG(ref KNNDOGFELOF);
				PGLAIPHJMIG(ref NPOLIMCBGAO);
			}

			protected override void NJOLJMLFPGF(CancellationToken FLJLLILPOHI)
			{
				base.NJOLJMLFPGF(FLJLLILPOHI);
				if (!FLJLLILPOHI.IsCancellationRequested)
				{
					if (File.Exists(JKPABHCDFLA))
					{
						DLFPGCDMLNA(ref ONMLNCLPDGJ, JKPABHCDFLA);
					}
					if (File.Exists(KFFDHNKEJPO))
					{
						DLFPGCDMLNA(ref OBNJKPGLFNE, KFFDHNKEJPO);
					}
					if (File.Exists(EMOHJLMPDOB))
					{
						DLFPGCDMLNA(ref KNNDOGFELOF, EMOHJLMPDOB);
					}
					if (File.Exists(EDFHMHADKNC))
					{
						DLFPGCDMLNA(ref NPOLIMCBGAO, EDFHMHADKNC);
					}
					if (FLJLLILPOHI.IsCancellationRequested)
					{
						PGLAIPHJMIG(ref ONMLNCLPDGJ);
						PGLAIPHJMIG(ref OBNJKPGLFNE);
						PGLAIPHJMIG(ref KNNDOGFELOF);
						PGLAIPHJMIG(ref NPOLIMCBGAO);
					}
				}
			}

			protected override void FBMJBPGLLFO(CancellationToken FLJLLILPOHI)
			{
				try
				{
					if (FLJLLILPOHI.IsCancellationRequested || OBNJKPGLFNE == null)
					{
						return;
					}
					lock (MDACPPMJBIG)
					{
						LOLGDHBNENP[] array = OBNJKPGLFNE.DOEAJJMPADO();
						Dictionary<string, string> dictionary = new Dictionary<string, string>();
						LOLGDHBNENP[] array2 = array;
						for (int i = 0; i < array2.Length; i++)
						{
							LOLGDHBNENP lOLGDHBNENP = array2[i];
							if (FLJLLILPOHI.IsCancellationRequested)
							{
								return;
							}
							if (!MIHGKNEINFE.ContainsKey(lOLGDHBNENP.MOLMKCBPIAH))
							{
								continue;
							}
							byte[] bytes = OBNJKPGLFNE.HMDHHDCNIGE(lOLGDHBNENP.MOLMKCBPIAH);
							string[] array3 = Encoding.ASCII.GetString(bytes).Split('\n');
							foreach (string text in array3)
							{
								if (!string.IsNullOrEmpty(text))
								{
									string text2 = text.Replace("\\", "/");
									if (!dictionary.ContainsKey(text2))
									{
										dictionary.Add(text2, text2);
									}
								}
							}
						}
						List<string> list = new List<string>();
						foreach (KeyValuePair<string, string> item in HPBNHKNBMII)
						{
							if (FLJLLILPOHI.IsCancellationRequested)
							{
								return;
							}
							if (!dictionary.ContainsKey(item.Key))
							{
								list.Add(item.Key);
							}
						}
						foreach (string item2 in list)
						{
							if (FLJLLILPOHI.IsCancellationRequested)
							{
								break;
							}
							string path = Path.Combine(OPAGPJJLNPL, item2);
							if (File.Exists(path))
							{
								LoggerHelper.Info("---> criware unzip Delete exits : " + item2);
								File.Delete(path);
							}
						}
					}
				}
				catch (Exception ex)
				{
					LoggerHelper.Info("CriWare ProcessAssetFiles Error: " + ex.Message);
				}
			}
		}

		private class CMGBCBFJDEO
		{
			private EPOMNICHCEN KHDIJCOPEKP;

			private AEIBBHBEANB DNJMOKIAOOO;

			private bool OOKBJMGJPCG;

			private bool NJGKICPJIHN;

			public bool ACIECADOCDA => OOKBJMGJPCG;

			public CMGBCBFJDEO()
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			protected bool JAECOKGDKAJ(string OICLNGFHCKK)
			{
				if (OICLNGFHCKK.EndsWith(".bundle", StringComparison.Ordinal))
				{
					return true;
				}
				if (OICLNGFHCKK.EndsWith(".json", StringComparison.Ordinal))
				{
					return true;
				}
				if (OICLNGFHCKK.EndsWith(".bin", StringComparison.Ordinal))
				{
					return true;
				}
				if (OICLNGFHCKK.EndsWith(".hash", StringComparison.Ordinal))
				{
					return true;
				}
				if (OICLNGFHCKK.EndsWith(".cfg", StringComparison.Ordinal))
				{
					return true;
				}
				return false;
			}

			public void LPGHBBNLIFA(Dictionary<string, OBOJLHAINBO> KEBAHHLOILK)
			{
				try
				{
					OOKBJMGJPCG = true;
					if (KHDIJCOPEKP != null)
					{
						KHDIJCOPEKP.GCOIBHGFMOC();
						KHDIJCOPEKP = null;
					}
					if (DNJMOKIAOOO != null)
					{
						DNJMOKIAOOO.GCOIBHGFMOC();
						DNJMOKIAOOO = null;
					}
					KHDIJCOPEKP = new EPOMNICHCEN();
					DNJMOKIAOOO = new AEIBBHBEANB();
					KHDIJCOPEKP.LPGHBBNLIFA();
					DNJMOKIAOOO.LPGHBBNLIFA();
					HHABDOODFIC();
					NBMLAIIFCOI(KEBAHHLOILK);
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogError("DeleteUnUsedAsset Init Failed " + ex.Message);
				}
			}

			private void NBMLAIIFCOI(Dictionary<string, OBOJLHAINBO> KEBAHHLOILK)
			{
				foreach (KeyValuePair<string, OBOJLHAINBO> item in KEBAHHLOILK)
				{
					string bPOBEPCMNIC = item.Value.BPOBEPCMNIC;
					if (bPOBEPCMNIC.EndsWith("gf", StringComparison.Ordinal))
					{
						DNJMOKIAOOO.OHLDLCDNDMH(bPOBEPCMNIC);
					}
					else if (JAECOKGDKAJ(bPOBEPCMNIC))
					{
						KHDIJCOPEKP.OHLDLCDNDMH(bPOBEPCMNIC);
					}
				}
			}

			public void Update()
			{
				if (DNJMOKIAOOO == null || KHDIJCOPEKP == null)
				{
					NJGKICPJIHN = true;
				}
				if (KHDIJCOPEKP.EJDNGDNKGOK() && DNJMOKIAOOO.EJDNGDNKGOK())
				{
					NJGKICPJIHN = true;
				}
			}

			private void HHABDOODFIC()
			{
				string text = Path.Combine(FFHMEDHDOCG.AFCJHBHEIOE(), FFHMEDHDOCG.MKPLGHLIBOA).TrimEnd('/');
				string[] fileSystemEntries = Directory.GetFileSystemEntries(text, "*", SearchOption.AllDirectories);
				for (int i = 0; i < fileSystemEntries.Length; i++)
				{
					string text2 = fileSystemEntries[i].Replace("\\", "/").Replace(text + "/", "");
					if (text2.StartsWith("Assets/"))
					{
						DNJMOKIAOOO.OBEFPPOAGHO(text2);
					}
					else if (JAECOKGDKAJ(text2) || text2.EndsWith(".download"))
					{
						text2 = "{0}/" + text2;
						KHDIJCOPEKP.OBEFPPOAGHO(text2);
					}
				}
			}

			public void GCOIBHGFMOC()
			{
				KHDIJCOPEKP?.GCOIBHGFMOC();
				KHDIJCOPEKP = null;
				DNJMOKIAOOO?.GCOIBHGFMOC();
				DNJMOKIAOOO = null;
				OOKBJMGJPCG = false;
			}

			public bool EJDNGDNKGOK()
			{
				return NJGKICPJIHN;
			}

			public void Start()
			{
				NJGKICPJIHN = false;
				try
				{
					KHDIJCOPEKP.Start();
					DNJMOKIAOOO.Start();
				}
				catch (Exception ex)
				{
					NJGKICPJIHN = true;
					UnityEngine.Debug.LogError("DeleteUnUsedAsset Start Failed " + ex.Message);
				}
			}
		}

		private interface EAKMMDLGCNE
		{
			event EventHandler<List<OEMCABCGLPG>> ELHOJEHFJHP;

			void BKLJLGLOGDL();
		}

		private class INMKOKDKKMG : OLLBPPGBNME
		{
			private NOBFKDHHKBA KGCAGPDNPBI = new NOBFKDHHKBA();

			private INDOGKOFAKB NJCPBKPJHHB = new INDOGKOFAKB();

			private PIMMFDLJJOB OGAHJJLDFAI;

			private CMGBCBFJDEO BENAPLGAFEC = new CMGBCBFJDEO();

			private Dictionary<string, OBOJLHAINBO> PFKMEOOAHCM = new Dictionary<string, OBOJLHAINBO>(2048);

			private NGAAJDHGPCK HGHOPENCABO;

			private bool JMHOINHLKKN;

			private List<object> NGCFAPKDJNC = new List<object>();

			private Dictionary<string, string> NPBACPBOKOC = new Dictionary<string, string>();

			private bool NOJAHHINJGD;

			private NGAAJDHGPCK MPMNLLBKDDI;

			private LMEIIECFIIF IDOBPOOEANO;

			private LOFNEEHMBME BBKMDHKFFBN;

			[CompilerGenerated]
			private void JJNGCHEKHNL(object BPNAMLNEDMJ)
			{
				ResUtils.JOANPPBCFOH = true;
				HGHOPENCABO = NGAAJDHGPCK.ResumeUpdate;
			}

			private void HHPPJOKGOLA()
			{
				Queue<OBOJLHAINBO> mKEECPDDJHD = IDOBPOOEANO.DONEGLCKHFN();
				Queue<OBOJLHAINBO> mKEECPDDJHD2 = IDOBPOOEANO.BABDOFJJGGE();
				PFKMEOOAHCM = IDOBPOOEANO.MINDBLCMANE();
				IDOBPOOEANO.GCOIBHGFMOC();
				IDOBPOOEANO = null;
				KGCAGPDNPBI.LPGHBBNLIFA(OGAHJJLDFAI.FECPOGMBBIK);
				NJCPBKPJHHB.LPGHBBNLIFA(OGAHJJLDFAI.FECPOGMBBIK);
				KGCAGPDNPBI.CBPMINHCBFE(mKEECPDDJHD);
				NJCPBKPJHHB.CBPMINHCBFE(mKEECPDDJHD2);
				HGHOPENCABO = NGAAJDHGPCK.CheckInternetReachability;
			}

			public void Start()
			{
				if (!Directory.Exists(OGAHJJLDFAI.FECPOGMBBIK))
				{
					Directory.CreateDirectory(OGAHJJLDFAI.FECPOGMBBIK);
				}
				if (ResUtils.GBCBLINHMPO())
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(33012u, 0f);
					OMJCIMPKJDP();
				}
				else
				{
					FENOJMGBPFE();
				}
			}

			private void FMKOMPIHILK(object KLEKEKBHFIK, List<OEMCABCGLPG> ILCDDLDDHCM)
			{
				OEMCABCGLPG oEMCABCGLPG = ILCDDLDDHCM.get_Item(0);
				string text = Path.GetFileName(oEMCABCGLPG.CLHLDHJBMIK.GOKPNPOEGEA) + "\r\n" + oEMCABCGLPG.HLJNMHALGDL;
				LoggerHelper.Info("下载ab出错了：" + text);
				NGCFAPKDJNC.Add(KLEKEKBHFIK);
				if (JMHOINHLKKN)
				{
					return;
				}
				JMHOINHLKKN = true;
				MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(108L), null, (object BPHHALPPCME) =>
				{
					JMHOINHLKKN = false;
					foreach (EAKMMDLGCNE item in NGCFAPKDJNC)
					{
						item.BKLJLGLOGDL();
					}
					NGCFAPKDJNC.Clear();
				}, null, -100, showCancelButton: false);
			}

			public long HDNNGHEFKGP(AMLCLADHJAF DKHJAOMOBJK)
			{
				return KGCAGPDNPBI.HDNNGHEFKGP(DKHJAOMOBJK) + NJCPBKPJHHB.HDNNGHEFKGP(DKHJAOMOBJK);
			}

			public INMKOKDKKMG(PIMMFDLJJOB AGFOOEIJDHF)
			{
				OGAHJJLDFAI = AGFOOEIJDHF;
				HGHOPENCABO = NGAAJDHGPCK.None;
			}

			private void FENOJMGBPFE()
			{
				if (IDOBPOOEANO != null)
				{
					IDOBPOOEANO.FLKHFKCODLD();
				}
				IDOBPOOEANO = new LMEIIECFIIF();
				IDOBPOOEANO.LPGHBBNLIFA();
				IDOBPOOEANO.Start();
				HGHOPENCABO = NGAAJDHGPCK.CollectDownloadInfo;
				long hAFKHOIKLHH = HDNNGHEFKGP(AMLCLADHJAF.Download);
				string lHEJKNAMILE = ClientConfig.ResVersion.Res.ToString();
				KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.ResourceDownload, 2, 1, lHEJKNAMILE, hAFKHOIKLHH, 0L);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
			}

			public float ALOPDJDECOA(AMLCLADHJAF DKHJAOMOBJK)
			{
				if (HDNNGHEFKGP(DKHJAOMOBJK) == 0L)
				{
					return 1f;
				}
				return Mathf.Clamp01((float)LJKJOPPPOIP(DKHJAOMOBJK) * 1f / (float)HDNNGHEFKGP(DKHJAOMOBJK));
			}

			private void KMMBFOJMMIL(object BPHHALPPCME)
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xAC*/;
			}

			[CompilerGenerated]
			private void HFJKBKIMLHO(object BPHHALPPCME)
			{
				HGHOPENCABO = NGAAJDHGPCK.CalculateDiskSpace;
				ResUtils.JOANPPBCFOH = true;
			}

			public void OFCHJEBIIKP()
			{
				KGCAGPDNPBI.OFCHJEBIIKP();
				NJCPBKPJHHB.OFCHJEBIIKP();
				PFKMEOOAHCM.Clear();
				HGHOPENCABO = NGAAJDHGPCK.None;
				NPBACPBOKOC.Clear();
				BENAPLGAFEC.GCOIBHGFMOC();
				if (IDOBPOOEANO != null)
				{
					IDOBPOOEANO.GCOIBHGFMOC();
					IDOBPOOEANO = null;
				}
				if (BBKMDHKFFBN != null)
				{
					BBKMDHKFFBN.GCOIBHGFMOC();
					BBKMDHKFFBN = null;
				}
				MessageBox.KAPHBNJOPJF();
			}

			[CompilerGenerated]
			private void CDMBFEPBICJ(object BPHHALPPCME)
			{
				JMHOINHLKKN = false;
				foreach (EAKMMDLGCNE item in NGCFAPKDJNC)
				{
					item.BKLJLGLOGDL();
				}
				NGCFAPKDJNC.Clear();
			}

			public void Update()
			{
				switch (HGHOPENCABO)
				{
				case NGAAJDHGPCK.CombinePreDownloadInfo:
					if (BBKMDHKFFBN != null)
					{
						if (BBKMDHKFFBN.EJDNGDNKGOK())
						{
							Singleton<MessageSystemEx>.Instance.SendMessage(33012u, 1f);
							BBKMDHKFFBN.GCOIBHGFMOC();
							BBKMDHKFFBN = null;
							FENOJMGBPFE();
						}
						else
						{
							float num = BBKMDHKFFBN.OIKKCBJGPPP();
							Singleton<MessageSystemEx>.Instance.SendMessage(33012u, num);
						}
					}
					break;
				case NGAAJDHGPCK.CollectDownloadInfo:
					if (IDOBPOOEANO != null && IDOBPOOEANO.EJDNGDNKGOK())
					{
						HHPPJOKGOLA();
					}
					break;
				case NGAAJDHGPCK.CheckInternetReachability:
					if (!ResUtils.JOANPPBCFOH && ResUtils.PGMMPLOMAHH())
					{
						LBFEOLIAHPE((object BPHHALPPCME) =>
						{
							HGHOPENCABO = NGAAJDHGPCK.CalculateDiskSpace;
							ResUtils.JOANPPBCFOH = true;
						});
						MPMNLLBKDDI = NGAAJDHGPCK.CalculateDiskSpace;
						HGHOPENCABO = NGAAJDHGPCK.WaitInternetPlayerInteract;
					}
					else
					{
						HGHOPENCABO = NGAAJDHGPCK.CalculateDiskSpace;
					}
					break;
				case NGAAJDHGPCK.WaitInternetPlayerInteract:
					if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)
					{
						MessageBox.KAPHBNJOPJF();
						HGHOPENCABO = MPMNLLBKDDI;
						MPMNLLBKDDI = NGAAJDHGPCK.None;
					}
					break;
				case NGAAJDHGPCK.CalculateDiskSpace:
				{
					long num2 = HDNNGHEFKGP(AMLCLADHJAF.Download) + 31457280;
					if (Singlet<PlatformLoginManager>.Instance.GetFreeDiskSpace() < num2)
					{
						string arg = ResUtils.PAPCJAMLOBH((ulong)num2);
						string content = string.Format(LanguageDataManager.Instance.GetLanguageStringContent(117L), arg);
						MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), content, null, KMMBFOJMMIL, null, -100, showCancelButton: false);
						HGHOPENCABO = NGAAJDHGPCK.WaitPlayerInteract;
					}
					else
					{
						HGHOPENCABO = NGAAJDHGPCK.StartSubUpdater;
					}
					break;
				}
				case NGAAJDHGPCK.StartSubUpdater:
					KGCAGPDNPBI.Start();
					KGCAGPDNPBI.ELHOJEHFJHP += FMKOMPIHILK;
					NJCPBKPJHHB.Start();
					NJCPBKPJHHB.ELHOJEHFJHP += FMKOMPIHILK;
					HGHOPENCABO = NGAAJDHGPCK.WaitingSubUpdaterFinish;
					Singleton<MessageSystemEx>.Instance.SendMessage(33003u, this);
					Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.UpdateResourceStart, this, null);
					break;
				case NGAAJDHGPCK.ResumeUpdate:
					KGCAGPDNPBI.EKELMLFAEFL();
					NJCPBKPJHHB.EKELMLFAEFL();
					HGHOPENCABO = NGAAJDHGPCK.WaitingSubUpdaterFinish;
					break;
				case NGAAJDHGPCK.WaitingSubUpdaterFinish:
					if (!ResUtils.JOANPPBCFOH && ResUtils.PGMMPLOMAHH())
					{
						LBFEOLIAHPE((object BPNAMLNEDMJ) =>
						{
							ResUtils.JOANPPBCFOH = true;
							HGHOPENCABO = NGAAJDHGPCK.ResumeUpdate;
						});
						KGCAGPDNPBI.FANBMNGPLKC();
						NJCPBKPJHHB.FANBMNGPLKC();
						MPMNLLBKDDI = NGAAJDHGPCK.ResumeUpdate;
						HGHOPENCABO = NGAAJDHGPCK.WaitInternetPlayerInteract;
						break;
					}
					KGCAGPDNPBI.Update();
					NJCPBKPJHHB.Update();
					if (KGCAGPDNPBI.DAICJNFOHJJ == NGAAJDHGPCK.Finish && NJCPBKPJHHB.DAICJNFOHJJ == NGAAJDHGPCK.Finish)
					{
						if (OGAHJJLDFAI.JDMEEOAMAEI.GIHKAGKCKEL.IKEKLNIMMEP)
						{
							HGHOPENCABO = NGAAJDHGPCK.Finish;
							break;
						}
						NJCPBKPJHHB.PGLAIPHJMIG();
						KGCAGPDNPBI.PGLAIPHJMIG();
						HGHOPENCABO = NGAAJDHGPCK.DeleteFile;
					}
					break;
				case NGAAJDHGPCK.DeleteFile:
					if (!BENAPLGAFEC.ACIECADOCDA)
					{
						BENAPLGAFEC.LPGHBBNLIFA(PFKMEOOAHCM);
						BENAPLGAFEC.Start();
					}
					else
					{
						BENAPLGAFEC.Update();
					}
					if (BENAPLGAFEC.EJDNGDNKGOK())
					{
						HGHOPENCABO = NGAAJDHGPCK.Finish;
					}
					break;
				case NGAAJDHGPCK.None:
				case NGAAJDHGPCK.WaitPlayerInteract:
				case NGAAJDHGPCK.DownloadFile:
				case NGAAJDHGPCK.WaitingDownloading:
				case NGAAJDHGPCK.DownloadingFinish:
				case NGAAJDHGPCK.Stop:
				case NGAAJDHGPCK.Finish:
					break;
				}
			}

			public bool GCNIACBOKAE()
			{
				return HGHOPENCABO == NGAAJDHGPCK.Finish;
			}

			private void OMJCIMPKJDP()
			{
				if (BBKMDHKFFBN != null)
				{
					BBKMDHKFFBN.GCOIBHGFMOC();
				}
				BBKMDHKFFBN = new LOFNEEHMBME();
				BBKMDHKFFBN.LPGHBBNLIFA();
				BBKMDHKFFBN.Start();
				HGHOPENCABO = NGAAJDHGPCK.CombinePreDownloadInfo;
			}

			private void LBFEOLIAHPE(MessageBoxAction JJKNCOLEFOO)
			{
				long num = HDNNGHEFKGP(AMLCLADHJAF.Download) + 31457280;
				long num2 = LJKJOPPPOIP(AMLCLADHJAF.Download);
				string arg = ResUtils.PAPCJAMLOBH((ulong)(num - num2));
				string content = string.Format(LanguageDataManager.Instance.GetLanguageStringContent(118L), arg);
				if (KBEBLHEANKM.JMCMDBIOGOP())
				{
					JJKNCOLEFOO?.Invoke(null);
				}
				else
				{
					MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), content, null, JJKNCOLEFOO, KMMBFOJMMIL);
				}
			}

			public long LJKJOPPPOIP(AMLCLADHJAF DKHJAOMOBJK)
			{
				return KGCAGPDNPBI.LJKJOPPPOIP(DKHJAOMOBJK) + NJCPBKPJHHB.LJKJOPPPOIP(DKHJAOMOBJK);
			}

			public void AFLJODDLOMB()
			{
				KGCAGPDNPBI.AFLJODDLOMB(OGAHJJLDFAI.FECPOGMBBIK);
				NJCPBKPJHHB.AFLJODDLOMB(OGAHJJLDFAI.FECPOGMBBIK);
				AHLDGDCHIPA.CPFJAFCCFLP.ALGLJDDAEGI.AFLJODDLOMB(OGAHJJLDFAI.FECPOGMBBIK);
			}
		}

		private DPOLDACLAPD IMIMGFCMLPK;

		private bool OLFDPGNJALC;

		private global::HNKLHDJFJJL<EFEHBNBJBFI> JDMEEOAMAEI;

		private string LANGJOPLPPE;

		private string FECPOGMBBIK;

		private string OKEKBCHPKAL;

		private string INDIIKJDNKN;

		private Dictionary<int, bool> PBLMGDLEIEP = new Dictionary<int, bool>();

		private INMKOKDKKMG BLGPCOCNICF;

		private string MOHDBNGJDJN;

		private string LHMKPBFNBDG;

		private int IHFFCGPJCBC = 10;

		private void BBHCPMDPJDA()
		{
			string languageStringContent = LanguageDataManager.Instance.GetLanguageStringContent(127L);
			string languageStringContent2 = LanguageDataManager.Instance.GetLanguageStringContent(128L);
			string oGILELNBMAJ = string.Empty;
			if (KBEBLHEANKM.LHPJEEKKJCE())
			{
				oGILELNBMAJ = LanguageDataManager.Instance.GetLanguageStringContent(130L);
			}
			int oAFFHIBOMCD = 2;
			if (KBEBLHEANKM.BAJCCPMCAIN())
			{
				DHNFFOLHJJI(2);
				return;
			}
			DACMDOIHHDK.FJCKNDEFDKB(languageStringContent, languageStringContent2, oGILELNBMAJ, (int JFDBEBMJNEE) =>
			{
				int num = 0;
				switch (JFDBEBMJNEE)
				{
				case 1:
					num = 0;
					break;
				case 2:
					num = 1;
					break;
				case 3:
					num = 2;
					break;
				}
				Singleton<AccountNetCmdHandler>.Instance.FMGODIJHCAL = num;
				DEPEKEPCFHD();
				KFKAAODFDAO kFKAAODFDAO2 = new KFKAAODFDAO(PHLOHBPOEOA.LanguageSelection, num, 2, "0", 0L, 0L);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO2);
			}, oAFFHIBOMCD);
			KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.LanguageSelection, 0, 1, "0", 0L, 0L);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			FECPOGMBBIK = Path.Combine(LANGJOPLPPE, FFHMEDHDOCG.MKPLGHLIBOA).TrimEnd('/');
			if (!Directory.Exists(FECPOGMBBIK))
			{
				Directory.CreateDirectory(FECPOGMBBIK);
			}
			OKEKBCHPKAL = Path.Combine(LANGJOPLPPE, "Version_D.txt");
			INDIIKJDNKN = Path.Combine(LANGJOPLPPE, "Version_D1.txt");
			if (File.Exists(OKEKBCHPKAL))
			{
				File.Delete(OKEKBCHPKAL);
			}
			if (File.Exists(INDIIKJDNKN))
			{
				File.Delete(INDIIKJDNKN);
			}
			BLGPCOCNICF.AFLJODDLOMB();
			HEJCIMGNHCH updateSource = ResUpdateConfig.Instance.updateSource;
			if (updateSource != HEJCIMGNHCH.E_Addressable_RemoteAB)
			{
				EINLOHBPEGO();
				return;
			}
			CriWareAudioController.AHBMKBDJNLE();
			Singleton<MessageSystemEx>.Instance.SendMessage(35016u, this);
			Singleton<AHLDGDCHIPA>.Instance.GGMBBFPLMHH();
			if (CDANONPBCKD())
			{
				BBHCPMDPJDA();
			}
			else
			{
				DEPEKEPCFHD();
			}
		}

		private bool CDANONPBCKD()
		{
			return !GameSettingConfig.CheckHasAttribute("AvgVoiceKey");
		}

		public PIMMFDLJJOB()
		{
			BLGPCOCNICF = new INMKOKDKKMG(this);
		}

		public override void FAGHHFMMNLH(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP)
		{
			base.FAGHHFMMNLH(FFFGAJGEOLP);
			LANGJOPLPPE = FFHMEDHDOCG.AFCJHBHEIOE();
			JDMEEOAMAEI = FFFGAJGEOLP;
		}

		private void KFCCBLDDHFB()
		{
			BLGPCOCNICF.AFLJODDLOMB();
			OLFDPGNJALC = false;
			ONCFGBFHMOE();
			GameSettingConfig.SetString("LastDownloadResVersion", ResUtils.JOGKGHGHEOG());
			INKFJBEFCKE();
		}

		private void DEPEKEPCFHD()
		{
			if (!ResUtils.OGPNCKGPGKO())
			{
				EINLOHBPEGO();
			}
			else if (KBEBLHEANKM.JMCMDBIOGOP() && HJFGOEOCNJO())
			{
				CHAAGAFGMHJ();
			}
			else
			{
				INKFJBEFCKE();
			}
		}

		private string BMDFBCCIKLO(string FMBBPDFFBOA, int HNHNIDJHOGL, bool JJBNPCKNPAH)
		{
			//IL_000b: Invalid comparison between Unknown and I8
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				if ((long)/*Error near IL_0010: Stack underflow*/ < -1676685653058255545L)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0010: Invalid branch target*/;
			}
			if ((int)/*Error near IL_001f: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_001f: Invalid branch target*/;
		}

		private void OCONAMDCBCD()
		{
			if (PBLMGDLEIEP.Count == 0)
			{
				Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI -= NGEHDDFHPIM;
				Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH -= FMKOMPIHILK;
				Singleton<ILGCDGNEIGJ>.Instance.JLJIONOJOGA -= MIAJAGKKPNG;
				BLGPCOCNICF.Start();
			}
		}

		private void FMKOMPIHILK(object KLEKEKBHFIK, ADFCBOHJHDB ILCDDLDDHCM)
		{
			if (!PBLMGDLEIEP.ContainsKey(ILCDDLDDHCM.ADKKCCMNPCJ))
			{
				return;
			}
			if (PBLMGDLEIEP.get_Item(ILCDDLDDHCM.ADKKCCMNPCJ))
			{
				PBLMGDLEIEP.Remove(ILCDDLDDHCM.ADKKCCMNPCJ);
				OCONAMDCBCD();
				return;
			}
			Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI -= NGEHDDFHPIM;
			Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH -= FMKOMPIHILK;
			Singleton<ILGCDGNEIGJ>.Instance.JLJIONOJOGA -= MIAJAGKKPNG;
			MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(107L), null, (object BLBAOLKJKLI) =>
			{
				OBOONDNMPED<PIMMFDLJJOB>(JDMEEOAMAEI);
			}, null, -100, showCancelButton: false);
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, global::LKIEDBJHDOG<EFEHBNBJBFI> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			BLGPCOCNICF.OFCHJEBIIKP();
			Singleton<MessageSystemEx>.Instance.SendMessage(35018u, "");
			Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI -= NGEHDDFHPIM;
			Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH -= FMKOMPIHILK;
			Singleton<ILGCDGNEIGJ>.Instance.JLJIONOJOGA -= MIAJAGKKPNG;
			PBLMGDLEIEP.Clear();
			DACMDOIHHDK.ENGADFKMDHK();
			if (File.Exists(OKEKBCHPKAL))
			{
				File.Delete(OKEKBCHPKAL);
			}
			if (File.Exists(INDIIKJDNKN))
			{
				File.Delete(INDIIKJDNKN);
			}
		}

		public void ONCFGBFHMOE()
		{
			IMIMGFCMLPK?.GCOIBHGFMOC();
			IMIMGFCMLPK = null;
		}

		private void NGEHDDFHPIM(object KLEKEKBHFIK, KKLHGHOHIFL ILCDDLDDHCM)
		{
			if (PBLMGDLEIEP.ContainsKey(ILCDDLDDHCM.ADKKCCMNPCJ))
			{
				PBLMGDLEIEP.Remove(ILCDDLDDHCM.ADKKCCMNPCJ);
				OCONAMDCBCD();
			}
		}

		private void EINLOHBPEGO()
		{
			OBOONDNMPED<LFHCKMGBEEO>(JDMEEOAMAEI);
		}

		public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
		{
			base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
			if (OLFDPGNJALC)
			{
				AMIHIGMDNDE();
			}
			if (BLGPCOCNICF.GCNIACBOKAE())
			{
				ResUtils.OFPOMFIEMHO = false;
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.UpdateResourceEnd, BLGPCOCNICF, null);
				string value = ResUtils.JOGKGHGHEOG();
				GameSettingConfig.SetString("CacheResVersion", value);
				BLGPCOCNICF.OFCHJEBIIKP();
				ResUtils.MMJKOOIKFBA(ResUtils.HMHJCNKKCLJ.Res, DCNCKLOKFJM: true);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.onUpdateResourceReYunSDk, null, null);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.OverSeaUpdateRes, null, null);
				long hAFKHOIKLHH = BLGPCOCNICF.HDNNGHEFKGP(AMLCLADHJAF.Download);
				string lHEJKNAMILE = ClientConfig.ResVersion.Res.ToString();
				KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.ResourceDownload, 2, 3, lHEJKNAMILE, hAFKHOIKLHH, 0L, 100);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
				EINLOHBPEGO();
			}
			else
			{
				BLGPCOCNICF.Update();
				long num = BLGPCOCNICF.HDNNGHEFKGP(AMLCLADHJAF.Download);
				long num2 = BLGPCOCNICF.LJKJOPPPOIP(AMLCLADHJAF.Download);
				float num3 = 0f;
				if (num > 0)
				{
					num3 = (float)num2 * 1f / (float)num * 100f;
				}
				if (num3 > (float)IHFFCGPJCBC)
				{
					string lHEJKNAMILE2 = ClientConfig.ResVersion.Res.ToString();
					KFKAAODFDAO kFKAAODFDAO2 = new KFKAAODFDAO(PHLOHBPOEOA.ResourceDownload, 2, 2, lHEJKNAMILE2, num, 0L, Mathf.CeilToInt(num3));
					Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO2);
					IHFFCGPJCBC += 10;
				}
			}
		}

		private bool HJFGOEOCNJO()
		{
			if (GameSettingConfig.GetString("LastDownloadResVersion", "0") == ResUtils.JOGKGHGHEOG())
			{
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		private void DHNFFOLHJJI(int JFDBEBMJNEE)
		{
			int num = 0;
			switch (JFDBEBMJNEE)
			{
			case 1:
				num = 0;
				break;
			case 2:
				num = 1;
				break;
			case 3:
				num = 2;
				break;
			}
			Singleton<AccountNetCmdHandler>.Instance.FMGODIJHCAL = num;
			DEPEKEPCFHD();
			KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.LanguageSelection, num, 2, "0", 0L, 0L);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
		}

		private void MIAJAGKKPNG(object KLEKEKBHFIK, OKFFFBBGEJI ILCDDLDDHCM)
		{
		}

		private void INKFJBEFCKE()
		{
			MOHDBNGJDJN = $"{FFHMEDHDOCG.BHGBKIDALJL()}{FFHMEDHDOCG.MKPLGHLIBOA}{ClientConfig.ResVersion.Res}";
			LHMKPBFNBDG = FFHMEDHDOCG.BHGBKIDALJL() + FFHMEDHDOCG.MKPLGHLIBOA;
			string bACMMHGFDBC = BMDFBCCIKLO(MOHDBNGJDJN, -1, JJBNPCKNPAH: false);
			Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI += NGEHDDFHPIM;
			Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH += FMKOMPIHILK;
			Singleton<ILGCDGNEIGJ>.Instance.JLJIONOJOGA += MIAJAGKKPNG;
			PBLMGDLEIEP.Add(Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(OKEKBCHPKAL, bACMMHGFDBC), value: false);
			if (GFVersion.TryParse(GameSettingConfig.GetString("CacheResVersion"), out var result))
			{
				string bACMMHGFDBC2 = BMDFBCCIKLO(MOHDBNGJDJN, result.Res, JJBNPCKNPAH: true);
				PBLMGDLEIEP.Add(Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(INDIIKJDNKN, bACMMHGFDBC2), value: true);
			}
			string bACMMHGFDBC3 = MOHDBNGJDJN + "/Version_Ex1.bin";
			string gIEGOFCNHIO = Path.Combine(LANGJOPLPPE, "Version_Ex1.bin");
			int key = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(gIEGOFCNHIO, bACMMHGFDBC3);
			PBLMGDLEIEP.Add(key, value: true);
			Singleton<MessageSystemEx>.Instance.SendMessage(35005u, LanguageDataManager.Instance.GetLanguageStringContent(19L));
			ResUtils.MMJKOOIKFBA(ResUtils.HMHJCNKKCLJ.Res, DCNCKLOKFJM: false);
		}

		[CompilerGenerated]
		private void KPPODOMEHPP(object BLBAOLKJKLI)
		{
			OBOONDNMPED<PIMMFDLJJOB>(JDMEEOAMAEI);
		}

		private void AMIHIGMDNDE()
		{
			if (IMIMGFCMLPK != null && (IMIMGFCMLPK.EJDNGDNKGOK() || IMIMGFCMLPK.BEHJPHMPDJJ()))
			{
				KFCCBLDDHFB();
			}
		}

		private void CHAAGAFGMHJ()
		{
			if (IMIMGFCMLPK != null)
			{
				IMIMGFCMLPK.GCOIBHGFMOC();
			}
			OLFDPGNJALC = true;
			IMIMGFCMLPK = new DPOLDACLAPD();
			string fECPOGMBBIK = FECPOGMBBIK;
			IMIMGFCMLPK.LPGHBBNLIFA(fECPOGMBBIK, null);
			IMIMGFCMLPK.Start();
		}
	}

	public enum AMLCLADHJAF
	{
		Download,
		Unzip,
		Count
	}

	public interface OLLBPPGBNME
	{
		long HDNNGHEFKGP(AMLCLADHJAF DKHJAOMOBJK);

		long LJKJOPPPOIP(AMLCLADHJAF DKHJAOMOBJK);

		float ALOPDJDECOA(AMLCLADHJAF DKHJAOMOBJK);
	}

	private class LFHCKMGBEEO : global::LKIEDBJHDOG<EFEHBNBJBFI>
	{
		private enum JBLLPBKMNNH
		{
			None,
			Down,
			UnZip,
			Move,
			Delete
		}

		private global::HNKLHDJFJJL<EFEHBNBJBFI> JDMEEOAMAEI;

		private EventComponent KKKFKGHONJE;

		private JBLLPBKMNNH DCNCKLOKFJM;

		private FDAEKMLKGOD JIJNKPDJIHF;

		private DPOLDACLAPD CONCEPMBGMO;

		private CPBOLFEIILJ PHILDEEHBJB;

		private ulong IGEOBBMOOBJ;

		private Dictionary<string, string> IMOLHOPGPPO = new Dictionary<string, string>();

		private bool BKEMKIHAHFH;

		private string HIPLANLFJPK = "bk_stc_pb.zip";

		private int OIIGNLCFFFG;

		private bool JDOBIODOOLN;

		[CompilerGenerated]
		private void OGILCCPPLAC(object BLBAOLKJKLI)
		{
			OBOONDNMPED<LFHCKMGBEEO>(JDMEEOAMAEI);
		}

		[CompilerGenerated]
		private void FLMFPDOAFPB(object BLBAOLKJKLI)
		{
			OBOONDNMPED<LFHCKMGBEEO>(JDMEEOAMAEI);
		}

		private void IDMPJCPJKPB()
		{
			MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(103L), LanguageDataManager.Instance.GetLanguageStringContent(111L), null, (object BLBAOLKJKLI) =>
			{
				OBOONDNMPED<LFHCKMGBEEO>(JDMEEOAMAEI);
			}, null, -100, showCancelButton: false);
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			DCNCKLOKFJM = JBLLPBKMNNH.None;
			if (!ResUtils.HINKOMFKEFD())
			{
				DJJAPBCFOKB();
			}
			else
			{
				AKPNGBCFFBN();
			}
		}

		private void DLJEABLNEFF()
		{
			if (PHILDEEHBJB == null)
			{
				return;
			}
			if (PHILDEEHBJB.EPHBNOHLNLO() && !BKEMKIHAHFH)
			{
				IGEOBBMOOBJ = PHILDEEHBJB.EKLEGKFHHJK();
				BKEMKIHAHFH = true;
				JDOBIODOOLN = true;
				string stcTableVersion = ClientConfig.StcTableVersion;
				KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.ResourceDownload, 3, 1, stcTableVersion, (long)IGEOBBMOOBJ, 0L);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
			}
			if (IMOLHOPGPPO.Count == 0)
			{
				string languageStringContent = LanguageDataManager.Instance.GetLanguageStringContent(19L);
				IMOLHOPGPPO.Add("msg", languageStringContent);
				IMOLHOPGPPO.Add("percent", "0");
				IMOLHOPGPPO.Add("size", "0");
				IMOLHOPGPPO.Add("speed", "0");
			}
			IMOLHOPGPPO.set_Item("percent", PHILDEEHBJB.ALOPDJDECOA().ToString());
			IMOLHOPGPPO.set_Item("size", ((float)IGEOBBMOOBJ * 1f).ToString());
			IMOLHOPGPPO.set_Item("speed", PHILDEEHBJB.KPHLGPELAPL().ToString());
			Singleton<MessageSystemEx>.Instance.SendMessage(35006u, IMOLHOPGPPO);
			if (JDOBIODOOLN)
			{
				float num = PHILDEEHBJB.ALOPDJDECOA();
				if (num > (float)OIIGNLCFFFG)
				{
					string stcTableVersion2 = ClientConfig.StcTableVersion;
					KFKAAODFDAO kFKAAODFDAO2 = new KFKAAODFDAO(PHLOHBPOEOA.ResourceDownload, 3, 2, stcTableVersion2, (long)IGEOBBMOOBJ, 0L, Mathf.CeilToInt(num));
					Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO2);
					OIIGNLCFFFG += 10;
				}
			}
		}

		private void DBHGCFLIAON()
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(35008u, LanguageDataManager.Instance.GetLanguageStringContent(20L));
			string path = FFHMEDHDOCG.DDEILPGDLMM().TrimEnd('/');
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			DCNCKLOKFJM = JBLLPBKMNNH.Delete;
			LKPKEOCIFAI.GCOIBHGFMOC();
			CONCEPMBGMO = new DPOLDACLAPD();
			CONCEPMBGMO.LPGHBBNLIFA(FFHMEDHDOCG.DDEILPGDLMM().TrimEnd('/'), new string[2] { "LangPackageTable", "bk_stc_pb" });
			CONCEPMBGMO.Start();
		}

		private void HMJEBHHMAPF()
		{
			DCNCKLOKFJM = JBLLPBKMNNH.UnZip;
			string text = FFHMEDHDOCG.DDEILPGDLMM().TrimEnd('/');
			string fBIHLBMACFJ = Path.Combine(text, HIPLANLFJPK);
			JIJNKPDJIHF = FDAEKMLKGOD.CPHAJOBJLKL(fBIHLBMACFJ, text);
			JIJNKPDJIHF.Start();
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, global::LKIEDBJHDOG<EFEHBNBJBFI> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			JIJNKPDJIHF?.OFCHJEBIIKP();
			JIJNKPDJIHF = null;
			CONCEPMBGMO?.GCOIBHGFMOC();
			CONCEPMBGMO = null;
			PHILDEEHBJB?.GCOIBHGFMOC();
			PHILDEEHBJB = null;
			DCNCKLOKFJM = JBLLPBKMNNH.None;
			BKEMKIHAHFH = false;
			OIIGNLCFFFG = 0;
			JDOBIODOOLN = false;
		}

		private void AKPNGBCFFBN()
		{
			if (PHILDEEHBJB != null)
			{
				PHILDEEHBJB.GCOIBHGFMOC();
			}
			ResUtils.MMJKOOIKFBA(ResUtils.HMHJCNKKCLJ.Table, DCNCKLOKFJM: false);
			PHILDEEHBJB = new CPBOLFEIILJ();
			PHILDEEHBJB.LPGHBBNLIFA();
			PHILDEEHBJB.Start();
			DCNCKLOKFJM = JBLLPBKMNNH.Down;
		}

		private void FHLDGJDLMMB()
		{
			MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(107L), null, (object BLBAOLKJKLI) =>
			{
				OBOONDNMPED<LFHCKMGBEEO>(JDMEEOAMAEI);
			}, null, -100, showCancelButton: false);
		}

		private void HLCJAOIMGLC()
		{
			DCNCKLOKFJM = JBLLPBKMNNH.None;
			JIJNKPDJIHF?.OFCHJEBIIKP();
			MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(116L), null, (object BLBAOLKJKLI) =>
			{
				OBOONDNMPED<LFHCKMGBEEO>(JDMEEOAMAEI);
			}, null, -100, showCancelButton: false);
		}

		[CompilerGenerated]
		private void ECINJKFHHNI(object BLBAOLKJKLI)
		{
			OBOONDNMPED<LFHCKMGBEEO>(JDMEEOAMAEI);
		}

		public override void FAGHHFMMNLH(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP)
		{
			base.FAGHHFMMNLH(FFFGAJGEOLP);
			JDMEEOAMAEI = FFFGAJGEOLP;
		}

		public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EFEHBNBJBFI> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
		{
			base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
			if (DCNCKLOKFJM == JBLLPBKMNNH.UnZip)
			{
				if (JIJNKPDJIHF.BFNMHCFDELN == FDAEKMLKGOD.ONHKAFMNPJM.Error)
				{
					HLCJAOIMGLC();
					DCNCKLOKFJM = JBLLPBKMNNH.None;
				}
				else if (JIJNKPDJIHF.BFNMHCFDELN == FDAEKMLKGOD.ONHKAFMNPJM.Success)
				{
					HCMFNPJBGBA();
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(35009u, JIJNKPDJIHF.ALOPDJDECOA() * 100f);
				}
			}
			else if (DCNCKLOKFJM == JBLLPBKMNNH.Delete)
			{
				if (CONCEPMBGMO.EJDNGDNKGOK())
				{
					HMJEBHHMAPF();
				}
				else if (CONCEPMBGMO.BEHJPHMPDJJ())
				{
					HLCJAOIMGLC();
					DCNCKLOKFJM = JBLLPBKMNNH.None;
				}
			}
			else if (DCNCKLOKFJM == JBLLPBKMNNH.Down)
			{
				if (PHILDEEHBJB != null && PHILDEEHBJB.EJDNGDNKGOK())
				{
					DBHGCFLIAON();
				}
				else if (PHILDEEHBJB != null && PHILDEEHBJB.OAGAIHHCNLB())
				{
					DCNCKLOKFJM = JBLLPBKMNNH.None;
					FHLDGJDLMMB();
				}
				else
				{
					DLJEABLNEFF();
				}
			}
		}

		private void DJJAPBCFOKB()
		{
			OBOONDNMPED<OPJEMFAGLFN>(JDMEEOAMAEI);
		}

		private void HCMFNPJBGBA()
		{
			ResUtils.MMJKOOIKFBA(ResUtils.HMHJCNKKCLJ.Table, DCNCKLOKFJM: true);
			Singleton<MessageSystemEx>.Instance.SendMessage(35009u, 100f);
			GameSettingConfig.SetString("StcTableVersion", ClientConfig.StcTableVersion);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.UpdateStcTableEnd, IGEOBBMOOBJ, null);
			string path = Path.Combine(FFHMEDHDOCG.DDEILPGDLMM().TrimEnd('/'), HIPLANLFJPK);
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			string stcTableVersion = ClientConfig.StcTableVersion;
			KFKAAODFDAO kFKAAODFDAO = new KFKAAODFDAO(PHLOHBPOEOA.ResourceDownload, 3, 3, stcTableVersion, (long)IGEOBBMOOBJ, 0L, 100);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.AppStartFunnelLog, null, kFKAAODFDAO);
			DJJAPBCFOKB();
		}
	}

	private global::KNKMJFCBJNF<EFEHBNBJBFI> AMDENPJBNDF;

	[CompilerGenerated]
	private bool MJFOMMLLENN__BackingField;

	[CompilerGenerated]
	private bool AILAMDDHJBI__BackingField;

	public bool LCDONIPIMKF
	{
		[CompilerGenerated]
		get
		{
			return MJFOMMLLENN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MJFOMMLLENN__BackingField = value;
		}
	}

	public bool IKEKLNIMMEP
	{
		[CompilerGenerated]
		get
		{
			return AILAMDDHJBI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AILAMDDHJBI__BackingField = value;
		}
	}

	public void GCOIBHGFMOC()
	{
		AMDENPJBNDF.KDJGOAOGOLM();
	}

	public EFEHBNBJBFI()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(33000u, LGFKEAMAGPL);
		AMDENPJBNDF = global::KNKMJFCBJNF<EFEHBNBJBFI>.CPHAJOBJLKL("GameProcess", this, new NHNOKJAOKPA(), new IGHGIOLPFNC(), new PENIEDPDLCD(), new MNHDGEILLAC(), new ALODEPPPBLL(), new BNLLICBPLBK(), new LFHCKMGBEEO(), new PIMMFDLJJOB(), new DCDACEEPBOG(), new IFJKDHJCJCH(), new HIDPMNNMBIP(), new BEMMGEJEPGL(), new AJMDLLLMFCC(), new MDONALLLDBB(), new OPJEMFAGLFN(), new BKHEJNDCIGJ(), new FCODILHNPLF(), new PBMJKFCFEDE());
		AMDENPJBNDF.Start<IGHGIOLPFNC>();
	}

	public void Update()
	{
		AMDENPJBNDF.Update(Time.deltaTime, Time.unscaledDeltaTime);
	}

	private void LGFKEAMAGPL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		AMDENPJBNDF.LNIBOOHEIAD.GetType();
		int eBIKBKEKOHI = (int)IHIJNGMLPPK.PGLIFEADPLM;
		AMDENPJBNDF.CLOIGAPKOJL(null, eBIKBKEKOHI, IHIJNGMLPPK);
	}
}
