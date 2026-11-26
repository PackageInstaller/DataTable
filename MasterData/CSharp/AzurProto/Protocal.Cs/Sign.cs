using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class Sign : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__count;

	private uint? __pbn__time;

	private bool? __pbn__show;

	[ProtoMember(1, Name = "count")]
	public uint count
	{
		get
		{
			return __pbn__count.GetValueOrDefault();
		}
		set
		{
			__pbn__count = value;
		}
	}

	[ProtoMember(2, Name = "time")]
	public uint time
	{
		get
		{
			return __pbn__time.GetValueOrDefault();
		}
		set
		{
			__pbn__time = value;
		}
	}

	[ProtoMember(3, Name = "show")]
	public bool show
	{
		get
		{
			return __pbn__show == true;
		}
		set
		{
			__pbn__show = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCount(uint count)
	{
		if (!ProtoPoolBase.CheckDefault(count))
		{
			this.count = count;
		}
	}

	public bool ShouldSerializeCount()
	{
		return __pbn__count.HasValue;
	}

	public void ResetCount()
	{
		__pbn__count = null;
	}

	public void SetTime(uint time)
	{
		if (!ProtoPoolBase.CheckDefault(time))
		{
			this.time = time;
		}
	}

	public bool ShouldSerializeTime()
	{
		return __pbn__time.HasValue;
	}

	public void ResetTime()
	{
		__pbn__time = null;
	}

	public void SetShow(bool show)
	{
		if (!ProtoPoolBase.CheckDefault(show))
		{
			this.show = show;
		}
	}

	public bool ShouldSerializeShow()
	{
		return __pbn__show.HasValue;
	}

	public void ResetShow()
	{
		__pbn__show = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCount();
		ResetTime();
		ResetShow();
	}
}
