using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.GamePlay;

public sealed class TBVFXBean : BeanBase
{
	public readonly int Id;

	public readonly string AssetName;

	public readonly List<int> MaxCount;

	public readonly List<EDespawnType> DespawnType;

	public readonly float VfxLifetime;

	public readonly int PreloadCount;

	public readonly bool Important;

	public readonly int Coexist;

	public readonly int HideWhenRecieverNotInSight;

	public const int __ID__ = -1477169214;

	public TBVFXBean(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		AssetName = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		MaxCount = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			MaxCount.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		DespawnType = new List<EDespawnType>(num2);
		for (int j = 0; j < num2; j++)
		{
			EDespawnType item2 = (EDespawnType)_buf.ReadInt();
			DespawnType.Add(item2);
		}
		VfxLifetime = _buf.ReadFloat();
		PreloadCount = _buf.ReadInt();
		Important = _buf.ReadBool();
		Coexist = _buf.ReadInt();
		HideWhenRecieverNotInSight = _buf.ReadInt();
	}

	public static TBVFXBean DeserializeTBVFXBean(ByteBuf _buf)
	{
		return new TBVFXBean(_buf);
	}

	public override int GetTypeId()
	{
		return -1477169214;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",assetName:" + AssetName + ",maxCount:" + StringUtil.CollectionToString(MaxCount) + ",despawnType:" + StringUtil.CollectionToString(DespawnType) + ",vfxLifetime:" + VfxLifetime + ",preloadCount:" + PreloadCount + ",important:" + Important + ",coexist:" + Coexist + ",HideWhenRecieverNotInSight:" + HideWhenRecieverNotInSight + ",}";
	}
}
