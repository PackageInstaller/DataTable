using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSStaminaBoxGet : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__boxId;

	private uint? __pbn__times;

	[ProtoMember(1, Name = "box_id")]
	public uint boxId
	{
		get
		{
			return __pbn__boxId.GetValueOrDefault();
		}
		set
		{
			__pbn__boxId = value;
		}
	}

	[ProtoMember(2, Name = "times")]
	public uint times
	{
		get
		{
			return __pbn__times.GetValueOrDefault();
		}
		set
		{
			__pbn__times = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBoxId(uint boxId)
	{
		if (!ProtoPoolBase.CheckDefault(boxId))
		{
			this.boxId = boxId;
		}
	}

	public bool ShouldSerializeBoxId()
	{
		return __pbn__boxId.HasValue;
	}

	public void ResetBoxId()
	{
		__pbn__boxId = null;
	}

	public void SetTimes(uint times)
	{
		if (!ProtoPoolBase.CheckDefault(times))
		{
			this.times = times;
		}
	}

	public bool ShouldSerializeTimes()
	{
		return __pbn__times.HasValue;
	}

	public void ResetTimes()
	{
		__pbn__times = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBoxId();
		ResetTimes();
	}
}
