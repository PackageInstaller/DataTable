#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using NodeCanvas.BehaviourTrees;
using NodeCanvas.Framework;
using NodeCanvas.StateMachines;
using UnityEngine;
using UnityEngine.Pool;
using cfg.common;

namespace CSnap.Gameplay;

public class MonsterEntityActor4Common : IBrain, IResetable
{
	private World _mWorld;

	public Action<bool> ChangeControllerEnable;

	public Action ResetController;

	public Action InitMonsterFormStateData;

	private string behaviorTreePath;

	[SerializeField]
	private BehaviourTreeOwner m_BTreeOwner;

	[SerializeField]
	private FSMOwner m_FsmOwner;

	public const string DoNothingBehaviorTreeAssetPath = "Assets/Resources/AI/DecisionMaker/BTAssets/DoNothingBT.asset";

	public const string NormalStateBehaviorTreeName = "NormalStateBehaviorTree";

	private IBrain m_BrainImpl;

	public EAIBrainType BrainType;

	private GraphOwner BehaviorGraphOwner;

	public World mWorld
	{
		get
		{
			return _mWorld;
		}
		set
		{
			_mWorld = value;
		}
	}

	public Entity OwnerEntity { get; set; }

	public GameObject OwnerGameObject { get; set; }

	public IBrain BrainImpl => m_BrainImpl;

	public bool IsActiveAndEnable => m_BrainImpl.IsActiveAndEnable;

	public EBrainState State => m_BrainImpl.State;

	public event BrainEvent OnEventReceived
	{
		add
		{
			if (m_BrainImpl == null)
			{
				Log.Error("[AI][Monster] 添加Brain事件失败，还没有初始化AIBrain");
			}
			else
			{
				m_BrainImpl.OnEventReceived += value;
			}
		}
		remove
		{
			if (m_BrainImpl == null)
			{
				Log.Error("[AI][Monster] 移除Brain事件失败，还没有初始化AIBrain");
			}
			else
			{
				m_BrainImpl.OnEventReceived -= value;
			}
		}
	}

	public void Init(World world, Entity ownerEntity, GameObject mGo, Action<bool> changeControllerEnable, Action resetController, Action initMonsterFormStateData)
	{
		mWorld = world;
		OwnerEntity = ownerEntity;
		OwnerGameObject = mGo;
		ChangeControllerEnable = changeControllerEnable;
		ResetController = resetController;
		InitMonsterFormStateData = initMonsterFormStateData;
		InitBrain(world);
	}

	public void OnShutDown()
	{
		ShutdownBrain();
		_mWorld = null;
		OwnerEntity = null;
		OwnerGameObject = null;
		ChangeControllerEnable = null;
		ResetController = null;
	}

	public T LoadAIAssets<T>(World world, string cfgPath) where T : UnityEngine.Object
	{
		T val = null;
		string empty = string.Empty;
		if (!string.IsNullOrEmpty(cfgPath))
		{
			if (world.IsRunningDedicatedServer())
			{
				int length = "Assets/Resources/".Length;
				int length2 = ".asset".Length;
				empty = cfgPath.Substring(length, cfgPath.Length - length - length2);
				val = Resources.Load<T>(empty);
			}
			else if (world.IsStandalone)
			{
				empty = ExtractFileName(cfgPath);
				if (!(world?.GetService<IService>("NewPoolService") is PoolService))
				{
					return null;
				}
				try
				{
					val = AssetFacade4Battle.LoadAsset<T>(empty);
				}
				catch (Exception arg)
				{
					Log.Error($"[Monster]:load AI Error. RealName:{empty} cfgPath:{cfgPath} e:{arg}");
					throw;
				}
				if (val == null)
				{
					Log.Error($"[Monster]:Check AI Logic,realPath:{empty} Standalone  转换类型 T:{typeof(T)}失败");
				}
			}
			else if (world.IsRunningClient())
			{
				Log.Error("[Monster]:Check AI Logic, 客户端不应该加载AIBrain配置");
			}
		}
		else
		{
			Log.Error("[Monster]:Check AI Configs");
		}
		return val;
	}

	private string ExtractFileName(string path)
	{
		int num = path.LastIndexOf('/');
		if (num == -1)
		{
			num = path.LastIndexOf('\\');
		}
		int num2 = path.LastIndexOf('.');
		if (num == -1 || num2 == -1)
		{
			return path;
		}
		return path.Substring(num + 1, num2 - num - 1);
	}

