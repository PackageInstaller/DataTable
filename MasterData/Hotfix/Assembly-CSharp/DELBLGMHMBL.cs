using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DELBLGMHMBL : global::ILIPKMFINDP<CNHKAIGGCEJ.BCFKPPDIGDJ>
{
	private Text ADDOEFIDCLO;

	public override void OOBMAFNFHCM()
	{
		switch (CFAFBBKOGLP)
		{
		case CNHKAIGGCEJ.BCFKPPDIGDJ.Weapon:
			ADDOEFIDCLO.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(1056L).NHIJNFCHPLL.EFBNCCHMFCE;
			break;
		case CNHKAIGGCEJ.BCFKPPDIGDJ.TalentKey:
			ADDOEFIDCLO.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(5201L).NHIJNFCHPLL.EFBNCCHMFCE;
			break;
		}
	}

	protected override void IBFLLHDMMKE()
	{
		base.IBFLLHDMMKE();
		LJIFGCCBABD(NGADOECMJMP: true);
	}

	public DELBLGMHMBL(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ADDOEFIDCLO = componentInChildren.GMBACJEEACH<Text>("mText_Name");
	}
}
