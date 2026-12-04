using CSnap.Core;
using CSnap.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

public class SummonedUtility
{
	private static float mLastSpawnSummonedTime;

	private static void SpawnSummoned_Server(World _world, SummonedSpawnInfo _spawnInfo)
	{
		_world.GetSingletonComponent<SummonedLifespanComponent>().WaitingSpawnEntity.Enqueue(_spawnInfo);
	}

	private static void SpawnSummoned_Clent(World _world, SummonedSpawnInfo _spawnInfo)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SummonedCreateReliableMsg>.Index) is SummonedCreateReliableMsg summonedCreateReliableMsg)
		{
			summonedCreateReliableMsg.RequestFrame = _world.CommandFrame;
			summonedCreateReliableMsg.SpawnPos = _spawnInfo.SpawnPos;
			summonedCreateReliableMsg.SpawnEuler = _spawnInfo.SpawnEuler;
			summonedCreateReliableMsg.SpawnDir = _spawnInfo.SpawnDir;
			summonedCreateReliableMsg.CasterEntityId = _spawnInfo.CasterEntityId;
			summonedCreateReliableMsg.SummonerEntityId = _spawnInfo.SummonerEntityId;
			summonedCreateReliableMsg.InstanceId = _spawnInfo.SummonedInstanceId;
			summonedCreateReliableMsg.BindBullet = _spawnInfo.BindBullet;
			ReliableEventUtil.ClientSendReliableEvent(_world, summonedCreateReliableMsg);
		}
	}

	public static void SpawnSummoned(World _world, SummonedSpawnInfo _spawnInfo)
	{
		if (_world.IsRunningDedicatedServer())
		{
			SpawnSummoned_Server(_world, _spawnInfo);
		}
		else if (_world.IsRunningClient())
		{
			SpawnSummoned_Clent(_world, _spawnInfo);
		}
	}

	public static void SpawnSummoned(World _world, float3 _spawnPosition, float3 _spawnEuler, float3 _forwardVector, uint _casterEntityId, uint _summonerEntityId, int _summonedInstanceId, bool _bindBullet, uint _netOwnerId = 0u)
	{
		SummonedSpawnInfo spawnInfo = new SummonedSpawnInfo();
		spawnInfo.SpawnPos = _spawnPosition;
		spawnInfo.SpawnEuler = _spawnEuler;
		spawnInfo.SpawnDir = _forwardVector;
		spawnInfo.SummonedInstanceId = _summonedInstanceId;
		spawnInfo.SummonerEntityId = _summonerEntityId;
		spawnInfo.CasterEntityId = _casterEntityId;
		spawnInfo.BindBullet = _bindBullet;
		spawnInfo.StartActionImmediately = true;
		SpawnSummoned(_world, spawnInfo);
	}

	public static void DefaultSpawnSummoned(World _world, Entity _summoner)
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (!(realtimeSinceStartup - mLastSpawnSummonedTime < 1f))
		{
			mLastSpawnSummonedTime = realtimeSinceStartup;
			SummonedSpawnInfo spawnInfo = new SummonedSpawnInfo();
			spawnInfo.SpawnPos = _summoner.GetComponent<TransformPositionComponent>().LogicPosition + float3.forward * 1.5f;
			spawnInfo.SpawnEuler = float3.zero;
			spawnInfo.SpawnDir = float3.forward;
			spawnInfo.SummonedInstanceId = 1;
			spawnInfo.SummonerEntityId = _summoner.ID;
			spawnInfo.CasterEntityId = 0u;
			spawnInfo.BindBullet = false;
			spawnInfo.StartActionImmediately = false;
			spawnInfo.FactionTeam = ETeam.TeamMonster;
			SpawnSummoned(_world, spawnInfo);
		}
	}
}
