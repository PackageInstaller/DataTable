using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class AugmentedRealityViewDescribeLevelMission : BeanBase
{
	public readonly long LevelGroupId;

	public readonly int? Title;

	public readonly List<int> Difficulty;

	public readonly List<int> SpecialDrop;

	public readonly int? Describe;

	public const int __ID__ = 1361972283;

	public AugmentedRealityViewDescribeLevelMission(ByteBuf _buf)
	{
		LevelGroupId = _buf.ReadLong();
		if (_buf.ReadBool())
		{
			Title = _buf.ReadInt();
		}
		else
		{
			Title = null;
		}
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Difficulty = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			Difficulty.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		SpecialDrop = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			SpecialDrop.Add(item2);
		}
		if (_buf.ReadBool())
		{
			Describe = _buf.ReadInt();
		}
		else
		{
			Describe = null;
		}
	}

	public static AugmentedRealityViewDescribeLevelMission DeserializeAugmentedRealityViewDescribeLevelMission(ByteBuf _buf)
	{
		return new AugmentedRealityViewDescribeLevelMission(_buf);
	}

	public override int GetTypeId()
	{
		return 1361972283;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ levelGroupId:" + LevelGroupId + ",title:" + Title + ",difficulty:" + StringUtil.CollectionToString(Difficulty) + ",specialDrop:" + StringUtil.CollectionToString(SpecialDrop) + ",describe:" + Describe + ",}";
	}
}
