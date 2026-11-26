using System;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using XLua;

namespace Lens.Gameplay.UI;

public class PetPropertyPanelBridge : IPetDuelPetPropertyPanel
{
	private readonly ModuleFormationPetProperty m_module;

	public bool IsAlive
	{
		get
		{
			if (m_module != null)
			{
				return m_module.scriptObject != null;
			}
			return false;
		}
	}

	public bool IsContentOpen
	{
		get
		{
			if (!IsAlive)
			{
				return false;
			}
			using LuaTable luaTable = m_module.scriptObject.Get<LuaTable>("bind");
			return luaTable?.Get<bool>("go_content") ?? false;
		}
	}

	public bool IsDetailOpen
	{
		get
		{
			if (IsAlive)
			{
				return m_module.scriptObject.DoFunc<bool>("isShowModuleInfoDetail");
			}
			return false;
		}
	}

	public PetPropertyPanelBridge(ModuleFormationPetProperty module)
	{
		m_module = module;
	}

	private void SafeDoAction(string key)
	{
		if (IsAlive)
		{
			m_module.scriptObject.Get<LuaFunction>(key)?.Action(m_module.scriptObject);
		}
	}

	private void SafeDoAction(string key, string fallbackKey)
	{
		if (IsAlive)
		{
			LuaFunction luaFunction = m_module.scriptObject.Get<LuaFunction>(key);
			if (luaFunction != null)
			{
				luaFunction.Action(m_module.scriptObject);
			}
			else
			{
				m_module.scriptObject.Get<LuaFunction>(fallbackKey)?.Action(m_module.scriptObject);
			}
		}
	}

	private void SafeDoAction<T1>(string key, T1 t1)
	{
		if (IsAlive)
		{
			m_module.scriptObject.Get<LuaFunction>(key)?.Action(m_module.scriptObject, t1);
		}
	}

	public void SetDetailCallbacks(Action onDetailChanged)
	{
		if (!IsAlive)
		{
			return;
		}
		using LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("showBattleSkillDetailCallback", onDetailChanged);
		luaTable.Set("hideBattleSkillDetailCallback", onDetailChanged);
		m_module.scriptObject.DoAction("setCallbacks", luaTable);
	}

	public void ClearDetailCallbacks()
	{
		if (IsAlive)
		{
			m_module.scriptObject.Set<string, Action>("_showBattleSkillDetailCallback", null);
			m_module.scriptObject.Set<string, Action>("_hideBattleSkillDetailCallback", null);
		}
	}

	public void ShowModuleInfo(bool show, ulong petGuid = 0uL, bool fromFormation = false)
	{
		if (IsAlive)
		{
			if (!show)
			{
				HideAllSkillDetails();
			}
			m_module.scriptObject.DoAction("showModuleInfo", show, petGuid, fromFormation, LuaCallMode.Self);
		}
	}

	public void HideAllSkillDetails()
	{
		if (IsAlive)
		{
			m_module.scriptObject.DoAction("HideBattleSkillDetail");
			SafeDoAction("HideGeneSkillDetail", "closeGeneSkillTip");
			m_module.scriptObject.DoAction("HidePetSkillTagInfo");
		}
	}

	public void CheckTipsHeight(bool expand)
	{
		SafeDoAction("checkTipsHeight", expand);
	}

	public void SetArrowActive(bool active)
	{
		if (!IsAlive)
		{
			return;
		}
		using LuaTable luaTable = m_module.scriptObject.Get<LuaTable>("bind");
		luaTable?.Set("arrowActive", active);
	}

	public void ShowBattleSkillDetail()
	{
		if (IsAlive)
		{
			m_module.scriptObject.DoAction("ShowBattleSkillDetail");
		}
	}

	public void ShowGeneSkillDetail()
	{
		SafeDoAction("ShowGeneSkillDetail", "showGeneSkillTip");
	}

	public void SwitchPetSkillTagInfo()
	{
		if (IsAlive)
		{
			m_module.scriptObject.DoAction("onSwitchPetSkillTagInfo");
		}
	}

	public void SwitchPetSkillDetail()
	{
		if (IsAlive)
		{
			m_module.scriptObject.DoAction("onSwitchPetSkillDetail");
		}
	}
}
