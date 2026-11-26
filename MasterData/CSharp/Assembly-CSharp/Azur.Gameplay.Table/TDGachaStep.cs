using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDGachaStep
{
	public int rowOffset;

	public int id => TDBaseTable<TDGachaStepTable, TDGachaStep, int>.GetInstance().GetInt(rowOffset, 0);

	public int stepId => TDBaseTable<TDGachaStepTable, TDGachaStep, int>.GetInstance().GetInt(rowOffset, 1);

	public int stepStage => TDBaseTable<TDGachaStepTable, TDGachaStep, int>.GetInstance().GetInt(rowOffset, 2);

	public int stepCount => TDBaseTable<TDGachaStepTable, TDGachaStep, int>.GetInstance().GetInt(rowOffset, 3);

	public string reward => TDBaseTable<TDGachaStepTable, TDGachaStep, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString rewardVStr => TDBaseTable<TDGachaStepTable, TDGachaStep, int>.GetInstance().GetVString(rowOffset, 4);

	public int keyStage => TDBaseTable<TDGachaStepTable, TDGachaStep, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDGachaStep left, TDGachaStep right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGachaStep left, TDGachaStep right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGachaStep? left, TDGachaStep? right)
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

	public static bool operator !=(TDGachaStep? left, TDGachaStep? right)
	{
		return !(left == right);
	}
}
