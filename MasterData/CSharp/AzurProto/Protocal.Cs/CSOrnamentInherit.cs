using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSOrnamentInherit : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__targetQualityGuid;

	private uint? __pbn__sourceQualityGuid;

	[ProtoMember(1, Name = "target_quality_guid")]
	public uint targetQualityGuid
	{
		get
		{
			return __pbn__targetQualityGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__targetQualityGuid = value;
		}
	}

	[ProtoMember(2, Name = "source_quality_guid")]
	public uint sourceQualityGuid
	{
		get
		{
			return __pbn__sourceQualityGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__sourceQualityGuid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTargetQualityGuid(uint targetQualityGuid)
	{
		if (!ProtoPoolBase.CheckDefault(targetQualityGuid))
		{
			this.targetQualityGuid = targetQualityGuid;
		}
	}

	public bool ShouldSerializeTargetQualityGuid()
	{
		return __pbn__targetQualityGuid.HasValue;
	}

	public void ResetTargetQualityGuid()
	{
		__pbn__targetQualityGuid = null;
	}

	public void SetSourceQualityGuid(uint sourceQualityGuid)
	{
		if (!ProtoPoolBase.CheckDefault(sourceQualityGuid))
		{
			this.sourceQualityGuid = sourceQualityGuid;
		}
	}

	public bool ShouldSerializeSourceQualityGuid()
	{
		return __pbn__sourceQualityGuid.HasValue;
	}

	public void ResetSourceQualityGuid()
	{
		__pbn__sourceQualityGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTargetQualityGuid();
		ResetSourceQualityGuid();
	}
}
