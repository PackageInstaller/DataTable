using System;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class Achievement : BeanBase
{
	public readonly int Id;

	public readonly int SystemId;

	public readonly int[][] Condition;

	public readonly int Name;

	public readonly int Reward;

	public const int __ID__ = -460288116;

	public Achievement(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		SystemId = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Condition = new int[num][];
		for (int i = 0; i < num; i++)
		{
			int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num2];
			for (int j = 0; j < num2; j++)
			{
				int num3 = _buf.ReadInt();
				array[j] = num3;
			}
			Condition[i] = array;
		}
		Name = _buf.ReadInt();
		Reward = _buf.ReadInt();
	}

	public static Achievement DeserializeAchievement(ByteBuf _buf)
	{
		return new Achievement(_buf);
	}

	public override int GetTypeId()
	{
		return -460288116;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",SystemId:" + SystemId + ",Condition:" + StringUtil.CollectionToString(Condition) + ",Name:" + Name + ",Reward:" + Reward + ",}";
	}
}
