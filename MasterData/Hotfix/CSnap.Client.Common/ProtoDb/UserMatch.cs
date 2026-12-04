using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserMatch : IMessage<UserMatch>, IMessage, IEquatable<UserMatch>, IDeepCloneable<UserMatch>
{
	private static readonly MessageParser<UserMatch> _parser = new MessageParser<UserMatch>(() => new UserMatch());

	private UnknownFieldSet _unknownFields;

	public const int UserMatchScoreRecodesFieldNumber = 1;

	private static readonly FieldCodec<MatchScoreInfo> _repeated_userMatchScoreRecodes_codec = FieldCodec.ForMessage(10u, MatchScoreInfo.Parser);

	private readonly RepeatedField<MatchScoreInfo> userMatchScoreRecodes_ = new RepeatedField<MatchScoreInfo>();

	public const int UserModeInfosFieldNumber = 3;

	private static readonly FieldCodec<UserModeSettlementRecode> _repeated_userModeInfos_codec = FieldCodec.ForMessage(26u, UserModeSettlementRecode.Parser);

	private readonly RepeatedField<UserModeSettlementRecode> userModeInfos_ = new RepeatedField<UserModeSettlementRecode>();

	public const int UserPowerLevelFieldNumber = 4;

	private int userPowerLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<UserMatch> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<MatchScoreInfo> UserMatchScoreRecodes => userMatchScoreRecodes_;

	[DebuggerNonUserCode]
	public RepeatedField<UserModeSettlementRecode> UserModeInfos => userModeInfos_;

	[DebuggerNonUserCode]
	public int UserPowerLevel
	{
		get
		{
			return userPowerLevel_;
		}
		set
		{
			userPowerLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserMatch()
	{
	}

	[DebuggerNonUserCode]
	public UserMatch(UserMatch other)
		: this()
	{
		userMatchScoreRecodes_ = other.userMatchScoreRecodes_.Clone();
		userModeInfos_ = other.userModeInfos_.Clone();
		userPowerLevel_ = other.userPowerLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserMatch Clone()
	{
		return new UserMatch(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserMatch);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserMatch other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!userMatchScoreRecodes_.Equals(other.userMatchScoreRecodes_))
		{
			return false;
		}
		if (!userModeInfos_.Equals(other.userModeInfos_))
		{
			return false;
		}
		if (UserPowerLevel != other.UserPowerLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= userMatchScoreRecodes_.GetHashCode();
		num ^= userModeInfos_.GetHashCode();
		if (UserPowerLevel != 0)
		{
			num ^= UserPowerLevel.GetHashCode();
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
		userMatchScoreRecodes_.WriteTo(output, _repeated_userMatchScoreRecodes_codec);
		userModeInfos_.WriteTo(output, _repeated_userModeInfos_codec);
		if (UserPowerLevel != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(UserPowerLevel);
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
		num += userMatchScoreRecodes_.CalculateSize(_repeated_userMatchScoreRecodes_codec);
		num += userModeInfos_.CalculateSize(_repeated_userModeInfos_codec);
		if (UserPowerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UserPowerLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserMatch other)
	{
		if (other != null)
		{
			userMatchScoreRecodes_.Add(other.userMatchScoreRecodes_);
			userModeInfos_.Add(other.userModeInfos_);
			if (other.UserPowerLevel != 0)
			{
				UserPowerLevel = other.UserPowerLevel;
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
				userMatchScoreRecodes_.AddEntriesFrom(input, _repeated_userMatchScoreRecodes_codec);
				break;
			case 26u:
				userModeInfos_.AddEntriesFrom(input, _repeated_userModeInfos_codec);
				break;
			case 32u:
				UserPowerLevel = input.ReadInt32();
				break;
			}
		}
	}
}
