using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.NestCoop;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Modules.Service.BigWorld.AttributeService;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.BigWorld.SyncData;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoBossEntity : KiBoVersusBaseEntity
{
	public new KiBoBossData data;

	private bool m_accumulatedVelocity;

	private bool m_istranslate;

	private Vector3 m_prefVelocity;

	public override string className => "KiBoBossEntity";

	public override float defaultUpdatePriorityDistance => 100f;

	public new TDEnemy config => data.config;

	public EffectPool.EffectHandleRef m_outLineEffect { get; set; }

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = data as KiBoBossData;
		base.Ctor(data, handler);
		m_istranslate = false;
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		forceFrameUpdatePriority = EFrameUpdatePriority.High;
		await base.Initialize(bindHandle, _token);
		InitMoveType();
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		model = await ModelManager.Get(data.unitConfig.GetModelPath().GetHashCode(), null, Vector3.zero, Quaternion.identity, autoActive: true, _token);
		_token?.ThrowIfCancellationRequested();
		data.transform.Initialize(model.gameObject);
		await base.InitCom(_token);
		GameObject gameObject = model.gameObject;
		if (gameObject != null)
		{
			gameObject.name = data.campType.ToString() + "-" + $"KiBoEntity-{data.configId}-{data.entityId}";
		}
		AzurWorld.Instance.SetEntityAttachToNode(_bindHandle, "[Node-BattleField]");
		data.SetCollisionType(131072);
		for (int i = 0; i < data.config.moveType.Count; i++)
		{
			data.controlProperty.SetAllowMoveType((ControlProperty.EMoveType)data.config.moveType.get_Item(i));
		}
		data.controlProperty.SetDefaultMoveType((ControlProperty.EMoveType)data.config.defaultMoveType);
		data.controlProperty.currentMoveType = data.controlProperty.defaultMoveType;
	}

	public override void SetAnimatorInfo()
	{
		base.SetAnimatorInfo();
		data.animator.SetBool(AnimParamHash.InBattle, value: true);
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystemInit(ClassManager.Get<AliveAnimatorSystem>(), _token);
		AliveFsmSystem fsmSystem = ClassManager.Get<AliveFsmSystem>();
		AddFsmSystemCtor(fsmSystem);
		await AddSystem(ClassManager.Get<RenderSystem>(), _token);
		await AddSystem(ClassManager.Get<KiBoControlSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveElementSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveHitSystem>(), _token);
		await AddSystem(ClassManager.Get<EffectSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveCollisionSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveTriggerSystem>(), _token);
		await AddSystem(ClassManager.Get<BNetSyncSystem>(), _token);
		await AddSystem(ClassManager.Get<WeakBreakSystem>(), _token);
		await AddSystem(ClassManager.Get<KiBoBossMultipleHpSystem>(), _token);
		RefreshEnemyGroupControlState();
		RefreshBossControlState();
		await AddSystemInit(fsmSystem, _token);
		await base.InitSystem(_token);
		AddSystemUpdate(GetSystem<AliveAnimatorSystem>());
		AddSystemUpdate(GetSystem<AliveFsmSystem>());
		RefreshBossMovementControlType();
		state.SetBool(state.globalData.InBattle, v: true);
		AzurWorld.NestCoopMgr.RegisterEvent(ENestCoopEvent.Battle, OnBattleStart);
		if (AzurWorld.NestCoopMgr.CurrentPhaseType == ENestCoopPhaseType.Battle)
		{
			if (data.isMainControl)
			{
				ai.StartGraph();
			}
		}
		else if (data.isMainControl)
		{
			state.SetPause(pause: true, EFsmPauseSourceType.WaitLoadCollider);
		}
		if (AzurWorld.NestCoopMgr.CurrentPhaseType == ENestCoopPhaseType.StarSettle)
		{
			ResetToStarLinkState();
		}
	}

	public void RefreshEnemyGroupControlState()
	{
		ulong uUID = data.UUID;
		bool enemyUnitObjectControl = AzurWorld.EnemyGroupMgr.GetEnemyUnitObjectControl(uUID);
		data.SetPlayerNetworkState((!enemyUnitObjectControl) ? EPlayerNetworkState.RemoteControlled : EPlayerNetworkState.LocalControlled);
	}

	private void OnBattleStart(ENestCoopEvent id, VarList args)
	{
		if (data.isMainControl)
		{
			ai.StartGraph();
			state.SetPause(pause: false, EFsmPauseSourceType.WaitLoadCollider);
			AddSystem(ClassManager.Get<MonsterSearchSystem>());
		}
	}

	public override void OnReset()
	{
		ORCAMoveManager.RemoveAgent(_bindHandle);
		if (m_outLineEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_outLineEffect, -1);
			m_outLineEffect = default;
		}
		AzurWorld.NestCoopMgr.UnregisterEvent(ENestCoopEvent.Battle, OnBattleStart);
		base.OnReset();
	}

	public override void OnSyncServerData(ESyncServerDataType syncServerDataType, BaseServerData serverData)
	{
		if (syncServerDataType != ESyncServerDataType.EntityLevel)
		{
			return;
		}
		int level = (serverData as SyncLevelData).level;
		level = MyMath.Max(1, level);
		data.SetLevel(level);
		TDEnemyPack value = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData((data.enemyPackId == 0) ? data.configId : data.enemyPackId);
		int num = ((null != value) ? value.templateID : data.config.enemyType);
		int key = (3000 + num) * 1000 + level;
		TDTemplateValue baseValue = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(data.unitPropertyConfig.baseAttributeId);
		TDTemplateValue extralValue = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(key);
		Dictionary<int, AttrInfo> dictionary = FormulaUtility.CalculateAttribute(baseValue, extralValue);
		if (data.config.IsMultipleHp())
		{
			data.aliveProperty.SetHpCount(data.config.GetHpIndex().Count);
			data.aliveProperty.SetHpIndex(0);
			if (dictionary.TryGetValue(5, out var value2))
			{
				data.SetMultipleHpInfo(value2, data.config.GetHpIndex());
				dictionary.set_Item(5, data.GetMultipleHpByHpIndex(0));
			}
		}
		data.SetAllBasePropertyValue(dictionary);
	}

	protected override void OnChangePlayerNetworkStateHandler()
	{
		base.OnChangePlayerNetworkStateHandler();
		RefreshBossControlState();
		RefreshBossMovementControlType();
	}

	private void RefreshBossControlState()
	{
		AddSkillSystem();
		if (!data.isMainControl)
		{
			RemoveSystem<WorldAISystem>();
			RemoveSystem<WorldFSMSystem>();
			RemoveSystem<AliveGraphSystem>();
			RemoveSystem<DoMoveSystem>();
			ServiceProxy.Instance.Get<AttributeService>().UnregisterEntityWatchers(_bindHandle);
			return;
		}
		ServiceProxy.Instance.Get<AttributeService>().RegisterEntityWatchers(_bindHandle);
		if (GetSystem<DoMoveSystem>() == null)
		{
			AddSystem(ClassManager.Get<DoMoveSystem>());
		}
		if (GetSystem<AliveGraphSystem>() == null)
		{
			AddSystem(ClassManager.Get<AliveGraphSystem>());
		}
		if (AzurWorld.NestCoopMgr.CurrentPhaseType == ENestCoopPhaseType.Battle)
		{
			ai?.StartGraph();
		}
	}

	private void RefreshBossMovementControlType()
	{
		if (data.playerNetworkState == EPlayerNetworkState.LocalControlled)
		{
			SetMovementControlType(EMovementDirectionType.AI);
		}
	}

	public bool CanBeChosen()
	{
		if (data != null)
		{
			return data.CanBeChosen;
		}
		return false;
	}

	public void ResetToStarLinkState()
	{
		int currentLevel = AzurWorld.NestCoopKiboDuelMgr.GetCurrentLevel();
		if (currentLevel != 0)
		{
			TDNestcoopLevel tDNestcoopLevel = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(currentLevel);
			Play(tDNestcoopLevel.starlinkKiboAction);
			data.animator.lockState = true;
			KiboExpression kiboExpression = model.Get<KiboExpression>();
			if (!(kiboExpression == null))
			{
				kiboExpression.SetEyeAndMouth(tDNestcoopLevel.starlinkKiboEmotion);
			}
		}
	}
}
