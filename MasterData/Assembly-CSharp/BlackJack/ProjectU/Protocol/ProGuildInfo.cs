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
	public ProGuildInfo(ProGuildInfo _1)
		: this()
	{
		BasicInfo_ = ((_1.BasicInfo_ != null) ? _1.BasicInfo_.Clone() : null);
		MembersInfo_ = ((_1.MembersInfo_ != null) ? _1.MembersInfo_.Clone() : null);
		MomentDSInfo_ = ((_1.MomentDSInfo_ != null) ? _1.MomentDSInfo_.Clone() : null);
		MissionDSInfo_ = ((_1.MissionDSInfo_ != null) ? _1.MissionDSInfo_.Clone() : null);
		LogDSInfo_ = ((_1.LogDSInfo_ != null) ? _1.LogDSInfo_.Clone() : null);
		ActivityDSInfo_ = ((_1.ActivityDSInfo_ != null) ? _1.ActivityDSInfo_.Clone() : null);
		OperationalActivityDSInfo_ = ((_1.OperationalActivityDSInfo_ != null) ? _1.OperationalActivityDSInfo_.Clone() : null);
		GuildTalentDSInfo_ = ((_1.GuildTalentDSInfo_ != null) ? _1.GuildTalentDSInfo_.Clone() : null);
		ExpeditionTeamDSInfo_ = ((_1.ExpeditionTeamDSInfo_ != null) ? _1.ExpeditionTeamDSInfo_.Clone() : null);
		BattleDSInfo_ = ((_1.BattleDSInfo_ != null) ? _1.BattleDSInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildInfo Clone()
	{
		return new ProGuildInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(BasicInfo, _1.BasicInfo))
		{
			return false;
		}
		if (!object.Equals(MembersInfo, _1.MembersInfo))
		{
			return false;
		}
		if (!object.Equals(MomentDSInfo, _1.MomentDSInfo))
		{
			return false;
		}
		if (!object.Equals(MissionDSInfo, _1.MissionDSInfo))
		{
			return false;
		}
		if (!object.Equals(LogDSInfo, _1.LogDSInfo))
		{
			return false;
		}
		if (!object.Equals(ActivityDSInfo, _1.ActivityDSInfo))
		{
			return false;
		}
		if (!object.Equals(OperationalActivityDSInfo, _1.OperationalActivityDSInfo))
		{
			return false;
		}
		if (!object.Equals(GuildTalentDSInfo, _1.GuildTalentDSInfo))
		{
			return false;
		}
		if (!object.Equals(ExpeditionTeamDSInfo, _1.ExpeditionTeamDSInfo))
		{
			return false;
		}
		if (!object.Equals(BattleDSInfo, _1.BattleDSInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (BasicInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(BasicInfo);
		}
		if (MembersInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(MembersInfo);
		}
		if (MomentDSInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(MomentDSInfo);
		}
		if (MissionDSInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(MissionDSInfo);
		}
		if (LogDSInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(LogDSInfo);
		}
		if (ActivityDSInfo_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(ActivityDSInfo);
		}
		if (OperationalActivityDSInfo_ != null)
		{
			_1.WriteRawTag(58);
			_1.WriteMessage(OperationalActivityDSInfo);
		}
		if (GuildTalentDSInfo_ != null)
		{
			_1.WriteRawTag(66);
			_1.WriteMessage(GuildTalentDSInfo);
		}
		if (ExpeditionTeamDSInfo_ != null)
		{
			_1.WriteRawTag(74);
			_1.WriteMessage(ExpeditionTeamDSInfo);
		}
		if (BattleDSInfo_ != null)
		{
			_1.WriteRawTag(82);
			_1.WriteMessage(BattleDSInfo);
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
	public void MergeFrom(ProGuildInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BasicInfo_ != null)
		{
			if (BasicInfo_ == null)
			{
				BasicInfo_ = new ProGuildBasicInfo();
			}
			BasicInfo.MergeFrom(_1.BasicInfo);
		}
		if (_1.MembersInfo_ != null)
		{
			if (MembersInfo_ == null)
			{
				MembersInfo_ = new ProGuildMemberDSInfo();
			}
			MembersInfo.MergeFrom(_1.MembersInfo);
		}
		if (_1.MomentDSInfo_ != null)
		{
			if (MomentDSInfo_ == null)
			{
				MomentDSInfo_ = new ProGuildMomentDSInfo();
			}
			MomentDSInfo.MergeFrom(_1.MomentDSInfo);
		}
		if (_1.MissionDSInfo_ != null)
		{
			if (MissionDSInfo_ == null)
			{
				MissionDSInfo_ = new ProGuildMissionDSInfo();
			}
			MissionDSInfo.MergeFrom(_1.MissionDSInfo);
		}
		if (_1.LogDSInfo_ != null)
		{
			if (LogDSInfo_ == null)
			{
				LogDSInfo_ = new ProGuildLogDSInfo();
			}
			LogDSInfo.MergeFrom(_1.LogDSInfo);
		}
		if (_1.ActivityDSInfo_ != null)
		{
			if (ActivityDSInfo_ == null)
			{
				ActivityDSInfo_ = new ProGuildActivityDSInfo();
			}
			ActivityDSInfo.MergeFrom(_1.ActivityDSInfo);
		}
		if (_1.OperationalActivityDSInfo_ != null)
		{
			if (OperationalActivityDSInfo_ == null)
			{
				OperationalActivityDSInfo_ = new ProGuildOperationalActivityDSInfo();
			}
			OperationalActivityDSInfo.MergeFrom(_1.OperationalActivityDSInfo);
		}
		if (_1.GuildTalentDSInfo_ != null)
		{
			if (GuildTalentDSInfo_ == null)
			{
				GuildTalentDSInfo_ = new ProGuildTalentDSInfo();
			}
			GuildTalentDSInfo.MergeFrom(_1.GuildTalentDSInfo);
		}
		if (_1.ExpeditionTeamDSInfo_ != null)
		{
			if (ExpeditionTeamDSInfo_ == null)
			{
				ExpeditionTeamDSInfo_ = new ProGuildExpeditionTeamDSInfo();
			}
			ExpeditionTeamDSInfo.MergeFrom(_1.ExpeditionTeamDSInfo);
		}
		if (_1.BattleDSInfo_ != null)
		{
			if (BattleDSInfo_ == null)
			{
				BattleDSInfo_ = new ProGuildBattleDSInfo();
			}
			BattleDSInfo.MergeFrom(_1.BattleDSInfo);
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
				if (BasicInfo_ == null)
				{
					BasicInfo_ = new ProGuildBasicInfo();
				}
				_1.ReadMessage(BasicInfo_);
				break;
			case 18u:
				if (MembersInfo_ == null)
				{
					MembersInfo_ = new ProGuildMemberDSInfo();
				}
				_1.ReadMessage(MembersInfo_);
				break;
			case 26u:
				if (MomentDSInfo_ == null)
				{
					MomentDSInfo_ = new ProGuildMomentDSInfo();
				}
				_1.ReadMessage(MomentDSInfo_);
				break;
			case 34u:
				if (MissionDSInfo_ == null)
				{
					MissionDSInfo_ = new ProGuildMissionDSInfo();
				}
				_1.ReadMessage(MissionDSInfo_);
				break;
			case 42u:
				if (LogDSInfo_ == null)
				{
					LogDSInfo_ = new ProGuildLogDSInfo();
				}
				_1.ReadMessage(LogDSInfo_);
				break;
			case 50u:
				if (ActivityDSInfo_ == null)
				{
					ActivityDSInfo_ = new ProGuildActivityDSInfo();
				}
				_1.ReadMessage(ActivityDSInfo_);
				break;
			case 58u:
				if (OperationalActivityDSInfo_ == null)
				{
					OperationalActivityDSInfo_ = new ProGuildOperationalActivityDSInfo();
				}
				_1.ReadMessage(OperationalActivityDSInfo_);
				break;
			case 66u:
				if (GuildTalentDSInfo_ == null)
				{
					GuildTalentDSInfo_ = new ProGuildTalentDSInfo();
				}
				_1.ReadMessage(GuildTalentDSInfo_);
				break;
			case 74u:
				if (ExpeditionTeamDSInfo_ == null)
				{
					ExpeditionTeamDSInfo_ = new ProGuildExpeditionTeamDSInfo();
				}
				_1.ReadMessage(ExpeditionTeamDSInfo_);
				break;
			case 82u:
				if (BattleDSInfo_ == null)
				{
					BattleDSInfo_ = new ProGuildBattleDSInfo();
				}
				_1.ReadMessage(BattleDSInfo_);
				break;
			}
		}
	}
}
