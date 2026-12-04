using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_ReplaceWearAvatarDecoration : IMessage<SC_ReplaceWearAvatarDecoration>, IMessage, IEquatable<SC_ReplaceWearAvatarDecoration>, IDeepCloneable<SC_ReplaceWearAvatarDecoration>
{
	private static readonly MessageParser<SC_ReplaceWearAvatarDecoration> _parser = new MessageParser<SC_ReplaceWearAvatarDecoration>(() => new SC_ReplaceWearAvatarDecoration());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int NewRoleIdFieldNumber = 2;

	private int newRoleId_;

	public const int NewPartIdFieldNumber = 3;

	private int newPartId_;

	public const int OldRoleIdFieldNumber = 4;

	private int oldRoleId_;

	public const int OldPartIdFieldNumber = 5;

	private int oldPartId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_ReplaceWearAvatarDecoration> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AvatarDecorationReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int NewRoleId
	{
		get
		{
			return newRoleId_;
		}
		set
		{
			newRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NewPartId
	{
		get
		{
			return newPartId_;
		}
		set
		{
			newPartId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OldRoleId
	{
		get
		{
			return oldRoleId_;
		}
		set
		{
			oldRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OldPartId
	{
		get
		{
			return oldPartId_;
		}
		set
		{
			oldPartId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_ReplaceWearAvatarDecoration()
	{
	}

	[DebuggerNonUserCode]
	public SC_ReplaceWearAvatarDecoration(SC_ReplaceWearAvatarDecoration other)
		: this()
	{
		errorCode_ = other.errorCode_;
		newRoleId_ = other.newRoleId_;
		newPartId_ = other.newPartId_;
		oldRoleId_ = other.oldRoleId_;
		oldPartId_ = other.oldPartId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ReplaceWearAvatarDecoration Clone()
	{
		return new SC_ReplaceWearAvatarDecoration(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ReplaceWearAvatarDecoration);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ReplaceWearAvatarDecoration other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (NewRoleId != other.NewRoleId)
		{
			return false;
		}
		if (NewPartId != other.NewPartId)
		{
			return false;
		}
		if (OldRoleId != other.OldRoleId)
		{
			return false;
		}
		if (OldPartId != other.OldPartId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (NewRoleId != 0)
		{
			num ^= NewRoleId.GetHashCode();
		}
		if (NewPartId != 0)
		{
			num ^= NewPartId.GetHashCode();
		}
		if (OldRoleId != 0)
		{
			num ^= OldRoleId.GetHashCode();
		}
		if (OldPartId != 0)
		{
			num ^= OldPartId.GetHashCode();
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrorCode);
		}
		if (NewRoleId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(NewRoleId);
		}
		if (NewPartId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(NewPartId);
		}
		if (OldRoleId != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(OldRoleId);
		}
		if (OldPartId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(OldPartId);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (NewRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewRoleId);
		}
		if (NewPartId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewPartId);
		}
		if (OldRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OldRoleId);
		}
		if (OldPartId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OldPartId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ReplaceWearAvatarDecoration other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.NewRoleId != 0)
			{
				NewRoleId = other.NewRoleId;
			}
			if (other.NewPartId != 0)
			{
				NewPartId = other.NewPartId;
			}
			if (other.OldRoleId != 0)
			{
				OldRoleId = other.OldRoleId;
			}
			if (other.OldPartId != 0)
			{
				OldPartId = other.OldPartId;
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
				ErrorCode = input.ReadInt32();
				break;
			case 16u:
				NewRoleId = input.ReadInt32();
				break;
			case 24u:
				NewPartId = input.ReadInt32();
				break;
			case 32u:
				OldRoleId = input.ReadInt32();
				break;
			case 40u:
				OldPartId = input.ReadInt32();
				break;
			}
		}
	}
}
