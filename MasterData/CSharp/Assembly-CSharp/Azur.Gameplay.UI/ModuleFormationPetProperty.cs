using UnityEngine;
using XLua;

namespace Azur.Gameplay.UI;

public class ModuleFormationPetProperty : UILuaModule
{
	private LuaFunction m_LuaInit;

	private LuaFunction m_LuaOpenDetailBtn;

	private LuaFunction m_LuaShowInfo;

	private LuaFunction m_LuaSetKiboFormationState;

	private LuaFunction m_luaHideBattleSkillDetail;

	private LuaFunction m_luaCloseGeneSkillTip;

	private LuaFunction m_luaHidePetSkillTagInfo;

	public override void SetUiName()
	{
		uiName = "moduleFormationPetProperty";
	}

	public override void Initialize(GameObject go)
	{
		base.Initialize(go);
		m_LuaInit = scriptObject.Get<LuaFunction>("Init");
		m_LuaOpenDetailBtn = scriptObject.Get<LuaFunction>("openDetailBtn");
		m_LuaShowInfo = scriptObject.Get<LuaFunction>("showModuleInfo");
		m_LuaSetKiboFormationState = scriptObject.Get<LuaFunction>("setKiboFormationState");
		m_luaHideBattleSkillDetail = scriptObject.Get<LuaFunction>("HideBattleSkillDetail");
		m_luaCloseGeneSkillTip = scriptObject.Get<LuaFunction>("closeGeneSkillTip");
		m_luaHidePetSkillTagInfo = scriptObject.Get<LuaFunction>("HidePetSkillTagInfo");
	}

	public void InitModules(ModuleFormationPetPropertyOptions options)
	{
		using LuaTable a = options.ToLuaTable();
		m_LuaInit.Action(scriptObject, a);
		m_LuaOpenDetailBtn.Action(scriptObject);
	}

	public void Hide()
	{
		m_LuaShowInfo.Action(scriptObject, a2: false, 0);
	}

	public void RefreshModuleInfo(ulong guid)
	{
		m_LuaShowInfo.Action<LuaTable, bool, ulong, bool, object, bool>(scriptObject, a2: true, guid, a4: false, null, a6: false);
	}

	public void SetKiboFormationState()
	{
		m_LuaSetKiboFormationState.Action(scriptObject);
	}

	public void HideAllDetails()
	{
		m_luaHideBattleSkillDetail.Action(scriptObject);
		m_luaCloseGeneSkillTip.Action(scriptObject);
		m_luaHidePetSkillTagInfo.Action(scriptObject);
	}

	public void CheckTipsHeight(bool canScroll)
	{
	}
}
