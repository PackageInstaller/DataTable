using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ServerFramework.Protocol;

[Serializable]
public sealed class LoginByAuthTokenAck : IMessage<LoginByAuthTokenAck>, IMessage, IEquatable<LoginByAuthTokenAck>, IDeepCloneable<LoginByAuthTokenAck>
{
	private static readonly MessageParser<LoginByAuthTokenAck> _parser = new MessageParser<LoginByAuthTokenAck>(() => new LoginByAuthTokenAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int NeedRedirectFieldNumber = 2;

	private bool NeedRedirect_;

	public const int SessionTokenFieldNumber = 3;

	private string SessionToken_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<LoginByAuthTokenAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LoginByAuthTokenAckReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool NeedRedirect
	{
		get
		{
			return NeedRedirect_;
		}
		set
		{
			NeedRedirect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SessionToken
	{
		get
		{
			return SessionToken_;
		}
		set
		{
			SessionToken_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public LoginByAuthTokenAck()
	{
	}

	[DebuggerNonUserCode]
	public LoginByAuthTokenAck(LoginByAuthTokenAck _1)
		: this()
	{
		Result_ = _1.Result_;
		NeedRedirect_ = _1.NeedRedirect_;
		SessionToken_ = _1.SessionToken_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LoginByAuthTokenAck Clone()
	{
		return new LoginByAuthTokenAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as LoginByAuthTokenAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(LoginByAuthTokenAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (NeedRedirect != _1.NeedRedirect)
		{
			return false;
		}
		if (SessionToken != _1.SessionToken)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (NeedRedirect)
		{
			num ^= NeedRedirect.GetHashCode();
		}
		if (SessionToken.Length != 0)
		{
			num ^= SessionToken.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (NeedRedirect)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(NeedRedirect);
		}
		if (SessionToken.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(SessionToken);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (NeedRedirect)
		{
			num += 2;
		}
		if (SessionToken.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SessionToken);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LoginByAuthTokenAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.NeedRedirect)
			{
				NeedRedirect = _1.NeedRedirect;
			}
			if (_1.SessionToken.Length != 0)
			{
				SessionToken = _1.SessionToken;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				NeedRedirect = _1.ReadBool();
				break;
			case 26u:
				SessionToken = _1.ReadString();
				break;
			}
		}
	}
}
