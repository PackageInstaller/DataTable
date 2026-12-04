using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class PhysicsMaterialEffect : BeanBase
{
	public readonly int Id;

	public readonly Dictionary<int, int> MaterialEffectIDMap;

	public readonly Dictionary<int, string> MaterialAudioIDMap;

	public const int __ID__ = -432739364;

	public PhysicsMaterialEffect(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		MaterialEffectIDMap = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			MaterialEffectIDMap.Add(key, value);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		MaterialAudioIDMap = new Dictionary<int, string>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key2 = _buf.ReadInt();
			string value2 = _buf.ReadString();
			MaterialAudioIDMap.Add(key2, value2);
		}
	}

	public static PhysicsMaterialEffect DeserializePhysicsMaterialEffect(ByteBuf _buf)
	{
		return new PhysicsMaterialEffect(_buf);
	}

	public override int GetTypeId()
	{
		return -432739364;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",materialEffectIDMap:" + StringUtil.CollectionToString(MaterialEffectIDMap) + ",materialAudioIDMap:" + StringUtil.CollectionToString(MaterialAudioIDMap) + ",}";
	}
}
