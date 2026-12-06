using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IFEMKPCGONP
{
	private Transform KMJIHGABOMM;

	public Text PICPIOIIJDN;

	public Text PMPPIENCOIJ;

	public Text AOGLMLLNCLI;

	public Text JCJJOAEKCGH;

	public Button KPPAFEFDIFG;

	public Button GHHOGAGJKKM;

	public Button ODMDJJGEFML;

	public GFPSHintContainer EMGMCLDNNHL;

	public Text LJLBPLNFPDO;

	public Transform NNEKOHGNLJN;

	public Transform PHBEMNHAMJL;

	public Transform OFKNJMCOOJN;

	public Transform MHBPPKMCCLO;

	public Transform PLJBPGHCCPJ;

	public Text IKFNLGCKOKN;

	public ScrollListChild GBJGCGIMDIB;

	public IFEMKPCGONP(Transform KMJIHGABOMM)
	{
		this.KMJIHGABOMM = KMJIHGABOMM;
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		PICPIOIIJDN = component.GMBACJEEACH<Text>("mTxtStage");
		PMPPIENCOIJ = component.GMBACJEEACH<Text>("mTxtSuggestion1");
		AOGLMLLNCLI = component.GMBACJEEACH<Text>("mTxtSuggestion2");
		JCJJOAEKCGH = component.GMBACJEEACH<Text>("mTxtSuggestion3");
		LJLBPLNFPDO = component.GMBACJEEACH<Text>("mTxtFailed");
		KPPAFEFDIFG = MHCKECCEIAH.LAHMENLJLNI(component.GMBACJEEACH<Transform>("mBtnRestart"));
		GHHOGAGJKKM = MHCKECCEIAH.LAHMENLJLNI(component.GMBACJEEACH<Transform>("mBtnConfirm"));
		ODMDJJGEFML = MHCKECCEIAH.LAHMENLJLNI(component.GMBACJEEACH<Transform>("mBtnReplay"));
		EMGMCLDNNHL = component.GMBACJEEACH<Transform>("m_BtnReplayPS")?.GetComponent<GFPSHintContainer>();
		NNEKOHGNLJN = component.GMBACJEEACH<Transform>("mTrans_GrpDescription");
		PHBEMNHAMJL = component.GMBACJEEACH<Transform>("mTrans_GrpFailResult");
		OFKNJMCOOJN = component.GMBACJEEACH<Transform>("mTrans_GrpTextTittle");
		MHBPPKMCCLO = component.GMBACJEEACH<Transform>("mTrans_GrpSuggestion");
		PLJBPGHCCPJ = component.GMBACJEEACH<Transform>("mTrans_GrpItemList");
		IKFNLGCKOKN = component.GMBACJEEACH<Text>("mText_GrpItemText");
		GBJGCGIMDIB = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItemContent");
	}
}
