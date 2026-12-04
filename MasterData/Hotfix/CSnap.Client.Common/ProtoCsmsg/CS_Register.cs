using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_Register : IMessage<CS_Register>, IMessage, IEquatable<CS_Register>, IDeepCloneable<CS_Register>
{
	private static readonly MessageParser<CS_Register> _parser = new MessageParser<CS_Register>(() => new CS_Register());

	private UnknownFieldSet _unknownFields;

	public const int LoginFieldNumber = 1;

	private LoginInfo login_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_Register> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LoginReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public LoginInfo Login
	{
		get
		{
			return login_;
		}
		set
		{
			login_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_Register()
	{
	}

	[DebuggerNonUserCode]
	public CS_Register(CS_Register other)
		: this()
	{
		login_ = ((other.login_ != null) ? other.login_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_Register Clone()
	{
		return new CS_Register(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_Register);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_Register other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Login, other.Login))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (login_ != null)
		{
			num ^= Login.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (login_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(Login);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (login_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Login);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_Register other)
	{
		if (other == null)
		{
			return;
		}
		if (other.login_ != null)
		{
			if (login_ == null)
			{
				Login = new LoginInfo();
			}
			Login.MergeFrom(other.Login);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				continue;
			}
			if (login_ == null)
			{
				Login = new LoginInfo();
			}
			input.ReadMessage(Login);
		}
	}
}
