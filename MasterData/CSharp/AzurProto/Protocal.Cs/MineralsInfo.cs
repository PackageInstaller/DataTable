using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MineralsInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__regionId;

	[ProtoMember(1, Name = "region_id")]
	public uint regionId
	{
		get
		{
			return __pbn__regionId.GetValueOrDefault();
		}
		set
		{
			__pbn__regionId = value;
		}
	}

	[ProtoMember(2, Name = "mineral_id")]
	public uint[] mineralIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRegionId(uint regionId)
	{
		if (!ProtoPoolBase.CheckDefault(regionId))
		{
			this.regionId = regionId;
		}
	}

	public bool ShouldSerializeRegionId()
	{
		return __pbn__regionId.HasValue;
	}

	public void ResetRegionId()
	{
		__pbn__regionId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRegionId();
		mineralIds = null;
	}
}
