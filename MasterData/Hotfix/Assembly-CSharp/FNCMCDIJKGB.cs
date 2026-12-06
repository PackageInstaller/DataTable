using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FNCMCDIJKGB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Text BKIILIBOOFE;

	private Button LNBCPIMEHFM;

	private Transform KPPPHEIFOFH;

	private Transform EPBDIDEAHAO;

	private ScrollListChild LNCGECFOJDD;

	private List<uint> NGDGFGCBALJ;

	private void OKCFENAJICA(object BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public FNCMCDIJKGB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		EIJFLKEIEOB = true;
		NGHOELNANMG = false;
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NGDGFGCBALJ = (BLBAOLKJKLI.CEGOMBCLFEM as RepeatedField<uint>).ToList();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		for (int i = 0; i < NGDGFGCBALJ.Count; i++)
		{
			new NKMOBDEIEML(LNCGECFOJDD.GHHMGPGKEBD()).NDKIIECELIC((int)NGDGFGCBALJ.get_Item(i));
		}
		Singleton<MessageSystemEx>.Instance.AddListener(1801u, OKCFENAJICA);
	}

	private void AHBFDFNEPFG()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1801u, OKCFENAJICA);
		LHNGKALMHLN.FEGOPPKBHKH(LNCGECFOJDD.transform);
		NGDGFGCBALJ = null;
	}

	private void CABFAEFNFJI()
	{
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BKIILIBOOFE = componentInChildren.GMBACJEEACH<Text>("mText_Text");
		LNBCPIMEHFM = componentInChildren.GMBACJEEACH<Button>("mBtn_Close");
		KPPPHEIFOFH = componentInChildren.GMBACJEEACH<Transform>("mBtn_GrpClose");
		KPPPHEIFOFH.GetComponent<UIContainer>().BAELAHFIHKD().onClick.AddListener(AHBFDFNEPFG);
		EPBDIDEAHAO = componentInChildren.GMBACJEEACH<Transform>("mObj_GrpBg");
		LNCGECFOJDD = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		MHCKECCEIAH.DCCGIKDBLPO(LNBCPIMEHFM).onClick = NODMPBIEKNK;
	}

	private void NODMPBIEKNK(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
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
}
