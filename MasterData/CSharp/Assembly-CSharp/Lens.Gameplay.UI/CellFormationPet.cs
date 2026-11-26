using Azur.Gameplay.UI;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellFormationPet : UILuaModule
{
	private LuaFunction m_setPetDataContent;

	private LuaFunction m_SetSelectNew;

	public override void Initialize(GameObject go)
	{
		base.Initialize(go);
		m_setPetDataContent = scriptObject.SafeGet<LuaFunction>("setPetDataContent");
		m_SetSelectNew = scriptObject.SafeGet<LuaFunction>("setSelectNew");
	}

	public override void SetUiName()
	{
		uiName = "CellFormationPet";
	}

	public void SetPetDataContent(ulong petGuid)
	{
		m_setPetDataContent.Call(scriptObject, petGuid);
	}

	public void SetSelectNew(bool isSelect)
	{
		m_SetSelectNew.Call(scriptObject, isSelect);
	}
}
