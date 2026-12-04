using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserActivityOpenServerCelebration : IMessage<UserActivityOpenServerCelebration>, IMessage, IEquatable<UserActivityOpenServerCelebration>, IDeepCloneable<UserActivityOpenServerCelebration>
{
	private static readonly MessageParser<UserActivityOpenServerCelebration> _parser = new MessageParser<UserActivityOpenServerCelebration>(() => new UserActivityOpenServerCelebration());

	private UnknownFieldSet _unknownFields;

	public const int UserActivityCardInfoFieldNumber = 1;

	private UserActivityCardInfo userActivityCardInfo_;

	public const int PresentListFieldNumber = 2;

	private static readonly FieldCodec<PresentCardRecord> _repeated_presentList_codec = FieldCodec.ForMessage(18u, PresentCardRecord.Parser);

	private readonly RepeatedField<PresentCardRecord> presentList_ = new RepeatedField<PresentCardRecord>();

	[DebuggerNonUserCode]
	public static MessageParser<UserActivityOpenServerCelebration> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityOpenServerCelebrationReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public UserActivityCardInfo UserActivityCardInfo
	{
		get
		{
			return userActivityCardInfo_;
		}
		set
		{
			userActivityCardInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<PresentCardRecord> PresentList => presentList_;

	[DebuggerNonUserCode]
	public UserActivityOpenServerCelebration()
	{
	}

	[DebuggerNonUserCode]
	public UserActivityOpenServerCelebration(UserActivityOpenServerCelebration other)
		: this()
	{
		userActivityCardInfo_ = ((other.userActivityCardInfo_ != null) ? other.userActivityCardInfo_.Clone() : null);
		presentList_ = other.presentList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserActivityOpenServerCelebration Clone()
	{
		return new UserActivityOpenServerCelebration(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserActivityOpenServerCelebration);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserActivityOpenServerCelebration other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(UserActivityCardInfo, other.UserActivityCardInfo))
		{
			return false;
		}
		if (!presentList_.Equals(other.presentList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (userActivityCardInfo_ != null)
		{
			num ^= UserActivityCardInfo.GetHashCode();
		}
		num ^= presentList_.GetHashCode();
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
		if (userActivityCardInfo_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(UserActivityCardInfo);
		}
		presentList_.WriteTo(output, _repeated_presentList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (userActivityCardInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserActivityCardInfo);
		}
		num += presentList_.CalculateSize(_repeated_presentList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserActivityOpenServerCelebration other)
	{
		if (other == null)
		{
			return;
		}
		if (other.userActivityCardInfo_ != null)
		{
			if (userActivityCardInfo_ == null)
			{
				UserActivityCardInfo = new UserActivityCardInfo();
			}
			UserActivityCardInfo.MergeFrom(other.UserActivityCardInfo);
		}
		presentList_.Add(other.presentList_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				if (userActivityCardInfo_ == null)
				{
					UserActivityCardInfo = new UserActivityCardInfo();
				}
				input.ReadMessage(UserActivityCardInfo);
				break;
			case 18u:
				presentList_.AddEntriesFrom(input, _repeated_presentList_codec);
				break;
			}
		}
	}
}
