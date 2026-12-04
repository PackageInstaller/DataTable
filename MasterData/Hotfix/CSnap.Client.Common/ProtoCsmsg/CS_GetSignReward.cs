using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_GetSignReward : IMessage<CS_GetSignReward>, IMessage, IEquatable<CS_GetSignReward>, IDeepCloneable<CS_GetSignReward>
{
	private static readonly MessageParser<CS_GetSignReward> _parser = new MessageParser<CS_GetSignReward>(() => new CS_GetSignReward());

	private UnknownFieldSet _unknownFields;

	public const int SignIdFieldNumber = 1;

	private int signId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_GetSignReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SignReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SignId
	{
		get
		{
			return signId_;
		}
		set
		{
			signId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_GetSignReward()
	{
	}

	[DebuggerNonUserCode]
	public CS_GetSignReward(CS_GetSignReward other)
		: this()
	{
		signId_ = other.signId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_GetSignReward Clone()
	{
		return new CS_GetSignReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_GetSignReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_GetSignReward other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SignId != other.SignId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SignId != 0)
		{
			num ^= SignId.GetHashCode();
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
		if (SignId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(SignId);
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
		if (SignId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SignId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_GetSignReward other)
	{
		if (other != null)
		{
			if (other.SignId != 0)
			{
				SignId = other.SignId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				SignId = input.ReadInt32();
			}
		}
	}
}
