using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserActivitySocialFissionInfo : IMessage<UserActivitySocialFissionInfo>, IMessage, IEquatable<UserActivitySocialFissionInfo>, IDeepCloneable<UserActivitySocialFissionInfo>
{
	private static readonly MessageParser<UserActivitySocialFissionInfo> _parser = new MessageParser<UserActivitySocialFissionInfo>(() => new UserActivitySocialFissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int InviteCodeFieldNumber = 1;

	private string inviteCode_ = "";

	public const int BoundInviteCodeFieldNumber = 2;

	private string boundInviteCode_ = "";

	public const int BinderUsersFieldNumber = 3;

	private static readonly FieldCodec<BinderInfo> _repeated_binderUsers_codec = FieldCodec.ForMessage(26u, BinderInfo.Parser);

	private readonly RepeatedField<BinderInfo> binderUsers_ = new RepeatedField<BinderInfo>();

	public const int CreateTimeFieldNumber = 4;

	private long createTime_;

	public const int ActivityIdFieldNumber = 5;

	private int activityId_;

	[DebuggerNonUserCode]
	public static MessageParser<UserActivitySocialFissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivitySocialFissionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string InviteCode
	{
		get
		{
			return inviteCode_;
		}
		set
		{
			inviteCode_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BoundInviteCode
	{
		get
		{
			return boundInviteCode_;
		}
		set
		{
			boundInviteCode_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<BinderInfo> BinderUsers => binderUsers_;

	[DebuggerNonUserCode]
	public long CreateTime
	{
		get
		{
			return createTime_;
		}
		set
		{
			createTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserActivitySocialFissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserActivitySocialFissionInfo(UserActivitySocialFissionInfo other)
		: this()
	{
		inviteCode_ = other.inviteCode_;
		boundInviteCode_ = other.boundInviteCode_;
		binderUsers_ = other.binderUsers_.Clone();
		createTime_ = other.createTime_;
		activityId_ = other.activityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserActivitySocialFissionInfo Clone()
	{
		return new UserActivitySocialFissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserActivitySocialFissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserActivitySocialFissionInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InviteCode != other.InviteCode)
		{
			return false;
		}
		if (BoundInviteCode != other.BoundInviteCode)
		{
			return false;
		}
		if (!binderUsers_.Equals(other.binderUsers_))
		{
			return false;
		}
		if (CreateTime != other.CreateTime)
		{
			return false;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InviteCode.Length != 0)
		{
			num ^= InviteCode.GetHashCode();
		}
		if (BoundInviteCode.Length != 0)
		{
			num ^= BoundInviteCode.GetHashCode();
		}
		num ^= binderUsers_.GetHashCode();
		if (CreateTime != 0L)
		{
			num ^= CreateTime.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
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
		if (InviteCode.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(InviteCode);
		}
		if (BoundInviteCode.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(BoundInviteCode);
		}
		binderUsers_.WriteTo(output, _repeated_binderUsers_codec);
		if (CreateTime != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(CreateTime);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(ActivityId);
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
		if (InviteCode.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(InviteCode);
		}
		if (BoundInviteCode.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BoundInviteCode);
		}
		num += binderUsers_.CalculateSize(_repeated_binderUsers_codec);
		if (CreateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CreateTime);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserActivitySocialFissionInfo other)
	{
		if (other != null)
		{
			if (other.InviteCode.Length != 0)
			{
				InviteCode = other.InviteCode;
			}
			if (other.BoundInviteCode.Length != 0)
			{
				BoundInviteCode = other.BoundInviteCode;
			}
			binderUsers_.Add(other.binderUsers_);
			if (other.CreateTime != 0L)
			{
				CreateTime = other.CreateTime;
			}
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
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
			case 10u:
				InviteCode = input.ReadString();
				break;
			case 18u:
				BoundInviteCode = input.ReadString();
				break;
			case 26u:
				binderUsers_.AddEntriesFrom(input, _repeated_binderUsers_codec);
				break;
			case 32u:
				CreateTime = input.ReadInt64();
				break;
			case 40u:
				ActivityId = input.ReadInt32();
				break;
			}
		}
	}
}
