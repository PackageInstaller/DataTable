using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.TeleportGate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("007979")]
[Name("传送石门 主模块", 0)]
[Category("世界/玩法")]
[Description("传送石门 主流程")]
[HasRefreshButton]
public class PlayableTeleportGateMainNode : BasePlayableFlowNode
{
	[Name("前置条件", 0)]
	[GatherPortsCallback]
	public BBParameter<int> condition;

	[Name("解谜类型", 0)]
	public BBParameter<EPetPuzzleType> petPuzzleType;

	[Name("元素属性", 0)]
	public BBParameter<EDamageElementalType> damageElementType;

	[Name("传送门Tag", 0)]
	public BBParameter<string> tagGate;

	[Name("怪物组Tag", 0)]
	public BBParameter<string> tagMonster;

	[Name("传送门交互id", 0)]
	public BBParameter<int> interactConfigId;

	[Name("传送门解锁timeline名", 0)]
	public BBParameter<string> gateUnlockTimeline;

	[Name("传送门解谜timeline名", 0)]
	public BBParameter<string> gatePuzzleTimeline;

	[Name("轨道组ID", 0)]
	public BBParameter<int> railGroupId;

	[Name("传送门CubeMap路径", 0)]
	public List<TeleportGateCubemapArgs> cubemapPaths;

	private ValueInput<EntityHandle> m_PlayerEntity;

	private ValueInput<int> m_RailIndex;

	private FlowOutput m_Out;

	private FlowOutput m_OnGateInstanceCreated;

	private FlowOutput m_OnAllEnemyDead;

	private FlowOutput m_OnDamageSuccess;

	private FlowOutput m_OnDamageFail;

	private FlowOutput m_OnGateInteract;

	private FlowOutput m_TransportFinish;

	private int m_CurrentGateId;

	private string m_CurrentGateTag;

	private PlayableObjectBase m_CurrentGateObjBase;

	private EntityHandle m_CurrentGateEntity;

	private EntityHandle m_KiboCaster;

	private PlayableTeleportGate m_Module;

	private bool m_HasForbid;

