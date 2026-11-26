using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableRangeCheckComponent : PlayableUnitComponent
{
	private class PlayableRangeData : IClass
	{
		public int id;

		public bool inited;

		public bool isIn;

		public int playableObjId = -1;

		public float range;

		public bool triggerOnInit;

		public bool checkTransfer;

		public bool pendingRemove;

		public Action<bool, int> callback;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			inited = false;
			isIn = false;
			playableObjId = -1;
			range = 0f;
			id = 0;
			triggerOnInit = false;
			checkTransfer = false;
			pendingRemove = false;
			callback = null;
		}
	}

	private int m_RangeDataSId;

	private List<PlayableRangeData> m_RangeDatas;

	private bool m_IsUpdatingRangeChecks;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		DisposeRangeChecks();
		m_RangeDataSId = 0;
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		OnUpdateRangeCheck();
	}

	private void DisposeRangeChecks()
	{
		NetManager.RemoveListener(CSProtoIDType.CSProtoWorldMapSync, OnSocket_9103);
		if (m_RangeDatas != null)
		{
			foreach (PlayableRangeData rangeData in m_RangeDatas)
			{
				ClassManager.Free(rangeData);
			}
			m_RangeDatas = null;
		}
		m_RangeDataSId = 0;
		m_IsUpdatingRangeChecks = false;
	}

	private void OnUpdateRangeCheck()
	{
		if (playableUnit == null || m_RangeDatas == null)
		{
			return;
		}
		Entity entity = EntityManager.ControllingEntity?.entity;
		if (entity == null)
		{
			return;
		}
		Vector3 position = entity.transform.position;
		int count = m_RangeDatas.Count;
		m_IsUpdatingRangeChecks = true;
		for (int i = 0; i < count; i++)
		{
			PlayableRangeData playableRangeData = m_RangeDatas.get_Item(i);
			if (playableRangeData.pendingRemove || !GetTargetPos(playableRangeData, out var targetPos) || (playableRangeData.playableObjId != -1 && playableUnit.FindIPlayableObject(playableRangeData.playableObjId) is PlayableObject { entity: not null } playableObject && !playableObject.entity.data.active))
			{
				continue;
			}
			if (!playableRangeData.inited)
			{
				playableRangeData.isIn = WorldHelper.IsInRange(position, targetPos, playableRangeData.range);
				playableRangeData.inited = true;
				if (playableRangeData.triggerOnInit)
				{
					playableRangeData.callback?.Invoke(playableRangeData.isIn, playableUnit.id);
				}
			}
			else
			{
				bool flag = WorldHelper.IsInRange(position, targetPos, playableRangeData.range);
				if (flag != playableRangeData.isIn)
				{
					playableRangeData.isIn = flag;
					playableRangeData.callback?.Invoke(playableRangeData.isIn, playableUnit.id);
				}
			}
		}
		m_IsUpdatingRangeChecks = false;
		RemovePendingRangeChecks();
	}

	private bool GetTargetPos(PlayableRangeData rangeData, out Vector3 targetPos)
	{
		targetPos = default;
		if (playableUnit == null)
		{
			return false;
		}
		if (rangeData.playableObjId == -1)
		{
			targetPos = playableUnit.Pos;
		}
		else
		{
			IPlayableObject playableObject = playableUnit.FindIPlayableObject(rangeData.playableObjId);
			if (playableObject == null || playableObject.belongUnit == null)
			{
				return false;
			}
			targetPos = playableObject.GetWorldPosition();
		}
		return true;
	}

	public int AddRangeCheck(int playableObjId, float range, bool triggerOnInit, bool checkTransfer, Action<bool, int> rangeChanged)
	{
		m_RangeDataSId++;
		PlayableRangeData playableRangeData = ClassManager.Get<PlayableRangeData>();
		playableRangeData.playableObjId = playableObjId;
		playableRangeData.range = range;
		playableRangeData.triggerOnInit = triggerOnInit;
		playableRangeData.checkTransfer = checkTransfer;
		playableRangeData.callback = rangeChanged;
		playableRangeData.id = m_RangeDataSId;
		if (m_RangeDatas == null)
		{
			m_RangeDatas = new List<PlayableRangeData>();
		}
		m_RangeDatas.Add(playableRangeData);
		NetManager.RemoveListener(CSProtoIDType.CSProtoWorldMapSync, OnSocket_9103);
		if (checkTransfer || m_RangeDatas.Find((PlayableRangeData x) => x.checkTransfer) != null)
		{
			NetManager.AddListener(CSProtoIDType.CSProtoWorldMapSync, OnSocket_9103);
		}
		return playableRangeData.id;
	}

	public void RemoveRangeCheck(Action<bool, int> rangeChanged)
	{
		if (m_RangeDatas == null)
		{
			return;
		}
		for (int i = 0; i < m_RangeDatas.Count; i++)
		{
			if (m_RangeDatas.get_Item(i).callback == rangeChanged)
			{
				RemoveRangeCheckByIndex(i);
				break;
			}
		}
	}

	public void RemoveRangeCheck(int id)
	{
		if (id <= 0 || m_RangeDatas == null)
		{
			return;
		}
		for (int i = 0; i < m_RangeDatas.Count; i++)
		{
			if (m_RangeDatas.get_Item(i).id == id)
			{
				RemoveRangeCheckByIndex(i);
				break;
			}
		}
	}

	private void RemoveRangeCheckByIndex(int index)
	{
		if (m_RangeDatas == null || index < 0 || index >= m_RangeDatas.Count)
		{
			return;
		}
		if (m_IsUpdatingRangeChecks)
		{
			m_RangeDatas.get_Item(index).pendingRemove = true;
			return;
		}
		ClassManager.Free(m_RangeDatas.get_Item(index));
		m_RangeDatas.RemoveAt(index);
		if (m_RangeDatas.Find((PlayableRangeData x) => x.checkTransfer) == null)
		{
			NetManager.RemoveListener(CSProtoIDType.CSProtoWorldMapSync, OnSocket_9103);
		}
	}

	private void RemovePendingRangeChecks()
	{
		if (m_RangeDatas == null)
		{
			return;
		}
		for (int num = m_RangeDatas.Count - 1; num >= 0; num--)
		{
			if (m_RangeDatas.get_Item(num).pendingRemove)
			{
				RemoveRangeCheckByIndex(num);
			}
		}
	}

	private void OnSocket_9103(int code, object data)
	{
		if (!(data is WorldMapNotify { mapInfo: not null } worldMapNotify) || worldMapNotify.mapInfo.players.Count == 0)
		{
			return;
		}
		Entity entity = EntityManager.ControllingEntity?.entity;
		if (entity == null || entity.transform == null || m_RangeDatas == null)
		{
			return;
		}
		bool flag = false;
		Vector3 srcPos = default;
		uint myPlayerId = AzurWorld.playerMgr.myPlayerId;
		foreach (WorldMapPlayer player in worldMapNotify.mapInfo.players)
		{
			if (player.playerId == myPlayerId && player.moves.Count != 0)
			{
				flag = true;
				srcPos = player.moves.get_Item(player.moves.Count - 1).pos.ToClientPos();
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		for (int i = 0; i < m_RangeDatas.Count; i++)
		{
			PlayableRangeData playableRangeData = m_RangeDatas.get_Item(i);
			if (playableRangeData.inited && GetTargetPos(playableRangeData, out var targetPos))
			{
				bool flag2 = WorldHelper.IsInRange(srcPos, targetPos, playableRangeData.range);
				if (flag2 != playableRangeData.isIn)
				{
					playableRangeData.isIn = flag2;
					playableRangeData.callback?.Invoke(playableRangeData.isIn, playableUnit.id);
				}
				if (m_RangeDatas == null)
				{
					break;
				}
			}
		}
	}
}
