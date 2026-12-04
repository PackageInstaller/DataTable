using System;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class GameRating : BeanBase
{
	public readonly int Id;

	public readonly bool Enable;

	public readonly int[][] IntGroup;

	public readonly int ModePvpMatch;

	public readonly int ModeControlPoint;

	public readonly int ModeTeamCompetition;

	public readonly int ModePayload;

	public const int __ID__ = -2122011598;

	public GameRating(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Enable = _buf.ReadBool();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		IntGroup = new int[num][];
		for (int i = 0; i < num; i++)
		{
			int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num2];
			for (int j = 0; j < num2; j++)
			{
				int num3 = _buf.ReadInt();
				array[j] = num3;
			}
			IntGroup[i] = array;
		}
		ModePvpMatch = _buf.ReadInt();
		ModeControlPoint = _buf.ReadInt();
		ModeTeamCompetition = _buf.ReadInt();
		ModePayload = _buf.ReadInt();
	}

	public static GameRating DeserializeGameRating(ByteBuf _buf)
	{
		return new GameRating(_buf);
	}

	public override int GetTypeId()
	{
		return -2122011598;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",enable:" + Enable + ",intGroup:" + StringUtil.CollectionToString(IntGroup) + ",modePvpMatch:" + ModePvpMatch + ",modeControlPoint:" + ModeControlPoint + ",modeTeamCompetition:" + ModeTeamCompetition + ",modePayload:" + ModePayload + ",}";
	}
}
