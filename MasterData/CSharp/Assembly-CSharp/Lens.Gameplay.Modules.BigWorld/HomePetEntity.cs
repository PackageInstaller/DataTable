using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldAbility;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class HomePetEntity : WorldEntity
{
	public HomePetData homePetData;

	private List<Action<int>> m_GraphDeserializeActions;

	public override string className => "HomePetEntity";

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		base.Ctor(data, handler);
		homePetData = data as HomePetData;
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
		InitMoveType();
		if (homePetData.createHomePetData.flashParam)
		{
			MediaPackUtility.MediaPackPlay(TDGameTable.GetData("PET_FLASH_EFFECT_PATH_MUTE").value, bindHandle, -1f, Vector3.zero, EEffectBindType.Local, null, Vector3.zero);
		}
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		model = await ModelManager.Get(homePetData.GetModelPath().GetHashCode(), null, homePetData.birthPos, Quaternion.Euler(homePetData.birthRot), autoActive: true, _token);
		_token?.ThrowIfCancellationRequested();
		data.transform.Initialize(model.gameObject);
		await base.InitCom(_token);
		InitRVOController();
		CapsuleCollider capsuleCollider = model.Get<CapsuleCollider>();
		if (capsuleCollider != null)
		{
			capsuleCollider.radius = Mathf.Min(capsuleCollider.radius, 0.8f);
		}
		for (int i = 0; i < homePetData.petConfig.moveType.Count; i++)
		{
			data.controlProperty.SetAllowMoveType((ControlProperty.EMoveType)homePetData.petConfig.moveType.get_Item(i));
		}
		data.characterControlProperty.IKPropertyInit(_bindHandle);
		data.controlProperty.SetDefaultMoveType((ControlProperty.EMoveType)homePetData.petConfig.defaultMoveType);
		data.controlProperty.currentMoveType = data.controlProperty.defaultMoveType;
		OnSetStarColor(homePetData.StarColorId);
	}

	public override void SetAnimatorInfo()
	{
		base.SetAnimatorInfo();
		data.animator.useLod = true;
		data.animator.SetOverrideTypeId(101);
	}

	public override void OnReset()
	{
		if (ai != null && m_GraphDeserializeActions != null)
		{
			foreach (Action<int> graphDeserializeAction in m_GraphDeserializeActions)
			{
				BehaviourTreeOwner behaviourTreeOwner = ai;
				behaviourTreeOwner.onGraphDeserializeCallback = (Action<int>)Delegate.Remove(behaviourTreeOwner.onGraphDeserializeCallback, graphDeserializeAction);
			}
		}
		m_GraphDeserializeActions?.Clear();
		m_GraphDeserializeActions = null;
		base.OnReset();
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystemInit(ClassManager.Get<AliveAnimatorSystem>(), _token);
		AliveFsmSystem fsmSystem = ClassManager.Get<AliveFsmSystem>();
		AddFsmSystemCtor(fsmSystem);
		await base.InitSystem(_token);
		LoadAiTree(601001);
		await AddSystem(ClassManager.Get<AliveSkillSystem>(), _token);
		await AddSystem(ClassManager.Get<DoMoveSystem>(), _token);
		await AddSystem(ClassManager.Get<HomePetControlSystem>(), _token);
		await AddSystem(ClassManager.Get<AnimatorTimelineSystem>(), _token);
		await AddSystem(ClassManager.Get<RenderSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveCollisionSystem>(), _token);
		await AddSystem(ClassManager.Get<WorldAISystem>(), _token);
		await AddSystem(ClassManager.Get<EntityTagAbilitySystem>(), _token);
		await AddSystem(ClassManager.Get<WorldFSMSystem>(), _token);
		await AddSystem(ClassManager.Get<WorldAnimationSystem>(), _token);
		await AddSystem(ClassManager.Get<EntityTipSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveElementSystem>(), _token);
		await AddSystem(ClassManager.Get<EffectSystem>(), _token);
		await AddSystem(ClassManager.Get<WorldWaitColliderLoadSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveGraphSystem>(), _token);
		await AddSystemInit(fsmSystem, _token);
		AddSystemUpdate(GetSystem<AliveAnimatorSystem>());
		AddSystemUpdate(GetSystem<AliveFsmSystem>());
	}

	public override void OnBorn()
	{
		base.OnBorn();
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
	}

	public void LoadAiTree(int aiId)
	{
		string treePath = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(aiId).behaviorTree[0];
		GraphManager.StoreOne(BindHandle, treePath.GetHashCode(), treePath, () =>
		{
			data.SetBehaviorTreeID(aiId);
			data.SetAiPath(treePath);
		}, ExternalManager.ELoadMode.Sync);
	}

	public override void InitMoveType()
	{
		base.InitMoveType();
		OnSetMovementLOD();
	}

	public void OnSetMovementLOD(EcMovementLod movementLod = EcMovementLod.NPC)
	{
		if ((bool)characterMovement)
		{
			characterMovement.SetCMovementLod(movementLod);
		}
	}

	public void SetUpdatePriority(bool isEnable)
	{
		if (isEnable)
		{
			frameUpdatePriorityModifyMode = EFrameUpdatePriorityModifyMode.Auto;
			forceFrameUpdatePriority = EFrameUpdatePriority.MAX;
			FrameUpdatePriority = EFrameUpdatePriority.High;
		}
		else
		{
			frameUpdatePriorityModifyMode = EFrameUpdatePriorityModifyMode.Manual;
			forceFrameUpdatePriority = EFrameUpdatePriority.None;
			FrameUpdatePriority = EFrameUpdatePriority.None;
		}
	}

	public void RestartTree()
	{
		ai?.graph?.Restart();
	}

	public bool IsAIInit()
	{
		if (ai == null)
		{
			return false;
		}
		return ai.initialized;
	}

	public void SetTreeBlackboard(string name, int value)
	{
		SetTreeBlackboardGeneric(name, value);
	}

	public void SetTreeBlackboardFloat(string name, float value)
	{
		SetTreeBlackboardGeneric(name, value);
	}

	public void SetTreeBlackboard(string name, bool value)
	{
		SetTreeBlackboardGeneric(name, value);
	}

	public void SetTreeBlackboard(string name, string value)
	{
		SetTreeBlackboardGeneric(name, value);
	}

	public void SetTreeBlackboard(string name, Vector3 value)
	{
		SetTreeBlackboardGeneric(name, value);
	}

	private void SetTreeBlackboardGeneric<T>(string name, T value)
	{
		if ((object)ai == null)
		{
			return;
		}
		if (ai.initialized)
		{
			SetTreeBlackboardInternal(name, value);
			return;
		}
		if (m_GraphDeserializeActions == null)
		{
			m_GraphDeserializeActions = new List<Action<int>>();
		}
		m_GraphDeserializeActions.Add(OnMonoBehaviourStart);
		BehaviourTreeOwner behaviourTreeOwner = ai;
		behaviourTreeOwner.onGraphDeserializeCallback = (Action<int>)Delegate.Combine(behaviourTreeOwner.onGraphDeserializeCallback, new Action<int>(OnMonoBehaviourStart));
		void OnMonoBehaviourStart(int rid)
		{
			if (rid == ai.graph.Rid)
			{
				BehaviourTreeOwner behaviourTreeOwner2 = ai;
				behaviourTreeOwner2.onGraphDeserializeCallback = (Action<int>)Delegate.Remove(behaviourTreeOwner2.onGraphDeserializeCallback, new Action<int>(OnMonoBehaviourStart));
				m_GraphDeserializeActions.Remove(OnMonoBehaviourStart);
				SetTreeBlackboardInternal(name, value);
			}
		}
	}

	private void SetTreeBlackboardInternal<T>(string name, T value)
	{
		if ((object)ai != null)
		{
			Variable variable = ai.graph.blackboard.GetVariable(name);
			if (variable != null)
			{
				variable.value = value;
			}
			else
			{
				Debug.LogError("SetAiTreeParameterInternal: " + name + " not found");
			}
		}
	}

	public T GetTreeBlackboardGeneric<T>(string name)
	{
		if ((object)ai == null)
		{
			return default;
		}
		if (ai.initialized)
		{
			return GetTreeBlackboardInternal<T>(name);
		}
		return default;
	}

	private T GetTreeBlackboardInternal<T>(string name)
	{
		if ((object)ai == null)
		{
			return default;
		}
		Variable variable = ai.graph.blackboard.GetVariable(name);
		if (variable != null)
		{
			return (T)variable.value;
		}
		Debug.LogError("GetAiTreeParameterInternal: " + name + " not found");
		return default;
	}
}