	public void InitBrain(World world)
	{
		MonsterInfoComponent component = OwnerEntity.GetComponent<MonsterInfoComponent>();
		if (!component.HasInitialized)
		{
			Log.Error($"[Monster][AI] 怪物Id:{OwnerEntity.ID}行为树启动失败因为怪物数据初始化失败");
			return;
		}
		IBlackboard blackboard = OwnerGameObject.GetComponent<IBlackboard>() ?? OwnerGameObject.AddComponent<Blackboard>();
		if (!string.IsNullOrEmpty(component.InstanceInfo.FSMPath))
		{
			BrainType = EAIBrainType.CanvasFsm;
		}
		else
		{
			BrainType = EAIBrainType.CanvasTree;
		}
		BehaviourTree btAsset = null;
		behaviorTreePath = "";
		if (BrainType == EAIBrainType.CanvasTree)
		{
			if (TryGetTemplateBehaviorTree(world, component.InstanceInfo.MainTree, out btAsset))
			{
				behaviorTreePath = component.InstanceInfo.MainTree;
			}
			else if (TryGetTemplateBehaviorTree(world, component.InstanceInfo.BehaviorTreePath, out btAsset))
			{
				behaviorTreePath = component.InstanceInfo.BehaviorTreePath;
			}
			else if (TryGetTemplateBehaviorTree(world, "Assets/Resources/AI/DecisionMaker/BTAssets/DoNothingBT.asset", out btAsset))
			{
				behaviorTreePath = "Assets/Resources/AI/DecisionMaker/BTAssets/DoNothingBT.asset";
			}
			if (btAsset == null)
			{
				Log.Error($"[AI][Monster] 加载行为树资产失败，名称:{component.InstanceInfo.MainTree}, instanceId = {component.InstanceInfo.Id}");
				return;
			}
		}
		m_BrainImpl = BrainType switch
		{
			EAIBrainType.CanvasFsm => InitializeCanvasFsm(world, component, blackboard), 
			EAIBrainType.CanvasTree => InitializeCanvasTree(world, component, blackboard, btAsset), 
			_ => throw new ArgumentOutOfRangeException("BrainType", BrainType, $"[AI][Monster] BrainType:{BrainType} 没有编写对应case"), 
		};
		InitMonsterFormStateData();
		EAiLodLevel eAiLodLevel = EAiLodLevel.Level_1;
		AiControllerRegisterParam _registerParam = new AiControllerRegisterParam
		{
			AiBrain = this,
			EntityId = OwnerEntity.ID,
			ControllerType = ((BrainType == EAIBrainType.CanvasFsm) ? EAiControllerType.FsmOwner : EAiControllerType.BtOwner),
			AiLodLevel = eAiLodLevel
		};
		OwnerEntity.GetComponent<MonsterInfoComponent>().CurAILodLevel = eAiLodLevel;
		mWorld.GetService<IAiControllerService>("AiControllerService")?.AddAiController(mWorld, in _registerParam);
	}

	private void ShutdownBrain()
	{
		if (LevelUtils.ChecKWorldValid(mWorld))
		{
			mWorld.GetService<IAiControllerService>("AiControllerService")?.RemoveController(mWorld, OwnerEntity.ID);
		}
		if (m_BrainImpl != null)
		{
			m_BrainImpl.Stop();
			m_BrainImpl.ResetBrain();
			UnityEngine.Object.Destroy(m_BTreeOwner);
			UnityEngine.Object.Destroy(m_FsmOwner);
			m_BTreeOwner = null;
			m_FsmOwner = null;
			CommonObjectPool.Instance().RecycleToPool(ref m_BrainImpl);
			m_BrainImpl = null;
			behaviorTreePath = "";
		}
	}

	private IBrain InitializeCanvasFsm(World world, MonsterInfoComponent infoComp, IBlackboard blackboard)
	{
		if ((object)m_FsmOwner == null)
		{
			m_FsmOwner = OwnerGameObject.GetComponent<FSMOwner>() ?? OwnerGameObject.AddComponent<FSMOwner>();
		}
		m_FsmOwner.behaviour = LoadAIAssets<FSM>(world, infoComp.InstanceInfo.FSMPath);
		m_FsmOwner.enabled = true;
		FSMOwner fsmOwner = m_FsmOwner;
		if (fsmOwner.blackboard == null)
		{
			IBlackboard blackboard2 = (fsmOwner.blackboard = OwnerGameObject.GetComponent<Blackboard>());
		}
		BehaviorGraphOwner = m_FsmOwner;
		CanvasFsm oneObject = CommonObjectPool.Instance().GetOneObject<CanvasFsm>();
		oneObject.Init(mWorld, m_FsmOwner, OwnerEntity.GetComponent<AIBattleFsmComponent>());
		return oneObject;
	}

