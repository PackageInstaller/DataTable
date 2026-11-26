using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Flows;
using Gameplay.Modules.BigWorld.Entity.Common.NetWork.Component;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Modules.Service.BigWorld.AnimatorService;

public class AnimatorService : BaseService, IServiceUpdate, IService
{
	private bool m_canSend = true;

	private Dictionary<ulong, AnimatorInfo> m_stateChangesCache = new Dictionary<ulong, AnimatorInfo>(8);

	private List<FsmParamChange> m_paramChangesCache = new List<FsmParamChange>(8);

	public float updateFrequency { get; } = 15f;

	private AnimatorServiceStore m_Store => StoreManager.GetStore<AnimatorServiceStore>();

	public override void InitService()
	{
		base.InitService();
		AddNetListener(CSProtoIDType.CSProtoAnimatorSyncInfoSync, OnNetMessageSync);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		m_canSend = true;
	}

	public override void Dispose()
	{
		m_stateChangesCache.Clear();
		m_paramChangesCache.Clear();
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		m_canSend = false;
		base.Dispose();
	}

	public void AddAnimatorSyncData(ulong uuid, AnimStateSyncInfo stateInfo, float speed = 1f)
	{
		if (!m_stateChangesCache.TryGetValue(uuid, out var value))
		{
			value = ProtoFactory.Get<AnimatorInfo>();
			value.targetId = uuid;
			value.speed = 1f;
			m_stateChangesCache.set_Item(uuid, value);
		}
		Protocal.Cs.AnimatorStateInfo animatorStateInfo = ProtoFactory.Get<Protocal.Cs.AnimatorStateInfo>();
		animatorStateInfo.layerIndex = stateInfo.layerIndex;
		animatorStateInfo.stateHash = stateInfo.stateHash;
		animatorStateInfo.normalizedTime = stateInfo.normalizedTime;
		value.stateInfoes.Add(animatorStateInfo);
	}

	public void AddAnimatorSyncData(ulong uuid, float speed = 1f)
	{
		if (!m_stateChangesCache.TryGetValue(uuid, out var value))
		{
			value = ProtoFactory.Get<AnimatorInfo>();
			value.targetId = uuid;
			value.speed = 1f;
			m_stateChangesCache.set_Item(uuid, value);
		}
		value.speed = speed;
	}

	public void AddParamSyncData(ulong uuid, AnimParamInfo paramInfo)
	{
		FsmParamChange fsmParamChange = ProtoFactory.Get<FsmParamChange>();
		fsmParamChange.targetId = uuid;
		fsmParamChange.paramName = paramInfo.paramName;
		fsmParamChange.paramType = paramInfo.paramType;
		switch ((AnimatorControllerParameterType)paramInfo.paramType)
		{
		case AnimatorControllerParameterType.Bool:
			fsmParamChange.boolValue = paramInfo.valBool;
			break;
		case AnimatorControllerParameterType.Int:
			fsmParamChange.intValue = paramInfo.valInt;
			break;
		case AnimatorControllerParameterType.Float:
			fsmParamChange.floatValue = paramInfo.valFloat;
			break;
		}
		fsmParamChange.boolValue = paramInfo.valBool;
		m_paramChangesCache.Add(fsmParamChange);
	}

	public void OnUpdate(float deltaTime)
	{
		if ((m_stateChangesCache.Count == 0 && m_paramChangesCache.Count == 0) || !m_canSend)
		{
			return;
		}
		CSAnimatorSyncInfo cSAnimatorSyncInfo = ProtoFactory.Get<CSAnimatorSyncInfo>();
		foreach (KeyValuePair<ulong, AnimatorInfo> item in m_stateChangesCache)
		{
			cSAnimatorSyncInfo.animatorInfoes.Add(item.Value);
		}
		m_stateChangesCache.Clear();
		cSAnimatorSyncInfo.paramChanges.AddRange(m_paramChangesCache);
		m_paramChangesCache.Clear();
		NetManager.SendMessage(CSProtoIDType.CSProtoAnimatorSyncInfo, cSAnimatorSyncInfo, null, isMask: false);
	}

	private void OnNetMessageSync(int errorcode, object msgdata)
	{
		if (!(msgdata is CSAnimatorSyncInfo cSAnimatorSyncInfo))
		{
			return;
		}
		foreach (AnimatorInfo animatorInfo in cSAnimatorSyncInfo.animatorInfoes)
		{
			m_Store.StoreAnimatorInfo(animatorInfo);
		}
		foreach (FsmParamChange paramChange in cSAnimatorSyncInfo.paramChanges)
		{
			m_Store.StoreParamChange(paramChange);
		}
	}

	public void ClearPauseData()
	{
	}

	private void OnCutWorldStart(EGameFlowEvent id, VarList args)
	{
		m_Store.Clear();
		m_stateChangesCache.Clear();
		m_paramChangesCache.Clear();
		m_canSend = false;
	}

	private void OnCutWorldEnd(EGameFlowEvent id, VarList args)
	{
		m_canSend = true;
	}
}
