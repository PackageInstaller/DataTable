using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.World.Proxy;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

internal sealed class PositionTransferComponent
{
	private Transform m_TransBindPoint;

	private readonly List<Action> m_TransferCallbacks = new List<Action>();

	private readonly PlayerManager m_PlayerMgr;

	private readonly PositionLedgerComponent m_Ledger;

	internal PositionTransferComponent(PlayerManager playerMgr, PositionLedgerComponent ledger)
	{
		m_PlayerMgr = playerMgr;
		m_Ledger = ledger;
	}

	internal void OnCreate()
	{
		RegisterTransferEvents();
	}

	internal void OnDestroy()
	{
		UnregisterTransferEvents();
		m_TransferCallbacks.Clear();
	}

	internal Transform GetTransferBindPoint()
	{
		return m_TransBindPoint;
	}

	internal void SetTransferPoint(Vector3 lookPos, Vector3 lookRot)
	{
		if (m_TransBindPoint == null)
		{
			GameObject gameObject = new GameObject("[VirtualPoint (Transfer)]");
			m_TransBindPoint = gameObject.transform;
			m_TransBindPoint.SetParent(LuaUtility.GetRootNode());
			if (!gameObject.TryGetComponent<ColliderProbe>(out var _))
			{
				gameObject.AddComponent<ColliderProbe>();
			}
		}
		m_TransBindPoint.gameObject.SetActive(value: true);
		Vector3 vector = ((lookPos != default(Vector3)) ? lookPos : Vector3.zero);
		m_TransBindPoint.localPosition = new Vector3(vector.x, vector.y, vector.z);
		Vector3 vector2 = ((lookRot != default(Vector3)) ? lookRot : Vector3.zero);
		m_TransBindPoint.localEulerAngles = new Vector3(vector2.x, vector2.y, vector2.z);
	}

	internal void ClearTransferPoint()
	{
		if (m_TransBindPoint != null)
		{
			m_TransBindPoint.gameObject.SetActive(value: false);
		}
		WorldSceneManager.SetTraceTransform(CameraManager.GetFollowNode().transform);
	}

	internal void ClientTransferStartFlow(Vector3 pos, Vector3 rot, Action callBack = null)
	{
		ClientTransferStartFlow(pos, rot, ETranslateLoadingType.UIShow, callBack);
	}

	internal void ClientTransferStartFlow(Vector3 pos, Vector3 rot, ETranslateLoadingType type, Action callBack = null)
	{
		AzurWorld.proxyCenter.ClientTransferPlayer(pos, rot, type);
		if (callBack != null)
		{
			m_TransferCallbacks.Add(callBack);
		}
	}

	internal void SyncPlayerState(WorldMapNotify notifydata)
	{
		foreach (WorldMapPlayer player in notifydata.mapInfo.players)
		{
			if (player.moves != null && player.moves.Count > 0 && player.playerId == m_PlayerMgr.myPlayerId)
			{
				int count = player.moves.Count;
				Vector3 vector = player.moves.get_Item(count - 1).pos.ToClientPos();
				float num = (float)player.moves.get_Item(count - 1).angle / 100f;
				Quaternion rotation = Quaternion.Euler(0f, num, 0f);
				m_Ledger.Set(EPosLedgerSource.ServerSync, vector, rotation);
				m_Ledger.Invalidate(EPosLedgerSource.ServerSceneBirth | EPosLedgerSource.ClientSceneBirth | EPosLedgerSource.ClientPostTransfer | EPosLedgerSource.SwitchControl | EPosLedgerSource.LiveControlling);
				m_PlayerMgr.Dispatch(EPlayerEvent.MyPlayerPosUpdate, VarList.Get() < vector < num);
			}
		}
	}

	internal void SyncMyPlayerMoveOnEnterScene(WorldMapNotify notifyData)
	{
		foreach (WorldMapPlayer player in notifyData.mapInfo.players)
		{
			if (player.moves != null && player.moves.Count > 0 && player.playerId == m_PlayerMgr.myPlayerId)
			{
				int count = player.moves.Count;
				Vector3 vector = player.moves.get_Item(count - 1).pos.ToClientPos();
				float num = (float)player.moves.get_Item(count - 1).angle / 100f;
				m_PlayerMgr.myPlayerData.mapData.PopulatePos(vector, num);
				m_Ledger.Set(EPosLedgerSource.ServerSync, vector, Quaternion.Euler(0f, num, 0f));
				m_Ledger.Invalidate(EPosLedgerSource.ClientPostTransfer | EPosLedgerSource.SwitchControl | EPosLedgerSource.LiveControlling);
			}
		}
	}

	private void OnTransmitOver(EWorldEvent id, VarList args)
	{
		for (int i = 0; i < m_TransferCallbacks.Count; i++)
		{
			m_TransferCallbacks.get_Item(i)();
		}
		m_TransferCallbacks.Clear();
	}

	private void RegisterTransferEvents()
	{
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnTransmitOver, OnTransmitOver);
	}

	private void UnregisterTransferEvents()
	{
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnTransmitOver, OnTransmitOver);
	}
}
