using System.Collections.Generic;
using Lens.Framework;
using Lens.Framework.Managers;
using UnityEngine;

namespace Azur.Gameplay.World.Proxy;

public class EnemyWaveInfo : IClass
{
	public int waveId { get; private set; }

	public EnemyWaveState state { get; private set; }

	public List<int> mapIds { get; private set; } = new List<int>();

	public Vector3 position { get; private set; }

	public float preloadDis { get; private set; }

	public float preloadDisSqr { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		waveId = 0;
		state = EnemyWaveState.None;
		mapIds?.Clear();
		preloadDis = 0f;
		preloadDisSqr = 0f;
	}

	public void Init(int _waveId, Vector3 _position, int _mapId, float maxWalkSpeed)
	{
		waveId = _waveId;
		state = EnemyWaveState.None;
		if (mapIds == null)
		{
			mapIds = new List<int>();
		}
		mapIds.Clear();
		mapIds.Add(_mapId);
		position = _position;
		preloadDis = GetValidDis(maxWalkSpeed);
		preloadDisSqr = preloadDis * preloadDis;
	}

	public void AddMapId(int _mapId)
	{
		if (mapIds == null)
		{
			mapIds = new List<int>();
		}
		if (!mapIds.Contains(_mapId))
		{
			mapIds.Add(_mapId);
		}
	}

	private float GetValidDis(float maxWalkSpeed)
	{
		return DeviceGradingManager.deviceGrade switch
		{
			DeviceGradingManager.EDeviceGrade.Ultra => 10f, 
			DeviceGradingManager.EDeviceGrade.High => 10f, 
			DeviceGradingManager.EDeviceGrade.Medium => 10f, 
			_ => 15f, 
		} * Mathf.Max(maxWalkSpeed * 2f, 10f);
	}

	public void SetState(EnemyWaveState s)
	{
		state = s;
	}
}
