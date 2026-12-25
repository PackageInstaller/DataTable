using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGameAssistCharInfo : IMessage<ProBotGameAssistCharInfo>, IMessage, IEquatable<ProBotGameAssistCharInfo>, IDeepCloneable<ProBotGameAssistCharInfo>
{
	private static readonly MessageParser<ProBotGameAssistCharInfo> _parser = new MessageParser<ProBotGameAssistCharInfo>(() => new ProBotGameAssistCharInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int CharInfoFieldNumber = 2;

	private ProCharInstanceInfo CharInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGameAssistCharInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameAssistanceReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public ProCharInstanceInfo CharInfo
	{
		get
		{
			return CharInfo_;
		}
		set
		{
			CharInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameAssistCharInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGameAssistCharInfo(ProBotGameAssistCharInfo p1)
		: this()
	{
		UserId_ = p1.UserId_;
		CharInfo_ = ((p1.CharInfo_ != null) ? p1.CharInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameAssistCharInfo Clone()
	{
		return new ProBotGameAssistCharInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBotGameAssistCharInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameAssistCharInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (!object.Equals(CharInfo, p1.CharInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (CharInfo_ != null)
		{
			num ^= CharInfo.GetHashCode();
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
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(UserId);
		}
		if (CharInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(CharInfo);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (CharInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CharInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGameAssistCharInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.UserId.Length != 0)
		{
			UserId = p1.UserId;
		}
		if (p1.CharInfo_ != null)
		{
			if (CharInfo_ == null)
			{
				CharInfo_ = new ProCharInstanceInfo();
			}
			CharInfo.MergeFrom(p1.CharInfo);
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
				UserId = p1.ReadString();
				break;
			case 18u:
				if (CharInfo_ == null)
				{
					CharInfo_ = new ProCharInstanceInfo();
				}
				p1.ReadMessage(CharInfo_);
				break;
			}
		}
	}
}
