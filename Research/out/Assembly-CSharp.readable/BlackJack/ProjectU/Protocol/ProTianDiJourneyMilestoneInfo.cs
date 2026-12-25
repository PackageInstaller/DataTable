using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTianDiJourneyMilestoneInfo : IMessage<ProTianDiJourneyMilestoneInfo>, IMessage, IEquatable<ProTianDiJourneyMilestoneInfo>, IDeepCloneable<ProTianDiJourneyMilestoneInfo>
{
	private static readonly MessageParser<ProTianDiJourneyMilestoneInfo> _parser = new MessageParser<ProTianDiJourneyMilestoneInfo>(() => new ProTianDiJourneyMilestoneInfo());

	private UnknownFieldSet _unknownFields;

	public const int MilestoneItemsFieldNumber = 1;

	private static readonly FieldCodec<ProTianDiJourneyMilestoneItemInfo> _repeated_MilestoneItems_codec = FieldCodec.ForMessage(10u, ProTianDiJourneyMilestoneItemInfo.Parser);

	private readonly RepeatedField<ProTianDiJourneyMilestoneItemInfo> MilestoneItems_ = new RepeatedField<ProTianDiJourneyMilestoneItemInfo>();

	public const int ParticipatedActivityRecordsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_ParticipatedActivityRecords_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> ParticipatedActivityRecords_ = new RepeatedField<int>();

	public const int ActivityHistoryFieldNumber = 3;

	private static readonly FieldCodec<ProTianDiJourneyActivityHistory> _repeated_ActivityHistory_codec = FieldCodec.ForMessage(26u, ProTianDiJourneyActivityHistory.Parser);

	private readonly RepeatedField<ProTianDiJourneyActivityHistory> ActivityHistory_ = new RepeatedField<ProTianDiJourneyActivityHistory>();

	public const int ClimbTowerHistroyListFieldNumber = 4;

	private static readonly FieldCodec<ProTianDiJourneyClimbTowerRecord> _repeated_ClimbTowerHistroyList_codec = FieldCodec.ForMessage(34u, ProTianDiJourneyClimbTowerRecord.Parser);

	private readonly RepeatedField<ProTianDiJourneyClimbTowerRecord> ClimbTowerHistroyList_ = new RepeatedField<ProTianDiJourneyClimbTowerRecord>();

	public const int AbyssChallengeHardItemsFieldNumber = 5;

	private static readonly FieldCodec<ProTianDiJourneyAbyssChallengeHardItem> _repeated_AbyssChallengeHardItems_codec = FieldCodec.ForMessage(42u, ProTianDiJourneyAbyssChallengeHardItem.Parser);

	private readonly RepeatedField<ProTianDiJourneyAbyssChallengeHardItem> AbyssChallengeHardItems_ = new RepeatedField<ProTianDiJourneyAbyssChallengeHardItem>();

	public const int SBSectSeasonRecordsFieldNumber = 6;

	private static readonly FieldCodec<ProTianDiJourneySBSectSeasonRecord> _repeated_SBSectSeasonRecords_codec = FieldCodec.ForMessage(50u, ProTianDiJourneySBSectSeasonRecord.Parser);

	private readonly RepeatedField<ProTianDiJourneySBSectSeasonRecord> SBSectSeasonRecords_ = new RepeatedField<ProTianDiJourneySBSectSeasonRecord>();

	public const int GDTribulationRecordsFieldNumber = 7;

	private static readonly FieldCodec<ProTianDiJourneyGDTribulationBossRecord> _repeated_GDTribulationRecords_codec = FieldCodec.ForMessage(58u, ProTianDiJourneyGDTribulationBossRecord.Parser);

	private readonly RepeatedField<ProTianDiJourneyGDTribulationBossRecord> GDTribulationRecords_ = new RepeatedField<ProTianDiJourneyGDTribulationBossRecord>();

	[DebuggerNonUserCode]
	public static MessageParser<ProTianDiJourneyMilestoneInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TianDiJourneyReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProTianDiJourneyMilestoneItemInfo> MilestoneItems => MilestoneItems_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ParticipatedActivityRecords => ParticipatedActivityRecords_;

	[DebuggerNonUserCode]
	public RepeatedField<ProTianDiJourneyActivityHistory> ActivityHistory => ActivityHistory_;

	[DebuggerNonUserCode]
	public RepeatedField<ProTianDiJourneyClimbTowerRecord> ClimbTowerHistroyList => ClimbTowerHistroyList_;

	[DebuggerNonUserCode]
	public RepeatedField<ProTianDiJourneyAbyssChallengeHardItem> AbyssChallengeHardItems => AbyssChallengeHardItems_;

	[DebuggerNonUserCode]
	public RepeatedField<ProTianDiJourneySBSectSeasonRecord> SBSectSeasonRecords => SBSectSeasonRecords_;

	[DebuggerNonUserCode]
	public RepeatedField<ProTianDiJourneyGDTribulationBossRecord> GDTribulationRecords => GDTribulationRecords_;

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneInfo(ProTianDiJourneyMilestoneInfo p1)
		: this()
	{
		MilestoneItems_ = p1.MilestoneItems_.Clone();
		ParticipatedActivityRecords_ = p1.ParticipatedActivityRecords_.Clone();
		ActivityHistory_ = p1.ActivityHistory_.Clone();
		ClimbTowerHistroyList_ = p1.ClimbTowerHistroyList_.Clone();
		AbyssChallengeHardItems_ = p1.AbyssChallengeHardItems_.Clone();
		SBSectSeasonRecords_ = p1.SBSectSeasonRecords_.Clone();
		GDTribulationRecords_ = p1.GDTribulationRecords_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneInfo Clone()
	{
		return new ProTianDiJourneyMilestoneInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTianDiJourneyMilestoneInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyMilestoneInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!MilestoneItems_.Equals(p1.MilestoneItems_))
		{
			return false;
		}
		if (!ParticipatedActivityRecords_.Equals(p1.ParticipatedActivityRecords_))
		{
			return false;
		}
		if (!ActivityHistory_.Equals(p1.ActivityHistory_))
		{
			return false;
		}
		if (!ClimbTowerHistroyList_.Equals(p1.ClimbTowerHistroyList_))
		{
			return false;
		}
		if (!AbyssChallengeHardItems_.Equals(p1.AbyssChallengeHardItems_))
		{
			return false;
		}
		if (!SBSectSeasonRecords_.Equals(p1.SBSectSeasonRecords_))
		{
			return false;
		}
		if (!GDTribulationRecords_.Equals(p1.GDTribulationRecords_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MilestoneItems_.GetHashCode();
		num ^= ParticipatedActivityRecords_.GetHashCode();
		num ^= ActivityHistory_.GetHashCode();
		num ^= ClimbTowerHistroyList_.GetHashCode();
		num ^= AbyssChallengeHardItems_.GetHashCode();
		num ^= SBSectSeasonRecords_.GetHashCode();
		num ^= GDTribulationRecords_.GetHashCode();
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
		MilestoneItems_.WriteTo(p1, _repeated_MilestoneItems_codec);
		ParticipatedActivityRecords_.WriteTo(p1, _repeated_ParticipatedActivityRecords_codec);
		ActivityHistory_.WriteTo(p1, _repeated_ActivityHistory_codec);
		ClimbTowerHistroyList_.WriteTo(p1, _repeated_ClimbTowerHistroyList_codec);
		AbyssChallengeHardItems_.WriteTo(p1, _repeated_AbyssChallengeHardItems_codec);
		SBSectSeasonRecords_.WriteTo(p1, _repeated_SBSectSeasonRecords_codec);
		GDTribulationRecords_.WriteTo(p1, _repeated_GDTribulationRecords_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += MilestoneItems_.CalculateSize(_repeated_MilestoneItems_codec);
		num += ParticipatedActivityRecords_.CalculateSize(_repeated_ParticipatedActivityRecords_codec);
		num += ActivityHistory_.CalculateSize(_repeated_ActivityHistory_codec);
		num += ClimbTowerHistroyList_.CalculateSize(_repeated_ClimbTowerHistroyList_codec);
		num += AbyssChallengeHardItems_.CalculateSize(_repeated_AbyssChallengeHardItems_codec);
		num += SBSectSeasonRecords_.CalculateSize(_repeated_SBSectSeasonRecords_codec);
		num += GDTribulationRecords_.CalculateSize(_repeated_GDTribulationRecords_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTianDiJourneyMilestoneInfo p1)
	{
		if (p1 != null)
		{
			MilestoneItems_.Add(p1.MilestoneItems_);
			ParticipatedActivityRecords_.Add(p1.ParticipatedActivityRecords_);
			ActivityHistory_.Add(p1.ActivityHistory_);
			ClimbTowerHistroyList_.Add(p1.ClimbTowerHistroyList_);
			AbyssChallengeHardItems_.Add(p1.AbyssChallengeHardItems_);
			SBSectSeasonRecords_.Add(p1.SBSectSeasonRecords_);
			GDTribulationRecords_.Add(p1.GDTribulationRecords_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				MilestoneItems_.AddEntriesFrom(p1, _repeated_MilestoneItems_codec);
				break;
			case 16u:
			case 18u:
				ParticipatedActivityRecords_.AddEntriesFrom(p1, _repeated_ParticipatedActivityRecords_codec);
				break;
			case 26u:
				ActivityHistory_.AddEntriesFrom(p1, _repeated_ActivityHistory_codec);
				break;
			case 34u:
				ClimbTowerHistroyList_.AddEntriesFrom(p1, _repeated_ClimbTowerHistroyList_codec);
				break;
			case 42u:
				AbyssChallengeHardItems_.AddEntriesFrom(p1, _repeated_AbyssChallengeHardItems_codec);
				break;
			case 50u:
				SBSectSeasonRecords_.AddEntriesFrom(p1, _repeated_SBSectSeasonRecords_codec);
				break;
			case 58u:
				GDTribulationRecords_.AddEntriesFrom(p1, _repeated_GDTribulationRecords_codec);
				break;
			}
		}
	}
}
