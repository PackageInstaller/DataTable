using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.UI;

[CSPage("PageSimulatorMain")]
public class PageSimulatorMain : Page, IUpdateSystem, IEscSystem, IUISystem
{
	private LuaTable _settingStore = LuaShitManager.GetTable("L_SettingStore");

	private const string BTN_FORMATION = "btn_formation";

	private const string BTN_BATTLE = "btn_battle";

	private const string BTN_SCENE = "btn_scene";

	private const string BTN_MOUNT_SELECT = "btn_mountSelect";

	private const string BTN_MOUNT = "btn_mount";

	private const string BTN_OUT_MOUNT = "btn_outMount";

	private const string BTN_PET = "btn_pet";

	private const string BTN_MONSTER = "btn_monster";

	private const string BTN_DECORATE = "btn_decorate";

	private const string BTN_SELECTMAIN = "btn_selectMain";

	private LButton m_BtnNpc;

	private LButton m_BtnFormation;

	private LButton m_BtnBattle;

	private LButton m_BtnScene;

	private LButton m_BtnMountSelect;

	private LButton m_BtnMount;

	private LButton m_BtnOutMount;

	private LButton m_BtnPet;

	private LButton m_BtnMonster;

	private LButton m_BtnDecorate;

	private LButton m_BtnSelectMain;

	private int m_savedState = 1;

	public override void Created()
	{
		BindComponents();
	}

	private void BindComponents()
	{
		m_BtnFormation = bind.GetComponent<LButton>("btn_formation");
		m_BtnBattle = bind.GetComponent<LButton>("btn_battle");
		m_BtnScene = bind.GetComponent<LButton>("btn_scene");
		m_BtnMountSelect = bind.GetComponent<LButton>("btn_mountSelect");
		m_BtnMount = bind.GetComponent<LButton>("btn_mount");
		m_BtnOutMount = bind.GetComponent<LButton>("btn_outMount");
		m_BtnPet = bind.GetComponent<LButton>("btn_pet");
		m_BtnMonster = bind.GetComponent<LButton>("btn_monster");
		m_BtnDecorate = bind.GetComponent<LButton>("btn_decorate");
		m_BtnSelectMain = bind.GetComponent<LButton>("btn_selectMain");
		m_BtnFormation?.onClick.AddListener(OnClickFormation);
		m_BtnBattle?.onClick.AddListener(OnClickBattle);
		m_BtnScene?.onClick.AddListener(OnClickScene);
		m_BtnMountSelect?.onClick.AddListener(OnClickMountSelect);
		m_BtnMount?.onClick.AddListener(OnClickMount);
		m_BtnOutMount?.onClick.AddListener(OnClickOutMount);
		m_BtnPet?.onClick.AddListener(OnClickPet);
		m_BtnMonster?.onClick.AddListener(OnClickMonster);
		m_BtnDecorate?.onClick.AddListener(OnClickDecorate);
		m_BtnSelectMain?.onClick.AddListener(OnClickSelectMain);
	}

	public void OnUpdate(float deltaTime)
	{
		if (moduleCtrl != null)
		{
			moduleCtrl.Update();
		}
	}

	public override void OnPreOpen()
	{
		Debug.LogError("进入模拟器总共花费" + Time.realtimeSinceStartup + "秒");
		RegisterModule();
		moduleCtrl.OpenSubModulesByIndex(1);
	}

	private void RegisterModule()
	{
		InitSubModules();
		moduleCtrl.Init();
		moduleCtrl.InitSubModules(0);
		moduleCtrl.AddSubModule(131073, "moduleMovementBlockNew", bind.GetComponent<RectTransform>("transMovementBlock"), typeof(ModuleMovementBlockNew));
		moduleCtrl.AddSubModule(131072, "moduleRealTimePetCatch", rectTransform, typeof(ModuleRealTimePetCatch));
		moduleCtrl.AddSubModule(1, "moduleBattleControl", bind.GetComponent<RectTransform>("transSkillControl"), typeof(ModuleBattleControl));
		RegisterListeners();
	}

	public void EnterPetCatchAimState()
	{
		m_savedState = moduleCtrl.curState;
		moduleCtrl.OpenSubModulesByIndex(131072, null, isForceSync: true);
		overrideInputMap = EInputMapType.RealTimePetCatch;
		InputManager.SetInputmap(EInputMapType.RealTimePetCatch, enableUI: true);
	}

	public void ExitPetCatchAimState()
	{
		overrideInputMap = EInputMapType.MainInputMap;
		InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		moduleCtrl.OpenSubModulesByIndex(m_savedState, null, isForceSync: true);
	}

	public override void OnClose()
	{
		m_BtnFormation?.onClick.RemoveListener(OnClickFormation);
		m_BtnBattle?.onClick.RemoveListener(OnClickBattle);
		m_BtnScene?.onClick.RemoveListener(OnClickScene);
		m_BtnMountSelect?.onClick.RemoveListener(OnClickMountSelect);
		m_BtnMount?.onClick.RemoveListener(OnClickMount);
		m_BtnOutMount?.onClick.RemoveListener(OnClickOutMount);
		m_BtnPet?.onClick.RemoveListener(OnClickPet);
		m_BtnMonster?.onClick.RemoveListener(OnClickMonster);
		m_BtnDecorate?.onClick.RemoveListener(OnClickDecorate);
		m_BtnSelectMain?.onClick.RemoveListener(OnClickSelectMain);
		moduleCtrl.CloseAllSubModules();
		RemoveListeners();
	}

	private void OnClickNpc()
	{
	}

	private void OnClickSelectMain()
	{
		UIManager.Open("PageSimulatorChangeDefaultHero");
	}

	private void OnClickFormation()
	{
		UIManager.Open("PageCreateTestTeam");
	}

	private void OnClickBattle()
	{
		UIManager.Open("PageCreateTestBattle");
	}

	private void OnClickScene()
	{
		MJLog.LogError("Release包无法打开传送界面");
	}

	private void OnClickMountSelect()
	{
		MJLog.LogError("Release包无法打开坐骑选择界面");
	}

	private void OnClickMount()
	{
		Mount();
	}

	private void OnClickOutMount()
	{
		OutMount();
	}

	private void OnClickPet()
	{
		UIManager.Open("PageTestCreatePet");
	}

	private void OnClickMonster()
	{
		UIManager.Open("PageCreateTestMonster");
	}

	private void OnClickDecorate()
	{
		UIManager.Open("pageDecorateDemo");
	}

	private void Mount()
	{
		if (AzurWorld.playerMgr?.myPlayerUnitAdapter != null)
		{
			AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchToMountMainControl();
		}
	}

	private void OutMount()
	{
		if (AzurWorld.playerMgr?.myPlayerUnitAdapter != null)
		{
			AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchOutMountMainControl();
		}
	}

	public void OnEsc()
	{
	}

	private void RegisterListeners()
	{
		_settingStore.DoStoreListenCallFunc("refreshEquipment", OnRefreshEquipment);
	}

	private void RemoveListeners()
	{
		_settingStore.DoStoreUnListenCallFunc("refreshEquipment", OnRefreshEquipment);
	}

	private void OnRefreshEquipment()
	{
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			UIManager.Close("pageShortcutGuidePc");
		}
	}
}
