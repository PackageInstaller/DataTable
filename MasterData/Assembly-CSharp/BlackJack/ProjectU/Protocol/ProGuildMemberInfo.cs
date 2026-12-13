using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildMemberInfo : IMessage<ProGuildMemberInfo>, IMessage, IEquatable<ProGuildMemberInfo>, IDeepCloneable<ProGuildMemberInfo>
{
	private static readonly MessageParser<ProGuildMemberInfo> _parser = new MessageParser<ProGuildMemberInfo>(() => new ProGuildMemberInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int EnergyConsumeFieldNumber = 2;

	private int EnergyConsume_;

	public const int TitleFieldNumber = 4;

	private int Title_;

	public const int SummaryFieldNumber = 5;

	private ProUserSummary Summary_;

	public const int JoinTimeFieldNumber = 6;

	private long JoinTime_;

	public const int WeekDonationCrystalFieldNumber = 7;

	private int WeekDonationCrystal_;

	public const int WeekDonationItemFieldNumber = 8;

	private int WeekDonationItem_;

	public const int GuildBattleWeekScoreFieldNumber = 9;

	private int GuildBattleWeekScore_;

	public const int GuildBattleSeasonScoreFieldNumber = 10;

	private int GuildBattleSeasonScore_;

	public const int GuildBattleStageBattleTimesFieldNumber = 11;

	private int GuildBattleStageBattleTimes_;

	public const int GuildBattleSeasonBattleTimesFieldNumber = 12;

	private int GuildBattleSeasonBattleTimes_;

	public const int IsJoinCurrentStageFieldNumber = 13;

	private bool IsJoinCurrentStage_;

	public const int IsUrgeAttackFieldNumber = 14;

	private bool IsUrgeAttack_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildMemberInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int EnergyConsume
	{
		get
		{
			return EnergyConsume_;
		}
		set
		{
			EnergyConsume_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Title
	{
		get
		{
			return Title_;
		}
		set
		{
			Title_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProUserSummary Summary
	{
		get
		{
			return Summary_;
		}
		set
		{
			Summary_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long JoinTime
	{
		get
		{
			return JoinTime_;
		}
		set
		{
			JoinTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeekDonationCrystal
	{
		get
		{
			return WeekDonationCrystal_;
		}
		set
		{
			WeekDonationCrystal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeekDonationItem
	{
		get
		{
			return WeekDonationItem_;
		}
		set
		{
			WeekDonationItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GuildBattleWeekScore
	{
		get
		{
			return GuildBattleWeekScore_;
		}
		set
		{
			GuildBattleWeekScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GuildBattleSeasonScore
	{
		get
		{
			return GuildBattleSeasonScore_;
		}
		set
		{
			GuildBattleSeasonScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GuildBattleStageBattleTimes
	{
		get
		{
			return GuildBattleStageBattleTimes_;
		}
		set
		{
			GuildBattleStageBattleTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GuildBattleSeasonBattleTimes
	{
		get
		{
			return GuildBattleSeasonBattleTimes_;
		}
		set
		{
			GuildBattleSeasonBattleTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsJoinCurrentStage
	{
		get
		{
			return IsJoinCurrentStage_;
		}
		set
		{
			IsJoinCurrentStage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsUrgeAttack
	{
		get
		{
			return IsUrgeAttack_;
		}
		set
		{
			IsUrgeAttack_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildMemberInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildMemberInfo(ProGuildMemberInfo _1)
		: this()
	{
		UserId_ = _1.UserId_;
		EnergyConsume_ = _1.EnergyConsume_;
		Title_ = _1.Title_;
		Summary_ = ((_1.Summary_ != null) ? _1.Summary_.Clone() : null);
		JoinTime_ = _1.JoinTime_;
		WeekDonationCrystal_ = _1.WeekDonationCrystal_;
		WeekDonationItem_ = _1.WeekDonationItem_;
		GuildBattleWeekScore_ = _1.GuildBattleWeekScore_;
		GuildBattleSeasonScore_ = _1.GuildBattleSeasonScore_;
		GuildBattleStageBattleTimes_ = _1.GuildBattleStageBattleTimes_;
		GuildBattleSeasonBattleTimes_ = _1.GuildBattleSeasonBattleTimes_;
		IsJoinCurrentStage_ = _1.IsJoinCurrentStage_;
		IsUrgeAttack_ = _1.IsUrgeAttack_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildMemberInfo Clone()
	{
		return new ProGuildMemberInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildMemberInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildMemberInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (EnergyConsume != _1.EnergyConsume)
		{
			return false;
		}
		if (Title != _1.Title)
		{
			return false;
		}
		if (!object.Equals(Summary, _1.Summary))
		{
			return false;
		}
		if (JoinTime != _1.JoinTime)
		{
			return false;
		}
		if (WeekDonationCrystal != _1.WeekDonationCrystal)
		{
			return false;
		}
		if (WeekDonationItem != _1.WeekDonationItem)
		{
			return false;
		}
		if (GuildBattleWeekScore != _1.GuildBattleWeekScore)
		{
			return false;
		}
		if (GuildBattleSeasonScore != _1.GuildBattleSeasonScore)
		{
			return false;
		}
		if (GuildBattleStageBattleTimes != _1.GuildBattleStageBattleTimes)
		{
			return false;
		}
		if (GuildBattleSeasonBattleTimes != _1.GuildBattleSeasonBattleTimes)
		{
			return false;
		}
		if (IsJoinCurrentStage != _1.IsJoinCurrentStage)
		{
			return false;
		}
		if (IsUrgeAttack != _1.IsUrgeAttack)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (EnergyConsume != 0)
		{
			num ^= EnergyConsume.GetHashCode();
		}
		if (Title != 0)
		{
			num ^= Title.GetHashCode();
		}
		if (Summary_ != null)
		{
			num ^= Summary.GetHashCode();
		}
		if (JoinTime != 0L)
		{
			num ^= JoinTime.GetHashCode();
		}
		if (WeekDonationCrystal != 0)
		{
			num ^= WeekDonationCrystal.GetHashCode();
		}
		if (WeekDonationItem != 0)
		{
			num ^= WeekDonationItem.GetHashCode();
		}
		if (GuildBattleWeekScore != 0)
		{
			num ^= GuildBattleWeekScore.GetHashCode();
		}
		if (GuildBattleSeasonScore != 0)
		{
			num ^= GuildBattleSeasonScore.GetHashCode();
		}
		if (GuildBattleStageBattleTimes != 0)
		{
			num ^= GuildBattleStageBattleTimes.GetHashCode();
		}
		if (GuildBattleSeasonBattleTimes != 0)
		{
			num ^= GuildBattleSeasonBattleTimes.GetHashCode();
		}
		if (IsJoinCurrentStage)
		{
			num ^= IsJoinCurrentStage.GetHashCode();
		}
		if (IsUrgeAttack)
		{
			num ^= IsUrgeAttack.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(UserId);
		}
		if (EnergyConsume != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EnergyConsume);
		}
		if (Title != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Title);
		}
		if (Summary_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(Summary);
		}
		if (JoinTime != 0L)
		{
			_1.WriteRawTag(48);
			_1.WriteInt64(JoinTime);
		}
		if (WeekDonationCrystal != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(WeekDonationCrystal);
		}
		if (WeekDonationItem != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(WeekDonationItem);
		}
		if (GuildBattleWeekScore != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(GuildBattleWeekScore);
		}
		if (GuildBattleSeasonScore != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(GuildBattleSeasonScore);
		}
		if (GuildBattleStageBattleTimes != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(GuildBattleStageBattleTimes);
		}
		if (GuildBattleSeasonBattleTimes != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(GuildBattleSeasonBattleTimes);
		}
		if (IsJoinCurrentStage)
		{
			_1.WriteRawTag(104);
			_1.WriteBool(IsJoinCurrentStage);
		}
		if (IsUrgeAttack)
		{
			_1.WriteRawTag(112);
			_1.WriteBool(IsUrgeAttack);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (EnergyConsume != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyConsume);
		}
		if (Title != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Title);
		}
		if (Summary_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Summary);
		}
		if (JoinTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JoinTime);
		}
		if (WeekDonationCrystal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeekDonationCrystal);
		}
		if (WeekDonationItem != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeekDonationItem);
		}
		if (GuildBattleWeekScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GuildBattleWeekScore);
		}
		if (GuildBattleSeasonScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GuildBattleSeasonScore);
		}
		if (GuildBattleStageBattleTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GuildBattleStageBattleTimes);
		}
		if (GuildBattleSeasonBattleTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GuildBattleSeasonBattleTimes);
		}
		if (IsJoinCurrentStage)
		{
			num += 2;
		}
		if (IsUrgeAttack)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildMemberInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.UserId.Length != 0)
		{
			UserId = _1.UserId;
		}
		if (_1.EnergyConsume != 0)
		{
			EnergyConsume = _1.EnergyConsume;
		}
		if (_1.Title != 0)
		{
			Title = _1.Title;
		}
		if (_1.Summary_ != null)
		{
			if (Summary_ == null)
			{
				Summary_ = new ProUserSummary();
			}
			Summary.MergeFrom(_1.Summary);
		}
		if (_1.JoinTime != 0L)
		{
			JoinTime = _1.JoinTime;
		}
		if (_1.WeekDonationCrystal != 0)
		{
			WeekDonationCrystal = _1.WeekDonationCrystal;
		}
		if (_1.WeekDonationItem != 0)
		{
			WeekDonationItem = _1.WeekDonationItem;
		}
		if (_1.GuildBattleWeekScore != 0)
		{
			GuildBattleWeekScore = _1.GuildBattleWeekScore;
		}
		if (_1.GuildBattleSeasonScore != 0)
		{
			GuildBattleSeasonScore = _1.GuildBattleSeasonScore;
		}
		if (_1.GuildBattleStageBattleTimes != 0)
		{
			GuildBattleStageBattleTimes = _1.GuildBattleStageBattleTimes;
		}
		if (_1.GuildBattleSeasonBattleTimes != 0)
		{
			GuildBattleSeasonBattleTimes = _1.GuildBattleSeasonBattleTimes;
		}
		if (_1.IsJoinCurrentStage)
		{
			IsJoinCurrentStage = _1.IsJoinCurrentStage;
		}
		if (_1.IsUrgeAttack)
		{
			IsUrgeAttack = _1.IsUrgeAttack;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 10u:
				UserId = _1.ReadString();
				break;
			case 16u:
				EnergyConsume = _1.ReadInt32();
				break;
			case 32u:
				Title = _1.ReadInt32();
				break;
			case 42u:
				if (Summary_ == null)
				{
					Summary_ = new ProUserSummary();
				}
				_1.ReadMessage(Summary_);
				break;
			case 48u:
				JoinTime = _1.ReadInt64();
				break;
			case 56u:
				WeekDonationCrystal = _1.ReadInt32();
				break;
			case 64u:
				WeekDonationItem = _1.ReadInt32();
				break;
			case 72u:
				GuildBattleWeekScore = _1.ReadInt32();
				break;
			case 80u:
				GuildBattleSeasonScore = _1.ReadInt32();
				break;
			case 88u:
				GuildBattleStageBattleTimes = _1.ReadInt32();
				break;
			case 96u:
				GuildBattleSeasonBattleTimes = _1.ReadInt32();
				break;
			case 104u:
				IsJoinCurrentStage = _1.ReadBool();
				break;
			case 112u:
				IsUrgeAttack = _1.ReadBool();
				break;
			}
		}
	}
}
