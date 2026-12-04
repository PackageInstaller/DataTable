using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class TrailingEffect : IMessage<TrailingEffect>, IMessage, IEquatable<TrailingEffect>, IDeepCloneable<TrailingEffect>
{
	private static readonly MessageParser<TrailingEffect> _parser = new MessageParser<TrailingEffect>(() => new TrailingEffect());

	private UnknownFieldSet _unknownFields;

	public const int GuidFieldNumber = 1;

	private ulong guid_;

	public const int IdFieldNumber = 2;

	private int id_;

	public const int ExpireTimeFieldNumber = 3;

	private long expireTime_;

	public const int LastAddTimeFieldNumber = 4;

	private int lastAddTime_;

	public const int ExperienceCardIdFieldNumber = 5;

	private int experienceCardId_;

	public const int IsNewFieldNumber = 6;

	private bool isNew_;

	[DebuggerNonUserCode]
	public static MessageParser<TrailingEffect> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SkinReflection.Descriptor.MessageTypes.get_Item(4);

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
	public TrailingEffect()
	{
	}

	[DebuggerNonUserCode]
	public TrailingEffect(TrailingEffect other)
		: this()
	{
		guid_ = other.guid_;
		id_ = other.id_;
		expireTime_ = other.expireTime_;
		lastAddTime_ = other.lastAddTime_;
		experienceCardId_ = other.experienceCardId_;
		isNew_ = other.isNew_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public TrailingEffect Clone()
	{
		return new TrailingEffect(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as TrailingEffect);
	}

	[DebuggerNonUserCode]
	public bool Equals(TrailingEffect other)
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
		if (Id != other.Id)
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
		if (IsNew != other.IsNew)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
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
		if (IsNew)
		{
			num ^= IsNew.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Id);
		}
		if (ExpireTime != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(ExpireTime);
		}
		if (LastAddTime != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(LastAddTime);
		}
		if (ExperienceCardId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(ExperienceCardId);
		}
		if (IsNew)
		{
			output.WriteRawTag(48);
			output.WriteBool(IsNew);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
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
		if (IsNew)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TrailingEffect other)
	{
		if (other != null)
		{
			if (other.Guid != 0L)
			{
				Guid = other.Guid;
			}
			if (other.Id != 0)
			{
				Id = other.Id;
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
			if (other.IsNew)
			{
				IsNew = other.IsNew;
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
				Id = input.ReadInt32();
				break;
			case 24u:
				ExpireTime = input.ReadInt64();
				break;
			case 32u:
				LastAddTime = input.ReadInt32();
				break;
			case 40u:
				ExperienceCardId = input.ReadInt32();
				break;
			case 48u:
				IsNew = input.ReadBool();
				break;
			}
		}
	}
}
