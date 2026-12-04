using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_ReplaceTroopMember : IMessage<SC_ReplaceTroopMember>, IMessage, IEquatable<SC_ReplaceTroopMember>, IDeepCloneable<SC_ReplaceTroopMember>
{
	private static readonly MessageParser<SC_ReplaceTroopMember> _parser = new MessageParser<SC_ReplaceTroopMember>(() => new SC_ReplaceTroopMember());

	private UnknownFieldSet _unknownFields;

	public const int TroopIndexFieldNumber = 1;

	private int troopIndex_;

	public const int ErrorCodeFieldNumber = 2;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_ReplaceTroopMember> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TroopReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TroopIndex
	{
		get
		{
			return troopIndex_;
		}
		set
		{
			troopIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_ReplaceTroopMember()
	{
	}

	[DebuggerNonUserCode]
	public SC_ReplaceTroopMember(SC_ReplaceTroopMember other)
		: this()
	{
		troopIndex_ = other.troopIndex_;
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ReplaceTroopMember Clone()
	{
		return new SC_ReplaceTroopMember(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ReplaceTroopMember);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ReplaceTroopMember other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TroopIndex != other.TroopIndex)
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TroopIndex != 0)
		{
			num ^= TroopIndex.GetHashCode();
		}
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (TroopIndex != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(TroopIndex);
		}
		if (ErrorCode != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ErrorCode);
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
		if (TroopIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TroopIndex);
		}
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ReplaceTroopMember other)
	{
		if (other != null)
		{
			if (other.TroopIndex != 0)
			{
				TroopIndex = other.TroopIndex;
			}
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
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
				TroopIndex = input.ReadInt32();
				break;
			case 16u:
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
