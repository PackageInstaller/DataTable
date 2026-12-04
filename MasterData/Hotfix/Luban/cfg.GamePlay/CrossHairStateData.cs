using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.GamePlay;

public sealed class CrossHairStateData : BeanBase
{
	public readonly string CrossHairStateName;

	public readonly List<string> CrossHairStateAnimList;

	public const int __ID__ = 1225008737;

	public CrossHairStateData(ByteBuf _buf)
	{
		CrossHairStateName = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		CrossHairStateAnimList = new List<string>(num);
		for (int i = 0; i < num; i++)
		{
			string item = _buf.ReadString();
			CrossHairStateAnimList.Add(item);
		}
	}

	public static CrossHairStateData DeserializeCrossHairStateData(ByteBuf _buf)
	{
		return new CrossHairStateData(_buf);
	}

	public override int GetTypeId()
	{
		return 1225008737;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ CrossHairStateName:" + CrossHairStateName + ",CrossHairStateAnimList:" + StringUtil.CollectionToString(CrossHairStateAnimList) + ",}";
	}
}
