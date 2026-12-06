using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__killRotateActivityEnemy : DungeonContext_battleStatisticListener
{
	private int _waveNumber;

	private float _enemyKillScore;

	private List<float> _listWaveScore = new List<float>();

	public DungeonContext_battleStatisticListener__killRotateActivityEnemy()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombaterDying>(callBack_Signal_Combat__CombaterDying);
		Singleton<SignalManager>.Get().Subscribe<Signal_DungeonDesignGraph__waveCounter>(callBack_Signal_DungeonDesignGraph__waveCounter);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombaterDying>(callBack_Signal_Combat__CombaterDying);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DungeonDesignGraph__waveCounter>(callBack_Signal_DungeonDesignGraph__waveCounter);
	}

	public override void Init(int in_addedParam)
	{
		base.Init(in_addedParam);
		_waveNumber = 0;
		_enemyKillScore = 0f;
		_listWaveScore.Clear();
		if (Singleton<RotateActivityManager>.Get().RotationDungeon != null && !Singleton<RotateActivityManager>.Get().RotationDungeon.Monster_score_wave_value.IsNullOrEmpty())
		{
			string[] array = Singleton<RotateActivityManager>.Get().RotationDungeon.Monster_score_wave_value.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				float item = array[i].ToFloat();
				_listWaveScore.Add(item);
			}
		}
	}

	public override int GetValue()
	{
		return (int)_enemyKillScore;
	}

	private void callBack_Signal_Combat__CombaterDying(DCombater in_combater, DCombater sourceCombater)
	{
		if (in_combater == null || in_combater.InManual || !(in_combater.BindChar != null) || in_combater.BindChar.Trait == null || in_combater.BindChar.Data == null || in_combater.BindChar.Data.alias.LineSpliteContain_and("NotAddCount") || in_combater.BindChar.Trait.Check(TagEnum.Object) || in_combater.Camp != Camp.Blue)
		{
			return;
		}
		GameData_RotationEnemy data = Singleton<DataHub>.Get().GetData<GameData_RotationEnemy>(in_combater.BindChar.Data.ID);
		if (data != null)
		{
			float num = 1f;
			int a = _waveNumber - 1;
			a = Mathf.Min(a, _listWaveScore.Count - 1);
			if (a >= 0 && a < _listWaveScore.Count)
			{
				num = _listWaveScore.get_Item(a);
			}
			_enemyKillScore += (float)data.Score * num;
		}
	}

	private void callBack_Signal_DungeonDesignGraph__waveCounter(int waveAdd)
	{
		if (waveAdd > 0)
		{
			_waveNumber += waveAdd;
		}
	}
}
