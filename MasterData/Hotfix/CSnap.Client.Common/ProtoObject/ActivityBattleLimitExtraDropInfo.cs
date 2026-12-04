using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ActivityBattleLimitExtraDropInfo : IMessage<ActivityBattleLimitExtraDropInfo>, IMessage, IEquatable<ActivityBattleLimitExtraDropInfo>, IDeepCloneable<ActivityBattleLimitExtraDropInfo>
{
	private static readonly MessageParser<ActivityBattleLimitExtraDropInfo> _parser = new MessageParser<ActivityBattleLimitExtraDropInfo>(() => new ActivityBattleLimitExtraDropInfo());

	private UnknownFieldSet _unknownFields;

	public const int LimitDropInfosFieldNumber = 1;

	private static readonly MapField<int, UBattleLimitExtraDropInfo>.Codec _map_limitDropInfos_codec = new MapField<int, UBattleLimitExtraDropInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, UBattleLimitExtraDropInfo.Parser), 10u);

	private readonly MapField<int, UBattleLimitExtraDropInfo> limitDropInfos_ = new MapField<int, UBattleLimitExtraDropInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ActivityBattleLimitExtraDropInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityBattleLimitDropReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, UBattleLimitExtraDropInfo> LimitDropInfos => limitDropInfos_;

	[DebuggerNonUserCode]
	public ActivityBattleLimitExtraDropInfo()
	{
	}

	[DebuggerNonUserCode]
	public ActivityBattleLimitExtraDropInfo(ActivityBattleLimitExtraDropInfo other)
		: this()
	{
		limitDropInfos_ = other.limitDropInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityBattleLimitExtraDropInfo Clone()
	{
		return new ActivityBattleLimitExtraDropInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ActivityBattleLimitExtraDropInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityBattleLimitExtraDropInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!LimitDropInfos.Equals(other.LimitDropInfos))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LimitDropInfos.GetHashCode();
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
		limitDropInfos_.WriteTo(output, _map_limitDropInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += limitDropInfos_.CalculateSize(_map_limitDropInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ActivityBattleLimitExtraDropInfo other)
	{
		if (other != null)
		{
			limitDropInfos_.Add(other.limitDropInfos_);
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
				limitDropInfos_.AddEntriesFrom(input, _map_limitDropInfos_codec);
			}
		}
	}
}
