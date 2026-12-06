using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DCCKFPEEINH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform ABDALNLHEPI;

	private VirtualListEx GOHHAFLNAGG;

	private RectTransform DDKJEHBNIIB;

	private GrabScreen MGHEEDMCHNN;

	private SmoothMask MDGEMPAAABJ;

	private RectTransform HJACHMMDFAL;

	private RectTransform PBEDEFJJDIM;

	private GFButton GGMOOAPGDEF;

	private void IBKHNIKNMJB(int JFDBEBMJNEE, OONLPLPJHMF OEDJAIAEONJ)
	{
		HJHFGOKNEEO dMLAAAJAFLL = Singleton<IPEDFCLPJCD>.Instance.HJHFGOKNEEO.get_Item(JFDBEBMJNEE);
		((GBBKJNOOGGE)OEDJAIAEONJ.DMLAAAJAFLL).PKBKGFGNFBL(dMLAAAJAFLL, AKBJJOPGJOK.DBLCICNOKPI.History, 0);
	}

	private OONLPLPJHMF IMEGMNLEKDE()
	{
		GBBKJNOOGGE gBBKJNOOGGE = new GBBKJNOOGGE(null, FAALMOIFKAC.transform);
		return new OONLPLPJHMF
		{
			DNGMPHCIJAM = gBBKJNOOGGE.IIOABMACGMK.gameObject,
			DMLAAAJAFLL = gBBKJNOOGGE
		};
	}

	private void HEOGMHCMIDN()
	{
		bool flag = Singleton<IPEDFCLPJCD>.Instance.HJHFGOKNEEO.Count == 0;
		HNPDKPBBNJF.BOCNBCKMHOI(ABDALNLHEPI, flag);
		if (flag)
		{
			CGBMGEDJEOK.GIHGGCIHBLK(1020005);
		}
		else
		{
			CGBMGEDJEOK.GIHGGCIHBLK(1020048);
		}
		GOHHAFLNAGG.NDHGHLJMJKB = Singleton<IPEDFCLPJCD>.Instance.HJHFGOKNEEO.Count;
		GOHHAFLNAGG.OOBMAFNFHCM();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HNPDKPBBNJF.BOCNBCKMHOI(PBEDEFJJDIM, ECACABAAFDJ: false);
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIPVPChallengeRecordDialog);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIPVPChallengeRecordDialog);
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		};
		GOHHAFLNAGG.ABEOKLHACPO = IMEGMNLEKDE;
		GOHHAFLNAGG.PLPAJEHLGFB = IBKHNIKNMJB;
		HNPDKPBBNJF.BOCNBCKMHOI(ABDALNLHEPI, ECACABAAFDJ: false);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		GOHHAFLNAGG = EBPOFLJGDIC.GMBACJEEACH<VirtualListEx>("mVirtualListEx_List");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		MGHEEDMCHNN = EBPOFLJGDIC.GMBACJEEACH<GrabScreen>("mGrabScreen_Root");
		MDGEMPAAABJ = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_ProgressBar");
		HJACHMMDFAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Item");
		PBEDEFJJDIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardItem1");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward");
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		Singleton<IPEDFCLPJCD>.Instance.IGAJAJFCGGJ(LPFMLLCAINB.MLEIFJFPIHL.CAEHNNNCBHJ.Brief, 0L, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				HEOGMHCMIDN();
			}
		});
	}

	[CompilerGenerated]
	private void IDLKCPODEGA(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			HEOGMHCMIDN();
		}
	}

	public DCCKFPEEINH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}
}
