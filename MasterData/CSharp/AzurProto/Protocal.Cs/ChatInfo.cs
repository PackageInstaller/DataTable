using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ChatInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__msg;

	private uint? __pbn__time;

	private uint? __pbn__type;

	private uint? __pbn__playerId;

	private uint? __pbn__order;

	private byte[] __pbn__extraInfo;

	private uint? __pbn__bubbleId;

	private uint? __pbn__language;

	[ProtoMember(1, Name = "msg")]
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

	[ProtoMember(4, Name = "player_id")]
	public uint playerId
	{
		get
		{
			return __pbn__playerId.GetValueOrDefault();
		}
		set
		{
			__pbn__playerId = value;
		}
	}

	[ProtoMember(5, Name = "order")]
	public uint order
	{
		get
		{
			return __pbn__order.GetValueOrDefault();
		}
		set
		{
			__pbn__order = value;
		}
	}

	[ProtoMember(6, Name = "basic_info")]
	public PlayerBasicInfo basicInfo { get; set; }

	[ProtoMember(7, Name = "extra_info")]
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

	[ProtoMember(8)]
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

	[ProtoMember(9, Name = "language")]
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

	public void SetPlayerId(uint playerId)
	{
		if (!ProtoPoolBase.CheckDefault(playerId))
		{
			this.playerId = playerId;
		}
	}

	public bool ShouldSerializePlayerId()
	{
		return __pbn__playerId.HasValue;
	}

	public void ResetPlayerId()
	{
		__pbn__playerId = null;
	}

	public void SetOrder(uint order)
	{
		if (!ProtoPoolBase.CheckDefault(order))
		{
			this.order = order;
		}
	}

	public bool ShouldSerializeOrder()
	{
		return __pbn__order.HasValue;
	}

	public void ResetOrder()
	{
		__pbn__order = null;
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
		ResetMsg();
		ResetTime();
		ResetType();
		ResetPlayerId();
		ResetOrder();
		if (basicInfo != null)
		{
			ProtoFactory.Recycle(basicInfo);
			basicInfo = null;
		}
		ResetExtraInfo();
		ResetBubbleId();
		ResetLanguage();
	}
}
