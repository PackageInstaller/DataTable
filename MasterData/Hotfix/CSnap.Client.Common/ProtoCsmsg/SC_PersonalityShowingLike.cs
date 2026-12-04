using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_PersonalityShowingLike : IMessage<SC_PersonalityShowingLike>, IMessage, IEquatable<SC_PersonalityShowingLike>, IDeepCloneable<SC_PersonalityShowingLike>
{
	private static readonly MessageParser<SC_PersonalityShowingLike> _parser = new MessageParser<SC_PersonalityShowingLike>(() => new SC_PersonalityShowingLike());

	private UnknownFieldSet _unknownFields;

	public const int TargetUserIdFieldNumber = 1;

	private uint targetUserId_;

	public const int ErrorCodeFieldNumber = 2;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_PersonalityShowingLike> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DecorationReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint TargetUserId
	{
		get
		{
			return targetUserId_;
		}
		set
		{
			targetUserId_ = value;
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
	public SC_PersonalityShowingLike()
	{
	}

	[DebuggerNonUserCode]
	public SC_PersonalityShowingLike(SC_PersonalityShowingLike other)
		: this()
	{
		targetUserId_ = other.targetUserId_;
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_PersonalityShowingLike Clone()
	{
		return new SC_PersonalityShowingLike(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_PersonalityShowingLike);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_PersonalityShowingLike other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetUserId != other.TargetUserId)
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
		if (TargetUserId != 0)
		{
			num ^= TargetUserId.GetHashCode();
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
		if (TargetUserId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(TargetUserId);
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
		if (TargetUserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(TargetUserId);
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
	public void MergeFrom(SC_PersonalityShowingLike other)
	{
		if (other != null)
		{
			if (other.TargetUserId != 0)
			{
				TargetUserId = other.TargetUserId;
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
				TargetUserId = input.ReadUInt32();
				break;
			case 16u:
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
