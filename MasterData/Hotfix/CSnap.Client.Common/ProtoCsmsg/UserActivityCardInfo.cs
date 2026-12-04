using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class UserActivityCardInfo : IMessage<UserActivityCardInfo>, IMessage, IEquatable<UserActivityCardInfo>, IDeepCloneable<UserActivityCardInfo>
{
	private static readonly MessageParser<UserActivityCardInfo> _parser = new MessageParser<UserActivityCardInfo>(() => new UserActivityCardInfo());

	private UnknownFieldSet _unknownFields;

	public const int UidFieldNumber = 1;

	private uint uid_;

	public const int ActivityCardInfoFieldNumber = 2;

	private static readonly FieldCodec<ActivityCardInfo> _repeated_activityCardInfo_codec = FieldCodec.ForMessage(18u, ProtoCsmsg.ActivityCardInfo.Parser);

	private readonly RepeatedField<ActivityCardInfo> activityCardInfo_ = new RepeatedField<ActivityCardInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<UserActivityCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityOpenServerCelebrationReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Uid
	{
		get
		{
			return uid_;
		}
		set
		{
			uid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ActivityCardInfo> ActivityCardInfo => activityCardInfo_;

	[DebuggerNonUserCode]
	public UserActivityCardInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserActivityCardInfo(UserActivityCardInfo other)
		: this()
	{
		uid_ = other.uid_;
		activityCardInfo_ = other.activityCardInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserActivityCardInfo Clone()
	{
		return new UserActivityCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserActivityCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserActivityCardInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Uid != other.Uid)
		{
			return false;
		}
		if (!activityCardInfo_.Equals(other.activityCardInfo_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Uid != 0)
		{
			num ^= Uid.GetHashCode();
		}
		num ^= activityCardInfo_.GetHashCode();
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
		if (Uid != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(Uid);
		}
		activityCardInfo_.WriteTo(output, _repeated_activityCardInfo_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Uid != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Uid);
		}
		num += activityCardInfo_.CalculateSize(_repeated_activityCardInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserActivityCardInfo other)
	{
		if (other != null)
		{
			if (other.Uid != 0)
			{
				Uid = other.Uid;
			}
			activityCardInfo_.Add(other.activityCardInfo_);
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
				Uid = input.ReadUInt32();
				break;
			case 18u:
				activityCardInfo_.AddEntriesFrom(input, _repeated_activityCardInfo_codec);
				break;
			}
		}
	}
}
