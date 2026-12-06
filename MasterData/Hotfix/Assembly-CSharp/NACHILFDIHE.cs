using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NACHILFDIHE : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	public struct HIILKBMEDOE
	{
		public uint GICFPAGICGE;
	}

	public enum CJIJDMEJJGG
	{
		Kill,
		SuppressBreak,
		SingleRestrain,
		DoubleRestrain
	}

	private ScrollListChild EJCDMGAGPKN;

	private Button KOHOOKFPIBO;

	private Button PJMPPHACKOG;

	private List<GameObject> ELNLLEKBFCP = new List<GameObject>();

	private HIILKBMEDOE PENPPFHAHML;

	private void PNOIGEDOIFF()
	{
		KOHOOKFPIBO.onClick.AddListener(ELNDJNFKFON);
		PJMPPHACKOG.onClick.AddListener(ELNDJNFKFON);
	}

	private void FCNPOOKDNDL()
	{
		PENPPFHAHML = (HIILKBMEDOE)MDOEPDEILIN;
		uint gICFPAGICGE = PENPPFHAHML.GICFPAGICGE;
		GDAKNBEGIIL dataById = LKPKEOCIFAI.DNABOKFGJIG.GetDataById(gICFPAGICGE);
		if (dataById == null)
		{
			return;
		}
		foreach (CJIJDMEJJGG value in Enum.GetValues(typeof(CJIJDMEJJGG)))
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(EJCDMGAGPKN.childItem.gameObject, EJCDMGAGPKN.transform);
			ELNLLEKBFCP.Add(gameObject);
			LuaBindingNew luaBindingNew = gameObject?.GetComponent<LuaBindingNew>();
			Text text = luaBindingNew.GMBACJEEACH<Text>("mText_Type");
			Text text2 = luaBindingNew.GMBACJEEACH<Text>("mText_Score");
			switch (value)
			{
			case CJIJDMEJJGG.SingleRestrain:
				text.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82029L).NHIJNFCHPLL);
				text2.text = dataById.HOLNFAIIBEC.PLBJLNMMDCI.ToString();
				break;
			case CJIJDMEJJGG.DoubleRestrain:
				text.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82030L).NHIJNFCHPLL);
				text2.text = dataById.ECAHBINPCLD.PLBJLNMMDCI.ToString();
				break;
			case CJIJDMEJJGG.Kill:
			{
				text.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82027L).NHIJNFCHPLL);
				string text3 = (text2.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82043L).NHIJNFCHPLL), dataById.JEHNCGKBONB.PLBJLNMMDCI.ToString()));
				text2.text = text3;
				break;
			}
			case CJIJDMEJJGG.SuppressBreak:
				text.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82028L).NHIJNFCHPLL);
				text2.text = dataById.KCDKGCDHCHI.PLBJLNMMDCI.ToString();
				break;
			}
		}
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

	private void GCGFEILBGDM()
	{
		KOHOOKFPIBO.onClick.RemoveListener(ELNDJNFKFON);
		PJMPPHACKOG.onClick.RemoveListener(ELNDJNFKFON);
	}

	protected override void FALCDMCOLAO()
	{
		GCGFEILBGDM();
		foreach (GameObject item in ELNLLEKBFCP)
		{
			UnityEngine.Object.Destroy(item);
		}
		ELNLLEKBFCP.Clear();
	}

	public NACHILFDIHE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void FAGHHFMMNLH()
	{
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		EJCDMGAGPKN = component.GMBACJEEACH<ScrollListChild>("mGripListContent");
		KOHOOKFPIBO = component.GMBACJEEACH<Button>("m_BtnCloseBg");
		Transform transform = component.GMBACJEEACH<Transform>("m_BtnClose");
		PJMPPHACKOG = transform.GetComponent<UIContainer>().BAELAHFIHKD();
		FCNPOOKDNDL();
		PNOIGEDOIFF();
	}

	private void ELNDJNFKFON()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(111, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}
}
