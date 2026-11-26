using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSAnnivTestInject : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__repeat;

	private bool? __pbn__autoFill;

	private bool? __pbn__flush;

	[ProtoMember(1, Name = "events")]
	public List<AnnivTestInjectEvent> events { get; } = new List<AnnivTestInjectEvent>();

	[ProtoMember(2, Name = "repeat")]
	public uint repeat
	{
		get
		{
			return __pbn__repeat.GetValueOrDefault();
		}
		set
		{
			__pbn__repeat = value;
		}
	}

	[ProtoMember(3, Name = "auto_fill")]
	public bool autoFill
	{
		get
		{
			return __pbn__autoFill == true;
		}
		set
		{
			__pbn__autoFill = value;
		}
	}

	[ProtoMember(4, Name = "flush")]
	public bool flush
	{
		get
		{
			return __pbn__flush == true;
		}
		set
		{
			__pbn__flush = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRepeat(uint repeat)
	{
		if (!ProtoPoolBase.CheckDefault(repeat))
		{
			this.repeat = repeat;
		}
	}

	public bool ShouldSerializeRepeat()
	{
		return __pbn__repeat.HasValue;
	}

	public void ResetRepeat()
	{
		__pbn__repeat = null;
	}

	public void SetAutoFill(bool autoFill)
	{
		if (!ProtoPoolBase.CheckDefault(autoFill))
		{
			this.autoFill = autoFill;
		}
	}

	public bool ShouldSerializeAutoFill()
	{
		return __pbn__autoFill.HasValue;
	}

	public void ResetAutoFill()
	{
		__pbn__autoFill = null;
	}

	public void SetFlush(bool flush)
	{
		if (!ProtoPoolBase.CheckDefault(flush))
		{
			this.flush = flush;
		}
	}

	public bool ShouldSerializeFlush()
	{
		return __pbn__flush.HasValue;
	}

	public void ResetFlush()
	{
		__pbn__flush = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (AnnivTestInjectEvent @event in events)
		{
			if (@event != null)
			{
				ProtoFactory.Recycle(@event);
			}
		}
		events.Clear();
		ResetRepeat();
		ResetAutoFill();
		ResetFlush();
	}
}
