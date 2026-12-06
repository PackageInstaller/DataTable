using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GEDJAGIPEID : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class KOOCJGCGLCN
	{
		public BCNMFICECEA tabItem;

		public GEDJAGIPEID _003C_003E4__this;

		internal void IAJNPLPBJMP(GameObject go)
		{
			_003C_003E4__this.CFHIPHDPNFF(tabItem);
		}

		public KOOCJGCGLCN()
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
	private sealed class DAMCCKGNMEI
	{
		public GEDJAGIPEID _003C_003E4__this;

		public JDFFJHLFAPF item;

		public DAMCCKGNMEI()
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

		internal void BICOMKGPMGH(GameObject go)
		{
			_003C_003E4__this.MMHBFKKCKCJ(item.DMLAAAJAFLL);
		}
	}

	private List<uint> PFILBIIHKCL = new List<uint>();

	private List<BCNMFICECEA> HBGEGDEBLMF = new List<BCNMFICECEA>();

	private BCNMFICECEA OADKLAKAMHL;

	private Dictionary<uint, List<KMLIAFHDACG>> MHGIIDIDIPB;

	private List<KMLIAFHDACG> JPKNANGJDMM;

	private KMLIAFHDACG DBPANLMMOAL;

	private int NJEEHBMDLGH;

	private uint JLBPPCKLMMJ;

	private uint LCHBIFICKIB = 901u;

	private uint EGMLJPAGJED = 42u;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private SuperGridScrollerController EHKJCGHNIBD;

	private RectTransform HFGHFMJGDEH;

	private Button NMLEDDFACCG;

	private RectTransform AEJKHIPKDNJ;

	private ScrollListChild FAALMOIFKAC;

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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		LCHBIFICKIB = Singleton<HNODGCDADKL>.Instance.CALMBONCKAC;
		FJNHIPFPBME();
		BPEABJHNNOE.JFHELBAHNIM(EANLGNOHIBE);
		MHGIIDIDIPB = Singleton<HNODGCDADKL>.Instance.LLBGJAMGKDO(JLBPPCKLMMJ);
		EHKJCGHNIBD.FNDPOPNPFMI = IMEGMNLEKDE;
		EHKJCGHNIBD.PLPAJEHLGFB = IBKHNIKNMJB;
		NMLEDDFACCG.gameObject.JMHGAPHAOEO(Singleton<HNODGCDADKL>.Instance.EMLIEEFNMJD(MHGIIDIDIPB).Length != 0);
		PGCDAOHKLNO();
	}

	private void PGCDAOHKLNO()
	{
		foreach (uint item in LKPKEOCIFAI.BGIMNOLNDIB.GetDataById(Singleton<HNODGCDADKL>.Instance.GGPFGKMLBBL.HODMPDFCLFO).BJHIGAPDGBP)
		{
			PFILBIIHKCL.Add(item);
		}
		PFILBIIHKCL.Sort((uint a, uint b) => a.CompareTo(b));
		for (int num = 0; num < PFILBIIHKCL.Count; num++)
		{
			KOOCJGCGLCN CS_0024_003C_003E8__locals9 = new KOOCJGCGLCN();
			CS_0024_003C_003E8__locals9._003C_003E4__this = this;
			if (HBGEGDEBLMF.Count > num)
			{
				CS_0024_003C_003E8__locals9.tabItem = HBGEGDEBLMF.get_Item(num);
			}
			else
			{
				CS_0024_003C_003E8__locals9.tabItem = new BCNMFICECEA(FAALMOIFKAC.GHHMGPGKEBD());
				HBGEGDEBLMF.Add(CS_0024_003C_003E8__locals9.tabItem);
			}
			CS_0024_003C_003E8__locals9.tabItem.JLDCJPBHCEL(PFILBIIHKCL.get_Item(num), num);
			CS_0024_003C_003E8__locals9.tabItem.LDAEHIJLPDJ(Singleton<HNODGCDADKL>.Instance.CEIANKGDNBA(PFILBIIHKCL.get_Item(num)));
			MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals9.tabItem.ALCHCJOGCJF).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.CFHIPHDPNFF(CS_0024_003C_003E8__locals9.tabItem);
			};
		}
		uint num2 = Singleton<HNODGCDADKL>.Instance.JPDAOAHLHBN();
		if (num2 == 0)
		{
			num2 = Singleton<HNODGCDADKL>.Instance.NHEAOGHIDOM();
		}
		if (num2 != 0)
		{
			foreach (BCNMFICECEA item2 in HBGEGDEBLMF)
			{
				if (item2.EMOAEIIAJCD == num2)
				{
					NJEEHBMDLGH = item2.JFDBEBMJNEE;
					break;
				}
			}
			return;
		}
		NJEEHBMDLGH = 0;
	}

	private void FJNHIPFPBME()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(NMLEDDFACCG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (!Singleton<LCHCJLPEHJI>.Instance.PDLINEKPMDL(LCHBIFICKIB))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			}
			else
			{
				uint[] array = Singleton<HNODGCDADKL>.Instance.EMLIEEFNMJD(MHGIIDIDIPB);
				if (array.Length == 0)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(3300111));
				}
				else
				{
					Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.RichMan, array, checked((int ret) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = (int)(uint)/*Error near IL_0003: Stack underflow*/;
						/*Error near IL_0004: Unknown opcode: 0xC5*/;
					}));
				}
			}
		};
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		DAMCCKGNMEI CS_0024_003C_003E8__locals6 = new DAMCCKGNMEI();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		KMLIAFHDACG kMLIAFHDACG = JPKNANGJDMM.get_Item(JFDBEBMJNEE);
		if (kMLIAFHDACG != null)
		{
			CS_0024_003C_003E8__locals6.item = (JDFFJHLFAPF)FDMMKGKDJHI.DMLAAAJAFLL;
			CS_0024_003C_003E8__locals6.item.PKBKGFGNFBL(kMLIAFHDACG);
			ButtonEventTriggerListener.GMBACJEEACH(CS_0024_003C_003E8__locals6.item.PBPIIFHIJDK).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.MMHBFKKCKCJ(CS_0024_003C_003E8__locals6.item.DMLAAAJAFLL);
			};
		}
	}

	public void CFHIPHDPNFF(BCNMFICECEA GBHEEMBOAEC)
	{
		if (OADKLAKAMHL != null)
		{
			OADKLAKAMHL.CHCPAPEHNOG(GFDABLKFBKG: false);
		}
		OADKLAKAMHL = GBHEEMBOAEC;
		NJEEHBMDLGH = GBHEEMBOAEC.JFDBEBMJNEE;
		OADKLAKAMHL.CHCPAPEHNOG(GFDABLKFBKG: true);
		JPKNANGJDMM = MHGIIDIDIPB.get_Item(OADKLAKAMHL.EMOAEIIAJCD);
		EHKJCGHNIBD.NDHGHLJMJKB = JPKNANGJDMM.Count;
		EHKJCGHNIBD.CHMBEHKCGJE(0);
		EHKJCGHNIBD.OOBMAFNFHCM();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		DKJJGBLOCJL();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void ACGJCOOCGPF(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<LCHCJLPEHJI>.Instance.PDLINEKPMDL(LCHBIFICKIB))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			return;
		}
		uint[] array = Singleton<HNODGCDADKL>.Instance.EMLIEEFNMJD(MHGIIDIDIPB);
		if (array.Length == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(3300111));
			return;
		}
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.RichMan, array, checked((int ret) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (int)(uint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC5*/;
		}));
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		DKJJGBLOCJL();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		DKJJGBLOCJL();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (BCNMFICECEA item in HBGEGDEBLMF)
		{
			item.MHEEICBDOEE();
		}
		HBGEGDEBLMF.Clear();
	}

	protected void DKJJGBLOCJL()
	{
		foreach (BCNMFICECEA item in HBGEGDEBLMF)
		{
			item.LDAEHIJLPDJ(Singleton<HNODGCDADKL>.Instance.CEIANKGDNBA(item.EMOAEIIAJCD));
			item.KEBOPCBDEDP();
		}
		CFHIPHDPNFF(HBGEGDEBLMF.get_Item(NJEEHBMDLGH));
		MHGIIDIDIPB = Singleton<HNODGCDADKL>.Instance.LLBGJAMGKDO(JLBPPCKLMMJ);
		AEJKHIPKDNJ.gameObject.JMHGAPHAOEO(Singleton<HNODGCDADKL>.Instance.EMLIEEFNMJD(MHGIIDIDIPB).Length != 0);
	}

	private void MMHBFKKCKCJ(KMLIAFHDACG DMLAAAJAFLL)
	{
		if (!Singleton<LCHCJLPEHJI>.Instance.PDLINEKPMDL(LCHBIFICKIB))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			return;
		}
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(EGMLJPAGJED, DMLAAAJAFLL.IHCHOJFOAAJ, checked((int ret) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (int)(uint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC5*/;
		}));
	}

	public GEDJAGIPEID(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			JLBPPCKLMMJ = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
		}
	}

	public void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		JDFFJHLFAPF iMBDBDFDNLH = new JDFFJHLFAPF(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EHKJCGHNIBD = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_MissionList");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}
}
