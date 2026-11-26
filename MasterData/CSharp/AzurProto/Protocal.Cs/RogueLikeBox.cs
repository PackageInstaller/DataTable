using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueLikeBox : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__boxId;

	private uint? __pbn__boxLv;

	private uint? __pbn__eventId;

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

	[ProtoMember(2, Name = "box_lv")]
	public uint boxLv
	{
		get
		{
			return __pbn__boxLv.GetValueOrDefault();
		}
		set
		{
			__pbn__boxLv = value;
		}
	}

	[ProtoMember(3, Name = "event_id")]
	public uint eventId
	{
		get
		{
			return __pbn__eventId.GetValueOrDefault();
		}
		set
		{
			__pbn__eventId = value;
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

	public void SetBoxLv(uint boxLv)
	{
		if (!ProtoPoolBase.CheckDefault(boxLv))
		{
			this.boxLv = boxLv;
		}
	}

	public bool ShouldSerializeBoxLv()
	{
		return __pbn__boxLv.HasValue;
	}

	public void ResetBoxLv()
	{
		__pbn__boxLv = null;
	}

	public void SetEventId(uint eventId)
	{
		if (!ProtoPoolBase.CheckDefault(eventId))
		{
			this.eventId = eventId;
		}
	}

	public bool ShouldSerializeEventId()
	{
		return __pbn__eventId.HasValue;
	}

	public void ResetEventId()
	{
		__pbn__eventId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBoxId();
		ResetBoxLv();
		ResetEventId();
	}
}
