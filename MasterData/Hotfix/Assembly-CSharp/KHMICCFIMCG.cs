using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KHMICCFIMCG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class ADBJOCGMOGD
	{
		public KIGIFPPMDJM enemyData;

		public uint enemyLevel;

		internal void OJPHCKOMKAA()
		{
			Singleton<BAOMMGKLFOI>.Instance.JLMDGLKMKFO((int)enemyData.BJHIGAPDGBP, (int)enemyLevel);
		}

		public ADBJOCGMOGD()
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

	private uint CABNPEAOCPN = 10001u;

	private List<OBFJLFIHCGJ> CFHFDPAOPNH = new List<OBFJLFIHCGJ>();

	private List<MJHJCPICCOD> MKEOLDGOINF = new List<MJHJCPICCOD>();

	private DHEFFNPAPKL CFCCDHGKALG;

	private bool FKAEIKDJGPG;

	private bool GIEMIDBBNDA;

	private LuaBindingNew EBPOFLJGDIC;

	private Text NDKPHIEHIIA;

	private Button GDAFPBPJKPG;

	private GFButton EIKEJBEIJJP;

	private GFButton CNACEEBAEGL;

	private Button GFKJCDIECBK;

	private Button MDOKDHOMPNJ;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private RectTransform GNKBEFFADIE;

	private RectTransform AEJKHIPKDNJ;

	private Text JNIFLDMOINM;

	private Image KHLAIMNHAPA;

	private Text GAPBBEOBNKF;

	private RectTransform CPCLCAEMELG;

	private RectTransform EKAALIIDFAE;

	private Image CBJBELMDLCB;

	private Image IPAEHEIANAF;

	private Animator LNOMNBILFHE;

	private Animator KBHCFONAGAM;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < MKEOLDGOINF.Count; i++)
		{
			MKEOLDGOINF.get_Item(i).MHEEICBDOEE();
		}
		MKEOLDGOINF.Clear();
		for (int j = 0; j < CFHFDPAOPNH.Count; j++)
		{
			CFHFDPAOPNH.get_Item(j).MHEEICBDOEE();
		}
		MKEOLDGOINF.Clear();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NDKPHIEHIIA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameLayer");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EIKEJBEIJJP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TopTitle");
		CNACEEBAEGL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TopTitle_1");
		GFKJCDIECBK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnStart");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
		KHLAIMNHAPA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_bg");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		CPCLCAEMELG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GprList2");
		EKAALIIDFAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GprList1");
		CBJBELMDLCB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ArrowEnemy");
		IPAEHEIANAF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ArrowReward");
		LNOMNBILFHE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Miss");
		KBHCFONAGAM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Reward");
	}

	private void EMAEDCCJLJO(GameObject PJIBLJBPEAO)
	{
		DHEFFNPAPKL dataById = LKPKEOCIFAI.HFDKJKIIHHK.GetDataById(Singleton<BGOLELMCJCK>.Instance.BJJDGJBHGNC);
		if (dataById != null)
		{
			HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.NDPDLEEFKFJ);
			Singleton<FBMILMFLJFI>.Instance.NEKNNKFCHEE(dataById2);
		}
	}

	private void IFIICBLNEDC()
	{
		JHCFGJPMEPJ jHCFGJPMEPJ = CFCCDHGKALG.CLCCFJJKABH;
		for (int i = 0; i < jHCFGJPMEPJ.OMLJOLDNBOE.Count; i++)
		{
			ADBJOCGMOGD CS_0024_003C_003E8__locals6 = new ADBJOCGMOGD();
			OBFJLFIHCGJ oBFJLFIHCGJ = new OBFJLFIHCGJ(FAALMOIFKAC.GHHMGPGKEBD());
			CS_0024_003C_003E8__locals6.enemyData = HOMJKCMHFCE.BCAMEMFLENF(jHCFGJPMEPJ.OMLJOLDNBOE[i]);
			CS_0024_003C_003E8__locals6.enemyLevel = Singleton<BGOLELMCJCK>.Instance.ACGHGENHBGP;
			oBFJLFIHCGJ.PKBKGFGNFBL(CS_0024_003C_003E8__locals6.enemyData, 0u, () =>
			{
				Singleton<BAOMMGKLFOI>.Instance.JLMDGLKMKFO((int)CS_0024_003C_003E8__locals6.enemyData.BJHIGAPDGBP, (int)CS_0024_003C_003E8__locals6.enemyLevel);
			});
			oBFJLFIHCGJ.ABAGOKIGIEJ(CS_0024_003C_003E8__locals6.enemyLevel);
			CFHFDPAOPNH.Add(oBFJLFIHCGJ);
		}
	}

	public KHMICCFIMCG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JOPOBCPDHCB();
		Singleton<BGOLELMCJCK>.Instance.GPLLABNPBOI();
		CIBHKKGJLFC();
	}

	private void FPACMHCIAJP(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void FKKHFNPNKLA(GameObject PJIBLJBPEAO)
	{
		GIEMIDBBNDA = !GIEMIDBBNDA;
		KBHCFONAGAM.SetBool(GMDHDIBKINA.DGJMKLJIHBG, GIEMIDBBNDA);
		CPCLCAEMELG.KJKHOEOBEPE(GIEMIDBBNDA);
	}

	private void GIKMGENJLDA()
	{
		JHCFGJPMEPJ jHCFGJPMEPJ = CFCCDHGKALG.LDNHJOFIGAJ;
		if (jHCFGJPMEPJ == null)
		{
			return;
		}
		for (int i = 0; i < jHCFGJPMEPJ.OMLJOLDNBOE.Count; i++)
		{
			uint iHCHOJFOAAJ = jHCFGJPMEPJ.OMLJOLDNBOE[i];
			uint iNBEPFFJIJG = jHCFGJPMEPJ.DNKINNAGKKE[i];
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(EMDFAECEFCL.transform, OCGOGGDCOFE: true);
			mJHJCPICCOD.OEFDOBHINHI(iHCHOJFOAAJ, (int)iNBEPFFJIJG, 0L);
			MKEOLDGOINF.Add(mJHJCPICCOD);
		}
		foreach (KeyValuePair<uint, uint> item in LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(Singleton<BGOLELMCJCK>.Instance.ABCPDDIOOJG.CBLHHMLLKCE).GEHGMPEGIGK)
		{
			uint key = item.Key;
			uint value = item.Value;
			MJHJCPICCOD mJHJCPICCOD2 = new MJHJCPICCOD(EMDFAECEFCL.transform, OCGOGGDCOFE: true);
			mJHJCPICCOD2.OEFDOBHINHI(key, (int)value, 0L);
			MKEOLDGOINF.Add(mJHJCPICCOD2);
		}
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(EIKEJBEIJJP).onClick = CEEEJPLHKLN;
		MHCKECCEIAH.DCCGIKDBLPO(CNACEEBAEGL).onClick = FKKHFNPNKLA;
		MHCKECCEIAH.DCCGIKDBLPO(GFKJCDIECBK).onClick = EMAEDCCJLJO;
	}

	private void CIBHKKGJLFC()
	{
		CABNPEAOCPN = Singleton<BGOLELMCJCK>.Instance.BJJDGJBHGNC;
		FKAEIKDJGPG = true;
		GIEMIDBBNDA = true;
		EMDFAECEFCL.KJKHOEOBEPE(GIEMIDBBNDA);
		FAALMOIFKAC.KJKHOEOBEPE(FKAEIKDJGPG);
		CFCCDHGKALG = LKPKEOCIFAI.HFDKJKIIHHK.GetDataById(CABNPEAOCPN);
		GAPBBEOBNKF.text = CFCCDHGKALG.LOFOELMBDBM.EFBNCCHMFCE;
		JNIFLDMOINM.text = CFCCDHGKALG.IEELGIJIDAL?.EFBNCCHMFCE;
		bool flag = Singleton<BGOLELMCJCK>.Instance.GIHEIMLKKDM;
		GNKBEFFADIE.KJKHOEOBEPE(flag);
		AEJKHIPKDNJ.KJKHOEOBEPE(!flag);
		NDKPHIEHIIA.text = CFCCDHGKALG.LFGKLDPELDJ.EFBNCCHMFCE;
		IFIICBLNEDC();
		GIKMGENJLDA();
	}

	private void CEEEJPLHKLN(GameObject PJIBLJBPEAO)
	{
		FKAEIKDJGPG = !FKAEIKDJGPG;
		LNOMNBILFHE.SetBool(GMDHDIBKINA.DGJMKLJIHBG, FKAEIKDJGPG);
		EKAALIIDFAE.KJKHOEOBEPE(FKAEIKDJGPG);
	}
}
