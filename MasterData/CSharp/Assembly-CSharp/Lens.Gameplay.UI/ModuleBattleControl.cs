using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleBattleControl : UIModule
{
	private enum EBattletStatus
	{
		None = 0,
		PC = 1,
		Mobile = 2,
		Gamepad = 4
	}

	private LuaTable _settingStore = LuaShitManager.GetTable("L_SettingStore");

	public override void Created()
	{
		RegisterModule();
	}

	public override void OnShow()
	{
		RegisterListeners();
		OnRefreshSkillPanel();
	}

	private void RegisterModule()
	{
		InitSubModules();
		moduleCtrl.Init();
		moduleCtrl.InitSubModules(0);
		moduleCtrl.AddSubModule(1, "moduleSkillControlPc", bind.GetComponent<RectTransform>("transParent"), typeof(ModuleBattleControlPC));
		moduleCtrl.AddSubModule(2, "moduleSkillControlMobile", bind.GetComponent<RectTransform>("transParent"), typeof(ModuleBattleControlMobile));
		moduleCtrl.AddSubModule(4, "moduleSkillControlGamepad", bind.GetComponent<RectTransform>("transParent"), typeof(ModuleBattleControlGamepad));
	}

	private void OnRefreshSkillPanel()
	{
		int index = (GamepadUtility.CheckShowGamepadHud() ? 4 : (AppConfigManager.IsPcPlatformForUI ? 1 : 2));
		moduleCtrl.OpenSubModulesByIndex(index, null, isForceSync: true);
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		OnRefreshSkillPanel();
	}

	private void RegisterListeners()
	{
		_settingStore.DoStoreListenCallFunc("refreshEquipment", OnRefreshSkillPanel);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	private void RemoveListeners()
	{
		_settingStore.DoStoreUnListenCallFunc("refreshEquipment", OnRefreshSkillPanel);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnHide()
	{
		RemoveListeners();
	}

	public override void Destroy()
	{
		moduleCtrl.CloseAllSubModules();
		base.Destroy();
	}
}
