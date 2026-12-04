using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserMatchInfo : IMessage<UserMatchInfo>, IMessage, IEquatable<UserMatchInfo>, IDeepCloneable<UserMatchInfo>
{
	private static readonly MessageParser<UserMatchInfo> _parser = new MessageParser<UserMatchInfo>(() => new UserMatchInfo());

	private UnknownFieldSet _unknownFields;

	public const int BattleInfoFieldNumber = 1;

	private UserBattleInfo battleInfo_;

	public const int ModeRecodeFieldNumber = 3;

	private static readonly MapField<int, UserModeSettlementRecode>.Codec _map_modeRecode_codec = new MapField<int, UserModeSettlementRecode>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, UserModeSettlementRecode.Parser), 26u);

	private readonly MapField<int, UserModeSettlementRecode> modeRecode_ = new MapField<int, UserModeSettlementRecode>();

	public const int TierModeRecodeFieldNumber = 5;

	private static readonly MapField<int, TierModeBattleInfo>.Codec _map_tierModeRecode_codec = new MapField<int, TierModeBattleInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, TierModeBattleInfo.Parser), 42u);

	private readonly MapField<int, TierModeBattleInfo> tierModeRecode_ = new MapField<int, TierModeBattleInfo>();

	public const int AllMatchScoreFieldNumber = 6;

	private static readonly MapField<int, MatchScoreInfo>.Codec _map_allMatchScore_codec = new MapField<int, MatchScoreInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, MatchScoreInfo.Parser), 50u);

	private readonly MapField<int, MatchScoreInfo> allMatchScore_ = new MapField<int, MatchScoreInfo>();

	public const int ModeExtraInfoFieldNumber = 10;

	private UserMatchModeInfo modeExtraInfo_;

	public const int Punish2ExpirationTimeFieldNumber = 11;

	private static readonly MapField<int, long>.Codec _map_punish2ExpirationTime_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 90u);

	private readonly MapField<int, long> punish2ExpirationTime_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<UserMatchInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public UserBattleInfo BattleInfo
	{
		get
		{
			return battleInfo_;
		}
		set
		{
			battleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, UserModeSettlementRecode> ModeRecode => modeRecode_;

	[DebuggerNonUserCode]
	public MapField<int, TierModeBattleInfo> TierModeRecode => tierModeRecode_;

	[DebuggerNonUserCode]
	public MapField<int, MatchScoreInfo> AllMatchScore => allMatchScore_;

	[DebuggerNonUserCode]
	public UserMatchModeInfo ModeExtraInfo
	{
		get
		{
			return modeExtraInfo_;
		}
		set
		{
			modeExtraInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> Punish2ExpirationTime => punish2ExpirationTime_;

	[DebuggerNonUserCode]
	public UserMatchInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserMatchInfo(UserMatchInfo other)
		: this()
	{
		battleInfo_ = ((other.battleInfo_ != null) ? other.battleInfo_.Clone() : null);
		modeRecode_ = other.modeRecode_.Clone();
		tierModeRecode_ = other.tierModeRecode_.Clone();
		allMatchScore_ = other.allMatchScore_.Clone();
		modeExtraInfo_ = ((other.modeExtraInfo_ != null) ? other.modeExtraInfo_.Clone() : null);
		punish2ExpirationTime_ = other.punish2ExpirationTime_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserMatchInfo Clone()
	{
		return new UserMatchInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserMatchInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserMatchInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(BattleInfo, other.BattleInfo))
		{
			return false;
		}
		if (!ModeRecode.Equals(other.ModeRecode))
		{
			return false;
		}
		if (!TierModeRecode.Equals(other.TierModeRecode))
		{
			return false;
		}
		if (!AllMatchScore.Equals(other.AllMatchScore))
		{
			return false;
		}
		if (!object.Equals(ModeExtraInfo, other.ModeExtraInfo))
		{
			return false;
		}
		if (!Punish2ExpirationTime.Equals(other.Punish2ExpirationTime))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (battleInfo_ != null)
		{
			num ^= BattleInfo.GetHashCode();
		}
		num ^= ModeRecode.GetHashCode();
		num ^= TierModeRecode.GetHashCode();
		num ^= AllMatchScore.GetHashCode();
		if (modeExtraInfo_ != null)
		{
			num ^= ModeExtraInfo.GetHashCode();
		}
		num ^= Punish2ExpirationTime.GetHashCode();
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
		if (battleInfo_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(BattleInfo);
		}
		modeRecode_.WriteTo(output, _map_modeRecode_codec);
		tierModeRecode_.WriteTo(output, _map_tierModeRecode_codec);
		allMatchScore_.WriteTo(output, _map_allMatchScore_codec);
		if (modeExtraInfo_ != null)
		{
			output.WriteRawTag(82);
			output.WriteMessage(ModeExtraInfo);
		}
		punish2ExpirationTime_.WriteTo(output, _map_punish2ExpirationTime_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (battleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleInfo);
		}
		num += modeRecode_.CalculateSize(_map_modeRecode_codec);
		num += tierModeRecode_.CalculateSize(_map_tierModeRecode_codec);
		num += allMatchScore_.CalculateSize(_map_allMatchScore_codec);
		if (modeExtraInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ModeExtraInfo);
		}
		num += punish2ExpirationTime_.CalculateSize(_map_punish2ExpirationTime_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserMatchInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.battleInfo_ != null)
		{
			if (battleInfo_ == null)
			{
				BattleInfo = new UserBattleInfo();
			}
			BattleInfo.MergeFrom(other.BattleInfo);
		}
		modeRecode_.Add(other.modeRecode_);
		tierModeRecode_.Add(other.tierModeRecode_);
		allMatchScore_.Add(other.allMatchScore_);
		if (other.modeExtraInfo_ != null)
		{
			if (modeExtraInfo_ == null)
			{
				ModeExtraInfo = new UserMatchModeInfo();
			}
			ModeExtraInfo.MergeFrom(other.ModeExtraInfo);
		}
		punish2ExpirationTime_.Add(other.punish2ExpirationTime_);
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
				if (battleInfo_ == null)
				{
					BattleInfo = new UserBattleInfo();
				}
				input.ReadMessage(BattleInfo);
				break;
			case 26u:
				modeRecode_.AddEntriesFrom(input, _map_modeRecode_codec);
				break;
			case 42u:
				tierModeRecode_.AddEntriesFrom(input, _map_tierModeRecode_codec);
				break;
			case 50u:
				allMatchScore_.AddEntriesFrom(input, _map_allMatchScore_codec);
				break;
			case 82u:
				if (modeExtraInfo_ == null)
				{
					ModeExtraInfo = new UserMatchModeInfo();
				}
				input.ReadMessage(ModeExtraInfo);
				break;
			case 90u:
				punish2ExpirationTime_.AddEntriesFrom(input, _map_punish2ExpirationTime_codec);
				break;
			}
		}
	}
}
