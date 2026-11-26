using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SimpleHeroShowInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__id;

	private uint? __pbn__config;

	private uint? __pbn__lv;

	private uint? __pbn__pos;

	private uint? __pbn__star;

	private uint? __pbn__skin;

	[ProtoMember(1, Name = "id")]
	public ulong id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "config")]
	public uint config
	{
		get
		{
			return __pbn__config.GetValueOrDefault();
		}
		set
		{
			__pbn__config = value;
		}
	}

	[ProtoMember(3, Name = "lv")]
	public uint lv
	{
		get
		{
			return __pbn__lv.GetValueOrDefault();
		}
		set
		{
			__pbn__lv = value;
		}
	}

	[ProtoMember(4, Name = "pos")]
	public uint pos
	{
		get
		{
			return __pbn__pos.GetValueOrDefault();
		}
		set
		{
			__pbn__pos = value;
		}
	}

	[ProtoMember(5, Name = "star")]
	public uint star
	{
		get
		{
			return __pbn__star.GetValueOrDefault();
		}
		set
		{
			__pbn__star = value;
		}
	}

	[ProtoMember(6, Name = "skin")]
	public uint skin
	{
		get
		{
			return __pbn__skin.GetValueOrDefault();
		}
		set
		{
			__pbn__skin = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(ulong id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetConfig(uint config)
	{
		if (!ProtoPoolBase.CheckDefault(config))
		{
			this.config = config;
		}
	}

	public bool ShouldSerializeConfig()
	{
		return __pbn__config.HasValue;
	}

	public void ResetConfig()
	{
		__pbn__config = null;
	}

	public void SetLv(uint lv)
	{
		if (!ProtoPoolBase.CheckDefault(lv))
		{
			this.lv = lv;
		}
	}

	public bool ShouldSerializeLv()
	{
		return __pbn__lv.HasValue;
	}

	public void ResetLv()
	{
		__pbn__lv = null;
	}

	public void SetPos(uint pos)
	{
		if (!ProtoPoolBase.CheckDefault(pos))
		{
			this.pos = pos;
		}
	}

	public bool ShouldSerializePos()
	{
		return __pbn__pos.HasValue;
	}

	public void ResetPos()
	{
		__pbn__pos = null;
	}

	public void SetStar(uint star)
	{
		if (!ProtoPoolBase.CheckDefault(star))
		{
			this.star = star;
		}
	}

	public bool ShouldSerializeStar()
	{
		return __pbn__star.HasValue;
	}

	public void ResetStar()
	{
		__pbn__star = null;
	}

	public void SetSkin(uint skin)
	{
		if (!ProtoPoolBase.CheckDefault(skin))
		{
			this.skin = skin;
		}
	}

	public bool ShouldSerializeSkin()
	{
		return __pbn__skin.HasValue;
	}

	public void ResetSkin()
	{
		__pbn__skin = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetConfig();
		ResetLv();
		ResetPos();
		ResetStar();
		ResetSkin();
	}
}
