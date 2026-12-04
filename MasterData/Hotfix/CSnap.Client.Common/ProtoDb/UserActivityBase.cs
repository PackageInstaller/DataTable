using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDb;

public sealed class UserActivityBase : IMessage<UserActivityBase>, IMessage, IEquatable<UserActivityBase>, IDeepCloneable<UserActivityBase>
{
	private static readonly MessageParser<UserActivityBase> _parser = new MessageParser<UserActivityBase>(() => new UserActivityBase());

	private UnknownFieldSet _unknownFields;

	public const int ActivityListFieldNumber = 1;

	private static readonly FieldCodec<ActivityInfo> _repeated_activityList_codec = FieldCodec.ForMessage(10u, ActivityInfo.Parser);

	private readonly RepeatedField<ActivityInfo> activityList_ = new RepeatedField<ActivityInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<UserActivityBase> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ActivityInfo> ActivityList => activityList_;

	[DebuggerNonUserCode]
	public UserActivityBase()
	{
	}

	[DebuggerNonUserCode]
	public UserActivityBase(UserActivityBase other)
		: this()
	{
		activityList_ = other.activityList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserActivityBase Clone()
	{
		return new UserActivityBase(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserActivityBase);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserActivityBase other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!activityList_.Equals(other.activityList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= activityList_.GetHashCode();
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
		activityList_.WriteTo(output, _repeated_activityList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += activityList_.CalculateSize(_repeated_activityList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserActivityBase other)
	{
		if (other != null)
		{
			activityList_.Add(other.activityList_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				activityList_.AddEntriesFrom(input, _repeated_activityList_codec);
			}
		}
	}
}
