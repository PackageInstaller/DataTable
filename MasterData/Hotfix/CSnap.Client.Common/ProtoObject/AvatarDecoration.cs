using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class AvatarDecoration : IMessage<AvatarDecoration>, IMessage, IEquatable<AvatarDecoration>, IDeepCloneable<AvatarDecoration>
{
	private static readonly MessageParser<AvatarDecoration> _parser = new MessageParser<AvatarDecoration>(() => new AvatarDecoration());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int IsNewFieldNumber = 4;

	private bool isNew_;

	public const int ExpireTimeFieldNumber = 5;

	private long expireTime_;

	public const int LastAddTimeFieldNumber = 6;

	private int lastAddTime_;

	public const int ExperienceCardIdFieldNumber = 7;

	private int experienceCardId_;

	public const int GuidFieldNumber = 8;

	private ulong guid_;

	[DebuggerNonUserCode]
	public static MessageParser<AvatarDecoration> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AvatarDecorationReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsNew
	{
		get
		{
			return isNew_;
		}
		set
		{
			isNew_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ExpireTime
	{
		get
		{
			return expireTime_;
		}
		set
		{
			expireTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastAddTime
	{
		get
		{
			return lastAddTime_;
		}
		set
		{
			lastAddTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExperienceCardId
	{
		get
		{
			return experienceCardId_;
		}
		set
		{
			experienceCardId_ = value;
		}
	}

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
	public AvatarDecoration()
	{
	}

	[DebuggerNonUserCode]
	public AvatarDecoration(AvatarDecoration other)
		: this()
	{
		id_ = other.id_;
		isNew_ = other.isNew_;
		expireTime_ = other.expireTime_;
		lastAddTime_ = other.lastAddTime_;
		experienceCardId_ = other.experienceCardId_;
		guid_ = other.guid_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public AvatarDecoration Clone()
	{
		return new AvatarDecoration(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as AvatarDecoration);
	}

	[DebuggerNonUserCode]
	public bool Equals(AvatarDecoration other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (IsNew != other.IsNew)
		{
			return false;
		}
		if (ExpireTime != other.ExpireTime)
		{
			return false;
		}
		if (LastAddTime != other.LastAddTime)
		{
			return false;
		}
		if (ExperienceCardId != other.ExperienceCardId)
		{
			return false;
		}
		if (Guid != other.Guid)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (IsNew)
		{
			num ^= IsNew.GetHashCode();
		}
		if (ExpireTime != 0L)
		{
			num ^= ExpireTime.GetHashCode();
		}
		if (LastAddTime != 0)
		{
			num ^= LastAddTime.GetHashCode();
		}
		if (ExperienceCardId != 0)
		{
			num ^= ExperienceCardId.GetHashCode();
		}
		if (Guid != 0L)
		{
			num ^= Guid.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Id);
		}
		if (IsNew)
		{
			output.WriteRawTag(32);
			output.WriteBool(IsNew);
		}
		if (ExpireTime != 0L)
		{
			output.WriteRawTag(40);
			output.WriteInt64(ExpireTime);
		}
		if (LastAddTime != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(LastAddTime);
		}
		if (ExperienceCardId != 0)
		{
			output.WriteRawTag(56);
			output.WriteInt32(ExperienceCardId);
		}
		if (Guid != 0L)
		{
			output.WriteRawTag(64);
			output.WriteUInt64(Guid);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (IsNew)
		{
			num += 2;
		}
		if (ExpireTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExpireTime);
		}
		if (LastAddTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastAddTime);
		}
		if (ExperienceCardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExperienceCardId);
		}
		if (Guid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(Guid);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AvatarDecoration other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.IsNew)
			{
				IsNew = other.IsNew;
			}
			if (other.ExpireTime != 0L)
			{
				ExpireTime = other.ExpireTime;
			}
			if (other.LastAddTime != 0)
			{
				LastAddTime = other.LastAddTime;
			}
			if (other.ExperienceCardId != 0)
			{
				ExperienceCardId = other.ExperienceCardId;
			}
			if (other.Guid != 0L)
			{
				Guid = other.Guid;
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
				Id = input.ReadInt32();
				break;
			case 32u:
				IsNew = input.ReadBool();
				break;
			case 40u:
				ExpireTime = input.ReadInt64();
				break;
			case 48u:
				LastAddTime = input.ReadInt32();
				break;
			case 56u:
				ExperienceCardId = input.ReadInt32();
				break;
			case 64u:
				Guid = input.ReadUInt64();
				break;
			}
		}
	}
}
