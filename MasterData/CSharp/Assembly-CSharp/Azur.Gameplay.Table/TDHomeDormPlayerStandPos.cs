using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDHomeDormPlayerStandPos
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeDormPlayerStandPosTable, TDHomeDormPlayerStandPos, int>.GetInstance().GetInt(rowOffset, 0);

	public List<float> playerPosOffset => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeDormPlayerStandPosTable, TDHomeDormPlayerStandPos, int>.GetInstance().GetVString(rowOffset, 1));

	public List<float> playerEulerOffset => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDHomeDormPlayerStandPosTable, TDHomeDormPlayerStandPos, int>.GetInstance().GetVString(rowOffset, 2));

	public float cameraVerticalPov => TDBaseTable<TDHomeDormPlayerStandPosTable, TDHomeDormPlayerStandPos, int>.GetInstance().GetFloat(rowOffset, 3);

	public static bool operator ==(TDHomeDormPlayerStandPos left, TDHomeDormPlayerStandPos right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeDormPlayerStandPos left, TDHomeDormPlayerStandPos right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeDormPlayerStandPos? left, TDHomeDormPlayerStandPos? right)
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

	public static bool operator !=(TDHomeDormPlayerStandPos? left, TDHomeDormPlayerStandPos? right)
	{
		return !(left == right);
	}
}
