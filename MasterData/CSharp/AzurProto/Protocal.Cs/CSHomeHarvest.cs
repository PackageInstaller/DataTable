using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSHomeHarvest : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__buildGuid;

	private bool? __pbn__isPet;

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

	[ProtoMember(2, Name = "is_pet")]
	public bool isPet
	{
		get
		{
			return __pbn__isPet == true;
		}
		set
		{
			__pbn__isPet = value;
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

	public void SetIsPet(bool isPet)
	{
		if (!ProtoPoolBase.CheckDefault(isPet))
		{
			this.isPet = isPet;
		}
	}

	public bool ShouldSerializeIsPet()
	{
		return __pbn__isPet.HasValue;
	}

	public void ResetIsPet()
	{
		__pbn__isPet = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBuildGuid();
		ResetIsPet();
	}
}
