using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HeroAttrInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__heroGuid;

	private uint? __pbn__heroConfId;

	private uint? __pbn__type;

	[ProtoMember(1, Name = "hero_guid")]
	public ulong heroGuid
	{
		get
		{
			return __pbn__heroGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__heroGuid = value;
		}
	}

	[ProtoMember(2, Name = "hero_conf_id")]
	public uint heroConfId
	{
		get
		{
			return __pbn__heroConfId.GetValueOrDefault();
		}
		set
		{
			__pbn__heroConfId = value;
		}
	}

	[ProtoMember(3, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(4, Name = "modules")]
	public List<HeroAttrModuleInfo> modules { get; } = new List<HeroAttrModuleInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHeroGuid(ulong heroGuid)
	{
		if (!ProtoPoolBase.CheckDefault(heroGuid))
		{
			this.heroGuid = heroGuid;
		}
	}

	public bool ShouldSerializeHeroGuid()
	{
		return __pbn__heroGuid.HasValue;
	}

	public void ResetHeroGuid()
	{
		__pbn__heroGuid = null;
	}

	public void SetHeroConfId(uint heroConfId)
	{
		if (!ProtoPoolBase.CheckDefault(heroConfId))
		{
			this.heroConfId = heroConfId;
		}
	}

	public bool ShouldSerializeHeroConfId()
	{
		return __pbn__heroConfId.HasValue;
	}

	public void ResetHeroConfId()
	{
		__pbn__heroConfId = null;
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHeroGuid();
		ResetHeroConfId();
		ResetType();
		foreach (HeroAttrModuleInfo module in modules)
		{
			if (module != null)
			{
				ProtoFactory.Recycle(module);
			}
		}
		modules.Clear();
	}
}
