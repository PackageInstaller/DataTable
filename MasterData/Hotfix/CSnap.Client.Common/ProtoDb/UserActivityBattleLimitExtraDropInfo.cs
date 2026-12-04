using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDb;

public sealed class UserActivityBattleLimitExtraDropInfo : IMessage<UserActivityBattleLimitExtraDropInfo>, IMessage, IEquatable<UserActivityBattleLimitExtraDropInfo>, IDeepCloneable<UserActivityBattleLimitExtraDropInfo>
{
	private static readonly MessageParser<UserActivityBattleLimitExtraDropInfo> _parser = new MessageParser<UserActivityBattleLimitExtraDropInfo>(() => new UserActivityBattleLimitExtraDropInfo());

	private UnknownFieldSet _unknownFields;

	public const int ActivityLimitDropInfosFieldNumber = 1;

	private static readonly MapField<int, ActivityBattleLimitExtraDropInfo>.Codec _map_activityLimitDropInfos_codec = new MapField<int, ActivityBattleLimitExtraDropInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ActivityBattleLimitExtraDropInfo.Parser), 10u);

	private readonly MapField<int, ActivityBattleLimitExtraDropInfo> activityLimitDropInfos_ = new MapField<int, ActivityBattleLimitExtraDropInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<UserActivityBattleLimitExtraDropInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityBattleLimitDropReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, ActivityBattleLimitExtraDropInfo> ActivityLimitDropInfos => activityLimitDropInfos_;

	[DebuggerNonUserCode]
	public UserActivityBattleLimitExtraDropInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserActivityBattleLimitExtraDropInfo(UserActivityBattleLimitExtraDropInfo other)
		: this()
	{
		activityLimitDropInfos_ = other.activityLimitDropInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserActivityBattleLimitExtraDropInfo Clone()
	{
		return new UserActivityBattleLimitExtraDropInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserActivityBattleLimitExtraDropInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserActivityBattleLimitExtraDropInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ActivityLimitDropInfos.Equals(other.ActivityLimitDropInfos))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ActivityLimitDropInfos.GetHashCode();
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
		activityLimitDropInfos_.WriteTo(output, _map_activityLimitDropInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += activityLimitDropInfos_.CalculateSize(_map_activityLimitDropInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserActivityBattleLimitExtraDropInfo other)
	{
		if (other != null)
		{
			activityLimitDropInfos_.Add(other.activityLimitDropInfos_);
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
				activityLimitDropInfos_.AddEntriesFrom(input, _map_activityLimitDropInfos_codec);
			}
		}
	}
}
