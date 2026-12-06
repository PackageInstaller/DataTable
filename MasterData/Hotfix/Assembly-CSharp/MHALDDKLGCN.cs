using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MHALDDKLGCN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class BOKMODJJOAK
	{
		public int monCardRewardId;

		public BOKMODJJOAK()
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

		internal void FEHJDHFFBDL(GameObject x)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(monCardRewardId);
			if (oIJFLKHENML != null)
			{
				NLMJDPDDGON.JLKLAKGIIAK(oIJFLKHENML, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
			}
		}
	}

	private Action JJKNCOLEFOO;

	private bool NLLCNMLCNLN;

	private bool JDDJIDNOBFO = true;

	private List<JCGMGOKEKBD> LOKPLLGDBMB;

	private bool HBJEDEBMLDA;

	private JCGMGOKEKBD BNMJAOMADPM;

	private EHIMLDNAFOP IJAMDEBLILO;

	private uint JIHHCDIMAGD;

	private uint FOKKJMIILEN;

	private uint CKNMLKIDBAL;

	private Dictionary<int, AJKNCHEJGEA> NAOBNCFFJJN = new Dictionary<int, AJKNCHEJGEA>();

	private LHPDMMOLGJK JPCDKDEOKMG;

	private bool JOHNPLEBCNB;

	private const float OAKCAACIKII = 5f;

	private float PKEEOAACCCH = -1f;

	private LuaBindingNew EBPOFLJGDIC;

	private Button CBLMKILMLFC;

	private GFGridLayoutGroup CINFEIOPCJG;

	private Button KGLGENCGONB;

	private Text HNDKDNECGLN;

	private RectTransform ANCNBMICMKC;

	private Text DGCPGIFLGBE;

	private RectTransform DDKJEHBNIIB;

	private Text ALECGJNLLNK;

	private Text AEAEMNGPIFA;

	private GFButton PHKFCIFKLFJ;

	private GFButton FFMKONOGMHJ;

	private GFButton PAOGGJKPFHE;

	private Image GCLAMIDCKEG;

	private Animator IIELBLPBLKC;

	private Animator EBIEFCELOPJ;

	private Animator FEHIELDLNKB;

	private Animator AFBIPFBMJNM;

	private ScrollListChild JDDFHDLEILD;

	private RectTransform LCLBHEMIGDG;

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void EMKNFMCOIPF(int JFDBEBMJNEE)
	{
		if (NAOBNCFFJJN.ContainsKey(JFDBEBMJNEE))
		{
			NAOBNCFFJJN.get_Item(JFDBEBMJNEE).OFCHJEBIIKP();
			NAOBNCFFJJN.Remove(JFDBEBMJNEE);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		OHECEEGBLOJ();
	}

	[CompilerGenerated]
	private void HJAOMOJMGJP(object MDLJCPCEJCM)
	{
		DHFCAOFJKFD(null);
	}

	public void JOGMKKMGFDJ()
	{
		for (int i = 0; i < NAOBNCFFJJN.Keys.Count; i++)
		{
			EMKNFMCOIPF(i + 1);
		}
	}

	public MHALDDKLGCN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		JJKNCOLEFOO = BLBAOLKJKLI.CEGOMBCLFEM as Action;
		if (Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH().LLODOHKONNJ.NHKPCEKHMKG != HNPDKPBBNJF.PKJPHFKJKFG(LODPNJFOIBN.UICommandCenterHudPanel) && Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH().LLODOHKONNJ.NHKPCEKHMKG != 554)
		{
			JOHNPLEBCNB = true;
		}
	}

	public void DJIEKAIGNIO()
	{
		foreach (JCGMGOKEKBD item in LOKPLLGDBMB)
		{
			if (item.JPCDKDEOKMG.JIPCCPADALL == FOKKJMIILEN)
			{
				BNMJAOMADPM = item;
				break;
			}
		}
		Singleton<BLFOMBOIOLM>.Instance.PCPHPDDDIGH(FOKKJMIILEN - 1, (int FBALCCPOKGO) =>
		{
			CGONPCHDACI(FBALCCPOKGO);
		});
	}

	[CompilerGenerated]
	private void IABACCDIGEH()
	{
		EMKNFMCOIPF(2);
		NAOBNCFFJJN.set_Item(2, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object MDLJCPCEJCM) =>
		{
			Singleton<BLFOMBOIOLM>.Instance.GOHEMCPCDMN();
			LAPJKEEMGFK(KAOHPHHGHOD: true);
			NLLCNMLCNLN = true;
			HBJEDEBMLDA = true;
		}));
	}

	public void MCGJNAOMMGL()
	{
		JPCDKDEOKMG = Singleton<BLFOMBOIOLM>.Instance.MOCOFNNOELF;
		FOKKJMIILEN = JPCDKDEOKMG.GHCENHKAJGF + 1;
		CKNMLKIDBAL = JPCDKDEOKMG.DNBAJNPCNAC;
		PKEEOAACCCH = Time.time;
		CBLMKILMLFC.enabled = false;
		List<JFNCFDOMGEL> list = Singleton<BLFOMBOIOLM>.Instance.JLAEHAFPBJE(CKNMLKIDBAL);
		for (int i = 0; i < list.Count; i++)
		{
			JCGMGOKEKBD jCGMGOKEKBD = new JCGMGOKEKBD(JDDFHDLEILD.GHHMGPGKEBD());
			jCGMGOKEKBD.MPCNKJNKGOL(list.get_Item(i));
			if (list.get_Item(i).JIPCCPADALL < FOKKJMIILEN)
			{
				jCGMGOKEKBD.BFGEOJCDCFD();
			}
			if (list.get_Item(i).JIPCCPADALL == FOKKJMIILEN - 1)
			{
				jCGMGOKEKBD.IAPMMJGCLGM();
			}
			LOKPLLGDBMB.Add(jCGMGOKEKBD);
		}
		if (!JPCDKDEOKMG.NOPBNHFAIEK)
		{
			JDDJIDNOBFO = false;
			EMKNFMCOIPF(1);
			NAOBNCFFJJN.set_Item(1, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object MDLJCPCEJCM) =>
			{
				DJIEKAIGNIO();
			}));
		}
		else
		{
			LAPJKEEMGFK(KAOHPHHGHOD: true);
			CBLMKILMLFC.enabled = true;
			NLLCNMLCNLN = true;
			JDDJIDNOBFO = true;
			HBJEDEBMLDA = false;
		}
	}

	public void KGOIKIAHNJL()
	{
		IJAMDEBLILO = DKPKAKAEJLO.IMEHFOJFKKB.CJPPAGLPALD();
		JIHHCDIMAGD = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		DKPKAKAEJLO.IMEHFOJFKKB.LDKNOKJMBIE(IJAMDEBLILO, JIHHCDIMAGD);
		string text = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(11L, ignoreEmpty: true).JAEAJPOPOIN;
		int num = Convert.ToInt32(text.get_Chars(0)) - 48;
		int num2 = Convert.ToInt32(text.get_Chars(2)) - 48;
		long num3 = 23 + num - IJAMDEBLILO.IFOHLEPBJHI;
		if (num3 >= 24)
		{
			num3 -= 24;
		}
		long num4 = 59 + num2 - IJAMDEBLILO.LANEEMMFOCD;
		if (num4 >= 60)
		{
			num4 -= 60;
			num3++;
		}
		uint num5 = 60 - IJAMDEBLILO.JLOBEIGHBJN;
		if (num5 == 60)
		{
			num5 = 0u;
			num4++;
			if (num4 == 60)
			{
				num4 = 0L;
				num3++;
			}
		}
		string jEDEDILFJAK = $"{num3:00}" + ":" + $"{num4:00}" + ":" + $"{num5:00}" + " ";
		if (DGCPGIFLGBE != null)
		{
			DGCPGIFLGBE.text = HOMJKCMHFCE.CEKDGPMKOLP(60074, jEDEDILFJAK);
		}
	}

	[CompilerGenerated]
	private void HMACOMPOMJB(object MDLJCPCEJCM)
	{
		DJIEKAIGNIO();
	}

	public void CGONPCHDACI(int FBALCCPOKGO)
	{
		ANCNBMICMKC.gameObject.SetActive(value: false);
		JDDJIDNOBFO = false;
		if (FBALCCPOKGO == -1000001)
		{
			if (BNMJAOMADPM != null)
			{
				BNMJAOMADPM.FFGCBKGDJDD(() =>
				{
					EMKNFMCOIPF(2);
					NAOBNCFFJJN.set_Item(2, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object MDLJCPCEJCM) =>
					{
						Singleton<BLFOMBOIOLM>.Instance.GOHEMCPCDMN();
						LAPJKEEMGFK(KAOHPHHGHOD: true);
						NLLCNMLCNLN = true;
						HBJEDEBMLDA = true;
					}));
				});
				ANCNBMICMKC.gameObject.SetActive(value: true);
			}
			else
			{
				NLLCNMLCNLN = true;
				HBJEDEBMLDA = false;
			}
		}
		CBLMKILMLFC.enabled = true;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		BNMJAOMADPM = null;
		JOGMKKMGFDJ();
		NLLCNMLCNLN = false;
		if (LOKPLLGDBMB != null && LOKPLLGDBMB.Count > 0)
		{
			for (int i = 0; i < LOKPLLGDBMB.Count; i++)
			{
				HNPDKPBBNJF.BGEOHDGJPOC(LOKPLLGDBMB.get_Item(i).IIOABMACGMK);
			}
			LOKPLLGDBMB.Clear();
		}
	}

	[CompilerGenerated]
	private void ENFMKBEIANI(int FBALCCPOKGO)
	{
		CGONPCHDACI(FBALCCPOKGO);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EBJFCANJLLO = false;
		if (JOHNPLEBCNB)
		{
			DDKJEHBNIIB.gameObject.SetActive(value: false);
		}
		else
		{
			DDKJEHBNIIB.gameObject.SetActive(value: true);
			LOKPLLGDBMB = new List<JCGMGOKEKBD>();
			MHCKECCEIAH.DCCGIKDBLPO(CBLMKILMLFC.gameObject).onClick = DHFCAOFJKFD;
			MHCKECCEIAH.DCCGIKDBLPO(KGLGENCGONB.gameObject).onClick = DHFCAOFJKFD;
			ENEBPHLFCEA();
			HBJEDEBMLDA = false;
			MCGJNAOMMGL();
		}
		OHECEEGBLOJ();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		OHECEEGBLOJ();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		KGOIKIAHNJL();
	}

	public void LAPJKEEMGFK(bool KAOHPHHGHOD)
	{
		foreach (JCGMGOKEKBD item in LOKPLLGDBMB)
		{
			item.LAPJKEEMGFK(KAOHPHHGHOD);
		}
	}

	[CompilerGenerated]
	private void LNMLCELBMMC(object MDLJCPCEJCM)
	{
		Singleton<BLFOMBOIOLM>.Instance.GOHEMCPCDMN();
		LAPJKEEMGFK(KAOHPHHGHOD: true);
		NLLCNMLCNLN = true;
		HBJEDEBMLDA = true;
	}

	public void OHECEEGBLOJ()
	{
		BOKMODJJOAK CS_0024_003C_003E8__locals3 = new BOKMODJJOAK();
		bool flag = Singleton<AccountNetCmdHandler>.Instance.KNKHBGHONKN();
		LCLBHEMIGDG.gameObject.SetActive(!flag);
		FFMKONOGMHJ.transform.parent.gameObject.SetActive(flag);
		FEHIELDLNKB.SetBool("ExpiringSoon_Fx", Singleton<OILGONAIODM>.Instance.EHHKEEFGEBM());
		int num = 8;
		KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		int iMJMMNPMIEH = HOMJKCMHFCE.FKPHOLEIBBK(dataById.AGIAEBKPEIM).get_Item(0).IMJMMNPMIEH;
		CFGJFMNHKLD dataById2 = LKPKEOCIFAI.ILGNFMPHBPM.GetDataById(iMJMMNPMIEH);
		if (dataById2 == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals3.monCardRewardId = -1;
		if (dataById2.CJPGCJIGOOJ.Count > 0)
		{
			foreach (KeyValuePair<uint, uint> item in dataById2.CJPGCJIGOOJ)
			{
				CS_0024_003C_003E8__locals3.monCardRewardId = (int)item.Key;
				GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(item.Key);
				ALECGJNLLNK.text = item.Value.ToString();
			}
		}
		if (flag)
		{
			long num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			long num3 = Singleton<AccountNetCmdHandler>.Instance.LILAFNKCHFK();
			if (num3 > num2)
			{
				int num4 = NJLJGIPKOMP.NKENDDOBFLL(num3 - num2);
				AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(106019), num4);
			}
		}
		PAOGGJKPFHE.transform.parent.gameObject.SetActive(value: false);
		if (JJKNCOLEFOO == null && !flag)
		{
			PAOGGJKPFHE.transform.parent.gameObject.SetActive(value: true);
			LCLBHEMIGDG.gameObject.SetActive(value: false);
		}
		if ((JPCDKDEOKMG != null && !JPCDKDEOKMG.NOPBNHFAIEK) & flag)
		{
			EBIEFCELOPJ.SetTrigger("Finished");
		}
		if ((JPCDKDEOKMG != null && JPCDKDEOKMG.NOPBNHFAIEK) & flag)
		{
			EBIEFCELOPJ.SetTrigger("Done");
		}
		if (!flag)
		{
			EBIEFCELOPJ.SetTrigger("Base");
		}
		MHCKECCEIAH.DCCGIKDBLPO(PAOGGJKPFHE.gameObject).onClick = (GameObject x) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xED*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ.gameObject).onClick = (GameObject x) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xED*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(PHKFCIFKLFJ.gameObject).onClick = (GameObject x) =>
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals3.monCardRewardId);
			if (oIJFLKHENML != null)
			{
				NLMJDPDDGON.JLKLAKGIIAK(oIJFLKHENML, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
			}
		};
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		CBLMKILMLFC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_DailyCheckIn_Confirm");
		CINFEIOPCJG = EBPOFLJGDIC.GMBACJEEACH<GFGridLayoutGroup>("mLayout_DailyCheckIn_CheckInItemList");
		KGLGENCGONB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_DailyCheckInClose");
		HNDKDNECGLN = EBPOFLJGDIC.GMBACJEEACH<Text>("mCheckInMonth");
		ANCNBMICMKC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mCheckInMark");
		DGCPGIFLGBE = EBPOFLJGDIC.GMBACJEEACH<Text>("mTimeToRefresh");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		PHKFCIFKLFJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ShopCard");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		PAOGGJKPFHE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root1");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		EBIEFCELOPJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_ShopCard");
		FEHIELDLNKB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root1");
		AFBIPFBMJNM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root2");
		JDDFHDLEILD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content");
		LCLBHEMIGDG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnOpenMonCard");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public void ENEBPHLFCEA()
	{
		EHIMLDNAFOP eHIMLDNAFOP = DKPKAKAEJLO.IMEHFOJFKKB.CJPPAGLPALD();
		ulong kOBFELPLNJB = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		DKPKAKAEJLO.IMEHFOJFKKB.LDKNOKJMBIE(eHIMLDNAFOP, kOBFELPLNJB);
		HNDKDNECGLN.text = $"{eHIMLDNAFOP.KOEPFFMKOGI:D4}" + "." + $"{eHIMLDNAFOP.DIABDOHFGNK:D2}";
	}

	public void DHFCAOFJKFD(GameObject LLJMDMEOLKJ)
	{
		if (!NLLCNMLCNLN)
		{
			if (PKEEOAACCCH < 0f || Time.time - PKEEOAACCCH < 5f)
			{
				return;
			}
			Debug.LogError("[CheckIn-TIMEOUT] 签到回包超时，强制放开关闭闸门");
			NLLCNMLCNLN = true;
			JDDJIDNOBFO = true;
		}
		JOGMKKMGFDJ();
		NLLCNMLCNLN = false;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICheckInDialog);
		JJKNCOLEFOO?.Invoke();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		if (HBJEDEBMLDA)
		{
			EMKNFMCOIPF(3);
			NAOBNCFFJJN.set_Item(3, Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object MDLJCPCEJCM) =>
			{
				DHFCAOFJKFD(null);
			}));
		}
	}
}
