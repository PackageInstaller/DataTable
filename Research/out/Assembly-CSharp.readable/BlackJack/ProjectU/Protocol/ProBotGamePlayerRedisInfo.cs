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
	public ProBotGamePlayerRedisInfo(ProBotGamePlayerRedisInfo p1)
		: this()
	{
		DisplayInfo_ = ((p1.DisplayInfo_ != null) ? p1.DisplayInfo_.Clone() : null);
		UserId_ = p1.UserId_;
		BottedInfo_ = ((p1.BottedInfo_ != null) ? p1.BottedInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGamePlayerRedisInfo Clone()
	{
		return new ProBotGamePlayerRedisInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBotGamePlayerRedisInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGamePlayerRedisInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(DisplayInfo, p1.DisplayInfo))
		{
			return false;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (!object.Equals(BottedInfo, p1.BottedInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (DisplayInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(DisplayInfo);
		}
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(UserId);
		}
		if (BottedInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(BottedInfo);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProBotGamePlayerRedisInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.DisplayInfo_ != null)
		{
			if (DisplayInfo_ == null)
			{
				DisplayInfo_ = new ProBotGameDisplayInfo();
			}
			DisplayInfo.MergeFrom(p1.DisplayInfo);
		}
		if (p1.UserId.Length != 0)
		{
			UserId = p1.UserId;
		}
		if (p1.BottedInfo_ != null)
		{
			if (BottedInfo_ == null)
			{
				BottedInfo_ = new ProBotGameBottedInfo();
			}
			BottedInfo.MergeFrom(p1.BottedInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 10u:
				if (DisplayInfo_ == null)
				{
					DisplayInfo_ = new ProBotGameDisplayInfo();
				}
				p1.ReadMessage(DisplayInfo_);
				break;
			case 18u:
				UserId = p1.ReadString();
				break;
			case 26u:
				if (BottedInfo_ == null)
				{
					BottedInfo_ = new ProBotGameBottedInfo();
				}
				p1.ReadMessage(BottedInfo_);
				break;
			}
		}
	}
}
