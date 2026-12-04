using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserStatisticData : IMessage<UserStatisticData>, IMessage, IEquatable<UserStatisticData>, IDeepCloneable<UserStatisticData>
{
	private static readonly MessageParser<UserStatisticData> _parser = new MessageParser<UserStatisticData>(() => new UserStatisticData());

	private UnknownFieldSet _unknownFields;

	public const int TodayTotalOnlineTimeFieldNumber = 1;

	private long todayTotalOnlineTime_;

	public const int CumulativeLoginDaysFieldNumber = 2;

	private int cumulativeLoginDays_;

	public const int ShowAchievementMedalsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_showAchievementMedals_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> showAchievementMedals_ = new RepeatedField<int>();

	public const int UserTotalOnlineTimeFieldNumber = 4;

	private long userTotalOnlineTime_;

	public const int ExpFieldNumber = 5;

	private long exp_;

	public const int ShowRolesFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_showRoles_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> showRoles_ = new RepeatedField<int>();

	public const int BattleSettleLikedCountFieldNumber = 7;

	private int battleSettleLikedCount_;

	public const int GainLevelRewardIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_gainLevelRewardIds_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> gainLevelRewardIds_ = new RepeatedField<int>();

	public const int ProhibitedViewByOthersFieldNumber = 9;

	private bool prohibitedViewByOthers_;

	public const int ShowUserParamsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_showUserParams_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> showUserParams_ = new RepeatedField<int>();

	public const int PvpCurDanFieldNumber = 11;

	private int pvpCurDan_;

	public const int PvpMaxDanFieldNumber = 12;

	private int pvpMaxDan_;

	public const int MvpCountFieldNumber = 13;

	private int mvpCount_;

	public const int BattleCountFieldNumber = 14;

	private int battleCount_;

	public const int RoleCountFieldNumber = 15;

	private int roleCount_;

	public const int RoleSkinCountFieldNumber = 16;

	private int roleSkinCount_;

	public const int RoleWeaponSkinCountFieldNumber = 17;

	private int roleWeaponSkinCount_;

	public const int CumulativeRechargeFieldNumber = 18;

	private long cumulativeRecharge_;

	public const int PersonalityShowingLikedCountFieldNumber = 19;

	private long personalityShowingLikedCount_;

	public const int TotalGradeScoreFieldNumber = 20;

	private long totalGradeScore_;

	public const int WinnerCountFieldNumber = 21;

	private int winnerCount_;

	public const int LastRechargeTimeFieldNumber = 22;

	private long lastRechargeTime_;

	[DebuggerNonUserCode]
	public static MessageParser<UserStatisticData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserBaseReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long TodayTotalOnlineTime
	{
		get
		{
			return todayTotalOnlineTime_;
		}
		set
		{
			todayTotalOnlineTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CumulativeLoginDays
	{
		get
		{
			return cumulativeLoginDays_;
		}
		set
		{
			cumulativeLoginDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ShowAchievementMedals => showAchievementMedals_;

	[DebuggerNonUserCode]
	public long UserTotalOnlineTime
	{
		get
		{
			return userTotalOnlineTime_;
		}
		set
		{
			userTotalOnlineTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long Exp
	{
		get
		{
			return exp_;
		}
		set
		{
			exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ShowRoles => showRoles_;

	[DebuggerNonUserCode]
	public int BattleSettleLikedCount
	{
		get
		{
			return battleSettleLikedCount_;
		}
		set
		{
			battleSettleLikedCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GainLevelRewardIds => gainLevelRewardIds_;

	[DebuggerNonUserCode]
	public bool ProhibitedViewByOthers
	{
		get
		{
			return prohibitedViewByOthers_;
		}
		set
		{
			prohibitedViewByOthers_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ShowUserParams => showUserParams_;

	[DebuggerNonUserCode]
	public int PvpCurDan
	{
		get
		{
			return pvpCurDan_;
		}
		set
		{
			pvpCurDan_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PvpMaxDan
	{
		get
		{
			return pvpMaxDan_;
		}
		set
		{
			pvpMaxDan_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MvpCount
	{
		get
		{
			return mvpCount_;
		}
		set
		{
			mvpCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleCount
	{
		get
		{
			return battleCount_;
		}
		set
		{
			battleCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoleCount
	{
		get
		{
			return roleCount_;
		}
		set
		{
			roleCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoleSkinCount
	{
		get
		{
			return roleSkinCount_;
		}
		set
		{
			roleSkinCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoleWeaponSkinCount
	{
		get
		{
			return roleWeaponSkinCount_;
		}
		set
		{
			roleWeaponSkinCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long CumulativeRecharge
	{
		get
		{
			return cumulativeRecharge_;
		}
		set
		{
			cumulativeRecharge_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long PersonalityShowingLikedCount
	{
		get
		{
			return personalityShowingLikedCount_;
		}
		set
		{
			personalityShowingLikedCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long TotalGradeScore
	{
		get
		{
			return totalGradeScore_;
		}
		set
		{
			totalGradeScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WinnerCount
	{
		get
		{
			return winnerCount_;
		}
		set
		{
			winnerCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LastRechargeTime
	{
		get
		{
			return lastRechargeTime_;
		}
		set
		{
			lastRechargeTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserStatisticData()
	{
	}

	[DebuggerNonUserCode]
	public UserStatisticData(UserStatisticData other)
		: this()
	{
		todayTotalOnlineTime_ = other.todayTotalOnlineTime_;
		cumulativeLoginDays_ = other.cumulativeLoginDays_;
		showAchievementMedals_ = other.showAchievementMedals_.Clone();
		userTotalOnlineTime_ = other.userTotalOnlineTime_;
		exp_ = other.exp_;
		showRoles_ = other.showRoles_.Clone();
		battleSettleLikedCount_ = other.battleSettleLikedCount_;
		gainLevelRewardIds_ = other.gainLevelRewardIds_.Clone();
		prohibitedViewByOthers_ = other.prohibitedViewByOthers_;
		showUserParams_ = other.showUserParams_.Clone();
		pvpCurDan_ = other.pvpCurDan_;
		pvpMaxDan_ = other.pvpMaxDan_;
		mvpCount_ = other.mvpCount_;
		battleCount_ = other.battleCount_;
		roleCount_ = other.roleCount_;
		roleSkinCount_ = other.roleSkinCount_;
		roleWeaponSkinCount_ = other.roleWeaponSkinCount_;
		cumulativeRecharge_ = other.cumulativeRecharge_;
		personalityShowingLikedCount_ = other.personalityShowingLikedCount_;
		totalGradeScore_ = other.totalGradeScore_;
		winnerCount_ = other.winnerCount_;
		lastRechargeTime_ = other.lastRechargeTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserStatisticData Clone()
	{
		return new UserStatisticData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserStatisticData);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserStatisticData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TodayTotalOnlineTime != other.TodayTotalOnlineTime)
		{
			return false;
		}
		if (CumulativeLoginDays != other.CumulativeLoginDays)
		{
			return false;
		}
		if (!showAchievementMedals_.Equals(other.showAchievementMedals_))
		{
			return false;
		}
		if (UserTotalOnlineTime != other.UserTotalOnlineTime)
		{
			return false;
		}
		if (Exp != other.Exp)
		{
			return false;
		}
		if (!showRoles_.Equals(other.showRoles_))
		{
			return false;
		}
		if (BattleSettleLikedCount != other.BattleSettleLikedCount)
		{
			return false;
		}
		if (!gainLevelRewardIds_.Equals(other.gainLevelRewardIds_))
		{
			return false;
		}
		if (ProhibitedViewByOthers != other.ProhibitedViewByOthers)
		{
			return false;
		}
		if (!showUserParams_.Equals(other.showUserParams_))
		{
			return false;
		}
		if (PvpCurDan != other.PvpCurDan)
		{
			return false;
		}
		if (PvpMaxDan != other.PvpMaxDan)
		{
			return false;
		}
		if (MvpCount != other.MvpCount)
		{
			return false;
		}
		if (BattleCount != other.BattleCount)
		{
			return false;
		}
		if (RoleCount != other.RoleCount)
		{
			return false;
		}
		if (RoleSkinCount != other.RoleSkinCount)
		{
			return false;
		}
		if (RoleWeaponSkinCount != other.RoleWeaponSkinCount)
		{
			return false;
		}
		if (CumulativeRecharge != other.CumulativeRecharge)
		{
			return false;
		}
		if (PersonalityShowingLikedCount != other.PersonalityShowingLikedCount)
		{
			return false;
		}
		if (TotalGradeScore != other.TotalGradeScore)
		{
			return false;
		}
		if (WinnerCount != other.WinnerCount)
		{
			return false;
		}
		if (LastRechargeTime != other.LastRechargeTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TodayTotalOnlineTime != 0L)
		{
			num ^= TodayTotalOnlineTime.GetHashCode();
		}
		if (CumulativeLoginDays != 0)
		{
			num ^= CumulativeLoginDays.GetHashCode();
		}
		num ^= showAchievementMedals_.GetHashCode();
		if (UserTotalOnlineTime != 0L)
		{
			num ^= UserTotalOnlineTime.GetHashCode();
		}
		if (Exp != 0L)
		{
			num ^= Exp.GetHashCode();
		}
		num ^= showRoles_.GetHashCode();
		if (BattleSettleLikedCount != 0)
		{
			num ^= BattleSettleLikedCount.GetHashCode();
		}
		num ^= gainLevelRewardIds_.GetHashCode();
		if (ProhibitedViewByOthers)
		{
			num ^= ProhibitedViewByOthers.GetHashCode();
		}
		num ^= showUserParams_.GetHashCode();
		if (PvpCurDan != 0)
		{
			num ^= PvpCurDan.GetHashCode();
		}
		if (PvpMaxDan != 0)
		{
			num ^= PvpMaxDan.GetHashCode();
		}
		if (MvpCount != 0)
		{
			num ^= MvpCount.GetHashCode();
		}
		if (BattleCount != 0)
		{
			num ^= BattleCount.GetHashCode();
		}
		if (RoleCount != 0)
		{
			num ^= RoleCount.GetHashCode();
		}
		if (RoleSkinCount != 0)
		{
			num ^= RoleSkinCount.GetHashCode();
		}
		if (RoleWeaponSkinCount != 0)
		{
			num ^= RoleWeaponSkinCount.GetHashCode();
		}
		if (CumulativeRecharge != 0L)
		{
			num ^= CumulativeRecharge.GetHashCode();
		}
		if (PersonalityShowingLikedCount != 0L)
		{
			num ^= PersonalityShowingLikedCount.GetHashCode();
		}
		if (TotalGradeScore != 0L)
		{
			num ^= TotalGradeScore.GetHashCode();
		}
		if (WinnerCount != 0)
		{
			num ^= WinnerCount.GetHashCode();
		}
		if (LastRechargeTime != 0L)
		{
			num ^= LastRechargeTime.GetHashCode();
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
		if (TodayTotalOnlineTime != 0L)
		{
			output.WriteRawTag(8);
			output.WriteInt64(TodayTotalOnlineTime);
		}
		if (CumulativeLoginDays != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(CumulativeLoginDays);
		}
		showAchievementMedals_.WriteTo(output, _repeated_showAchievementMedals_codec);
		if (UserTotalOnlineTime != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(UserTotalOnlineTime);
		}
		if (Exp != 0L)
		{
			output.WriteRawTag(40);
			output.WriteInt64(Exp);
		}
		showRoles_.WriteTo(output, _repeated_showRoles_codec);
		if (BattleSettleLikedCount != 0)
		{
			output.WriteRawTag(56);
			output.WriteInt32(BattleSettleLikedCount);
		}
		gainLevelRewardIds_.WriteTo(output, _repeated_gainLevelRewardIds_codec);
		if (ProhibitedViewByOthers)
		{
			output.WriteRawTag(72);
			output.WriteBool(ProhibitedViewByOthers);
		}
		showUserParams_.WriteTo(output, _repeated_showUserParams_codec);
		if (PvpCurDan != 0)
		{
			output.WriteRawTag(88);
			output.WriteInt32(PvpCurDan);
		}
		if (PvpMaxDan != 0)
		{
			output.WriteRawTag(96);
			output.WriteInt32(PvpMaxDan);
		}
		if (MvpCount != 0)
		{
			output.WriteRawTag(104);
			output.WriteInt32(MvpCount);
		}
		if (BattleCount != 0)
		{
			output.WriteRawTag(112);
			output.WriteInt32(BattleCount);
		}
		if (RoleCount != 0)
		{
			output.WriteRawTag(120);
			output.WriteInt32(RoleCount);
		}
		if (RoleSkinCount != 0)
		{
			output.WriteRawTag(128, 1);
			output.WriteInt32(RoleSkinCount);
		}
		if (RoleWeaponSkinCount != 0)
		{
			output.WriteRawTag(136, 1);
			output.WriteInt32(RoleWeaponSkinCount);
		}
		if (CumulativeRecharge != 0L)
		{
			output.WriteRawTag(144, 1);
			output.WriteInt64(CumulativeRecharge);
		}
		if (PersonalityShowingLikedCount != 0L)
		{
			output.WriteRawTag(152, 1);
			output.WriteInt64(PersonalityShowingLikedCount);
		}
		if (TotalGradeScore != 0L)
		{
			output.WriteRawTag(160, 1);
			output.WriteInt64(TotalGradeScore);
		}
		if (WinnerCount != 0)
		{
			output.WriteRawTag(168, 1);
			output.WriteInt32(WinnerCount);
		}
		if (LastRechargeTime != 0L)
		{
			output.WriteRawTag(176, 1);
			output.WriteInt64(LastRechargeTime);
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
		if (TodayTotalOnlineTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TodayTotalOnlineTime);
		}
		if (CumulativeLoginDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CumulativeLoginDays);
		}
		num += showAchievementMedals_.CalculateSize(_repeated_showAchievementMedals_codec);
		if (UserTotalOnlineTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UserTotalOnlineTime);
		}
		if (Exp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Exp);
		}
		num += showRoles_.CalculateSize(_repeated_showRoles_codec);
		if (BattleSettleLikedCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSettleLikedCount);
		}
		num += gainLevelRewardIds_.CalculateSize(_repeated_gainLevelRewardIds_codec);
		if (ProhibitedViewByOthers)
		{
			num += 2;
		}
		num += showUserParams_.CalculateSize(_repeated_showUserParams_codec);
		if (PvpCurDan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PvpCurDan);
		}
		if (PvpMaxDan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PvpMaxDan);
		}
		if (MvpCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MvpCount);
		}
		if (BattleCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleCount);
		}
		if (RoleCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleCount);
		}
		if (RoleSkinCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RoleSkinCount);
		}
		if (RoleWeaponSkinCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RoleWeaponSkinCount);
		}
		if (CumulativeRecharge != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(CumulativeRecharge);
		}
		if (PersonalityShowingLikedCount != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(PersonalityShowingLikedCount);
		}
		if (TotalGradeScore != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(TotalGradeScore);
		}
		if (WinnerCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(WinnerCount);
		}
		if (LastRechargeTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(LastRechargeTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserStatisticData other)
	{
		if (other != null)
		{
			if (other.TodayTotalOnlineTime != 0L)
			{
				TodayTotalOnlineTime = other.TodayTotalOnlineTime;
			}
			if (other.CumulativeLoginDays != 0)
			{
				CumulativeLoginDays = other.CumulativeLoginDays;
			}
			showAchievementMedals_.Add(other.showAchievementMedals_);
			if (other.UserTotalOnlineTime != 0L)
			{
				UserTotalOnlineTime = other.UserTotalOnlineTime;
			}
			if (other.Exp != 0L)
			{
				Exp = other.Exp;
			}
			showRoles_.Add(other.showRoles_);
			if (other.BattleSettleLikedCount != 0)
			{
				BattleSettleLikedCount = other.BattleSettleLikedCount;
			}
			gainLevelRewardIds_.Add(other.gainLevelRewardIds_);
			if (other.ProhibitedViewByOthers)
			{
				ProhibitedViewByOthers = other.ProhibitedViewByOthers;
			}
			showUserParams_.Add(other.showUserParams_);
			if (other.PvpCurDan != 0)
			{
				PvpCurDan = other.PvpCurDan;
			}
			if (other.PvpMaxDan != 0)
			{
				PvpMaxDan = other.PvpMaxDan;
			}
			if (other.MvpCount != 0)
			{
				MvpCount = other.MvpCount;
			}
			if (other.BattleCount != 0)
			{
				BattleCount = other.BattleCount;
			}
			if (other.RoleCount != 0)
			{
				RoleCount = other.RoleCount;
			}
			if (other.RoleSkinCount != 0)
			{
				RoleSkinCount = other.RoleSkinCount;
			}
			if (other.RoleWeaponSkinCount != 0)
			{
				RoleWeaponSkinCount = other.RoleWeaponSkinCount;
			}
			if (other.CumulativeRecharge != 0L)
			{
				CumulativeRecharge = other.CumulativeRecharge;
			}
			if (other.PersonalityShowingLikedCount != 0L)
			{
				PersonalityShowingLikedCount = other.PersonalityShowingLikedCount;
			}
			if (other.TotalGradeScore != 0L)
			{
				TotalGradeScore = other.TotalGradeScore;
			}
			if (other.WinnerCount != 0)
			{
				WinnerCount = other.WinnerCount;
			}
			if (other.LastRechargeTime != 0L)
			{
				LastRechargeTime = other.LastRechargeTime;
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
				TodayTotalOnlineTime = input.ReadInt64();
				break;
			case 16u:
				CumulativeLoginDays = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				showAchievementMedals_.AddEntriesFrom(input, _repeated_showAchievementMedals_codec);
				break;
			case 32u:
				UserTotalOnlineTime = input.ReadInt64();
				break;
			case 40u:
				Exp = input.ReadInt64();
				break;
			case 48u:
			case 50u:
				showRoles_.AddEntriesFrom(input, _repeated_showRoles_codec);
				break;
			case 56u:
				BattleSettleLikedCount = input.ReadInt32();
				break;
			case 64u:
			case 66u:
				gainLevelRewardIds_.AddEntriesFrom(input, _repeated_gainLevelRewardIds_codec);
				break;
			case 72u:
				ProhibitedViewByOthers = input.ReadBool();
				break;
			case 80u:
			case 82u:
				showUserParams_.AddEntriesFrom(input, _repeated_showUserParams_codec);
				break;
			case 88u:
				PvpCurDan = input.ReadInt32();
				break;
			case 96u:
				PvpMaxDan = input.ReadInt32();
				break;
			case 104u:
				MvpCount = input.ReadInt32();
				break;
			case 112u:
				BattleCount = input.ReadInt32();
				break;
			case 120u:
				RoleCount = input.ReadInt32();
				break;
			case 128u:
				RoleSkinCount = input.ReadInt32();
				break;
			case 136u:
				RoleWeaponSkinCount = input.ReadInt32();
				break;
			case 144u:
				CumulativeRecharge = input.ReadInt64();
				break;
			case 152u:
				PersonalityShowingLikedCount = input.ReadInt64();
				break;
			case 160u:
				TotalGradeScore = input.ReadInt64();
				break;
			case 168u:
				WinnerCount = input.ReadInt32();
				break;
			case 176u:
				LastRechargeTime = input.ReadInt64();
				break;
			}
		}
	}
}
