using System;
using System.Collections.Generic;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using GF2.RichMan;
using LogEngine;

public class AIMDECDAPLD : global::FKNEGCCBBKM<AIMDECDAPLD>
{
	private const string JENLGIFNMBN = "_RichMan_Report";

	public List<RichManReport> PLPFBHCIKGN;

	private void PDNAJFFBJCG(List<int> IMBDBDFDNLH, ref Tuple<int, string> PLDNADKNAIA)
	{
		if (IMBDBDFDNLH.Count == 2)
		{
			string format = HOMJKCMHFCE.OEFJKLGKDEC(410236);
			EKKKHKMDFCI eKKKHKMDFCI = Singleton<KMLMIFNHHKP>.Instance.JOICIHLOJPC((uint)IMBDBDFDNLH.get_Item(1));
			if (eKKKHKMDFCI == null)
			{
				eKKKHKMDFCI = Singleton<KMLMIFNHHKP>.Instance.FIMDIFKNOJP((uint)IMBDBDFDNLH.get_Item(1));
			}
			string arg = "";
			if (eKKKHKMDFCI != null)
			{
				arg = LKPKEOCIFAI.FEMOLGDFHJI.GetDataById((long)eKKKHKMDFCI.DKHGHIBLNED).MOLMKCBPIAH.EFBNCCHMFCE;
			}
			PLDNADKNAIA = Tuple.Create(IMBDBDFDNLH.get_Item(0), string.Format(format, arg));
		}
	}

	private void NOIGBEAOKOH(List<int> IMBDBDFDNLH, ref Tuple<int, string> PLDNADKNAIA)
	{
		if (IMBDBDFDNLH.Count == 2)
		{
			string format = HOMJKCMHFCE.OEFJKLGKDEC(410242);
			OAOJAPKLNJB dataById = LKPKEOCIFAI.HKOGCJJHNOJ.GetDataById(IMBDBDFDNLH.get_Item(1));
			PLDNADKNAIA = Tuple.Create(IMBDBDFDNLH.get_Item(0), string.Format(format, dataById.GDPKCKNNJFG.EFBNCCHMFCE));
		}
	}

