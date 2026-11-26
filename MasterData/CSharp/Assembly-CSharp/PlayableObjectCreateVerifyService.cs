using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using UnityEngine;

public class PlayableObjectCreateVerifyService : BaseService, IServiceUpdate, IService
{
	private class PendingItem
	{
		public Action<EPlayableObjectVerifyResult, ulong> callback;

		public ulong clientUuid;

		public float deadlineRealtime;

		public float autoSucceedAtRealtime;

		public int playableId;

		public int playableObjectId;

		public int worldSpawnerId;
	}

	private const float kVerifyTimeoutSeconds = 8f;

	private const float kUpdateFrequencyHz = 8f;

	private readonly Dictionary<ulong, PendingItem> m_Pending = new Dictionary<ulong, PendingItem>(8);

	private readonly List<ulong> m_ResolveBuffer = new List<ulong>(8);

	private ulong m_HandleSeed;

	public float updateFrequency => 8f;

	public override void InitService()
	{
		base.InitService();
	}

	public override void Dispose()
	{
		base.Dispose();
		m_Pending.Clear();
		m_ResolveBuffer.Clear();
	}

	public void ClearAll()
	{
		_ = m_Pending.Count;
		_ = 0;
		m_Pending.Clear();
		m_ResolveBuffer.Clear();
	}

	public ulong SendCreate(int playableId, int playableObjectId, int worldSpawnerId, ulong clientUuid, Vector3 pos, Quaternion rot, Action<EPlayableObjectVerifyResult, ulong> callback)
	{
		if (playableId <= 0 || playableObjectId <= 0 || worldSpawnerId <= 0)
		{
			MJLog.LogError("【玩法子对象】SendCreate failed: playableId:{0} objectId:{1} spawnerId:{2}", playableId, playableObjectId, worldSpawnerId, ELogModule.Playable);
			return 0uL;
		}
		if (clientUuid == 0L)
		{
			MJLog.LogError("【玩法子对象】SendCreate clientUuid 非法 playableId:{0} objectId:{1} spawnerId:{2}", playableId, playableObjectId, worldSpawnerId, ELogModule.Playable);
			return 0uL;
		}
		ulong num = ++m_HandleSeed;
		if (m_HandleSeed == 0L)
		{
			num = ++m_HandleSeed;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		m_Pending.set_Item(num, new PendingItem
		{
			callback = callback,
			clientUuid = clientUuid,
			deadlineRealtime = realtimeSinceStartup + 8f,
			autoSucceedAtRealtime = realtimeSinceStartup,
			playableId = playableId,
			playableObjectId = playableObjectId,
			worldSpawnerId = worldSpawnerId
		});
		return num;
	}

	public bool Cancel(ulong handle)
	{
		if (handle == 0L)
		{
			return false;
		}
		if (!m_Pending.TryGetValue(handle, out var _))
		{
			return false;
		}
		m_Pending.Remove(handle);
		return true;
	}

	public void OnUpdate(float deltaTime)
	{
		if (m_Pending.Count == 0)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		m_ResolveBuffer.Clear();
		foreach (KeyValuePair<ulong, PendingItem> item in m_Pending)
		{
			PendingItem value = item.Value;
			if (value.autoSucceedAtRealtime > 0f && realtimeSinceStartup >= value.autoSucceedAtRealtime)
			{
				m_ResolveBuffer.Add(item.Key);
			}
			else if (realtimeSinceStartup >= value.deadlineRealtime)
			{
				m_ResolveBuffer.Add(item.Key);
			}
		}
		for (int i = 0; i < m_ResolveBuffer.Count; i++)
		{
			ulong num = m_ResolveBuffer.get_Item(i);
			if (m_Pending.TryGetValue(num, out var value2))
			{
				m_Pending.Remove(num);
				EPlayableObjectVerifyResult arg;
				ulong arg2;
				if (value2.autoSucceedAtRealtime > 0f && realtimeSinceStartup >= value2.autoSucceedAtRealtime)
				{
					arg = EPlayableObjectVerifyResult.Succeed;
					arg2 = value2.clientUuid;
				}
				else
				{
					arg = EPlayableObjectVerifyResult.Timeout;
					arg2 = 0uL;
				}
				try
				{
					value2.callback?.Invoke(arg, arg2);
				}
				catch (Exception arg3)
				{
					MJLog.LogError("【玩法子对象】创建校验回调异常 handle:{0} playableId:{1} objectId:{2} err:{3}", num, value2.playableId, value2.playableObjectId, arg3, ELogModule.Playable);
				}
			}
		}
		m_ResolveBuffer.Clear();
	}

	public void ClearPauseData()
	{
	}
}
