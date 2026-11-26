using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSHomeDormEnter : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__buildGuid;

	private ulong? __pbn__heroId;

	private bool? __pbn__isChange;

	[ProtoMember(1, Name = "build_guid")]
	public uint buildGuid
	{
		get
		{
			return __pbn__buildGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__buildGuid = value;
		}
	}

	[ProtoMember(2, Name = "hero_id")]
	public ulong heroId
	{
		get
		{
			return __pbn__heroId.GetValueOrDefault();
		}
		set
		{
			__pbn__heroId = value;
		}
	}

	[ProtoMember(3, Name = "is_change")]
	public bool isChange
	{
		get
		{
			return __pbn__isChange == true;
		}
		set
		{
			__pbn__isChange = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBuildGuid(uint buildGuid)
	{
		if (!ProtoPoolBase.CheckDefault(buildGuid))
		{
			this.buildGuid = buildGuid;
		}
	}

	public bool ShouldSerializeBuildGuid()
	{
		return __pbn__buildGuid.HasValue;
	}

	public void ResetBuildGuid()
	{
		__pbn__buildGuid = null;
	}

	public void SetHeroId(ulong heroId)
	{
		if (!ProtoPoolBase.CheckDefault(heroId))
		{
			this.heroId = heroId;
		}
	}

	public bool ShouldSerializeHeroId()
	{
		return __pbn__heroId.HasValue;
	}

	public void ResetHeroId()
	{
		__pbn__heroId = null;
	}

	public void SetIsChange(bool isChange)
	{
		if (!ProtoPoolBase.CheckDefault(isChange))
		{
			this.isChange = isChange;
		}
	}

	public bool ShouldSerializeIsChange()
	{
		return __pbn__isChange.HasValue;
	}

	public void ResetIsChange()
	{
		__pbn__isChange = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBuildGuid();
		ResetHeroId();
		ResetIsChange();
	}
}
