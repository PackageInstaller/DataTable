using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using LFloatMath.Math;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class BattleRenderContrller : TController
{
	public BattleData data;

	private int _accGuid;

	public BattleRenderSceneController sceneCtrl { get; private set; }

	public BattleRenderQueueController queueCtrl { get; private set; }

	public BattleOrderController orderCtrl { get; private set; }

	public BattleRenderTurnController turnCtrl { get; private set; }

	public BattleRenderCloseUpController closeUpCtrl { get; private set; }

	public BattleRenderCollisionController collisionCtrl { get; private set; }

	public BattleRenderMapController renderMapCtrl { get; private set; }

	public BattleRenderHaloController haloCtrl { get; private set; }

	public BattleTouchController touchCtrl { get; private set; }

	public BattleRenderHideController hideCtrl { get; private set; }

	public BattleCameraController cameraCtrl { get; private set; }

	public BattleGuideController guideCtrl { get; private set; }

	public BattleRenderBubbleController bubbleController { get; private set; }

	public BattleRenderNervousController nervousController { get; private set; }

	public bool pause { get; private set; }

	public bool isAccelerate => _accGuid > 0;

	public bool lockPreviewEnabled { get; private set; } = true;

	public void SetLockPreviewEnabled(bool value)
	{
		new PlayerPreferenceBool("Game_BattleLockPreview_" + (GameDataCenter.PlayerData?.pid ?? 0), defaultValue: true).Value = value;
		if (lockPreviewEnabled == value)
		{
			return;
		}
		lockPreviewEnabled = value;
		if (data == null)
		{
			return;
		}
		foreach (UnitView unit in data.units)
		{
			unit.GetComponent<LockPreviewComponent>(ETComponentType.LockPreviewComponent)?.RefreshPreviewState();
		}
	}

	public async UniTask Initialize(BattleEnterPOD result, CancellationToken loadingCancel)
	{
		sceneCtrl = new BattleRenderSceneController();
		queueCtrl = new BattleRenderQueueController();
		orderCtrl = new BattleOrderController();
		turnCtrl = new BattleRenderTurnController();
		closeUpCtrl = new BattleRenderCloseUpController();
		collisionCtrl = new BattleRenderCollisionController();
		renderMapCtrl = new BattleRenderMapController();
		haloCtrl = new BattleRenderHaloController();
		touchCtrl = new BattleTouchController();
		hideCtrl = new BattleRenderHideController();
		cameraCtrl = new BattleCameraController();
		guideCtrl = new BattleGuideController();
		bubbleController = new BattleRenderBubbleController();
		nervousController = new BattleRenderNervousController();
		AddSubController(sceneCtrl);
		AddSubController(queueCtrl);
		AddSubController(orderCtrl);
		AddSubController(turnCtrl);
		AddSubController(closeUpCtrl);
		AddSubController(collisionCtrl);
		AddSubController(renderMapCtrl);
		AddSubController(haloCtrl);
		AddSubController(touchCtrl);
		AddSubController(hideCtrl);
		AddSubController(cameraCtrl);
		AddSubController(guideCtrl);
		AddSubController(bubbleController);
		AddSubController(nervousController);
		data = new BattleData();
		data.Initialize(result, 0);
		await sceneCtrl.Initialize(this, loadingCancel);
		await queueCtrl.Initialize(this, loadingCancel);
		await orderCtrl.Initialize(this, loadingCancel);
		await turnCtrl.Initialize(this, loadingCancel);
		await closeUpCtrl.Initialize(this, loadingCancel);
		await touchCtrl.Initialize(this, loadingCancel);
		await hideCtrl.Initialize(this, loadingCancel);
		await cameraCtrl.Initialize(this, loadingCancel);
		await guideCtrl.Initialize(this, loadingCancel);
		await bubbleController.Initialize(this, loadingCancel);
		await nervousController.Initialize(this, loadingCancel);
		await renderMapCtrl.Initialize(this, loadingCancel);
		await haloCtrl.Initialize(this, loadingCancel);
		ManagerCenter.Entity.EnableGroup(4);
		ManagerCenter.Entity.EnableGroup(5);
		await AfterInitialize(result, loadingCancel);
		loadingCancel.ThrowIfCancellationRequested();
	}

	public async UniTask Restart(BattleEnterPOD result, int restartCount, CancellationToken cancel)
	{
		pause = false;
		if (_accGuid > 0)
		{
			Singleton<TimeScaleManager>.Instance.RemoveTimeScale(_accGuid);
			_accGuid = 0;
		}
		ManagerCenter.Timeline.ClearAudioSheet();
		Singleton<BattleEffectManager>.Instance.StopAll();
		sceneCtrl.BeforeRestart(result);
		queueCtrl.BeforeRestart(result);
		orderCtrl.BeforeRestart(result);
		turnCtrl.BeforeRestart(result);
		closeUpCtrl.BeforeRestart(result);
		renderMapCtrl.BeforeRestart(result);
		haloCtrl.BeforeRestart(result);
		collisionCtrl.BeforeRestart(result);
		touchCtrl.BeforeRestart(result);
		hideCtrl.BeforeRestart(result);
		cameraCtrl.BeforeRestart(result);
		guideCtrl.BeforeRestart(result);
		bubbleController.BeforeRestart(result);
		nervousController.BeforeRestart(result);
		data?.Dispose();
		data = new BattleData();
		data.Initialize(result, restartCount);
		await sceneCtrl.AfterRestart(result, cancel);
		await queueCtrl.AfterRestart(result, cancel);
		await orderCtrl.AfterRestart(result, cancel);
		await turnCtrl.AfterRestart(result, cancel);
		await closeUpCtrl.AfterRestart(result, cancel);
		await collisionCtrl.AfterRestart(result, cancel);
		await renderMapCtrl.AfterRestart(result, cancel);
		await haloCtrl.AfterRestart(result, cancel);
		await touchCtrl.AfterRestart(result, cancel);
		await hideCtrl.AfterRestart(result, cancel);
		await cameraCtrl.AfterRestart(result, cancel);
		await guideCtrl.AfterRestart(result, cancel);
		await bubbleController.AfterRestart(result, cancel);
		await nervousController.AfterRestart(result, cancel);
		await AfterInitialize(result, cancel);
		cancel.ThrowIfCancellationRequested();
	}

	private async UniTask AfterInitialize(BattleEnterPOD result, CancellationToken cancel)
	{
		List<UnitView> allUnits = data.units;
		for (int i = 0; i < allUnits.Count; i++)
		{
			await allUnits.get_Item(i).InitializeView();
			cancel.ThrowIfCancellationRequested();
			allUnits.get_Item(i).GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).Enable();
		}
		for (int j = 0; j < result.teams.Count; j++)
		{
			BattleTeamViewPOD battleTeamViewPOD = result.teams.get_Item(j);
			if (battleTeamViewPOD.teamIndex == 1)
			{
				nervousController.SetBgmByTeam(battleTeamViewPOD);
				break;
			}
		}
		await Preload();
		cancel.ThrowIfCancellationRequested();
		if (Singleton<GuideModule>.Instance.enabled)
		{
			guideCtrl.CreateGuide();
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (!pause && data != null)
		{
			int count = data.units.Count;
			for (int i = 0; i < count; i++)
			{
				int index = count - i - 1;
				data.units.get_Item(index).OnUpdate(deltaTime);
			}
		}
	}

	public async UniTask ChangeMonsterTeam(BattleTeamViewPOD battleTeam)
	{
		data.RemoveMonsterTeam(battleTeam);
		data.SetTeam(battleTeam);
		if (data.teams.TryGetValue(1, out var rTeamData))
		{
			for (int i = 0; i < rTeamData.units.Count; i++)
			{
				UnitView rUnit = rTeamData.units.get_Item(i);
				await rUnit.InitializeView();
				rUnit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).Enable();
			}
		}
		nervousController.SetBgmByTeam(battleTeam);
		haloCtrl.MarkDirty();
	}

	public async UniTask ResetSelfTeamToBorn(CancellationToken cancel)
	{
		BattleSceneConfig sceneConfig = BattleSceneGlobal.GetSceneConfig(TableCenter.battleScene.Get(data.sceneId).BattleSceneFile);
		BattleTeamView battleTeamView = data.teams.get_Item(0);
		LVector2 lVector = sceneConfig.redForward.ToLVector2();
		List<UniTask> rTasks = ListPool<UniTask>.Get();
		for (int i = 0; i < battleTeamView.units.Count; i++)
		{
			UnitView unitView = battleTeamView.units.get_Item(i);
			if (!unitView.IsDead() && unitView.summoner == 0 && unitView.unitType != EUnitType.Totem && unitView.formationIndex >= 0)
			{
				unitView.pos = sceneConfig.redPos.get_Item(unitView.formationIndex).ToLVector2();
				if (lVector != LVector2.zero)
				{
					unitView.forward = lVector.normalized;
				}
				UnitViewComponent component = unitView.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
				rTasks.Add(component.SyncPos().AttachExternalCancellation(cancel));
			}
		}
		await UniTask.WhenAll(rTasks);
		ListPool<UniTask>.Put(rTasks);
	}

	protected override void OnDispose()
	{
		if (_accGuid > 0)
		{
			Singleton<TimeScaleManager>.Instance.RemoveTimeScale(_accGuid);
			_accGuid = 0;
		}
		data?.Dispose();
		data = null;
		ManagerCenter.Entity.DisableGroup(4);
		ManagerCenter.Entity.DisableGroup(5);
	}

	private UniTask Preload()
	{
		List<UniTask> list = new List<UniTask>();
		for (int i = 0; i < data.units.Count; i++)
		{
			List<string> effects = BattleScriptableLoader.GetEffects(data.units.get_Item(i).roleName);
			if (effects != null)
			{
				for (int j = 0; j < effects.Count; j++)
				{
					string effectName = effects.get_Item(j);
					list.Add(PreloadRoleEffect(data.units.get_Item(i), effectName));
				}
			}
		}
		list.Add(PreloadEffect("Res/03_Prefabs/Common/Battle/TargetSelect/Circle.prefab"));
		list.Add(PreloadEffect("Res/03_Prefabs/Common/Battle/TargetSelect/Cub.prefab"));
		list.Add(PreloadEffect("Res/03_Prefabs/Common/Battle/TargetSelect/ChargeCircle.prefab"));
		list.Add(PreloadEffect("Res/03_Prefabs/Common/Battle/TargetSelect/Fan.prefab"));
		list.Add(PreloadEffect("Res/03_Prefabs/Common/Battle/TargetSelect/InputUnit.prefab"));
		list.Add(PreloadEffect("Res/03_Prefabs/Common/Battle/TargetSelect/SkillRange.prefab"));
		return UniTask.WhenAll(list);
	}

	private async UniTask PreloadRoleEffect(UnitView unit, string effectName)
	{
		EffectComponent component = unit.GetComponent<EffectComponent>(ETComponentType.EffectComponent);
		if (component != null)
		{
			string roleEffectPath = component.GetRoleEffectPath(effectName);
			BattleSceneEntityView rEntity = ManagerCenter.Entity.Get(roleEffectPath, 5) as BattleSceneEntityView;
			if (await rEntity.Load() != EntityLoadState.Error)
			{
				rEntity.Put();
			}
		}
	}

	private async UniTask PreloadEffect(string path)
	{
		BattleSceneEntityView rEntity = ManagerCenter.Entity.Get(path, 5) as BattleSceneEntityView;
		if (await rEntity.Load() != EntityLoadState.Error)
		{
			rEntity.Put();
		}
	}

	public void Pause(bool pause)
	{
		this.pause = pause;
		queueCtrl.Pause(pause);
		if (pause)
		{
			Singleton<BattleEffectManager>.Instance.Disable();
		}
		else
		{
			Singleton<BattleEffectManager>.Instance.Enable();
		}
		for (int i = 0; i < data.units.Count; i++)
		{
			data.units.get_Item(i).OnPause(pause);
		}
	}

	public void Accelerate(bool acc)
	{
		if (_accGuid > 0 && !acc)
		{
			Singleton<TimeScaleManager>.Instance.RemoveTimeScale(_accGuid);
			_accGuid = 0;
		}
		else if (acc)
		{
			_accGuid = Singleton<TimeScaleManager>.Instance.AddTimeScale(1.5f, ETimeScaleType.BattleAcc);
		}
		orderCtrl.pad?.OnBattleAccelerate(isAccelerate);
		new PlayerPreferenceBool("Game_BattleAcc_" + (GameDataCenter.PlayerData?.pid ?? 0)).Value = isAccelerate;
	}

	public void SkipCloseUp(bool skip)
	{
		data.skipCloseUp = skip;
		orderCtrl.pad?.OnBattleSkipCloseUp(skip);
		new PlayerPreferenceBool("Game_BattleSkipCloseUp").Value = skip;
	}

	public async UniTaskVoid RemoveUnit(UnitView unit)
	{
		DeadViewComponent component = unit.GetComponent<DeadViewComponent>(ETComponentType.DeadViewComponent);
		if (component != null && !component.realDead)
		{
			await component.RealDeadAwait();
		}
		if (!unit.disposed)
		{
			data?.RemoveUnit(unit);
		}
	}
}
