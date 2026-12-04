using System.Collections.Generic;
using System.Threading;
using CfgTable;
using Cinemachine;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using NetProtocol.Enum;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_Start : BaseBattleCommandView<BaseBattleCommand>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.Min;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		CancellationTokenSource rCancel = cancel;
		await base.OnPlayUpdate(unit);
		long num = GameDataCenter.PlayerData?.pid ?? 0;
		PlayerPreferenceBool playerPreferenceBool = new PlayerPreferenceBool("Game_BattleLockPreview_" + num, defaultValue: true);
		ctrl.SetLockPreviewEnabled(playerPreferenceBool);
		PlayerPreferenceBool playerPreferenceBool2 = new PlayerPreferenceBool("Game_BattleAcc_" + num);
		if ((bool)playerPreferenceBool2)
		{
			ctrl.Accelerate(playerPreferenceBool2);
		}
		PlayerPreferenceBool playerPreferenceBool3 = new PlayerPreferenceBool("Game_BattleAuto_" + num);
		if ((bool)playerPreferenceBool3)
		{
			Singleton<BattleManager>.Instance.AutoBattle(playerPreferenceBool3).Forget();
		}
		PlayerPreferenceBool playerPreferenceBool4 = new PlayerPreferenceBool("Game_BattleSkipCloseUp");
		ctrl.SkipCloseUp(playerPreferenceBool4);
		BattleTeamId rStrikeTeam = ctrl.data.enterPod.strikeTeam;
		UIBattleRaid.UD_BattleRaid data = UIBattleRaid.UD_BattleRaid.Create(rStrikeTeam);
		if (!(await ManagerCenter.UI.ShowWindowAsync<UIBattleRaid>(data)))
		{
			Singleton<LoadingModule>.Instance.EndLoading();
			Singleton<BattleManager>.Instance.StopLoadingEffect().Forget();
			return;
		}
		Singleton<LoadingModule>.Instance.EndLoading();
		Singleton<BattleManager>.Instance.StopLoadingEffect().Forget();
		ctrl.sceneCtrl.vc_StrikeEnemyStart.gameObject.SetActive(value: false);
		ctrl.sceneCtrl.vc_StrikeSelfStart.gameObject.SetActive(value: false);
		ctrl.sceneCtrl.vc_StrikeEnemy.gameObject.SetActive(value: false);
		ctrl.sceneCtrl.vc_StrikeSelf.gameObject.SetActive(value: false);
		await ShowTeamBorn(ctrl.data.teams.get_Item(1), ctrl.sceneCtrl.vc_StrikeEnemyStart, ctrl.sceneCtrl.vc_StrikeEnemy, 2f, rCancel);
		if (rCancel.IsCancellationRequested)
		{
			rCancel.Throw();
			return;
		}
		List<UnitView> list = ctrl.data.teams.get_Item(0).units.FindAll((UnitView x) => x.unitType == EUnitType.Hero);
		if (list.Count > 0)
		{
			int index = Random.Range(0, list.Count);
			UnitView unitView = list.get_Item(index);
			CfgSkin cfgSkin = TableCenter.skin.Get(unitView.skinID);
			int num2 = rStrikeTeam switch
			{
				BattleTeamId.Blue => 2, 
				BattleTeamId.Red => 1, 
				_ => 0, 
			};
			if (num2 < cfgSkin.BattleBubbleHeroIn.Count)
			{
				ctrl.bubbleController.ShowBubble(cfgSkin.BattleBubbleHeroIn.get_Item(num2), unitView);
			}
		}
		await ShowTeamBorn(ctrl.data.teams.get_Item(0), ctrl.sceneCtrl.vc_StrikeSelfStart, ctrl.sceneCtrl.vc_StrikeSelf, 3.5f, rCancel);
		if (rCancel.IsCancellationRequested)
		{
			rCancel.Throw();
			return;
		}
		ManagerCenter.UI.CloseWindow<UIBattleRaid>();
		if (rCancel.IsCancellationRequested)
		{
			rCancel.Throw();
			return;
		}
		await ctrl.orderCtrl.Start();
		if (rCancel.IsCancellationRequested)
		{
			rCancel.Throw();
			return;
		}
		ctrl.cameraCtrl.ResetCamera();
		ctrl.guideCtrl.StartGuide().Forget();
	}

	private async UniTask ShowTeamBorn(BattleTeamView team, CinemachineVirtualCamera startCamera, CinemachineVirtualCamera endCamera, float minTime, CancellationTokenSource cancel)
	{
		if ((bool)startCamera)
		{
			startCamera.gameObject.SetActive(value: true);
		}
		await UniTask.Yield();
		if (cancel.IsCancellationRequested)
		{
			cancel.Throw();
			return;
		}
		foreach (UnitView unit in team.units)
		{
			if (!string.IsNullOrEmpty(unit.property.bornTimeline))
			{
				unit.GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent).PlayTimeline(unit.property.bornTimeline).Forget();
			}
		}
		if ((bool)endCamera)
		{
			endCamera.gameObject.SetActive(value: true);
		}
		if ((bool)startCamera)
		{
			startCamera.gameObject.SetActive(value: false);
		}
		await Singleton<TimerManager>.Instance.StartOneTimer(minTime).AwaitTimer();
		if ((bool)endCamera)
		{
			endCamera.gameObject.SetActive(value: false);
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
