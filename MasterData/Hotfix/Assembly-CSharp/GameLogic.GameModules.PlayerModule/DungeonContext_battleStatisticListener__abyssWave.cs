using Framework.Helper;
using Framework.Signal;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__abyssWave : DungeonContext_battleStatisticListener
{
	private int _waveNumber;

	private int _teamKillNumber;

	public DungeonContext_battleStatisticListener__abyssWave()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_DungeonDesignGraph__waveCounter>(callBack_Signal_DungeonDesignGraph__waveCounter);
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__GroupPurge>(callBack_LevelGroupPurge);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DungeonDesignGraph__waveCounter>(callBack_Signal_DungeonDesignGraph__waveCounter);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__GroupPurge>(callBack_LevelGroupPurge);
	}

	public override void Init(int in_addedParam)
	{
		base.Init(in_addedParam);
		_waveNumber = 0;
		_teamKillNumber = 0;
	}

	public override int GetValue()
	{
		return Mathf.Min(_waveNumber, _teamKillNumber);
	}

	private void callBack_Signal_DungeonDesignGraph__waveCounter(int waveAdd)
	{
		if (waveAdd > 0)
		{
			_waveNumber += waveAdd;
		}
	}

	private void callBack_LevelGroupPurge(string in_groupName)
	{
		_teamKillNumber++;
	}
}
