using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.client;

public sealed class TipsConfig : BeanBase
{
	public readonly int Id;

	public readonly int Type;

	public readonly string Prefab;

	public readonly int Queue;

	public readonly int? Content;

	public readonly int Icon;

	public readonly int Duration;

	public readonly List<int> ParamType;

	public readonly int Priority;

	public readonly int ConflictType;

	public readonly string Fadeinsfx;

	public readonly string Fadeoutsfx;

	public readonly int[] AudioId;

	public readonly int CD;

	public const int __ID__ = -1285766467;

	public TipsConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Type = _buf.ReadInt();
		Prefab = _buf.ReadString();
		Queue = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			Content = _buf.ReadInt();
		}
		else
		{
			Content = null;
		}
		Icon = _buf.ReadInt();
		Duration = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		ParamType = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			ParamType.Add(item);
		}
		Priority = _buf.ReadInt();
		ConflictType = _buf.ReadInt();
		Fadeinsfx = _buf.ReadString();
		Fadeoutsfx = _buf.ReadString();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		AudioId = new int[num2];
		for (int j = 0; j < num2; j++)
		{
			int num3 = _buf.ReadInt();
			AudioId[j] = num3;
		}
		CD = _buf.ReadInt();
	}

	public static TipsConfig DeserializeTipsConfig(ByteBuf _buf)
	{
		return new TipsConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -1285766467;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",type:" + Type + ",prefab:" + Prefab + ",queue:" + Queue + ",content:" + Content + ",icon:" + Icon + ",duration:" + Duration + ",paramType:" + StringUtil.CollectionToString(ParamType) + ",Priority:" + Priority + ",ConflictType:" + ConflictType + ",fadeinsfx:" + Fadeinsfx + ",fadeoutsfx:" + Fadeoutsfx + ",audioId:" + StringUtil.CollectionToString(AudioId) + ",CD:" + CD + ",}";
	}
}
