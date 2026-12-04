using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_ReputationBehaviorAppeal : IMessage<SC_ReputationBehaviorAppeal>, IMessage, IEquatable<SC_ReputationBehaviorAppeal>, IDeepCloneable<SC_ReputationBehaviorAppeal>
{
	private static readonly MessageParser<SC_ReputationBehaviorAppeal> _parser = new MessageParser<SC_ReputationBehaviorAppeal>(() => new SC_ReputationBehaviorAppeal());

	private UnknownFieldSet _unknownFields;

	public const int GuidFieldNumber = 1;

	private ulong guid_;

	public const int ErrorCodeFieldNumber = 2;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_ReputationBehaviorAppeal> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ReputationReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong Guid
	{
		get
		{
			return guid_;
		}
		set
		{
			guid_ = value;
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
	public SC_ReputationBehaviorAppeal()
	{
	}

	[DebuggerNonUserCode]
	public SC_ReputationBehaviorAppeal(SC_ReputationBehaviorAppeal other)
		: this()
	{
		guid_ = other.guid_;
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ReputationBehaviorAppeal Clone()
	{
		return new SC_ReputationBehaviorAppeal(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ReputationBehaviorAppeal);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ReputationBehaviorAppeal other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Guid != other.Guid)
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
		if (Guid != 0L)
		{
			num ^= Guid.GetHashCode();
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
		if (Guid != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(Guid);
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
		if (Guid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Guid);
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
	public void MergeFrom(SC_ReputationBehaviorAppeal other)
	{
		if (other != null)
		{
			if (other.Guid != 0L)
			{
				Guid = other.Guid;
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
				Guid = input.ReadUInt64();
				break;
			case 16u:
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
