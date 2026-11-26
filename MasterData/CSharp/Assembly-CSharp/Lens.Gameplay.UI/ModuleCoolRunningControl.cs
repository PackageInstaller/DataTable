using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleCoolRunningControl : UIModule
{
	private enum EPlatformStatus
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
		OnRefreshPanel();
	}

	public override void OnClose()
	{
		RemoveListeners();
		moduleCtrl.CloseAllSubModules();
	}

	private void RegisterModule()
	{
		InitSubModules();
		moduleCtrl.Init();
		moduleCtrl.InitSubModules(0);
		moduleCtrl.AddSubModule(1, "moduleCoolRunningControlPc", bind.GetComponent<RectTransform>("transParent"), typeof(ModuleCoolRunningControlPC));
		moduleCtrl.AddSubModule(2, "moduleCoolRunningControlMobile", bind.GetComponent<RectTransform>("transParent"), typeof(ModuleCoolRunningControlMobile));
	}

	private void OnRefreshPanel()
	{
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		moduleCtrl.OpenSubModulesByIndex(isPcPlatformForUI ? 1 : 2, null, isForceSync: true);
	}

	private void RegisterListeners()
	{
		_settingStore.DoStoreListenCallFunc("refreshEquipment", OnRefreshPanel);
	}

	private void RemoveListeners()
	{
		_settingStore.DoStoreUnListenCallFunc("refreshEquipment", OnRefreshPanel);
	}
}
