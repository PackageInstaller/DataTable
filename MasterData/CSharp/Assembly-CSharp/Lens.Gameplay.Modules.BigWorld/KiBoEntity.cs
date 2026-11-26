using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Modules.Service.BigWorld.AttributeService;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.KiBoVersus.Ai;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using RVOFix;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoEntity : KiBoVersusBaseEntity
{
	public new KiBoData data;

	private Vector3 m_prefVelocity;

	private bool m_accumulatedVelocity;

	private bool m_istranslate;

	public override string className => "KiBoEntity";

	public override TDPet config => data.config;

	public EffectPool.EffectHandleRef m_outLineEffect { get; set; }

	public override float defaultUpdatePriorityDistance => 20f;

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = data as KiBoData;
		base.Ctor(data, handler);
		forceFrameUpdatePriority = EFrameUpdatePriority.High;
		m_istranslate = false;
		if (Macro.openRVO)
		{
			handler.moveHandler = (Action)Delegate.Combine(handler.moveHandler, new Action(MoveHandler));
			handler.checkMoveTarget = (Action)Delegate.Combine(handler.checkMoveTarget, new Action(CheckMoveTarget));
			handler.setPreVelocityHandler = (Action)Delegate.Combine(handler.setPreVelocityHandler, new Action(SetPreVelocityHandler));
			handler.setPreVelocityHandler = (Action)Delegate.Combine(handler.setPreVelocityHandler, new Action(SetPreVelocityHandler));
		}
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
		InitMoveType();
		if (data.flashParam)
		{
			MediaPackUtility.MediaPackPlay(TDGameTable.GetData("PET_FLASH_EFFECT_PATH").value, _bindHandle, -1f, Vector3.zero, EEffectBindType.Local, null, Vector3.zero);
		}
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		model = await ModelManager.Get(data.GetModelPath().GetHashCode(), null, Vector3.zero, Quaternion.identity, autoActive: true, _token);
		_token?.ThrowIfCancellationRequested();
		data.transform.Initialize(model.gameObject);
		await base.InitCom(_token);
		BiologyAvatar biologyAvatar = model?.Get<BiologyAvatar>();
		SetAssetLoadPriority(biologyAvatar);
		biologyAvatar?.SetStarColor(data.StarColorId);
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

	private void SetAssetLoadPriority(BiologyAvatar biologyData)
	{
		int priority = (int)AssetLoadPriority.GetPriority("Battle_Monster_Model");
		biologyData?.SetAssetLoadPriority(priority);
	}

	protected override void InitCollider(ICollider modelCollider)
	{
		List<float> kiboColliderList = TDBaseTable<TDUnitColliderRuntimeTable, TDUnitColliderRuntime, int>.GetData(data.unitConfig.id).kiboColliderList;
		CapsuleCollider componentInChildren = model.gameObject.GetComponentInChildren<CapsuleCollider>();
		float num = componentInChildren.height;
		Vector3 center = componentInChildren.center;
		if (kiboColliderList.Count == 4)
		{
			float x = kiboColliderList.get_Item(0);
			float y = num / 2f;
			float z = kiboColliderList.get_Item(1);
			float num2 = kiboColliderList.get_Item(2);
			num = kiboColliderList.get_Item(3);
			componentInChildren.enabled = true;
			center = new Vector3(x, y, z);
			if (num2 > num / 2f)
			{
				num2 = num / 2f;
			}
			componentInChildren.radius = num2;
		}
		center.y = num / 2f;
		componentInChildren.center = center;
		componentInChildren.height = num;
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystemInit(ClassManager.Get<AliveAnimatorSystem>(), _token);
		AliveFsmSystem fsmSystem = ClassManager.Get<AliveFsmSystem>();
		AddFsmSystemCtor(fsmSystem);
		await AddSystem(ClassManager.Get<RenderSystem>(), _token);
		await AddSystem(ClassManager.Get<KiBoControlSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveElementSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveSkillSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveHitSystem>(), _token);
		if (data.kiBoCardProperty.state != KiBoCardProperty.State.Card)
		{
			await AddSystem(ClassManager.Get<FloatingBarSystem>(), _token);
		}
		await AddSystem(ClassManager.Get<EffectSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveCollisionSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveTriggerSystem>(), _token);
		await AddSystem(ClassManager.Get<BNetSyncSystem>(), _token);
		await AddSystem(ClassManager.Get<KiBoFluentBehaviorSystem>(), _token);
		await AddSystem(ClassManager.Get<SPSystem>(), _token);
		RefreshKiBoControlState();
		await AddSystemInit(fsmSystem, _token);
		AddSystemUpdate(GetSystem<AliveAnimatorSystem>());
		AddSystemUpdate(GetSystem<AliveFsmSystem>());
		await base.InitSystem(_token);
		RefreshBossMovementControlType();
		UpdateNetworkState();
		state.SetBool(state.globalData.InBattle, v: true);
	}

	public override void OnReset()
	{
		ORCAMoveManager.RemoveAgent(_bindHandle);
		if (m_outLineEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_outLineEffect, -1);
			m_outLineEffect = default;
		}
		base.OnReset();
	}

	private void OnStateChange(int arg1, StateNotifyType arg2, string arg3)
	{
	}

	public override void OnDead()
	{
		KiBoService.AddDeadData(data);
		base.OnDead();
	}

	protected override void OnChangePlayerNetworkStateHandler()
	{
		base.OnChangePlayerNetworkStateHandler();
		RefreshKiBoControlState();
		RefreshBossMovementControlType();
	}

	private void RefreshKiBoControlState()
	{
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			data.skillSyncInfo.SetSkillState(ESkillStateType.None);
			if (state != null && state.currentFsmStateType == EFsmStateType.Skill && state.updateMode == EFsmUpdateMode.SkillUpdate)
			{
				state.updateMode = EFsmUpdateMode.EntityUpdate;
				if (data.animator != null)
				{
					data.animator.updateMode = Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.UpdateMode.Manual;
				}
			}
		}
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
		if (GetSystem<AliveGraphSystem>() == null && KiboVersusAIUtility.IsKiboPvpPreloadBt())
		{
			AddSystem(ClassManager.Get<AliveGraphSystem>());
		}
	}

	private void RefreshBossMovementControlType()
	{
		if (data.playerNetworkState == EPlayerNetworkState.LocalControlled)
		{
			SetMovementControlType(EMovementDirectionType.AI);
		}
	}

	public override void Translate(Vector3 velocity, float deltatTime = -1f, bool accumulatedVelocity = true, bool ignoreGlobalTimeScale = false)
	{
		float num = ((deltatTime > 0f) ? deltatTime : deltaTimeFrame);
		bool flag = state != null && state.currentFsmStateType == EFsmStateType.Skill;
		if (Macro.openRVO && !flag && KiboDuelAPI.kiboDuelType != ClientKiboDuelType.KiboRing_PVE && KiboDuelAPI.kiboDuelType != ClientKiboDuelType.KiboRing_PVP)
		{
			m_istranslate = true;
			m_accumulatedVelocity = accumulatedVelocity;
			if (state != null)
			{
				m_prefVelocity = data.selfTimeScale * (ignoreGlobalTimeScale ? 1f : TimeManager.localTimeScale) * velocity;
				return;
			}
			m_prefVelocity = velocity * num;
			data.transform.Translate(velocity * num, Space.World);
		}
		else
		{
			base.Translate(velocity, deltatTime, accumulatedVelocity, ignoreGlobalTimeScale);
		}
	}

	private void SetPreVelocityHandler()
	{
		MyFloat eN = MyFloat.EN2;
		if (!(m_prefVelocity.sqrMagnitude <= eN))
		{
			Simulator.Instance.setAgentPrefVelocity(data.rvoId, new RVOFix.Vector2(m_prefVelocity.x, m_prefVelocity.z));
		}
	}

	private void CheckMoveTarget()
	{
	}

	private void MoveHandler()
	{
		if (m_istranslate)
		{
			RVOFix.Vector2 agentPosition = Simulator.Instance.getAgentPosition(data.rvoId);
			MyVector3 myVector = new MyVector3(agentPosition.x(), data.transform.position.y, agentPosition.y());
			if (!(myVector == data.transform.position.ToVector3()))
			{
				MyVector3 myVector2 = myVector - data.transform.position.ToVector3();
				TranslateWithRVO(myVector2 / deltaTimeFrame, m_accumulatedVelocity);
				m_istranslate = false;
			}
		}
	}
}
