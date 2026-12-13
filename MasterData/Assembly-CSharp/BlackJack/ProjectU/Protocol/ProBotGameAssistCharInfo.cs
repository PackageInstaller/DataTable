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
	public ProBotGameAssistCharInfo(ProBotGameAssistCharInfo _1)
		: this()
	{
		UserId_ = _1.UserId_;
		CharInfo_ = ((_1.CharInfo_ != null) ? _1.CharInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameAssistCharInfo Clone()
	{
		return new ProBotGameAssistCharInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBotGameAssistCharInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameAssistCharInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (!object.Equals(CharInfo, _1.CharInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(UserId);
		}
		if (CharInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(CharInfo);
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
	public void MergeFrom(ProBotGameAssistCharInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.UserId.Length != 0)
		{
			UserId = _1.UserId;
		}
		if (_1.CharInfo_ != null)
		{
			if (CharInfo_ == null)
			{
				CharInfo_ = new ProCharInstanceInfo();
			}
			CharInfo.MergeFrom(_1.CharInfo);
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
				UserId = _1.ReadString();
				break;
			case 18u:
				if (CharInfo_ == null)
				{
					CharInfo_ = new ProCharInstanceInfo();
				}
				_1.ReadMessage(CharInfo_);
				break;
			}
		}
	}
}
