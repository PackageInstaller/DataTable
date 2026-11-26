using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPetHobby
{
	public int rowOffset;

	public int id => TDBaseTable<TDPetHobbyTable, TDPetHobby, int>.GetInstance().GetInt(rowOffset, 0);

	public string hobby => TDBaseTable<TDPetHobbyTable, TDPetHobby, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString hobbyVStr => TDBaseTable<TDPetHobbyTable, TDPetHobby, int>.GetInstance().GetVString(rowOffset, 1);

	public string baseAttribute => TDBaseTable<TDPetHobbyTable, TDPetHobby, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString baseAttributeVStr => TDBaseTable<TDPetHobbyTable, TDPetHobby, int>.GetInstance().GetVString(rowOffset, 2);

	public Dictionary<int, int> GetBaseAttribute()
	{
		return Singleton<TableMgr>.Instance.GetIntIntDict(baseAttributeVStr);
	}

	public static bool operator ==(TDPetHobby left, TDPetHobby right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPetHobby left, TDPetHobby right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPetHobby? left, TDPetHobby? right)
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

	public static bool operator !=(TDPetHobby? left, TDPetHobby? right)
	{
		return !(left == right);
	}
}
