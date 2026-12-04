using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserActivityRanks : IMessage<UserActivityRanks>, IMessage, IEquatable<UserActivityRanks>, IDeepCloneable<UserActivityRanks>
{
	private static readonly MessageParser<UserActivityRanks> _parser = new MessageParser<UserActivityRanks>(() => new UserActivityRanks());

	private UnknownFieldSet _unknownFields;

	public const int UserActivityInfosFieldNumber = 1;

	private static readonly FieldCodec<UserActivityInfo> _repeated_userActivityInfos_codec = FieldCodec.ForMessage(10u, UserActivityInfo.Parser);

	private readonly RepeatedField<UserActivityInfo> userActivityInfos_ = new RepeatedField<UserActivityInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<UserActivityRanks> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityRankReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<UserActivityInfo> UserActivityInfos => userActivityInfos_;

	[DebuggerNonUserCode]
	public UserActivityRanks()
	{
	}

	[DebuggerNonUserCode]
	public UserActivityRanks(UserActivityRanks other)
		: this()
	{
		userActivityInfos_ = other.userActivityInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserActivityRanks Clone()
	{
		return new UserActivityRanks(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserActivityRanks);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserActivityRanks other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!userActivityInfos_.Equals(other.userActivityInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= userActivityInfos_.GetHashCode();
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
		userActivityInfos_.WriteTo(output, _repeated_userActivityInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += userActivityInfos_.CalculateSize(_repeated_userActivityInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserActivityRanks other)
	{
		if (other != null)
		{
			userActivityInfos_.Add(other.userActivityInfos_);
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
				userActivityInfos_.AddEntriesFrom(input, _repeated_userActivityInfos_codec);
			}
		}
	}
}
