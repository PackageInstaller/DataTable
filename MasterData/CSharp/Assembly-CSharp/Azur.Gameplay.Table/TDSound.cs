using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDSound
{
	public int rowOffset;

	public int id => TDBaseTable<TDSoundTable, TDSound, int>.GetInstance().GetInt(rowOffset, 0);

	public List<string> soundList => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDSoundTable, TDSound, int>.GetInstance().GetVString(rowOffset, 1));

	public int type => TDBaseTable<TDSoundTable, TDSound, int>.GetInstance().GetInt(rowOffset, 2);

	public float db => TDBaseTable<TDSoundTable, TDSound, int>.GetInstance().GetFloat(rowOffset, 3);

	public int randomType => TDBaseTable<TDSoundTable, TDSound, int>.GetInstance().GetInt(rowOffset, 4);

	public int isLoop => TDBaseTable<TDSoundTable, TDSound, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDSound left, TDSound right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSound left, TDSound right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSound? left, TDSound? right)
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

	public static bool operator !=(TDSound? left, TDSound? right)
	{
		return !(left == right);
	}
}
