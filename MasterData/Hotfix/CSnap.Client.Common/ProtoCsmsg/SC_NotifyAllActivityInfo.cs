using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyAllActivityInfo : IMessage<SC_NotifyAllActivityInfo>, IMessage, IEquatable<SC_NotifyAllActivityInfo>, IDeepCloneable<SC_NotifyAllActivityInfo>
{
	private static readonly MessageParser<SC_NotifyAllActivityInfo> _parser = new MessageParser<SC_NotifyAllActivityInfo>(() => new SC_NotifyAllActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int ActivityInfoListFieldNumber = 1;

	private static readonly FieldCodec<ActivityInfo> _repeated_activityInfoList_codec = FieldCodec.ForMessage(10u, ActivityInfo.Parser);

	private readonly RepeatedField<ActivityInfo> activityInfoList_ = new RepeatedField<ActivityInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyAllActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ActivityInfo> ActivityInfoList => activityInfoList_;

	[DebuggerNonUserCode]
	public SC_NotifyAllActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyAllActivityInfo(SC_NotifyAllActivityInfo other)
		: this()
	{
		activityInfoList_ = other.activityInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyAllActivityInfo Clone()
	{
		return new SC_NotifyAllActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyAllActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyAllActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!activityInfoList_.Equals(other.activityInfoList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= activityInfoList_.GetHashCode();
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
		activityInfoList_.WriteTo(output, _repeated_activityInfoList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += activityInfoList_.CalculateSize(_repeated_activityInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyAllActivityInfo other)
	{
		if (other != null)
		{
			activityInfoList_.Add(other.activityInfoList_);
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
				activityInfoList_.AddEntriesFrom(input, _repeated_activityInfoList_codec);
			}
		}
	}
}
