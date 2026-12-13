using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGamePlayerRedisInfo : IMessage<ProBotGamePlayerRedisInfo>, IMessage, IEquatable<ProBotGamePlayerRedisInfo>, IDeepCloneable<ProBotGamePlayerRedisInfo>
{
	private static readonly MessageParser<ProBotGamePlayerRedisInfo> _parser = new MessageParser<ProBotGamePlayerRedisInfo>(() => new ProBotGamePlayerRedisInfo());

	private UnknownFieldSet _unknownFields;

	public const int DisplayInfoFieldNumber = 1;

	private ProBotGameDisplayInfo DisplayInfo_;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	public const int BottedInfoFieldNumber = 3;

	private ProBotGameBottedInfo BottedInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGamePlayerRedisInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(43);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProBotGameDisplayInfo DisplayInfo
	{
		get
		{
			return DisplayInfo_;
		}
		set
		{
			DisplayInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameBottedInfo BottedInfo
	{
		get
		{
			return BottedInfo_;
		}
		set
		{
			BottedInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGamePlayerRedisInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGamePlayerRedisInfo(ProBotGamePlayerRedisInfo _1)
		: this()
	{
		DisplayInfo_ = ((_1.DisplayInfo_ != null) ? _1.DisplayInfo_.Clone() : null);
		UserId_ = _1.UserId_;
		BottedInfo_ = ((_1.BottedInfo_ != null) ? _1.BottedInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGamePlayerRedisInfo Clone()
	{
		return new ProBotGamePlayerRedisInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBotGamePlayerRedisInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGamePlayerRedisInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(DisplayInfo, _1.DisplayInfo))
		{
			return false;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (!object.Equals(BottedInfo, _1.BottedInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DisplayInfo_ != null)
		{
			num ^= DisplayInfo.GetHashCode();
		}
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (BottedInfo_ != null)
		{
			num ^= BottedInfo.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream _1)
	{
		if (DisplayInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(DisplayInfo);
		}
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(UserId);
		}
		if (BottedInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(BottedInfo);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DisplayInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DisplayInfo);
		}
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (BottedInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BottedInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGamePlayerRedisInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.DisplayInfo_ != null)
		{
			if (DisplayInfo_ == null)
			{
				DisplayInfo_ = new ProBotGameDisplayInfo();
			}
			DisplayInfo.MergeFrom(_1.DisplayInfo);
		}
		if (_1.UserId.Length != 0)
		{
			UserId = _1.UserId;
		}
		if (_1.BottedInfo_ != null)
		{
			if (BottedInfo_ == null)
			{
				BottedInfo_ = new ProBotGameBottedInfo();
			}
			BottedInfo.MergeFrom(_1.BottedInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 10u:
				if (DisplayInfo_ == null)
				{
					DisplayInfo_ = new ProBotGameDisplayInfo();
				}
				_1.ReadMessage(DisplayInfo_);
				break;
			case 18u:
				UserId = _1.ReadString();
				break;
			case 26u:
				if (BottedInfo_ == null)
				{
					BottedInfo_ = new ProBotGameBottedInfo();
				}
				_1.ReadMessage(BottedInfo_);
				break;
			}
		}
	}
}
