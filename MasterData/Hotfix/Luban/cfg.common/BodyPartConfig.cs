using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class BodyPartConfig : BeanBase
{
	public readonly int Id;

	public readonly List<float> FireColliderMulti;

	public readonly Dictionary<int, int> FireColliderDamageType;

	public readonly int HitEffectConfigIndex;

	public const int __ID__ = -581498150;

	public BodyPartConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		FireColliderMulti = new List<float>(num);
		for (int i = 0; i < num; i++)
		{
			float item = _buf.ReadFloat();
			FireColliderMulti.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		FireColliderDamageType = new Dictionary<int, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			FireColliderDamageType.Add(key, value);
		}
		HitEffectConfigIndex = _buf.ReadInt();
	}

	public static BodyPartConfig DeserializeBodyPartConfig(ByteBuf _buf)
	{
		return new BodyPartConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -581498150;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",fireColliderMulti:" + StringUtil.CollectionToString(FireColliderMulti) + ",fireColliderDamageType:" + StringUtil.CollectionToString(FireColliderDamageType) + ",hitEffectConfigIndex:" + HitEffectConfigIndex + ",}";
	}
}
