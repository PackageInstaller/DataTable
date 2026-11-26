using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulTrialWave
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCulTrialWaveTable, TDGameEventsCulTrialWave, int>.GetInstance().GetInt(rowOffset, 0);

	public int trialId => TDBaseTable<TDGameEventsCulTrialWaveTable, TDGameEventsCulTrialWave, int>.GetInstance().GetInt(rowOffset, 1);

	public int waveId => TDBaseTable<TDGameEventsCulTrialWaveTable, TDGameEventsCulTrialWave, int>.GetInstance().GetInt(rowOffset, 2);

	public List<int> worldMapId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulTrialWaveTable, TDGameEventsCulTrialWave, int>.GetInstance().GetVString(rowOffset, 3));

	public int commonScore => TDBaseTable<TDGameEventsCulTrialWaveTable, TDGameEventsCulTrialWave, int>.GetInstance().GetInt(rowOffset, 4);

	public int eliteScore => TDBaseTable<TDGameEventsCulTrialWaveTable, TDGameEventsCulTrialWave, int>.GetInstance().GetInt(rowOffset, 5);

	public int eliteHpCoefficient => TDBaseTable<TDGameEventsCulTrialWaveTable, TDGameEventsCulTrialWave, int>.GetInstance().GetInt(rowOffset, 6);

	public int bossScore => TDBaseTable<TDGameEventsCulTrialWaveTable, TDGameEventsCulTrialWave, int>.GetInstance().GetInt(rowOffset, 7);

	public int bossHpCoefficient => TDBaseTable<TDGameEventsCulTrialWaveTable, TDGameEventsCulTrialWave, int>.GetInstance().GetInt(rowOffset, 8);

	public int waveScore => TDBaseTable<TDGameEventsCulTrialWaveTable, TDGameEventsCulTrialWave, int>.GetInstance().GetInt(rowOffset, 9);

	public static bool operator ==(TDGameEventsCulTrialWave left, TDGameEventsCulTrialWave right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulTrialWave left, TDGameEventsCulTrialWave right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulTrialWave? left, TDGameEventsCulTrialWave? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDGameEventsCulTrialWave? left, TDGameEventsCulTrialWave? right)
	{
		return !(left == right);
	}
}
