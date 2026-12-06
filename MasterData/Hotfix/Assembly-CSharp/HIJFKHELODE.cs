using CommonFrameWork;
using TMPro;
using UnityEngine;
using XLua.LuaUiBind;

public class HIJFKHELODE : IIGFEDEEJDA
{
	private TMP_Text DNLIJLNAOAG;

	private TMP_Text BKFDGFFBJAF;

	private CanvasGroup JLIPOGFEGML;

	public HIJFKHELODE(GameObject IIHMKDNGOAA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -17;
		/*Error near IL_0004: Unknown opcode: 0xF7*/;
	}

	public override void ENGADFKMDHK()
	{
		JLIPOGFEGML.alpha = 0f;
		base.ENGADFKMDHK();
	}

	public override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
		JLIPOGFEGML.alpha = 0f;
	}

	protected override void MIBADDELPJD()
	{
		LuaBindingNew component = JPBINDCFGPI.GetComponent<LuaBindingNew>();
		DNLIJLNAOAG = component.GMBACJEEACH<TMP_Text>("mTextMeshProUGUI_Name");
		BKFDGFFBJAF = component.GMBACJEEACH<TMP_Text>("mTextMeshProUGUI_Content");
		JLIPOGFEGML = component.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Root");
	}

	public override void FJCKNDEFDKB(ABLIPPCGLLA CGLMHDBLEKB)
	{
		base.FJCKNDEFDKB(CGLMHDBLEKB);
		int commanderHintID = AdvEngineController.CommanderHintID;
		string text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(commanderHintID).EIMFKKINHMG.EFBNCCHMFCE;
		string text2 = ((JPKBLHJDOAI.MEKONCAOKFG(CGLMHDBLEKB.LOFOELMBDBM) == text) ? Singleton<AccountNetCmdHandler>.Instance.GetName() : CGLMHDBLEKB.LOFOELMBDBM.EFBNCCHMFCE);
		DNLIJLNAOAG.text = text2;
		CKAPHICAFCE cKAPHICAFCE = Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH();
		string text3 = ((!KBEBLHEANKM.LHPJEEKKJCE() || cKAPHICAFCE != CKAPHICAFCE.Female) ? CGLMHDBLEKB.EFAOABPGIJN.EFBNCCHMFCE : CGLMHDBLEKB.OOCDACDOOPE.EFBNCCHMFCE);
		BKFDGFFBJAF.text = text3;
	}
}
