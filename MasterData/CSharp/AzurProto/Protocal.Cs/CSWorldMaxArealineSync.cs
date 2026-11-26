using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSWorldMaxArealineSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__areaId;

	private uint? __pbn__maxArealine;

	[ProtoMember(1, Name = "area_id")]
	public uint areaId
	{
		get
		{
			return __pbn__areaId.GetValueOrDefault();
		}
		set
		{
			__pbn__areaId = value;
		}
	}

	[ProtoMember(2, Name = "max_arealine")]
	public uint maxArealine
	{
		get
		{
			return __pbn__maxArealine.GetValueOrDefault();
		}
		set
		{
			__pbn__maxArealine = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAreaId(uint areaId)
	{
		if (!ProtoPoolBase.CheckDefault(areaId))
		{
			this.areaId = areaId;
		}
	}

	public bool ShouldSerializeAreaId()
	{
		return __pbn__areaId.HasValue;
	}

	public void ResetAreaId()
	{
		__pbn__areaId = null;
	}

	public void SetMaxArealine(uint maxArealine)
	{
		if (!ProtoPoolBase.CheckDefault(maxArealine))
		{
			this.maxArealine = maxArealine;
		}
	}

	public bool ShouldSerializeMaxArealine()
	{
		return __pbn__maxArealine.HasValue;
	}

	public void ResetMaxArealine()
	{
		__pbn__maxArealine = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAreaId();
		ResetMaxArealine();
	}
}