	protected override void RegisterPorts()
	{
		AddFlowInput("初始化", OnFlowInit);
		AddFlowInput("开始传送玩家", OnTransportPlayerIn);
		m_PlayerEntity = AddValueInput<EntityHandle>("PlayerEntity");
		m_RailIndex = AddValueInput<int>("RailIndex");
		m_Out = AddFlowOutput("初始化完成");
		m_OnGateInstanceCreated = AddFlowOutput("传送门示例创建完成");
		m_OnDamageSuccess = AddFlowOutput("解谜技能命中");
		m_OnDamageFail = AddFlowOutput("解谜元素错误");
		m_OnGateInteract = AddFlowOutput("点击传送交互");
		m_TransportFinish = AddFlowOutput("传送完成");
		AddValueOutput("当前玩法状态步骤", () => (int)(m_Module?.CurrentState ?? ETeleportGateGameState.Locked));
		AddValueOutput("当前操作的传送门playableObject", () => m_CurrentGateObjBase);
		AddValueOutput("当前操作的传送门Entity", () => m_CurrentGateEntity);
		AddValueOutput("当前操作的传送门tag", () => m_CurrentGateTag);
		AddValueOutput("触发解谜的奇波Entity", () => m_KiboCaster);
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (Playable == null)
		{
			MJLog.LogError("[PlayableTeleportGate] 找不到所属的玩法unit,这个节点只能被使用在玩法蓝图内!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("[PlayableTeleportGate] 获取不到PlayableModuleComponent,添加玩法module失败!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		m_Module = component.AddPlayableModule<PlayableTeleportGate>();
		RegisterModuleCallbacks();
	}

	protected override void OnStop()
	{
		base.OnStop();
		ForbidInput(isForbid: false);
		UnRegisterModuleCallbacks();
		m_Module = null;
	}

	private void RegisterModuleCallbacks()
	{
		PlayableTeleportGate module = m_Module;
		module.OnRailCompleted = (Action)Delegate.Combine(module.OnRailCompleted, new Action(OnRailCompleted));
		PlayableTeleportGate module2 = m_Module;
		module2.OnRailStart = (Action)Delegate.Combine(module2.OnRailStart, new Action(OnRailStart));
		PlayableTeleportGate module3 = m_Module;
		module3.OnGateCreated = (Action<PlayableObjectBase>)Delegate.Combine(module3.OnGateCreated, new Action<PlayableObjectBase>(OnGateInstanceCreated));
		PlayableTeleportGate module4 = m_Module;
		module4.OnDamageSuccess = (Action<DamageRecord>)Delegate.Combine(module4.OnDamageSuccess, new Action<DamageRecord>(OnDamageSuccess));
		PlayableTeleportGate module5 = m_Module;
		module5.OnDamageElementFalse = (Action<DamageRecord>)Delegate.Combine(module5.OnDamageElementFalse, new Action<DamageRecord>(OnDamageFail));
		PlayableTeleportGate module6 = m_Module;
		module6.OnConfirmTransport = (Action<int>)Delegate.Combine(module6.OnConfirmTransport, new Action<int>(OnGateInteract));
	}

	private void UnRegisterModuleCallbacks()
	{
		PlayableTeleportGate module = m_Module;
		module.OnRailCompleted = (Action)Delegate.Remove(module.OnRailCompleted, new Action(OnRailCompleted));
		PlayableTeleportGate module2 = m_Module;
		module2.OnRailStart = (Action)Delegate.Remove(module2.OnRailStart, new Action(OnRailStart));
		PlayableTeleportGate module3 = m_Module;
		module3.OnGateCreated = (Action<PlayableObjectBase>)Delegate.Remove(module3.OnGateCreated, new Action<PlayableObjectBase>(OnGateInstanceCreated));
		PlayableTeleportGate module4 = m_Module;
		module4.OnDamageSuccess = (Action<DamageRecord>)Delegate.Remove(module4.OnDamageSuccess, new Action<DamageRecord>(OnDamageSuccess));
		PlayableTeleportGate module5 = m_Module;
		module5.OnDamageElementFalse = (Action<DamageRecord>)Delegate.Remove(module5.OnDamageElementFalse, new Action<DamageRecord>(OnDamageFail));
		PlayableTeleportGate module6 = m_Module;
		module6.OnConfirmTransport = (Action<int>)Delegate.Remove(module6.OnConfirmTransport, new Action<int>(OnGateInteract));
	}

	private void OnFlowInit(Flow f)
	{
		TeleportGateInitData teleportGateInitData = ClassManager.Get<TeleportGateInitData>();
		teleportGateInitData.cubemapConfig = cubemapPaths;
		teleportGateInitData.condition = (ETeleportGateConditionType)(condition?.value ?? 0);
		teleportGateInitData.petPuzzleType = petPuzzleType?.value ?? EPetPuzzleType.Element;
		teleportGateInitData.damageElementType = damageElementType?.value ?? EDamageElementalType.Thunder;
		teleportGateInitData.interactId = interactConfigId?.value ?? 4103;
		teleportGateInitData.tagGate = tagGate.value;
		teleportGateInitData.tagMonster = tagMonster.value;
		teleportGateInitData.gateUnlockTimeline = gateUnlockTimeline.value;
		teleportGateInitData.gatePuzzleTimeline = gatePuzzleTimeline.value;
		m_Module.Init(teleportGateInitData);
		ClassManager.Free(teleportGateInitData);
		m_Out.Call(f);
	}

	private void OnTransportPlayerIn(Flow f)
	{
		if (m_Module != null)
		{
			EntityHandle value = m_PlayerEntity.value;
			string railConfigPath = StringTool.Format("Config/World/RailConfig/railgroup_{0}.asset", railGroupId?.value);
			m_Module.StartTransport(value, railConfigPath, m_RailIndex?.value ?? 0);
		}
	}

	private void OnRailCompleted()
	{
		m_TransportFinish.Call(Flow.New);
		ForbidInput(isForbid: false);
	}

	private void OnRailStart()
	{
		ForbidInput(isForbid: true);
	}

	private void ForbidInput(bool isForbid)
	{
		if (m_HasForbid != isForbid)
		{
			m_HasForbid = isForbid;
			InputManager.ForbidInput(isForbid, InputManager.EForbidInputReason.Playable);
		}
	}

	private void OnGateInstanceCreated(PlayableObjectBase objBase)
	{
		if (objBase != null)
		{
			m_CurrentGateObjBase = objBase;
			objBase.TryGetWorldEntity(out m_CurrentGateEntity);
			m_CurrentGateTag = objBase.tag;
			m_CurrentGateId = objBase.id;
			m_OnGateInstanceCreated.Call(Flow.New);
		}
	}

	private void OnAllEnemyDead()
	{
		m_OnAllEnemyDead?.Call(Flow.New);
	}

	private void OnDamageSuccess(DamageRecord damageRecord)
	{
		ParseDamageRecord(damageRecord);
		m_OnDamageSuccess.Call(Flow.New);
	}

	private void OnDamageFail(DamageRecord damageRecord)
	{
		ParseDamageRecord(damageRecord);
		m_OnDamageFail.Call(Flow.New);
	}

	private void ParseDamageRecord(DamageRecord damageRecord)
	{
		m_KiboCaster = damageRecord.attacker;
		m_CurrentGateEntity = damageRecord.TargetEntity;
		if (PlayableObjectHelper.TryGetEntityPlayableObject(damageRecord.TargetEntity.GetEntity<WorldEntity>(), out var iPlayableObject))
		{
			m_CurrentGateObjBase = iPlayableObject as PlayableObjectBase;
			m_CurrentGateTag = m_CurrentGateObjBase.tag;
			m_CurrentGateId = m_CurrentGateObjBase.id;
		}
	}

	private void OnGateInteract(int objId)
	{
		if (!Playable.TryGetPlayableObject(objId, out m_CurrentGateObjBase))
		{
			MJLog.LogError("[TeleportGate] obj base not found, id:{0}", objId, ELogModule.Playable);
			return;
		}
		m_CurrentGateObjBase.TryGetWorldEntity(out m_CurrentGateEntity);
		m_CurrentGateId = objId;
		m_CurrentGateTag = m_CurrentGateObjBase.tag;
		m_OnGateInteract.Call(Flow.New);
	}
}