	private void NGDNNJKFHKG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LAPEEEBLNEP iDMNDPMGNJD = (LAPEEEBLNEP)DKMPBDOFJNA.PGLIFEADPLM;
		List<int> dLMELAFLEDO = (List<int>)DKMPBDOFJNA.NGKDJOAJPGD;
		RichManReport item = new RichManReport(iDMNDPMGNJD, dLMELAFLEDO);
		PLPFBHCIKGN.Add(item);
	}

	private void EKKIHODLACP(List<int> IMBDBDFDNLH, ref Tuple<int, string> PLDNADKNAIA)
	{
		if (IMBDBDFDNLH.Count == 2)
		{
			string format = HOMJKCMHFCE.OEFJKLGKDEC(410246);
			PLLDEKBIMMH dataById = LKPKEOCIFAI.DNLIBCMOBHI.GetDataById(IMBDBDFDNLH.get_Item(1));
			HCPMEFFIMNA dataById2 = LKPKEOCIFAI.MCICFOEIDJE.GetDataById(dataById.AIGDKNCFJMJ[0]);
			PLDNADKNAIA = Tuple.Create(IMBDBDFDNLH.get_Item(0), string.Format(format, dataById2.LOFOELMBDBM.EFBNCCHMFCE));
		}
	}

	private void AECMENPFOEL(List<int> IMBDBDFDNLH, ref Tuple<int, string> PLDNADKNAIA)
	{
		if (IMBDBDFDNLH.Count == 2)
		{
			string format = HOMJKCMHFCE.OEFJKLGKDEC(410241);
			PLLDEKBIMMH dataById = LKPKEOCIFAI.DNLIBCMOBHI.GetDataById(IMBDBDFDNLH.get_Item(1));
			HCPMEFFIMNA dataById2 = LKPKEOCIFAI.MCICFOEIDJE.GetDataById(dataById.AIGDKNCFJMJ[0]);
			PLDNADKNAIA = Tuple.Create(IMBDBDFDNLH.get_Item(0), string.Format(format, dataById2.LOFOELMBDBM.EFBNCCHMFCE));
		}
	}

	private void FDNNPGGAKOE(List<int> IMBDBDFDNLH, ref Tuple<int, string> PLDNADKNAIA)
	{
		if (IMBDBDFDNLH.Count == 2)
		{
			string format = HOMJKCMHFCE.OEFJKLGKDEC(410237);
			PLDNADKNAIA = Tuple.Create(IMBDBDFDNLH.get_Item(0), string.Format(format, IMBDBDFDNLH.get_Item(1)));
		}
	}

	private void JKLMEKIJCJI(List<int> IMBDBDFDNLH, ref Tuple<int, string> PLDNADKNAIA)
	{
		if (IMBDBDFDNLH.Count == 1)
		{
			string item = HOMJKCMHFCE.OEFJKLGKDEC(594007);
			PLDNADKNAIA = Tuple.Create(IMBDBDFDNLH.get_Item(0), item);
		}
	}

	private void NJCKDFEFOCG(List<int> IMBDBDFDNLH, ref Tuple<int, string> PLDNADKNAIA)
	{
		if (IMBDBDFDNLH.Count == 3)
		{
			string format = HOMJKCMHFCE.OEFJKLGKDEC(410238);
			CJMBDJDMAII dataById = LKPKEOCIFAI.EKGPIOGKFNM.GetDataById(IMBDBDFDNLH.get_Item(1));
			PLDNADKNAIA = Tuple.Create(IMBDBDFDNLH.get_Item(0), string.Format(format, dataById.LOFOELMBDBM.EFBNCCHMFCE, IMBDBDFDNLH.get_Item(2)));
		}
	}

	private void JHBLMEBAAOH(List<int> IMBDBDFDNLH, ref Tuple<int, string> PLDNADKNAIA)
	{
		if (IMBDBDFDNLH.Count == 2)
		{
			string format = HOMJKCMHFCE.OEFJKLGKDEC(410250);
			OAOJAPKLNJB dataById = LKPKEOCIFAI.HKOGCJJHNOJ.GetDataById(IMBDBDFDNLH.get_Item(1));
			PLDNADKNAIA = Tuple.Create(IMBDBDFDNLH.get_Item(0), string.Format(format, dataById.GDPKCKNNJFG.EFBNCCHMFCE));
		}
	}

	private void PJDMADLOFIE(List<int> IMBDBDFDNLH, ref Tuple<int, string> PLDNADKNAIA)
	{
		if (IMBDBDFDNLH.Count == 1)
		{
			string format = HOMJKCMHFCE.OEFJKLGKDEC(410234);
			PLDNADKNAIA = Tuple.Create(-1, string.Format(format, IMBDBDFDNLH.get_Item(0)));
		}
	}

	private void IMFLNFAAOLG(List<int> IMBDBDFDNLH, ref Tuple<int, string> PLDNADKNAIA)
	{
		if (IMBDBDFDNLH.Count == 3)
		{
			string format = HOMJKCMHFCE.OEFJKLGKDEC(410240);
			string text = "";
			PLDNADKNAIA = Tuple.Create(item2: string.Format(format, (IMBDBDFDNLH.get_Item(1) != 0) ? LKPKEOCIFAI.LOLLALCNDDC.GetDataById(IMBDBDFDNLH.get_Item(1)).LOFOELMBDBM.EFBNCCHMFCE : BPEABJHNNOE.IKJIJPGMOGH(), IMBDBDFDNLH.get_Item(2)), item1: IMBDBDFDNLH.get_Item(0));
		}
	}

	public Tuple<int, string> IDHLHBMIKPH(LAPEEEBLNEP JJHIEGJDPCP, List<int> IMBDBDFDNLH)
	{
		Tuple<int, string> PLDNADKNAIA = Tuple.Create(-1, "");
		switch (JJHIEGJDPCP)
		{
		case LAPEEEBLNEP.Round:
			PJDMADLOFIE(IMBDBDFDNLH, ref PLDNADKNAIA);
			break;
		case LAPEEEBLNEP.StayGrid:
			PDNAJFFBJCG(IMBDBDFDNLH, ref PLDNADKNAIA);
			break;
		case LAPEEEBLNEP.BasicScore:
			FDNNPGGAKOE(IMBDBDFDNLH, ref PLDNADKNAIA);
			break;
		case LAPEEEBLNEP.GameEventScore:
			NJCKDFEFOCG(IMBDBDFDNLH, ref PLDNADKNAIA);
			break;
		case LAPEEEBLNEP.LuckyEventScore:
			AINKBKFGPIJ(IMBDBDFDNLH, ref PLDNADKNAIA);
			break;
		case LAPEEEBLNEP.LootScore:
			IMFLNFAAOLG(IMBDBDFDNLH, ref PLDNADKNAIA);
			break;
		case LAPEEEBLNEP.TakeCard:
			AECMENPFOEL(IMBDBDFDNLH, ref PLDNADKNAIA);
			break;
		case LAPEEEBLNEP.BuildEvent:
			NOIGBEAOKOH(IMBDBDFDNLH, ref PLDNADKNAIA);
			break;
		case LAPEEEBLNEP.TakeOverBuild:
			IKGNONELPOD(IMBDBDFDNLH, ref PLDNADKNAIA);
			break;
		case LAPEEEBLNEP.ChangeBuild:
			DHOCNNKFEBK(IMBDBDFDNLH, ref PLDNADKNAIA);
			break;
		case LAPEEEBLNEP.UseCard:
			EKKIHODLACP(IMBDBDFDNLH, ref PLDNADKNAIA);
			break;
		case LAPEEEBLNEP.TriggerCard:
			MEBFFFODJKA(IMBDBDFDNLH, ref PLDNADKNAIA);
			break;
		case LAPEEEBLNEP.TriggerBuildScore:
			EPDAODAGONJ(IMBDBDFDNLH, ref PLDNADKNAIA);
			break;
		case LAPEEEBLNEP.TriggerBuildExtra:
			JHBLMEBAAOH(IMBDBDFDNLH, ref PLDNADKNAIA);
			break;
		case LAPEEEBLNEP.TriggerBuildLost:
			KHIECIOCCBN(IMBDBDFDNLH, ref PLDNADKNAIA);
			break;
		case LAPEEEBLNEP.PunishScore:
			GPNBGGGLBEC(IMBDBDFDNLH, ref PLDNADKNAIA);
			break;
		case LAPEEEBLNEP.HiddenMap:
			JKLMEKIJCJI(IMBDBDFDNLH, ref PLDNADKNAIA);
			break;
		}
		return PLDNADKNAIA;
	}

	private void KHIECIOCCBN(List<int> IMBDBDFDNLH, ref Tuple<int, string> PLDNADKNAIA)
	{
		if (IMBDBDFDNLH.Count == 4)
		{
			string format = HOMJKCMHFCE.OEFJKLGKDEC(410251);
			OAOJAPKLNJB dataById = LKPKEOCIFAI.HKOGCJJHNOJ.GetDataById(IMBDBDFDNLH.get_Item(1));
			string arg = BPEABJHNNOE.CELGMLELLNG((uint)IMBDBDFDNLH.get_Item(2));
			PLDNADKNAIA = Tuple.Create(IMBDBDFDNLH.get_Item(0), string.Format(format, dataById.GDPKCKNNJFG.EFBNCCHMFCE, arg, IMBDBDFDNLH.get_Item(3)));
		}
	}

	private void EPDAODAGONJ(List<int> IMBDBDFDNLH, ref Tuple<int, string> PLDNADKNAIA)
	{
		if (IMBDBDFDNLH.Count == 3)
		{
			string format = HOMJKCMHFCE.OEFJKLGKDEC(410248);
			OAOJAPKLNJB dataById = LKPKEOCIFAI.HKOGCJJHNOJ.GetDataById(IMBDBDFDNLH.get_Item(1));
			PLDNADKNAIA = Tuple.Create(IMBDBDFDNLH.get_Item(0), string.Format(format, dataById.GDPKCKNNJFG.EFBNCCHMFCE, IMBDBDFDNLH.get_Item(2)));
		}
	}

	private void GKOPFBLMLKG()
	{
		string text = GameSettingConfig.GetString(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_RichMan_Report");
		LoggerHelper.Info("[RichMan] LocalReport:" + text);
		if (string.IsNullOrEmpty(text))
		{
			PLPFBHCIKGN = new List<RichManReport>();
			return;
		}
		PLPFBHCIKGN = new List<RichManReport>();
		string[] array = text.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(',');
			LAPEEEBLNEP iDMNDPMGNJD = LAPEEEBLNEP.None;
			List<int> list = new List<int>();
			for (int j = 0; j < array2.Length; j++)
			{
				if (j == 0)
				{
					iDMNDPMGNJD = (LAPEEEBLNEP)int.Parse(array2[j]);
				}
				else
				{
					list.Add(int.Parse(array2[j]));
				}
			}
			RichManReport item = new RichManReport(iDMNDPMGNJD, list);
			PLPFBHCIKGN.Add(item);
		}
	}

	private void GPNBGGGLBEC(List<int> IMBDBDFDNLH, ref Tuple<int, string> PLDNADKNAIA)
	{
		if (IMBDBDFDNLH.Count == 1)
		{
			string format = HOMJKCMHFCE.OEFJKLGKDEC(410235);
			PLDNADKNAIA = Tuple.Create(-1, string.Format(format, IMBDBDFDNLH.get_Item(0)));
		}
	}

	public void IJKLKMIFMJK(RichManReport CKJGAJBGLDN)
	{
		string value = GameSettingConfig.GetString(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_RichMan_Report");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(value);
		if (stringBuilder.Length > 0)
		{
			stringBuilder.Append(";");
		}
		int reportKind = (int)CKJGAJBGLDN.reportKind;
		stringBuilder.Append(reportKind.ToString());
		stringBuilder.Append(",");
		for (int i = 0; i < CKJGAJBGLDN.reportValue.Count; i++)
		{
			if (i == CKJGAJBGLDN.reportValue.Count - 1)
			{
				stringBuilder.Append(CKJGAJBGLDN.reportValue.get_Item(i).ToString());
				continue;
			}
			stringBuilder.Append(CKJGAJBGLDN.reportValue.get_Item(i).ToString());
			stringBuilder.Append(",");
		}
		string text = stringBuilder.ToString();
		if (!string.IsNullOrEmpty(text))
		{
			LoggerHelper.Info("[RichMan] WriteReport:" + text);
			GameSettingConfig.SetString(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_RichMan_Report", text);
		}
	}

	public List<List<Tuple<LAPEEEBLNEP, Tuple<int, string>>>> AFOHDCMAAPI()
	{
		List<List<Tuple<LAPEEEBLNEP, Tuple<int, string>>>> list = new List<List<Tuple<LAPEEEBLNEP, Tuple<int, string>>>>();
		foreach (RichManReport item2 in PLPFBHCIKGN)
		{
			if (item2.reportKind == LAPEEEBLNEP.Round)
			{
				List<Tuple<LAPEEEBLNEP, Tuple<int, string>>> item = new List<Tuple<LAPEEEBLNEP, Tuple<int, string>>> { Tuple.Create(LAPEEEBLNEP.Round, IDHLHBMIKPH(item2.reportKind, item2.reportValue)) };
				list.Insert(0, item);
			}
			else
			{
				list.get_Item(0).Add(Tuple.Create(item2.reportKind, IDHLHBMIKPH(item2.reportKind, item2.reportValue)));
			}
		}
		return list;
	}

	private void AINKBKFGPIJ(List<int> IMBDBDFDNLH, ref Tuple<int, string> PLDNADKNAIA)
	{
		if (IMBDBDFDNLH.Count == 3)
		{
			string format = HOMJKCMHFCE.OEFJKLGKDEC(410239);
			PLDNADKNAIA = Tuple.Create(IMBDBDFDNLH.get_Item(0), string.Format(format, IMBDBDFDNLH.get_Item(1), IMBDBDFDNLH.get_Item(2)));
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		GKOPFBLMLKG();
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnAddNewReport, NGDNNJKFHKG);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnWriteNewReport, OFGKDFGPDAE);
	}

	private void DHOCNNKFEBK(List<int> IMBDBDFDNLH, ref Tuple<int, string> PLDNADKNAIA)
	{
		if (IMBDBDFDNLH.Count == 3)
		{
			string format = HOMJKCMHFCE.OEFJKLGKDEC(410245);
			OAOJAPKLNJB dataById = LKPKEOCIFAI.HKOGCJJHNOJ.GetDataById(IMBDBDFDNLH.get_Item(1));
			OAOJAPKLNJB dataById2 = LKPKEOCIFAI.HKOGCJJHNOJ.GetDataById(IMBDBDFDNLH.get_Item(2));
			PLDNADKNAIA = Tuple.Create(IMBDBDFDNLH.get_Item(0), string.Format(format, dataById.GDPKCKNNJFG.EFBNCCHMFCE, dataById2.GDPKCKNNJFG.EFBNCCHMFCE));
		}
	}

	private void OFGKDFGPDAE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LAPEEEBLNEP iDMNDPMGNJD = (LAPEEEBLNEP)DKMPBDOFJNA.PGLIFEADPLM;
		List<int> dLMELAFLEDO = (List<int>)DKMPBDOFJNA.NGKDJOAJPGD;
		RichManReport cKJGAJBGLDN = new RichManReport(iDMNDPMGNJD, dLMELAFLEDO);
		IJKLKMIFMJK(cKJGAJBGLDN);
	}

	protected override void MHEEICBDOEE()
	{
		PLPFBHCIKGN.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnAddNewReport, NGDNNJKFHKG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnWriteNewReport, OFGKDFGPDAE);
	}

	public void DIPFGNOONOP()
	{
		GameSettingConfig.DeleteKey(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_RichMan_Report");
	}

	private void IKGNONELPOD(List<int> IMBDBDFDNLH, ref Tuple<int, string> PLDNADKNAIA)
	{
		if (IMBDBDFDNLH.Count == 3)
		{
			if (IMBDBDFDNLH.get_Item(1) >= 0)
			{
				string format = HOMJKCMHFCE.OEFJKLGKDEC(410243);
				string arg = BPEABJHNNOE.CELGMLELLNG((uint)IMBDBDFDNLH.get_Item(1));
				OAOJAPKLNJB dataById = LKPKEOCIFAI.HKOGCJJHNOJ.GetDataById(IMBDBDFDNLH.get_Item(2));
				PLDNADKNAIA = Tuple.Create(IMBDBDFDNLH.get_Item(0), string.Format(format, arg, dataById.GDPKCKNNJFG.EFBNCCHMFCE));
			}
			else
			{
				string format2 = HOMJKCMHFCE.OEFJKLGKDEC(410244);
				OAOJAPKLNJB dataById2 = LKPKEOCIFAI.HKOGCJJHNOJ.GetDataById(IMBDBDFDNLH.get_Item(2));
				PLDNADKNAIA = Tuple.Create(IMBDBDFDNLH.get_Item(0), string.Format(format2, dataById2.GDPKCKNNJFG.EFBNCCHMFCE));
			}
		}
	}

	private void MEBFFFODJKA(List<int> IMBDBDFDNLH, ref Tuple<int, string> PLDNADKNAIA)
	{
		if (IMBDBDFDNLH.Count == 2)
		{
			string format = HOMJKCMHFCE.OEFJKLGKDEC(410247);
			HCPMEFFIMNA dataById = LKPKEOCIFAI.MCICFOEIDJE.GetDataById(IMBDBDFDNLH.get_Item(1));
			PLDNADKNAIA = Tuple.Create(IMBDBDFDNLH.get_Item(0), string.Format(format, dataById.LOFOELMBDBM.EFBNCCHMFCE));
		}
	}
}
