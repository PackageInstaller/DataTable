using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSHomeDormCheckInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__buildGuid;

	private uint? __pbn__dormIndex;

	private ulong? __pbn__heroIn;

	private ulong? __pbn__heroOut;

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

	[ProtoMember(2, Name = "dorm_index")]
	public uint dormIndex
	{
		get
		{
			return __pbn__dormIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__dormIndex = value;
		}
	}

	[ProtoMember(3, Name = "hero_in")]
	public ulong heroIn
	{
		get
		{
			return __pbn__heroIn.GetValueOrDefault();
		}
		set
		{
			__pbn__heroIn = value;
		}
	}

	[ProtoMember(4, Name = "hero_out")]
	public ulong heroOut
	{
		get
		{
			return __pbn__heroOut.GetValueOrDefault();
		}
		set
		{
			__pbn__heroOut = value;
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

	public void SetDormIndex(uint dormIndex)
	{
		if (!ProtoPoolBase.CheckDefault(dormIndex))
		{
			this.dormIndex = dormIndex;
		}
	}

	public bool ShouldSerializeDormIndex()
	{
		return __pbn__dormIndex.HasValue;
	}

	public void ResetDormIndex()
	{
		__pbn__dormIndex = null;
	}

	public void SetHeroIn(ulong heroIn)
	{
		if (!ProtoPoolBase.CheckDefault(heroIn))
		{
			this.heroIn = heroIn;
		}
	}

	public bool ShouldSerializeHeroIn()
	{
		return __pbn__heroIn.HasValue;
	}

	public void ResetHeroIn()
	{
		__pbn__heroIn = null;
	}

	public void SetHeroOut(ulong heroOut)
	{
		if (!ProtoPoolBase.CheckDefault(heroOut))
		{
			this.heroOut = heroOut;
		}
	}

	public bool ShouldSerializeHeroOut()
	{
		return __pbn__heroOut.HasValue;
	}

	public void ResetHeroOut()
	{
		__pbn__heroOut = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBuildGuid();
		ResetDormIndex();
		ResetHeroIn();
		ResetHeroOut();
	}
}
