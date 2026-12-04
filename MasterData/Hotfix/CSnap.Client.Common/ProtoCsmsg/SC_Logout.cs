using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_Logout : IMessage<SC_Logout>, IMessage, IEquatable<SC_Logout>, IDeepCloneable<SC_Logout>
{
	private static readonly MessageParser<SC_Logout> _parser = new MessageParser<SC_Logout>(() => new SC_Logout());

	private UnknownFieldSet _unknownFields;

	public const int ReasonFieldNumber = 1;

	private UserStatus reason_;

	public const int ParamsFieldNumber = 2;

	private string params_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<SC_Logout> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public UserStatus Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Params
	{
		get
		{
			return params_;
		}
		set
		{
			params_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public SC_Logout()
	{
	}

	[DebuggerNonUserCode]
	public SC_Logout(SC_Logout other)
		: this()
	{
		reason_ = other.reason_;
		params_ = other.params_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_Logout Clone()
	{
		return new SC_Logout(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_Logout);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_Logout other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Reason != other.Reason)
		{
			return false;
		}
		if (Params != other.Params)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Reason != UserStatus.StatusNormal)
		{
			num ^= Reason.GetHashCode();
		}
		if (Params.Length != 0)
		{
			num ^= Params.GetHashCode();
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
		if (Reason != UserStatus.StatusNormal)
		{
			output.WriteRawTag(8);
			output.WriteEnum((int)Reason);
		}
		if (Params.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Params);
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
		if (Reason != UserStatus.StatusNormal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Reason);
		}
		if (Params.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Params);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_Logout other)
	{
		if (other != null)
		{
			if (other.Reason != UserStatus.StatusNormal)
			{
				Reason = other.Reason;
			}
			if (other.Params.Length != 0)
			{
				Params = other.Params;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				Reason = (UserStatus)input.ReadEnum();
				break;
			case 18u:
				Params = input.ReadString();
				break;
			}
		}
	}
}
