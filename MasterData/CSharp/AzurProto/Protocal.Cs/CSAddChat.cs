using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSAddChat : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__msg;

	private uint? __pbn__type;

	private uint? __pbn__time;

	private byte[] __pbn__extraInfo;

	private uint? __pbn__bubbleId;

	private uint? __pbn__language;

	[ProtoMember(1, Name = "target")]
	public ChatTarget target { get; set; }

	[ProtoMember(2, Name = "msg")]
	public byte[] msg
	{
		get
		{
			return __pbn__msg;
		}
		set
		{
			__pbn__msg = value;
		}
	}

	[ProtoMember(3, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(4, Name = "time")]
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

	[ProtoMember(5, Name = "extra_info")]
	public byte[] extraInfo
	{
		get
		{
			return __pbn__extraInfo;
		}
		set
		{
			__pbn__extraInfo = value;
		}
	}

	[ProtoMember(6)]
	public uint bubbleId
	{
		get
		{
			return __pbn__bubbleId.GetValueOrDefault();
		}
		set
		{
			__pbn__bubbleId = value;
		}
	}

	[ProtoMember(7, Name = "language")]
	public uint language
	{
		get
		{
			return __pbn__language.GetValueOrDefault();
		}
		set
		{
			__pbn__language = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMsg(byte[] msg)
	{
		if (!ProtoPoolBase.CheckDefault(msg))
		{
			this.msg = msg;
		}
	}

	public bool ShouldSerializeMsg()
	{
		return __pbn__msg != null;
	}

	public void ResetMsg()
	{
		__pbn__msg = null;
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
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

	public void SetExtraInfo(byte[] extraInfo)
	{
		if (!ProtoPoolBase.CheckDefault(extraInfo))
		{
			this.extraInfo = extraInfo;
		}
	}

	public bool ShouldSerializeExtraInfo()
	{
		return __pbn__extraInfo != null;
	}

	public void ResetExtraInfo()
	{
		__pbn__extraInfo = null;
	}

	public void SetBubbleId(uint bubbleId)
	{
		if (!ProtoPoolBase.CheckDefault(bubbleId))
		{
			this.bubbleId = bubbleId;
		}
	}

	public bool ShouldSerializeBubbleId()
	{
		return __pbn__bubbleId.HasValue;
	}

	public void ResetBubbleId()
	{
		__pbn__bubbleId = null;
	}

	public void SetLanguage(uint language)
	{
		if (!ProtoPoolBase.CheckDefault(language))
		{
			this.language = language;
		}
	}

	public bool ShouldSerializeLanguage()
	{
		return __pbn__language.HasValue;
	}

	public void ResetLanguage()
	{
		__pbn__language = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (target != null)
		{
			ProtoFactory.Recycle(target);
			target = null;
		}
		ResetMsg();
		ResetType();
		ResetTime();
		ResetExtraInfo();
		ResetBubbleId();
		ResetLanguage();
	}
}
