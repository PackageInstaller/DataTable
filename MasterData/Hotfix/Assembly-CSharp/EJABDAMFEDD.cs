using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EJABDAMFEDD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class BIBOHBAADML
	{
		public KIGIFPPMDJM enemyData;

		public int enemyLevel;

		public ELCJBMGILCA stageEnemyData;

		public BIBOHBAADML()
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

		internal void NBHAIEGAFKO()
		{
			Singleton<BAOMMGKLFOI>.Instance.JLMDGLKMKFO((int)enemyData.BJHIGAPDGBP, enemyLevel, KOOODOBOGBA.OFPKOLFGBEM.Default, IPJEBGDPLAL.BlankStage, (int)stageEnemyData.DEGIHLKPONG);
		}
	}

	[CompilerGenerated]
	private sealed class LKHBBNBHENI
	{
		public global::KJOPGEHAFOL<int, int> enemyData;

		internal void JJFIJCHEOJF(GameObject go)
		{
			Singleton<BAOMMGKLFOI>.Instance.JLMDGLKMKFO(enemyData.JJHIEGJDPCP, enemyData.IMBDBDFDNLH);
		}

		public LKHBBNBHENI()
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

	public KLEDKMBBEAH DGHAPLOIMPJ;

	private List<global::KJOPGEHAFOL<int, int>> JIELGCJKMNM = new List<global::KJOPGEHAFOL<int, int>>();

	private List<KIGIFPPMDJM> EEBOIKALILN = new List<KIGIFPPMDJM>();

	private uint AFDKIKMNAHL;

	private HHJMIOFNAOC GGOAFPJADHM;

	private HNOIJIAPLAD PLIAKPIMEOB;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform FFIDCAMBALF;

	private RectTransform HMEFOPBCPEN;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void EDEHJLBAELB(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		BIBOHBAADML CS_0024_003C_003E8__locals10 = new BIBOHBAADML();
		OBFJLFIHCGJ obj = MHKAFCPGLBK.DMLAAAJAFLL as OBFJLFIHCGJ;
		CS_0024_003C_003E8__locals10.enemyData = EEBOIKALILN.get_Item(AJHOHMNKFJH);
		CS_0024_003C_003E8__locals10.enemyLevel = (int)Singleton<BGOLELMCJCK>.Instance.ACGHGENHBGP;
		CS_0024_003C_003E8__locals10.stageEnemyData = HOMJKCMHFCE.NNMFPIDBIOA(CS_0024_003C_003E8__locals10.enemyData.BJHIGAPDGBP, GGOAFPJADHM);
		obj.PKBKGFGNFBL(CS_0024_003C_003E8__locals10.enemyData, (uint)CS_0024_003C_003E8__locals10.enemyLevel, () =>
		{
			Singleton<BAOMMGKLFOI>.Instance.JLMDGLKMKFO((int)CS_0024_003C_003E8__locals10.enemyData.BJHIGAPDGBP, CS_0024_003C_003E8__locals10.enemyLevel, KOOODOBOGBA.OFPKOLFGBEM.Default, IPJEBGDPLAL.BlankStage, (int)CS_0024_003C_003E8__locals10.stageEnemyData.DEGIHLKPONG);
		});
		obj.ABAGOKIGIEJ((uint)CS_0024_003C_003E8__locals10.enemyLevel);
	}

	private void MOEBEFNCCPG(Transform OPAMKIIHLCD, global::KJOPGEHAFOL<int, int> MHOMGIADNBB)
	{
		LKHBBNBHENI CS_0024_003C_003E8__locals7 = new LKHBBNBHENI();
		CS_0024_003C_003E8__locals7.enemyData = MHOMGIADNBB;
		if (OPAMKIIHLCD == null)
		{
			return;
		}
		LuaBindingNew component = OPAMKIIHLCD.GetComponent<LuaBindingNew>();
		if (component == null)
		{
			return;
		}
		Image image = component.GMBACJEEACH<Image>("mImage_Icon");
		Text text = component.GMBACJEEACH<Text>("mText_Level");
		Text text2 = component.GMBACJEEACH<Text>("mText_Name");
		GFButton aAKDAINNPBB = component.GMBACJEEACH<GFButton>("mBtn_Root");
		text.text = HOMJKCMHFCE.OEFJKLGKDEC(901061).LDCKJACLBFO(CS_0024_003C_003E8__locals7.enemyData.IMBDBDFDNLH);
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(CS_0024_003C_003E8__locals7.enemyData.JJHIEGJDPCP, ignoreEmpty: true);
		if (dataById != null)
		{
			image.sprite = APCFNMEIDEM.EGJBNPIIMNB(dataById.NBAJHIOHHID, dataById.OMBMBNHHFID());
			text2.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		}
		else
		{
			MODJOHAABAE dataById2 = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(CS_0024_003C_003E8__locals7.enemyData.JJHIEGJDPCP);
			if (dataById2 != null)
			{
				image.sprite = APCFNMEIDEM.EGJBNPIIMNB(dataById2.NBAJHIOHHID);
				text2.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
			}
			else
			{
				LoggerHelper.Error("Enemy和EnemyParent表没有找到id：" + CS_0024_003C_003E8__locals7.enemyData.JJHIEGJDPCP);
			}
		}
		aAKDAINNPBB.HNHNMLLJGOI((GameObject go) =>
		{
			Singleton<BAOMMGKLFOI>.Instance.JLMDGLKMKFO(CS_0024_003C_003E8__locals7.enemyData.JJHIEGJDPCP, CS_0024_003C_003E8__locals7.enemyData.IMBDBDFDNLH);
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DGHAPLOIMPJ = (KLEDKMBBEAH)MMCIMBBDCPD.CEGOMBCLFEM;
		CMKMNMPAKDE.FNDPOPNPFMI = OCCHFPGJFDH;
		CMKMNMPAKDE.PLPAJEHLGFB = EDEHJLBAELB;
		JOPOBCPDHCB();
		CIBHKKGJLFC();
	}

	private void IKJKENPMIMC()
	{
		AFDKIKMNAHL = Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.NFCDDCGBLKM;
		BIMHNPFDLLC dataById = LKPKEOCIFAI.CILKOPPBDIP.GetDataById(AFDKIKMNAHL);
		GGOAFPJADHM = LKPKEOCIFAI.EKAILJAPOFG.GetDataById(dataById.IDKCAJBPGAD);
		PLIAKPIMEOB = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.IDKCAJBPGAD);
		RepeatedField<uint> repeatedField = HOMJKCMHFCE.NOILIBKKKNN(GGOAFPJADHM.CJMNKOPNMGO);
		EEBOIKALILN.Clear();
		for (int i = 0; i < repeatedField.Count; i++)
		{
			KIGIFPPMDJM item = HOMJKCMHFCE.BCAMEMFLENF(repeatedField[i]);
			EEBOIKALILN.Add(item);
		}
		CMKMNMPAKDE.NDHGHLJMJKB = EEBOIKALILN.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private void KIKJFECMNDG(int JFDBEBMJNEE, Transform OPAMKIIHLCD)
	{
		MOEBEFNCCPG(OPAMKIIHLCD, JIELGCJKMNM.get_Item(JFDBEBMJNEE));
	}

	private void OCCHFPGJFDH(LoopGridViewItem BPNAMLNEDMJ)
	{
		OBFJLFIHCGJ iMBDBDFDNLH = new OBFJLFIHCGJ(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		FFIDCAMBALF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Enemy");
		HMEFOPBCPEN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Boss");
	}

	private void CIBHKKGJLFC()
	{
		switch (DGHAPLOIMPJ)
		{
		case KLEDKMBBEAH.Normal:
			IKJKENPMIMC();
			break;
		case KLEDKMBBEAH.Boss:
			LAOLIEOEHNC();
			break;
		}
		FFIDCAMBALF.KJKHOEOBEPE(DGHAPLOIMPJ == KLEDKMBBEAH.Normal);
		HMEFOPBCPEN.KJKHOEOBEPE(DGHAPLOIMPJ == KLEDKMBBEAH.Boss);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void LAOLIEOEHNC()
	{
		AFDKIKMNAHL = Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.HMOLKMKFDOI;
		BIMHNPFDLLC dataById = LKPKEOCIFAI.CILKOPPBDIP.GetDataById(AFDKIKMNAHL);
		GGOAFPJADHM = LKPKEOCIFAI.EKAILJAPOFG.GetDataById(dataById.IDKCAJBPGAD);
		PLIAKPIMEOB = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.IDKCAJBPGAD);
		RepeatedField<uint> repeatedField = HOMJKCMHFCE.NOILIBKKKNN(GGOAFPJADHM.CJMNKOPNMGO);
		JIELGCJKMNM.Clear();
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num = repeatedField[i];
			KIGIFPPMDJM kIGIFPPMDJM = HOMJKCMHFCE.BCAMEMFLENF(num);
			int iMBDBDFDNLH = (int)PLIAKPIMEOB.DEEHHMGDHMB + kIGIFPPMDJM.OCDBEMKEIPD;
			JIELGCJKMNM.Add(new global::KJOPGEHAFOL<int, int>
			{
				JJHIEGJDPCP = (int)num,
				IMBDBDFDNLH = iMBDBDFDNLH
			});
		}
		FAALMOIFKAC.transform.IMOPKEPAJEB(FAALMOIFKAC.childItem.gameObject, JIELGCJKMNM.Count, (int JFDBEBMJNEE, Transform OPAMKIIHLCD) =>
		{
			MOEBEFNCCPG(OPAMKIIHLCD, JIELGCJKMNM.get_Item(JFDBEBMJNEE));
		});
	}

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

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = FPACMHCIAJP;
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

	public EJABDAMFEDD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
