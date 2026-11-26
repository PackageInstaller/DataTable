using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPlayableChiyoWave
{
	public int rowOffset;

	public List<int> noBaffleSectorIndexes => noBaffleIndex;

	public List<int> baffleTypes => baffleType;

	public int id => TDBaseTable<TDPlayableChiyoWaveTable, TDPlayableChiyoWave, int>.GetInstance().GetInt(rowOffset, 0);

	public int sectorCount => TDBaseTable<TDPlayableChiyoWaveTable, TDPlayableChiyoWave, int>.GetInstance().GetInt(rowOffset, 1);

	public float baffleRatio => TDBaseTable<TDPlayableChiyoWaveTable, TDPlayableChiyoWave, int>.GetInstance().GetFloat(rowOffset, 2);

	public List<int> noBaffleIndex => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPlayableChiyoWaveTable, TDPlayableChiyoWave, int>.GetInstance().GetVString(rowOffset, 3));

	public List<int> baffleType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPlayableChiyoWaveTable, TDPlayableChiyoWave, int>.GetInstance().GetVString(rowOffset, 4));

	public float maxRotateVelocity => TDBaseTable<TDPlayableChiyoWaveTable, TDPlayableChiyoWave, int>.GetInstance().GetFloat(rowOffset, 5);

	public float deltaAngleRatio => TDBaseTable<TDPlayableChiyoWaveTable, TDPlayableChiyoWave, int>.GetInstance().GetFloat(rowOffset, 6);

	public float rotateDeltaVelocity => TDBaseTable<TDPlayableChiyoWaveTable, TDPlayableChiyoWave, int>.GetInstance().GetFloat(rowOffset, 7);

	public float reboundDeltaVelocity => TDBaseTable<TDPlayableChiyoWaveTable, TDPlayableChiyoWave, int>.GetInstance().GetFloat(rowOffset, 8);

	public float reboundStayTime => TDBaseTable<TDPlayableChiyoWaveTable, TDPlayableChiyoWave, int>.GetInstance().GetFloat(rowOffset, 9);

	public float gravityDirectionAngle => TDBaseTable<TDPlayableChiyoWaveTable, TDPlayableChiyoWave, int>.GetInstance().GetFloat(rowOffset, 10);

	public float gravityDeltaVelocity => TDBaseTable<TDPlayableChiyoWaveTable, TDPlayableChiyoWave, int>.GetInstance().GetFloat(rowOffset, 11);

	public float maxVelocity => TDBaseTable<TDPlayableChiyoWaveTable, TDPlayableChiyoWave, int>.GetInstance().GetFloat(rowOffset, 12);

	public float dragDeltaVelocity => TDBaseTable<TDPlayableChiyoWaveTable, TDPlayableChiyoWave, int>.GetInstance().GetFloat(rowOffset, 13);

	public static bool operator ==(TDPlayableChiyoWave left, TDPlayableChiyoWave right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPlayableChiyoWave left, TDPlayableChiyoWave right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPlayableChiyoWave? left, TDPlayableChiyoWave? right)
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

	public static bool operator !=(TDPlayableChiyoWave? left, TDPlayableChiyoWave? right)
	{
		return !(left == right);
	}
}
