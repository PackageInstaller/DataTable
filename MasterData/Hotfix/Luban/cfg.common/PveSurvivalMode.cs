using System;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class PveSurvivalMode : BeanBase
{
	public readonly int Id;

	public readonly int MatchPool;

	public readonly int[][] MapGroup;

	public readonly int RankListId;

	public const int __ID__ = -1192967011;

	public PveSurvivalMode(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		MatchPool = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		MapGroup = new int[num][];
		for (int i = 0; i < num; i++)
		{
			int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num2];
			for (int j = 0; j < num2; j++)
			{
				int num3 = _buf.ReadInt();
				array[j] = num3;
			}
			MapGroup[i] = array;
		}
		RankListId = _buf.ReadInt();
	}

	public static PveSurvivalMode DeserializePveSurvivalMode(ByteBuf _buf)
	{
		return new PveSurvivalMode(_buf);
	}

	public override int GetTypeId()
	{
		return -1192967011;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",MatchPool:" + MatchPool + ",MapGroup:" + StringUtil.CollectionToString(MapGroup) + ",RankListId:" + RankListId + ",}";
	}
}
