using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserReqGlobalMailParam : IMessage<UserReqGlobalMailParam>, IMessage, IEquatable<UserReqGlobalMailParam>, IDeepCloneable<UserReqGlobalMailParam>
{
	private static readonly MessageParser<UserReqGlobalMailParam> _parser = new MessageParser<UserReqGlobalMailParam>(() => new UserReqGlobalMailParam());

	private UnknownFieldSet _unknownFields;

	public const int LastSyncFieldNumber = 1;

	private long lastSync_;

	public const int UserChannelFieldNumber = 2;

	private string userChannel_ = "";

	public const int RegisterTimeFieldNumber = 3;

	private long registerTime_;

	public const int LevelFieldNumber = 4;

	private int level_;

	public const int LastSyncDelMailTimeFieldNumber = 5;

	private long lastSyncDelMailTime_;

	[DebuggerNonUserCode]
	public static MessageParser<UserReqGlobalMailParam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long LastSync
	{
		get
		{
			return lastSync_;
		}
		set
		{
			lastSync_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string UserChannel
	{
		get
		{
			return userChannel_;
		}
		set
		{
			userChannel_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long RegisterTime
	{
		get
		{
			return registerTime_;
		}
		set
		{
			registerTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LastSyncDelMailTime
	{
		get
		{
			return lastSyncDelMailTime_;
		}
		set
		{
			lastSyncDelMailTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserReqGlobalMailParam()
	{
	}

	[DebuggerNonUserCode]
	public UserReqGlobalMailParam(UserReqGlobalMailParam other)
		: this()
	{
		lastSync_ = other.lastSync_;
		userChannel_ = other.userChannel_;
		registerTime_ = other.registerTime_;
		level_ = other.level_;
		lastSyncDelMailTime_ = other.lastSyncDelMailTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserReqGlobalMailParam Clone()
	{
		return new UserReqGlobalMailParam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserReqGlobalMailParam);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserReqGlobalMailParam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LastSync != other.LastSync)
		{
			return false;
		}
		if (UserChannel != other.UserChannel)
		{
			return false;
		}
		if (RegisterTime != other.RegisterTime)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (LastSyncDelMailTime != other.LastSyncDelMailTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LastSync != 0L)
		{
			num ^= LastSync.GetHashCode();
		}
		if (UserChannel.Length != 0)
		{
			num ^= UserChannel.GetHashCode();
		}
		if (RegisterTime != 0L)
		{
			num ^= RegisterTime.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (LastSyncDelMailTime != 0L)
		{
			num ^= LastSyncDelMailTime.GetHashCode();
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
		if (LastSync != 0L)
		{
			output.WriteRawTag(8);
			output.WriteInt64(LastSync);
		}
		if (UserChannel.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(UserChannel);
		}
		if (RegisterTime != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(RegisterTime);
		}
		if (Level != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(Level);
		}
		if (LastSyncDelMailTime != 0L)
		{
			output.WriteRawTag(40);
			output.WriteInt64(LastSyncDelMailTime);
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
		if (LastSync != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastSync);
		}
		if (UserChannel.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserChannel);
		}
		if (RegisterTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RegisterTime);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (LastSyncDelMailTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastSyncDelMailTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserReqGlobalMailParam other)
	{
		if (other != null)
		{
			if (other.LastSync != 0L)
			{
				LastSync = other.LastSync;
			}
			if (other.UserChannel.Length != 0)
			{
				UserChannel = other.UserChannel;
			}
			if (other.RegisterTime != 0L)
			{
				RegisterTime = other.RegisterTime;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.LastSyncDelMailTime != 0L)
			{
				LastSyncDelMailTime = other.LastSyncDelMailTime;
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
				LastSync = input.ReadInt64();
				break;
			case 18u:
				UserChannel = input.ReadString();
				break;
			case 24u:
				RegisterTime = input.ReadInt64();
				break;
			case 32u:
				Level = input.ReadInt32();
				break;
			case 40u:
				LastSyncDelMailTime = input.ReadInt64();
				break;
			}
		}
	}
}