	private IBrain InitializeCanvasTree(World world, MonsterInfoComponent infoComp, IBlackboard blackboard, BehaviourTree behaviourTreeAsset)
	{
		if ((object)m_BTreeOwner == null)
		{
			m_BTreeOwner = OwnerGameObject.GetComponent<BehaviourTreeOwner>() ?? OwnerGameObject.AddComponent<BehaviourTreeOwner>();
		}
		m_BTreeOwner.enabled = true;
		m_BTreeOwner.behaviour = behaviourTreeAsset;
		BehaviorGraphOwner = m_BTreeOwner;
		BehaviourTreeOwner bTreeOwner = m_BTreeOwner;
		if (bTreeOwner.blackboard == null)
		{
			IBlackboard blackboard2 = (bTreeOwner.blackboard = OwnerGameObject.GetComponent<Blackboard>());
		}
		NodeCanvasTree oneObject = CommonObjectPool.Instance().GetOneObject<NodeCanvasTree>();
		oneObject.Init(m_BTreeOwner, OwnerEntity.ID);
		MonsterInstance instanceInfo = mWorld.GetSingletonComponent<AITemplateSingletonComponent>().GetInstanceInfo(mWorld);
		Dictionary<string, (string, string)> dictionary = UnityEngine.Pool.CollectionPool<Dictionary<string, (string, string)>, KeyValuePair<string, (string, string)>>.Get();
		dictionary.Add("InitializeSubTree", (infoComp.InstanceInfo.InitializeSubTree, instanceInfo.InitializeSubTree));
		dictionary.Add("DecisionSubTree", (infoComp.InstanceInfo.DecisionSubTree, instanceInfo.DecisionSubTree));
		dictionary.Add("PatrolSubTree", (infoComp.InstanceInfo.PatrolSubTree, instanceInfo.PatrolSubTree));
		dictionary.Add("ReadySubTree", (infoComp.InstanceInfo.ReadySubTree, instanceInfo.ReadySubTree));
		dictionary.Add("CombatGuardSubTree", (infoComp.InstanceInfo.CombatGuardSubTree, instanceInfo.CombatGuardSubTree));
		dictionary.Add("CombatSubTree", (infoComp.InstanceInfo.CombatSubTree, instanceInfo.CombatSubTree));
		AdditionCanvasTree(infoComp, infoComp.InstanceInfo, dictionary);
		BehaviourTree btAsset = null;
		foreach (KeyValuePair<string, (string, string)> item in dictionary)
		{
			item.Deconstruct(out var key, out var value);
			(string, string) tuple = value;
			string text = key;
			var (text2, text3) = tuple;
			if (!TryGetTemplateBehaviorTree(world, text2, out btAsset))
			{
				TryGetTemplateBehaviorTree(world, text3, out btAsset);
			}
			if (btAsset == null)
			{
				Log.Error("[AI][Monster]子树加载失败 资源路径:" + text2 + "，模板路径：" + text3 + "  key:" + text);
			}
			else
			{
				oneObject.SetBlackboardVariableValue(text, btAsset);
			}
		}
		UnityEngine.Pool.CollectionPool<Dictionary<string, (string, string)>, KeyValuePair<string, (string, string)>>.Release(dictionary);
		return oneObject;
	}

	private void AdditionCanvasTree(MonsterInfoComponent infoComp, MonsterInstance instanceConfig, Dictionary<string, (string InstancePath, string TemplatePath)> subTrees)
	{
		int monsterFormMask = infoComp.TypeInfo.MonsterFormMask;
		if ((monsterFormMask & 0x40) != 0 || (monsterFormMask & 0x80) != 0)
		{
			subTrees.Add("legCombatSubTree", (instanceConfig.LegCombatSubTree, ""));
		}
		if ((monsterFormMask & 0x10) != 0 && (monsterFormMask & 0x20) != 0)
		{
			subTrees.Add("noneArmCombatSubTree", (instanceConfig.NoneArmCombatSubTree, ""));
		}
		if ((monsterFormMask & 0x10) != 0)
		{
			subTrees.Add("rightArmCombatSubTree", (instanceConfig.RightArmCombatSubTree, ""));
		}
		if ((monsterFormMask & 0x20) != 0)
		{
			subTrees.Add("leftArmCombatSubTree", (instanceConfig.LeftArmCombatSubTree, ""));
		}
		if ((monsterFormMask & 0x100) != 0)
		{
			subTrees.Add("extraCombatSubTree", (instanceConfig.ExtraCombatSubTree, ""));
		}
	}

