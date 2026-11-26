using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleMovementBlockNew : UIModule
{
	private enum EEquipmentStatus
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
		OnRefreshEquipment();
	}

	private void RegisterModule()
	{
		InitSubModules();
		moduleCtrl.Init();
		moduleCtrl.InitSubModules(0);
		moduleCtrl.AddSubModule(1, "moduleMovementBlockPc", bind.GetComponent<RectTransform>("transParent"), typeof(ModuleMovementBlockPc));
		moduleCtrl.AddSubModule(2, "moduleMovementBlockMobile", bind.GetComponent<RectTransform>("transParent"), typeof(ModuleMovementBlockMobile));
	}

	private void OnRefreshEquipment()
	{
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		moduleCtrl.OpenSubModulesByIndex(isPcPlatformForUI ? 1 : 2, null, isForceSync: true);
	}

	private void RegisterListeners()
	{
		_settingStore.DoStoreListenCallFunc("refreshEquipment", OnRefreshEquipment);
	}

	private void RemoveListeners()
	{
		_settingStore.DoStoreUnListenCallFunc("refreshEquipment", OnRefreshEquipment);
	}

	public override void OnClose()
	{
		RemoveListeners();
		moduleCtrl.CloseAllSubModules();
	}
}
