using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleSkyBattleControl : UIModule
{
	private enum EBattletStatus
	{
		None,
		PC,
		Mobile
	}

	private LuaTable _settingStore = LuaShitManager.GetTable("L_SettingStore");

	public override void Created()
	{
		RegisterModule();
	}

	public override void OnOpen()
	{
		RegisterListeners();
		OnRefreshSkillPanel();
	}

	private void RegisterModule()
	{
		InitSubModules();
		moduleCtrl.Init();
		moduleCtrl.InitSubModules(0);
		moduleCtrl.AddSubModule(1, "moduleSkyBattleControlPc", bind.GetComponent<RectTransform>("transParent"), typeof(ModuleSkyBattleControlPC));
		moduleCtrl.AddSubModule(2, "moduleSkyBattleControlMobile", bind.GetComponent<RectTransform>("transParent"), typeof(ModuleSkyBattleControlMobile));
	}

	private void OnRefreshSkillPanel()
	{
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		moduleCtrl.OpenSubModulesByIndex(isPcPlatformForUI ? 1 : 2, null, isForceSync: true);
	}

	private void RegisterListeners()
	{
		_settingStore.DoStoreListenCallFunc("refreshEquipment", OnRefreshSkillPanel);
	}

	private void RemoveListeners()
	{
		_settingStore.DoStoreUnListenCallFunc("refreshEquipment", OnRefreshSkillPanel);
	}

	public override void OnClose()
	{
		RemoveListeners();
		moduleCtrl.CloseAllSubModules();
	}
}
