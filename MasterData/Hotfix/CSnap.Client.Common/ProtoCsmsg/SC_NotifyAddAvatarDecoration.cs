using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_NotifyAddAvatarDecoration : IMessage<SC_NotifyAddAvatarDecoration>, IMessage, IEquatable<SC_NotifyAddAvatarDecoration>, IDeepCloneable<SC_NotifyAddAvatarDecoration>
{
	private static readonly MessageParser<SC_NotifyAddAvatarDecoration> _parser = new MessageParser<SC_NotifyAddAvatarDecoration>(() => new SC_NotifyAddAvatarDecoration());

	private UnknownFieldSet _unknownFields;

	public const int AvatarDecorationIdFieldNumber = 1;

	private int avatarDecorationId_;

	public const int IsNewFieldNumber = 3;

	private bool isNew_;

	public const int ExpireTimeFieldNumber = 4;

	private long expireTime_;

	public const int LastAddTimeFieldNumber = 5;

	private int lastAddTime_;

	public const int ExperienceCardIdFieldNumber = 6;

	private int experienceCardId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyAddAvatarDecoration> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AvatarDecorationReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SC_NotifyAddAvatarDecoration()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyAddAvatarDecoration(SC_NotifyAddAvatarDecoration other)
		: this()
	{
		avatarDecorationId_ = other.avatarDecorationId_;
		isNew_ = other.isNew_;
		expireTime_ = other.expireTime_;
		lastAddTime_ = other.lastAddTime_;
		experienceCardId_ = other.experienceCardId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyAddAvatarDecoration Clone()
	{
		return new SC_NotifyAddAvatarDecoration(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyAddAvatarDecoration);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyAddAvatarDecoration other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AvatarDecorationId != other.AvatarDecorationId)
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
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AvatarDecorationId != 0)
		{
			num ^= AvatarDecorationId.GetHashCode();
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
		if (AvatarDecorationId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(AvatarDecorationId);
		}
		if (IsNew)
		{
			output.WriteRawTag(24);
			output.WriteBool(IsNew);
		}
		if (ExpireTime != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(ExpireTime);
		}
		if (LastAddTime != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(LastAddTime);
		}
		if (ExperienceCardId != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(ExperienceCardId);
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
		if (AvatarDecorationId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AvatarDecorationId);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyAddAvatarDecoration other)
	{
		if (other != null)
		{
			if (other.AvatarDecorationId != 0)
			{
				AvatarDecorationId = other.AvatarDecorationId;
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
				AvatarDecorationId = input.ReadInt32();
				break;
			case 24u:
				IsNew = input.ReadBool();
				break;
			case 32u:
				ExpireTime = input.ReadInt64();
				break;
			case 40u:
				LastAddTime = input.ReadInt32();
				break;
			case 48u:
				ExperienceCardId = input.ReadInt32();
				break;
			}
		}
	}
}
