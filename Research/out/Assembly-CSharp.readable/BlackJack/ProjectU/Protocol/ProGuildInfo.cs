using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildInfo : IMessage<ProGuildInfo>, IMessage, IEquatable<ProGuildInfo>, IDeepCloneable<ProGuildInfo>
{
	private static readonly MessageParser<ProGuildInfo> _parser = new MessageParser<ProGuildInfo>(() => new ProGuildInfo());

	private UnknownFieldSet _unknownFields;

	public const int BasicInfoFieldNumber = 1;

	private ProGuildBasicInfo BasicInfo_;

	public const int MembersInfoFieldNumber = 2;

	private ProGuildMemberDSInfo MembersInfo_;

	public const int MomentDSInfoFieldNumber = 3;

	private ProGuildMomentDSInfo MomentDSInfo_;

	public const int MissionDSInfoFieldNumber = 4;

	private ProGuildMissionDSInfo MissionDSInfo_;

	public const int LogDSInfoFieldNumber = 5;

	private ProGuildLogDSInfo LogDSInfo_;

	public const int ActivityDSInfoFieldNumber = 6;

	private ProGuildActivityDSInfo ActivityDSInfo_;

	public const int OperationalActivityDSInfoFieldNumber = 7;

	private ProGuildOperationalActivityDSInfo OperationalActivityDSInfo_;

	public const int GuildTalentDSInfoFieldNumber = 8;

	private ProGuildTalentDSInfo GuildTalentDSInfo_;

	public const int ExpeditionTeamDSInfoFieldNumber = 9;

	private ProGuildExpeditionTeamDSInfo ExpeditionTeamDSInfo_;

	public const int BattleDSInfoFieldNumber = 10;

	private ProGuildBattleDSInfo BattleDSInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProGuildBasicInfo BasicInfo
	{
		get
		{
			return BasicInfo_;
		}
		set
		{
			BasicInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildMemberDSInfo MembersInfo
	{
		get
		{
			return MembersInfo_;
		}
		set
		{
			MembersInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildMomentDSInfo MomentDSInfo
	{
		get
		{
			return MomentDSInfo_;
		}
		set
		{
			MomentDSInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildMissionDSInfo MissionDSInfo
	{
		get
		{
			return MissionDSInfo_;
		}
		set
		{
			MissionDSInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildLogDSInfo LogDSInfo
	{
		get
		{
			return LogDSInfo_;
		}
		set
		{
			LogDSInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildActivityDSInfo ActivityDSInfo
	{
		get
		{
			return ActivityDSInfo_;
		}
		set
		{
			ActivityDSInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildOperationalActivityDSInfo OperationalActivityDSInfo
	{
		get
		{
			return OperationalActivityDSInfo_;
		}
		set
		{
			OperationalActivityDSInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildTalentDSInfo GuildTalentDSInfo
	{
		get
		{
			return GuildTalentDSInfo_;
		}
		set
		{
			GuildTalentDSInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildExpeditionTeamDSInfo ExpeditionTeamDSInfo
	{
		get
		{
			return ExpeditionTeamDSInfo_;
		}
		set
		{
			ExpeditionTeamDSInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleDSInfo BattleDSInfo
	{
		get
		{
			return BattleDSInfo_;
		}
		set
		{
			BattleDSInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildInfo(ProGuildInfo p1)
		: this()
	{
		BasicInfo_ = ((p1.BasicInfo_ != null) ? p1.BasicInfo_.Clone() : null);
		MembersInfo_ = ((p1.MembersInfo_ != null) ? p1.MembersInfo_.Clone() : null);
		MomentDSInfo_ = ((p1.MomentDSInfo_ != null) ? p1.MomentDSInfo_.Clone() : null);
		MissionDSInfo_ = ((p1.MissionDSInfo_ != null) ? p1.MissionDSInfo_.Clone() : null);
		LogDSInfo_ = ((p1.LogDSInfo_ != null) ? p1.LogDSInfo_.Clone() : null);
		ActivityDSInfo_ = ((p1.ActivityDSInfo_ != null) ? p1.ActivityDSInfo_.Clone() : null);
		OperationalActivityDSInfo_ = ((p1.OperationalActivityDSInfo_ != null) ? p1.OperationalActivityDSInfo_.Clone() : null);
		GuildTalentDSInfo_ = ((p1.GuildTalentDSInfo_ != null) ? p1.GuildTalentDSInfo_.Clone() : null);
		ExpeditionTeamDSInfo_ = ((p1.ExpeditionTeamDSInfo_ != null) ? p1.ExpeditionTeamDSInfo_.Clone() : null);
		BattleDSInfo_ = ((p1.BattleDSInfo_ != null) ? p1.BattleDSInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildInfo Clone()
	{
		return new ProGuildInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(BasicInfo, p1.BasicInfo))
		{
			return false;
		}
		if (!object.Equals(MembersInfo, p1.MembersInfo))
		{
			return false;
		}
		if (!object.Equals(MomentDSInfo, p1.MomentDSInfo))
		{
			return false;
		}
		if (!object.Equals(MissionDSInfo, p1.MissionDSInfo))
		{
			return false;
		}
		if (!object.Equals(LogDSInfo, p1.LogDSInfo))
		{
			return false;
		}
		if (!object.Equals(ActivityDSInfo, p1.ActivityDSInfo))
		{
			return false;
		}
		if (!object.Equals(OperationalActivityDSInfo, p1.OperationalActivityDSInfo))
		{
			return false;
		}
		if (!object.Equals(GuildTalentDSInfo, p1.GuildTalentDSInfo))
		{
			return false;
		}
		if (!object.Equals(ExpeditionTeamDSInfo, p1.ExpeditionTeamDSInfo))
		{
			return false;
		}
		if (!object.Equals(BattleDSInfo, p1.BattleDSInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BasicInfo_ != null)
		{
			num ^= BasicInfo.GetHashCode();
		}
		if (MembersInfo_ != null)
		{
			num ^= MembersInfo.GetHashCode();
		}
		if (MomentDSInfo_ != null)
		{
			num ^= MomentDSInfo.GetHashCode();
		}
		if (MissionDSInfo_ != null)
		{
			num ^= MissionDSInfo.GetHashCode();
		}
		if (LogDSInfo_ != null)
		{
			num ^= LogDSInfo.GetHashCode();
		}
		if (ActivityDSInfo_ != null)
		{
			num ^= ActivityDSInfo.GetHashCode();
		}
		if (OperationalActivityDSInfo_ != null)
		{
			num ^= OperationalActivityDSInfo.GetHashCode();
		}
		if (GuildTalentDSInfo_ != null)
		{
			num ^= GuildTalentDSInfo.GetHashCode();
		}
		if (ExpeditionTeamDSInfo_ != null)
		{
			num ^= ExpeditionTeamDSInfo.GetHashCode();
		}
		if (BattleDSInfo_ != null)
		{
			num ^= BattleDSInfo.GetHashCode();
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
		if (BasicInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(BasicInfo);
		}
		if (MembersInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(MembersInfo);
		}
		if (MomentDSInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(MomentDSInfo);
		}
		if (MissionDSInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(MissionDSInfo);
		}
		if (LogDSInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(LogDSInfo);
		}
		if (ActivityDSInfo_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(ActivityDSInfo);
		}
		if (OperationalActivityDSInfo_ != null)
		{
			p1.WriteRawTag(58);
			p1.WriteMessage(OperationalActivityDSInfo);
		}
		if (GuildTalentDSInfo_ != null)
		{
			p1.WriteRawTag(66);
			p1.WriteMessage(GuildTalentDSInfo);
		}
		if (ExpeditionTeamDSInfo_ != null)
		{
			p1.WriteRawTag(74);
			p1.WriteMessage(ExpeditionTeamDSInfo);
		}
		if (BattleDSInfo_ != null)
		{
			p1.WriteRawTag(82);
			p1.WriteMessage(BattleDSInfo);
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
		if (BasicInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BasicInfo);
		}
		if (MembersInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MembersInfo);
		}
		if (MomentDSInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MomentDSInfo);
		}
		if (MissionDSInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MissionDSInfo);
		}
		if (LogDSInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LogDSInfo);
		}
		if (ActivityDSInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ActivityDSInfo);
		}
		if (OperationalActivityDSInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OperationalActivityDSInfo);
		}
		if (GuildTalentDSInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GuildTalentDSInfo);
		}
		if (ExpeditionTeamDSInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ExpeditionTeamDSInfo);
		}
		if (BattleDSInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleDSInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.BasicInfo_ != null)
		{
			if (BasicInfo_ == null)
			{
				BasicInfo_ = new ProGuildBasicInfo();
			}
			BasicInfo.MergeFrom(p1.BasicInfo);
		}
		if (p1.MembersInfo_ != null)
		{
			if (MembersInfo_ == null)
			{
				MembersInfo_ = new ProGuildMemberDSInfo();
			}
			MembersInfo.MergeFrom(p1.MembersInfo);
		}
		if (p1.MomentDSInfo_ != null)
		{
			if (MomentDSInfo_ == null)
			{
				MomentDSInfo_ = new ProGuildMomentDSInfo();
			}
			MomentDSInfo.MergeFrom(p1.MomentDSInfo);
		}
		if (p1.MissionDSInfo_ != null)
		{
			if (MissionDSInfo_ == null)
			{
				MissionDSInfo_ = new ProGuildMissionDSInfo();
			}
			MissionDSInfo.MergeFrom(p1.MissionDSInfo);
		}
		if (p1.LogDSInfo_ != null)
		{
			if (LogDSInfo_ == null)
			{
				LogDSInfo_ = new ProGuildLogDSInfo();
			}
			LogDSInfo.MergeFrom(p1.LogDSInfo);
		}
		if (p1.ActivityDSInfo_ != null)
		{
			if (ActivityDSInfo_ == null)
			{
				ActivityDSInfo_ = new ProGuildActivityDSInfo();
			}
			ActivityDSInfo.MergeFrom(p1.ActivityDSInfo);
		}
		if (p1.OperationalActivityDSInfo_ != null)
		{
			if (OperationalActivityDSInfo_ == null)
			{
				OperationalActivityDSInfo_ = new ProGuildOperationalActivityDSInfo();
			}
			OperationalActivityDSInfo.MergeFrom(p1.OperationalActivityDSInfo);
		}
		if (p1.GuildTalentDSInfo_ != null)
		{
			if (GuildTalentDSInfo_ == null)
			{
				GuildTalentDSInfo_ = new ProGuildTalentDSInfo();
			}
			GuildTalentDSInfo.MergeFrom(p1.GuildTalentDSInfo);
		}
		if (p1.ExpeditionTeamDSInfo_ != null)
		{
			if (ExpeditionTeamDSInfo_ == null)
			{
				ExpeditionTeamDSInfo_ = new ProGuildExpeditionTeamDSInfo();
			}
			ExpeditionTeamDSInfo.MergeFrom(p1.ExpeditionTeamDSInfo);
		}
		if (p1.BattleDSInfo_ != null)
		{
			if (BattleDSInfo_ == null)
			{
				BattleDSInfo_ = new ProGuildBattleDSInfo();
			}
			BattleDSInfo.MergeFrom(p1.BattleDSInfo);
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
				if (BasicInfo_ == null)
				{
					BasicInfo_ = new ProGuildBasicInfo();
				}
				p1.ReadMessage(BasicInfo_);
				break;
			case 18u:
				if (MembersInfo_ == null)
				{
					MembersInfo_ = new ProGuildMemberDSInfo();
				}
				p1.ReadMessage(MembersInfo_);
				break;
			case 26u:
				if (MomentDSInfo_ == null)
				{
					MomentDSInfo_ = new ProGuildMomentDSInfo();
				}
				p1.ReadMessage(MomentDSInfo_);
				break;
			case 34u:
				if (MissionDSInfo_ == null)
				{
					MissionDSInfo_ = new ProGuildMissionDSInfo();
				}
				p1.ReadMessage(MissionDSInfo_);
				break;
			case 42u:
				if (LogDSInfo_ == null)
				{
					LogDSInfo_ = new ProGuildLogDSInfo();
				}
				p1.ReadMessage(LogDSInfo_);
				break;
			case 50u:
				if (ActivityDSInfo_ == null)
				{
					ActivityDSInfo_ = new ProGuildActivityDSInfo();
				}
				p1.ReadMessage(ActivityDSInfo_);
				break;
			case 58u:
				if (OperationalActivityDSInfo_ == null)
				{
					OperationalActivityDSInfo_ = new ProGuildOperationalActivityDSInfo();
				}
				p1.ReadMessage(OperationalActivityDSInfo_);
				break;
			case 66u:
				if (GuildTalentDSInfo_ == null)
				{
					GuildTalentDSInfo_ = new ProGuildTalentDSInfo();
				}
				p1.ReadMessage(GuildTalentDSInfo_);
				break;
			case 74u:
				if (ExpeditionTeamDSInfo_ == null)
				{
					ExpeditionTeamDSInfo_ = new ProGuildExpeditionTeamDSInfo();
				}
				p1.ReadMessage(ExpeditionTeamDSInfo_);
				break;
			case 82u:
				if (BattleDSInfo_ == null)
				{
					BattleDSInfo_ = new ProGuildBattleDSInfo();
				}
				p1.ReadMessage(BattleDSInfo_);
				break;
			}
		}
	}
}