	private BehaviourTree LoadBehaviourTreeIfPathExists(World world, string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		return LoadBehaviourTree(world, path);
	}

	private bool TryGetTemplateBehaviorTree(World world, string path, out BehaviourTree btAsset)
	{
		btAsset = null;
		if (string.IsNullOrEmpty(path))
		{
			return false;
		}
		BehaviorTreeComponent singletonComponent = world.GetSingletonComponent<BehaviorTreeComponent>();
		if (singletonComponent.TryGetTemplateBehaviorTree(path, out btAsset))
		{
			return true;
		}
		btAsset = LoadBehaviourTreeIfPathExists(world, path);
		if (btAsset != null)
		{
			singletonComponent.AddTemplateBehaviorTree(path, btAsset);
		}
		return btAsset != null;
	}

	private BehaviourTree LoadBehaviourTree(World world, string path)
	{
		BehaviourTree behaviourTree = LoadAIAssets<BehaviourTree>(world, path);
		if (behaviourTree == null)
		{
			Log.Error("[AI][Monster]加载行为树失败 path :" + path);
		}
		return behaviourTree;
	}

	public void ResetBrain()
	{
		m_BrainImpl.ResetBrain();
		ResetController();
	}

	public void Tick(float _dt)
	{
		m_BrainImpl.Tick(_dt);
	}

	public void Restart()
	{
		Stop();
		StartAction();
		ChangeControllerEnable(obj: true);
	}

	public void StartAction()
	{
		if (!PawnUtil.IsDead(OwnerEntity))
		{
			OwnerEntity.GetComponent<AICombatComponent, Game>();
			try
			{
				m_BrainImpl.StartAction();
				mWorld.GetService<IAiControllerService>("AiControllerService")?.StartController(mWorld, OwnerEntity.ID);
			}
			catch (Exception arg)
			{
				Log.Error($"[AI][Monster] StartAction Error:{arg}");
			}
			ChangeControllerEnable(obj: true);
		}
	}

	public void Pause()
	{
		m_BrainImpl.Pause();
		ChangeControllerEnable(obj: false);
		mWorld.GetService<IAiControllerService>("AiControllerService")?.PauseController(mWorld, OwnerEntity.ID);
	}

	public void Resume()
	{
		m_BrainImpl.Resume();
		ChangeControllerEnable(obj: true);
		mWorld.GetService<IAiControllerService>("AiControllerService")?.ResumeController(mWorld, OwnerEntity.ID);
	}

	public void Stop()
	{
		m_BrainImpl.Stop();
		ChangeControllerEnable(obj: false);
		mWorld.GetService<IAiControllerService>("AiControllerService")?.StopController(mWorld, OwnerEntity.ID);
	}

	public void SendEvent(string name)
	{
		m_BrainImpl?.SendEvent(name);
	}

	public void SendEvent<T>(string name, T value, object sender)
	{
		m_BrainImpl?.SendEvent(name, value, sender);
	}

	public void SetBlackboardVariableAsTargeID(string name, uint entityId, bool recursiveParent = false)
	{
		EntityActor entityActor = mWorld.GetEntity(entityId).GetEntityActor<IEntityActor>() as EntityActor;
		m_BrainImpl?.SetBlackboardVariableValue(name, entityActor.gameObject, recursiveParent);
	}

	public void SetBlackboardVariableAsFloat3(string name, float3 value, bool recursiveParent = false)
	{
		m_BrainImpl?.SetBlackboardVariableValue(name, value.ToUnityVector3(), recursiveParent);
	}

	public void SetBlackboardVariableValue(string name, object value, bool recursiveParent = false)
	{
		m_BrainImpl?.SetBlackboardVariableValue(name, value, recursiveParent);
	}

	public void AddBlackboardVariable(string name, object value)
	{
		m_BrainImpl?.AddBlackboardVariable(name, value);
	}

	public W GetVariable<W>(string name) where W : class
	{
		IBrain brainImpl = m_BrainImpl;
		if (brainImpl == null)
		{
			return null;
		}
		return brainImpl.GetVariable<W>(name);
	}

	public void Reset()
	{
	}
}
