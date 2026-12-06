using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BHKIANKFBAJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class IIMLFBBPIPD
	{
		public CHODPMCJLBO data;

		public BHKIANKFBAJ _003C_003E4__this;

		internal void OOAMCCJKFDD(GameObject x)
		{
			_003C_003E4__this.JANJCJEIHJC((int)(data.IHCHOJFOAAJ - 1));
		}

		public IIMLFBBPIPD()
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

	private int MMNKMDNMDCA = -1;

	private List<LJJFLDCEHKI> AELPKJJDEGP;

	private List<LJJFLDCEHKI> CLOLLDCOHEK;

	private Dictionary<int, bool> HCNHMOBAKMH = new Dictionary<int, bool>();

	private List<ALGMBMKKMHF> JHANEIAHKKL = new List<ALGMBMKKMHF>();

	private int JFDBEBMJNEE;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private SuperGridScrollerController LOKPJHPACEN;

	private ScrollListChild NDKDCBIEPHJ;

	private SuperGridScrollerController AOIEIJMJKFB;

	private ScrollListChild HLBNMIAGGFH;

	private RectTransform EKAACGLFOFC;

	private RectTransform FCKGGBPJNLJ;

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

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		int mMNKMDNMDCA = MMNKMDNMDCA;
		MMNKMDNMDCA = -1;
		JANJCJEIHJC(mMNKMDNMDCA);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		LOKPJHPACEN = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mVirtualListEx_Hard");
		NDKDCBIEPHJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_HardContent");
		AOIEIJMJKFB = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mVirtualListEx_Story");
		HLBNMIAGGFH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_StoryContent");
		EKAACGLFOFC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TabContent");
		FCKGGBPJNLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgPic");
	}

	public void LAPJKEEMGFK()
	{
		for (int i = 0; i < JHANEIAHKKL.Count; i++)
		{
			CHODPMCJLBO dataById = LKPKEOCIFAI.EPGCKDBGPPF.GetDataById(i + 1);
			JHANEIAHKKL.get_Item(i).NEKENOLFAJM(!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById.AKJFLNJEBCF));
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public void IPGBKNGGDCO(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		LJJFLDCEHKI dMLAAAJAFLL = CLOLLDCOHEK.get_Item(JFDBEBMJNEE);
		(FJBGLHBOJJI.DMLAAAJAFLL as MDJKPHMLNPM).PKBKGFGNFBL(dMLAAAJAFLL);
	}

	public void JMIMJLGFKGJ()
	{
		JHANEIAHKKL.get_Item(0).LDAEHIJLPDJ(Singleton<DMDCDBLCFBL>.Instance.LEFFGHBDIIE());
		JHANEIAHKKL.get_Item(1).LDAEHIJLPDJ(KNFEIEGADEF: false);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		JMIMJLGFKGJ();
	}

	public void FJNHIPFPBME()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA.gameObject).onClick = (GameObject x) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIArchivesCenterRecordEnterPanelV2);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN.gameObject).onClick = (GameObject x) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NKMKAMAAGBN();
		FJNHIPFPBME();
		AELPKJJDEGP = Singleton<DMDCDBLCFBL>.Instance.ONKCOPAGLNG(1u);
		CLOLLDCOHEK = Singleton<DMDCDBLCFBL>.Instance.ONKCOPAGLNG(2u);
		MMNKMDNMDCA = -1;
		LAPJKEEMGFK();
		JANJCJEIHJC(JFDBEBMJNEE);
	}

	public void JDINJDIIABO(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		LJJFLDCEHKI dMLAAAJAFLL = AELPKJJDEGP.get_Item(JFDBEBMJNEE);
		(FJBGLHBOJJI.DMLAAAJAFLL as JDINPNLHDHL).PKBKGFGNFBL(dMLAAAJAFLL, this);
	}

	public BHKIANKFBAJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			JFDBEBMJNEE = (int)BLBAOLKJKLI.CEGOMBCLFEM;
		}
	}

	public void CMBDKABOOCI(LoopGridViewItem FJBGLHBOJJI)
	{
		MDJKPHMLNPM iMBDBDFDNLH = new MDJKPHMLNPM(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < JHANEIAHKKL.Count; i++)
		{
			JHANEIAHKKL.get_Item(i).MHEEICBDOEE();
		}
		JHANEIAHKKL.Clear();
		HCNHMOBAKMH.Clear();
	}

	public void NKMKAMAAGBN()
	{
		ScrollListChild component = EKAACGLFOFC.GetComponent<ScrollListChild>();
		for (int i = 0; i < 2; i++)
		{
			IIMLFBBPIPD CS_0024_003C_003E8__locals5 = new IIMLFBBPIPD();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			ALGMBMKKMHF aLGMBMKKMHF = new ALGMBMKKMHF(component.GHHMGPGKEBD());
			CS_0024_003C_003E8__locals5.data = LKPKEOCIFAI.EPGCKDBGPPF.GetDataById(i + 1);
			aLGMBMKKMHF.PKBKGFGNFBL(CS_0024_003C_003E8__locals5.data);
			JHANEIAHKKL.Add(aLGMBMKKMHF);
			MHCKECCEIAH.DCCGIKDBLPO(aLGMBMKKMHF.CNNJPJEMAOL).onClick = (GameObject x) =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.JANJCJEIHJC((int)(CS_0024_003C_003E8__locals5.data.IHCHOJFOAAJ - 1));
			};
		}
	}

	public void GPPCGADIOAK(LoopGridViewItem FJBGLHBOJJI)
	{
		JDINPNLHDHL iMBDBDFDNLH = new JDINPNLHDHL(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public void JANJCJEIHJC(int JFDBEBMJNEE)
	{
		CHODPMCJLBO dataById = LKPKEOCIFAI.EPGCKDBGPPF.GetDataById(JFDBEBMJNEE + 1);
		if (dataById == null)
		{
			return;
		}
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById.AKJFLNJEBCF))
		{
			MLKDHFOFLBM dataById2 = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(dataById.AKJFLNJEBCF);
			if (dataById2 != null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(dataById2));
				return;
			}
		}
		if (MMNKMDNMDCA == JFDBEBMJNEE)
		{
			return;
		}
		MMNKMDNMDCA = JFDBEBMJNEE;
		for (int i = 0; i < JHANEIAHKKL.Count; i++)
		{
			JHANEIAHKKL.get_Item(i).HDAMEHKPKIH(i != MMNKMDNMDCA);
		}
		AOIEIJMJKFB.gameObject.SetActive(MMNKMDNMDCA == 0);
		LOKPJHPACEN.gameObject.SetActive(MMNKMDNMDCA == 1);
		if (MMNKMDNMDCA == 0)
		{
			if (AELPKJJDEGP.Count != 0)
			{
				if (!HCNHMOBAKMH.ContainsKey(MMNKMDNMDCA))
				{
					HCNHMOBAKMH.set_Item(MMNKMDNMDCA, true);
					AOIEIJMJKFB.FNDPOPNPFMI = GPPCGADIOAK;
					AOIEIJMJKFB.PLPAJEHLGFB = JDINJDIIABO;
				}
				AOIEIJMJKFB.NDHGHLJMJKB = AELPKJJDEGP.Count;
				AOIEIJMJKFB.OOBMAFNFHCM();
			}
		}
		else if (MMNKMDNMDCA == 1 && CLOLLDCOHEK.Count != 0)
		{
			if (!HCNHMOBAKMH.ContainsKey(MMNKMDNMDCA))
			{
				HCNHMOBAKMH.set_Item(MMNKMDNMDCA, true);
				LOKPJHPACEN.FNDPOPNPFMI = CMBDKABOOCI;
				LOKPJHPACEN.PLPAJEHLGFB = IPGBKNGGDCO;
			}
			LOKPJHPACEN.NDHGHLJMJKB = CLOLLDCOHEK.Count;
			LOKPJHPACEN.OOBMAFNFHCM();
		}
	}
}
