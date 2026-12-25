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
	public LoginByAuthTokenAck(LoginByAuthTokenAck p1)
		: this()
	{
		Result_ = p1.Result_;
		NeedRedirect_ = p1.NeedRedirect_;
		SessionToken_ = p1.SessionToken_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LoginByAuthTokenAck Clone()
	{
		return new LoginByAuthTokenAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as LoginByAuthTokenAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(LoginByAuthTokenAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (NeedRedirect != p1.NeedRedirect)
		{
			return false;
		}
		if (SessionToken != p1.SessionToken)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (NeedRedirect)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(NeedRedirect);
		}
		if (SessionToken.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(SessionToken);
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
	public void MergeFrom(LoginByAuthTokenAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.NeedRedirect)
			{
				NeedRedirect = p1.NeedRedirect;
			}
			if (p1.SessionToken.Length != 0)
			{
				SessionToken = p1.SessionToken;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				NeedRedirect = p1.ReadBool();
				break;
			case 26u:
				SessionToken = p1.ReadString();
				break;
			}
		}
	}
}
