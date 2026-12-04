using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ApplyInfo : IMessage<ApplyInfo>, IMessage, IEquatable<ApplyInfo>, IDeepCloneable<ApplyInfo>
{
	private static readonly MessageParser<ApplyInfo> _parser = new MessageParser<ApplyInfo>(() => new ApplyInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private uint userId_;

	public const int UserNameFieldNumber = 2;

	private string userName_ = "";

	public const int ApplyTimeFieldNumber = 3;

	private long applyTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ApplyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint UserId
	{
		get
		{
			return userId_;
		}
		set
		{
			userId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string UserName
	{
		get
		{
			return userName_;
		}
		set
		{
			userName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long ApplyTime
	{
		get
		{
			return applyTime_;
		}
		set
		{
			applyTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ApplyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ApplyInfo(ApplyInfo other)
		: this()
	{
		userId_ = other.userId_;
		userName_ = other.userName_;
		applyTime_ = other.applyTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ApplyInfo Clone()
	{
		return new ApplyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ApplyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ApplyInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UserId != other.UserId)
		{
			return false;
		}
		if (UserName != other.UserName)
		{
			return false;
		}
		if (ApplyTime != other.ApplyTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (UserName.Length != 0)
		{
			num ^= UserName.GetHashCode();
		}
		if (ApplyTime != 0L)
		{
			num ^= ApplyTime.GetHashCode();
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
		if (UserId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(UserId);
		}
		if (UserName.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(UserName);
		}
		if (ApplyTime != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(ApplyTime);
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
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UserId);
		}
		if (UserName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserName);
		}
		if (ApplyTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ApplyTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ApplyInfo other)
	{
		if (other != null)
		{
			if (other.UserId != 0)
			{
				UserId = other.UserId;
			}
			if (other.UserName.Length != 0)
			{
				UserName = other.UserName;
			}
			if (other.ApplyTime != 0L)
			{
				ApplyTime = other.ApplyTime;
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
				UserId = input.ReadUInt32();
				break;
			case 18u:
				UserName = input.ReadString();
				break;
			case 24u:
				ApplyTime = input.ReadInt64();
				break;
			}
		}
	}
}
