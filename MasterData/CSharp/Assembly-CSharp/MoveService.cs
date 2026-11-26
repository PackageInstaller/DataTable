using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Gameplay.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Service;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

public class MoveService : BaseService, IServiceUpdate, IService
{
	private float m_preSendTime;

	private bool m_canSend = true;

	private float m_sendInterval;

	private int m_scanCursor;

	private readonly List<MoveNetwork> m_controlled = new List<MoveNetwork>(16);

	public float updateFrequency => 0f;

	public override void InitService()
	{
		AddNetListener(CSProtoIDType.CSProtoWorldMapMoveNtf, OnMoveMsg);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnTransmitStart, OnTransmitStart);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnTransmitOver, OnTransmitOver);
		OnOnlineModeChange();
		RegisterDebug();
	}

	private void RegisterDebug()
	{
	}

	public override void OnOnlineModeChange()
	{
		m_sendInterval = (AzurWorld.Instance.IsMulitPlayerOnlineMode ? (1f / 15f) : 1f);
	}

	private void OnCutWorldStart(EGameFlowEvent id, VarList args)
	{
		m_canSend = false;
		m_preSendTime = TimeManager.globalTime;
	}

	private void OnCutWorldEnd(EGameFlowEvent id, VarList args)
	{
		m_canSend = true;
		m_preSendTime = TimeManager.globalTime;
	}

	private void OnTransmitStart(EWorldEvent id, VarList args)
	{
		m_canSend = false;
		m_preSendTime = TimeManager.globalTime;
	}

	private void OnTransmitOver(EWorldEvent id, VarList args)
	{
		m_canSend = true;
		m_preSendTime = TimeManager.globalTime;
	}

	[Obsolete("此接口弃用，外部不再控制是否发送")]
	public void IsCanEnableSend(bool canSend)
	{
	}

	public void RegisterControlled(MoveNetwork net)
	{
		if (net != null && !m_controlled.Contains(net))
		{
			m_controlled.Add(net);
		}
	}

	public void UnregisterControlled(MoveNetwork net)
	{
		if (net != null)
		{
			m_controlled.Remove(net);
		}
	}

	public void ForceSync()
	{
	}

	[Obsolete("此接口弃用, 移动信息是自动发送的，不受外界干涉")]
	public void EntityMove(Vector3 _pos, int _areaID, float _angle, ulong _uuid, uint _state = 0u, bool _isforce = false, Vector3 _dir = default(Vector3))
	{
	}

	public MoveMsg GetSyncData()
	{
		if (!m_canSend || !AzurWorld.service.inScene)
		{
			return null;
		}
		using (new ProfilerScopeName("MoveService.GetSyncData"))
		{
			m_scanCursor = 0;
			int count = m_controlled.Count;
			for (int i = 0; i < count; i++)
			{
				MoveNetwork moveNetwork = m_controlled.get_Item(i);
				if (!moveNetwork.isDirty)
				{
					moveNetwork.TryMarkDirty();
				}
			}
			MoveMsg moveMsg = null;
			int count2 = m_controlled.Count;
			for (int j = 0; j < count2; j++)
			{
				MoveNetwork moveNetwork2 = m_controlled.get_Item(j);
				if (moveNetwork2.isDirty)
				{
					if (moveMsg == null)
					{
						moveMsg = ProtoFactory.Get<MoveMsg>();
						moveMsg.mapId = (uint)AzurWorld.Instance.CurWorldId;
					}
					ulong uUID = moveNetwork2.UUID;
					MoveItem moveItem = ProtoFactory.Get<MoveItem>();
					moveItem.uuid = uUID;
					moveItem.info = ProtoFactory.Get<MoveInfo>();
					moveMsg.moves.Add(moveItem);
					moveNetwork2.FillMoveInfo(moveItem.info);
				}
			}
			return moveMsg;
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (!Macro.IsBattleSimulator && m_canSend && AzurWorld.service.inScene)
		{
			CheckDirty();
		}
	}

	private void CheckDirty()
	{
		int count = m_controlled.Count;
		if (count == 0)
		{
			return;
		}
		using (new ProfilerScopeName("MoveService.CheckDirty"))
		{
			int num = Mathf.Clamp(Mathf.CeilToInt((float)count * (Time.deltaTime / m_sendInterval)), 1, count);
			for (int i = 0; i < num; i++)
			{
				if (m_scanCursor >= count)
				{
					m_scanCursor = 0;
				}
				MoveNetwork moveNetwork = m_controlled.get_Item(m_scanCursor++);
				if (!moveNetwork.isDirty)
				{
					moveNetwork.TryMarkDirty();
				}
			}
		}
	}

	public void ClearPauseData()
	{
	}

	public void OnMoveMsg(int code, object obj)
	{
		using (new ProfilerScopeName("MoveService.OnMoveMsg"))
		{
			if (obj is MoveMsg moveMsg)
			{
				int count = moveMsg.moves.Count;
				for (int i = 0; i < count; i++)
				{
					MoveItem moveItem = moveMsg.moves.get_Item(i);
					BaseService.GetAliveEntityByUUID(moveItem.uuid)?.moveNetwork?.OnMoveNtf(moveItem);
				}
				MoveItem moveItem2 = moveMsg.moves.SafeGetDataSlient(count - 1);
				if (moveItem2 != null && moveItem2.info != null)
				{
					AzurWorld.playerMgr.RefreshOtherPlayerPos(moveItem2.uuid, moveItem2.info.pos.ToClientPos());
				}
			}
		}
	}

	public override void Dispose()
	{
		base.Dispose();
		m_controlled.Clear();
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTransmitStart, OnTransmitStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTransmitOver, OnTransmitOver);
	}
}
