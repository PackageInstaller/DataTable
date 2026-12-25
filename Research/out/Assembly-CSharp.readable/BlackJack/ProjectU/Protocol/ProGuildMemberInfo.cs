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
	public ProGuildMemberInfo(ProGuildMemberInfo p1)
		: this()
	{
		UserId_ = p1.UserId_;
		EnergyConsume_ = p1.EnergyConsume_;
		Title_ = p1.Title_;
		Summary_ = ((p1.Summary_ != null) ? p1.Summary_.Clone() : null);
		JoinTime_ = p1.JoinTime_;
		WeekDonationCrystal_ = p1.WeekDonationCrystal_;
		WeekDonationItem_ = p1.WeekDonationItem_;
		GuildBattleWeekScore_ = p1.GuildBattleWeekScore_;
		GuildBattleSeasonScore_ = p1.GuildBattleSeasonScore_;
		GuildBattleStageBattleTimes_ = p1.GuildBattleStageBattleTimes_;
		GuildBattleSeasonBattleTimes_ = p1.GuildBattleSeasonBattleTimes_;
		IsJoinCurrentStage_ = p1.IsJoinCurrentStage_;
		IsUrgeAttack_ = p1.IsUrgeAttack_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildMemberInfo Clone()
	{
		return new ProGuildMemberInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildMemberInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildMemberInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (EnergyConsume != p1.EnergyConsume)
		{
			return false;
		}
		if (Title != p1.Title)
		{
			return false;
		}
		if (!object.Equals(Summary, p1.Summary))
		{
			return false;
		}
		if (JoinTime != p1.JoinTime)
		{
			return false;
		}
		if (WeekDonationCrystal != p1.WeekDonationCrystal)
		{
			return false;
		}
		if (WeekDonationItem != p1.WeekDonationItem)
		{
			return false;
		}
		if (GuildBattleWeekScore != p1.GuildBattleWeekScore)
		{
			return false;
		}
		if (GuildBattleSeasonScore != p1.GuildBattleSeasonScore)
		{
			return false;
		}
		if (GuildBattleStageBattleTimes != p1.GuildBattleStageBattleTimes)
		{
			return false;
		}
		if (GuildBattleSeasonBattleTimes != p1.GuildBattleSeasonBattleTimes)
		{
			return false;
		}
		if (IsJoinCurrentStage != p1.IsJoinCurrentStage)
		{
			return false;
		}
		if (IsUrgeAttack != p1.IsUrgeAttack)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(UserId);
		}
		if (EnergyConsume != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EnergyConsume);
		}
		if (Title != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Title);
		}
		if (Summary_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(Summary);
		}
		if (JoinTime != 0L)
		{
			p1.WriteRawTag(48);
			p1.WriteInt64(JoinTime);
		}
		if (WeekDonationCrystal != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(WeekDonationCrystal);
		}
		if (WeekDonationItem != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(WeekDonationItem);
		}
		if (GuildBattleWeekScore != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(GuildBattleWeekScore);
		}
		if (GuildBattleSeasonScore != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(GuildBattleSeasonScore);
		}
		if (GuildBattleStageBattleTimes != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(GuildBattleStageBattleTimes);
		}
		if (GuildBattleSeasonBattleTimes != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(GuildBattleSeasonBattleTimes);
		}
		if (IsJoinCurrentStage)
		{
			p1.WriteRawTag(104);
			p1.WriteBool(IsJoinCurrentStage);
		}
		if (IsUrgeAttack)
		{
			p1.WriteRawTag(112);
			p1.WriteBool(IsUrgeAttack);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProGuildMemberInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.UserId.Length != 0)
		{
			UserId = p1.UserId;
		}
		if (p1.EnergyConsume != 0)
		{
			EnergyConsume = p1.EnergyConsume;
		}
		if (p1.Title != 0)
		{
			Title = p1.Title;
		}
		if (p1.Summary_ != null)
		{
			if (Summary_ == null)
			{
				Summary_ = new ProUserSummary();
			}
			Summary.MergeFrom(p1.Summary);
		}
		if (p1.JoinTime != 0L)
		{
			JoinTime = p1.JoinTime;
		}
		if (p1.WeekDonationCrystal != 0)
		{
			WeekDonationCrystal = p1.WeekDonationCrystal;
		}
		if (p1.WeekDonationItem != 0)
		{
			WeekDonationItem = p1.WeekDonationItem;
		}
		if (p1.GuildBattleWeekScore != 0)
		{
			GuildBattleWeekScore = p1.GuildBattleWeekScore;
		}
		if (p1.GuildBattleSeasonScore != 0)
		{
			GuildBattleSeasonScore = p1.GuildBattleSeasonScore;
		}
		if (p1.GuildBattleStageBattleTimes != 0)
		{
			GuildBattleStageBattleTimes = p1.GuildBattleStageBattleTimes;
		}
		if (p1.GuildBattleSeasonBattleTimes != 0)
		{
			GuildBattleSeasonBattleTimes = p1.GuildBattleSeasonBattleTimes;
		}
		if (p1.IsJoinCurrentStage)
		{
			IsJoinCurrentStage = p1.IsJoinCurrentStage;
		}
		if (p1.IsUrgeAttack)
		{
			IsUrgeAttack = p1.IsUrgeAttack;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 10u:
				UserId = p1.ReadString();
				break;
			case 16u:
				EnergyConsume = p1.ReadInt32();
				break;
			case 32u:
				Title = p1.ReadInt32();
				break;
			case 42u:
				if (Summary_ == null)
				{
					Summary_ = new ProUserSummary();
				}
				p1.ReadMessage(Summary_);
				break;
			case 48u:
				JoinTime = p1.ReadInt64();
				break;
			case 56u:
				WeekDonationCrystal = p1.ReadInt32();
				break;
			case 64u:
				WeekDonationItem = p1.ReadInt32();
				break;
			case 72u:
				GuildBattleWeekScore = p1.ReadInt32();
				break;
			case 80u:
				GuildBattleSeasonScore = p1.ReadInt32();
				break;
			case 88u:
				GuildBattleStageBattleTimes = p1.ReadInt32();
				break;
			case 96u:
				GuildBattleSeasonBattleTimes = p1.ReadInt32();
				break;
			case 104u:
				IsJoinCurrentStage = p1.ReadBool();
				break;
			case 112u:
				IsUrgeAttack = p1.ReadBool();
				break;
			}
		}
	}
}
