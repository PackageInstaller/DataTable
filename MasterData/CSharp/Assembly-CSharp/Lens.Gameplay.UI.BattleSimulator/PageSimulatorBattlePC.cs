using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI.BattleSimulator;

[CSPage("pageSimulatorBattlePC")]
public class PageSimulatorBattlePC : Page, IUpdateSystem, IModuleEventSystem<EMainCity>, IUISystem, IEscSystem
{
	public override void Created()
	{
	}

	public void OnUpdate(float time)
	{
		moduleCtrl?.Update();
	}

	public void OnModuleEvent(UIEntity sender, EMainCity eve, BaseModuleEventArgs args = null)
	{
	}

	public void OnEsc()
	{
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RegisterModule();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		bind.GetComponent<LButton>("close_btn").onClick.AddListener(OnCloseBtnClick);
		moduleCtrl.OpenSubModulesByIndex(1);
	}

	public override void OnClose()
	{
		bind.GetComponent<LButton>("close_btn").onClick.RemoveListener(OnCloseBtnClick);
		moduleCtrl.CloseAllSubModules();
		OnCloseCallback();
	}

	private void RegisterModule()
	{
		InitSubModules();
		moduleCtrl.Init();
		moduleCtrl.InitSubModules(0);
		moduleCtrl.AddSubModule(1, "moduleBattlePlayer", bind.GetComponent<RectTransform>("moduleHero"), typeof(ModuleBattlePlayer));
		moduleCtrl.AddSubModule(1, "modulePlayerHp", bind.GetComponent<RectTransform>("modulePlayerHp"), typeof(ModulePlayerHp));
		moduleCtrl.AddSubModule(1, "moduleBossHpList", bind.GetComponent<RectTransform>("moduleBossHpList"), typeof(ModuleBossHpList));
		moduleCtrl.AddSubModule(1, "moduleBattleDialog", bind.GetComponent<RectTransform>("moduleBattleDialog"), typeof(ModuleBattleDialog));
		moduleCtrl.AddSubModule(1, "moduleBattleControl", bind.GetComponent<RectTransform>("moduleSkillControl"), typeof(ModuleBattleControl));
		moduleCtrl.AddSubModule(1, "moduleBattleCombo", bind.GetComponent<RectTransform>("moduleBattleCombo"), typeof(ModuleBattleCombo));
		moduleCtrl.AddSubModule(1, "moduleBattleTextInfo", bind.GetComponent<RectTransform>("moduleBattleTextInfo"), typeof(ModuleBattleTextInfo));
		moduleCtrl.AddSubModule(1, "moduleBattleEffect", bind.GetComponent<RectTransform>("moduleBattleEffect"), typeof(ModuleBattleEffect));
		moduleCtrl.AddSubModule(1, "moduleBattleLimitTime", bind.GetComponent<RectTransform>("moduleBattleLimitTime"), typeof(ModuleBattleLimitTime));
		moduleCtrl.AddSubModule(1, "moduleLeaveWall", bind.GetComponent<RectTransform>("moduleBattleLeaveWall"), typeof(ModuleLeaveWall));
		moduleCtrl.AddSubModule(1, "moduleMovementBlockNew", bind.GetComponent<RectTransform>("moduleMovementBlock"), typeof(ModuleMovementBlockNew));
		moduleCtrl.AddSubModule(1, "moduleBossBuffBar", bind.GetComponent<RectTransform>("moduleBossBuffBar"), typeof(ModuleBossBuffBar));
	}

	private void OnCloseBtnClick()
	{
		BattleManager.ForceOutBattle();
	}
}
