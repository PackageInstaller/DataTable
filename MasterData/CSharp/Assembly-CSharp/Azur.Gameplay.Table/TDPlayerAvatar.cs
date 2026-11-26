using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDPlayerAvatar
{
	public int rowOffset;

	public int id => TDBaseTable<TDPlayerAvatarTable, TDPlayerAvatar, int>.GetInstance().GetInt(rowOffset, 0);

	public int heroid => TDBaseTable<TDPlayerAvatarTable, TDPlayerAvatar, int>.GetInstance().GetInt(rowOffset, 1);

	public string prefab_path => TDBaseTable<TDPlayerAvatarTable, TDPlayerAvatar, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString prefab_pathVStr => TDBaseTable<TDPlayerAvatarTable, TDPlayerAvatar, int>.GetInstance().GetVString(rowOffset, 2);

	public string playable_path => TDBaseTable<TDPlayerAvatarTable, TDPlayerAvatar, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString playable_pathVStr => TDBaseTable<TDPlayerAvatarTable, TDPlayerAvatar, int>.GetInstance().GetVString(rowOffset, 3);

	public string animate_template_path => TDBaseTable<TDPlayerAvatarTable, TDPlayerAvatar, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString animate_template_pathVStr => TDBaseTable<TDPlayerAvatarTable, TDPlayerAvatar, int>.GetInstance().GetVString(rowOffset, 4);

	public static bool operator ==(TDPlayerAvatar left, TDPlayerAvatar right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPlayerAvatar left, TDPlayerAvatar right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPlayerAvatar? left, TDPlayerAvatar? right)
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

	public static bool operator !=(TDPlayerAvatar? left, TDPlayerAvatar? right)
	{
		return !(left == right);
	}
}
