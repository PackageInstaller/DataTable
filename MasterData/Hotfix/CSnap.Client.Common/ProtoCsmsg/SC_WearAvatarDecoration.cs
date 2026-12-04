using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_WearAvatarDecoration : IMessage<SC_WearAvatarDecoration>, IMessage, IEquatable<SC_WearAvatarDecoration>, IDeepCloneable<SC_WearAvatarDecoration>
{
	private static readonly MessageParser<SC_WearAvatarDecoration> _parser = new MessageParser<SC_WearAvatarDecoration>(() => new SC_WearAvatarDecoration());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int AvatarDecorationIdFieldNumber = 2;

	private int avatarDecorationId_;

	public const int IndexFieldNumber = 3;

	private int index_;

	public const int RoleIdFieldNumber = 4;

	private int roleId_;

	public const int PartIdFieldNumber = 5;

	private int partId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_WearAvatarDecoration> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AvatarDecorationReflection.Descriptor.MessageTypes.get_Item(3);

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
	public int AvatarDecorationId
	{
		get
		{
			return avatarDecorationId_;
		}
		set
		{
			avatarDecorationId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PartId
	{
		get
		{
			return partId_;
		}
		set
		{
			partId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_WearAvatarDecoration()
	{
	}

	[DebuggerNonUserCode]
	public SC_WearAvatarDecoration(SC_WearAvatarDecoration other)
		: this()
	{
		errorCode_ = other.errorCode_;
		avatarDecorationId_ = other.avatarDecorationId_;
		index_ = other.index_;
		roleId_ = other.roleId_;
		partId_ = other.partId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_WearAvatarDecoration Clone()
	{
		return new SC_WearAvatarDecoration(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_WearAvatarDecoration);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_WearAvatarDecoration other)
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
		if (AvatarDecorationId != other.AvatarDecorationId)
		{
			return false;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (PartId != other.PartId)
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
		if (AvatarDecorationId != 0)
		{
			num ^= AvatarDecorationId.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (PartId != 0)
		{
			num ^= PartId.GetHashCode();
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
		if (AvatarDecorationId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(AvatarDecorationId);
		}
		if (Index != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(Index);
		}
		if (RoleId != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(RoleId);
		}
		if (PartId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(PartId);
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
		if (AvatarDecorationId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AvatarDecorationId);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (PartId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PartId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_WearAvatarDecoration other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.AvatarDecorationId != 0)
			{
				AvatarDecorationId = other.AvatarDecorationId;
			}
			if (other.Index != 0)
			{
				Index = other.Index;
			}
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.PartId != 0)
			{
				PartId = other.PartId;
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
				AvatarDecorationId = input.ReadInt32();
				break;
			case 24u:
				Index = input.ReadInt32();
				break;
			case 32u:
				RoleId = input.ReadInt32();
				break;
			case 40u:
				PartId = input.ReadInt32();
				break;
			}
		}
	}
}
