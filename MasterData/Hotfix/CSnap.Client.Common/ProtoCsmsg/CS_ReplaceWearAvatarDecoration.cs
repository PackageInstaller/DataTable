using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_ReplaceWearAvatarDecoration : IMessage<CS_ReplaceWearAvatarDecoration>, IMessage, IEquatable<CS_ReplaceWearAvatarDecoration>, IDeepCloneable<CS_ReplaceWearAvatarDecoration>
{
	private static readonly MessageParser<CS_ReplaceWearAvatarDecoration> _parser = new MessageParser<CS_ReplaceWearAvatarDecoration>(() => new CS_ReplaceWearAvatarDecoration());

	private UnknownFieldSet _unknownFields;

	public const int NewRoleIdFieldNumber = 1;

	private int newRoleId_;

	public const int NewPartIdFieldNumber = 2;

	private int newPartId_;

	public const int OldRoleIdFieldNumber = 3;

	private int oldRoleId_;

	public const int OldPartIdFieldNumber = 4;

	private int oldPartId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_ReplaceWearAvatarDecoration> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AvatarDecorationReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public CS_ReplaceWearAvatarDecoration()
	{
	}

	[DebuggerNonUserCode]
	public CS_ReplaceWearAvatarDecoration(CS_ReplaceWearAvatarDecoration other)
		: this()
	{
		newRoleId_ = other.newRoleId_;
		newPartId_ = other.newPartId_;
		oldRoleId_ = other.oldRoleId_;
		oldPartId_ = other.oldPartId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_ReplaceWearAvatarDecoration Clone()
	{
		return new CS_ReplaceWearAvatarDecoration(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_ReplaceWearAvatarDecoration);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_ReplaceWearAvatarDecoration other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		if (NewRoleId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(NewRoleId);
		}
		if (NewPartId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(NewPartId);
		}
		if (OldRoleId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(OldRoleId);
		}
		if (OldPartId != 0)
		{
			output.WriteRawTag(32);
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
	public void MergeFrom(CS_ReplaceWearAvatarDecoration other)
	{
		if (other != null)
		{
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
				NewRoleId = input.ReadInt32();
				break;
			case 16u:
				NewPartId = input.ReadInt32();
				break;
			case 24u:
				OldRoleId = input.ReadInt32();
				break;
			case 32u:
				OldPartId = input.ReadInt32();
				break;
			}
		}
	}
}
