using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

internal sealed class NCLOFAMEKDM
{
	public readonly Button KOEODCJFJFN;

	public readonly ScrollListChild MNNKBJFLKEN;

	public NCLOFAMEKDM(Transform IIHMKDNGOAA)
	{
		LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KOEODCJFJFN = componentInChildren.GMBACJEEACH<Button>("mBtn_BtnBack");
		MNNKBJFLKEN = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Map");
		AIKLLLOGGOI.BNMIMODLHDJ(componentInChildren.transform, "Root/GrpTop/TabModeList", "Root/GrpTop/TabModeList_PC", "Root/GrpTop/GrpTopLeftBtn/BtnHome", "Root/GrpTop/GrpTopLeftBtn/BtnDescription", "Root/Trans_Package_1", "Root/Trans_Quest_2", "Root/Trans_ChrState_4", "Root/Trans_End_5");
		MNNKBJFLKEN.gameObject.SetActive(value: true);
	}
}
