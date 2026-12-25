using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFengShenRoundInfo : IMessage<ProFengShenRoundInfo>, IMessage, IEquatable<ProFengShenRoundInfo>, IDeepCloneable<ProFengShenRoundInfo>
{
	private static readonly MessageParser<ProFengShenRoundInfo> _parser = new MessageParser<ProFengShenRoundInfo>(() => new ProFengShenRoundInfo());

	private UnknownFieldSet _unknownFields;

	public const int RoundFieldNumber = 1;

	private int Round_;

	public const int LoopFieldNumber = 2;

	private int Loop_;

	public const int ScheduleFieldNumber = 3;

	private int Schedule_;

	public const int ChiefIdFieldNumber = 4;

	private int ChiefId_;

	public const int AssistIdFieldNumber = 5;

	private int AssistId_;

	public const int TeamLevelFieldNumber = 6;

	private int TeamLevel_;

	public const int ExpFieldNumber = 7;

	private int Exp_;

	public const int IsBattleWinFieldNumber = 8;

	private bool IsBattleWin_;

	public const int ActorsFieldNumber = 9;

	private static readonly FieldCodec<ProFengShenActorInfo> _repeated_Actors_codec = FieldCodec.ForMessage(74u, ProFengShenActorInfo.Parser);

	private readonly RepeatedField<ProFengShenActorInfo> Actors_ = new RepeatedField<ProFengShenActorInfo>();

	public const int SelectedFaBaoFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_SelectedFaBao_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> SelectedFaBao_ = new RepeatedField<int>();

	public const int GainedFaBaoFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_GainedFaBao_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> GainedFaBao_ = new RepeatedField<int>();

	public const int LearnedPracticeNodesFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_LearnedPracticeNodes_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> LearnedPracticeNodes_ = new RepeatedField<int>();

	public const int GoldFieldNumber = 13;

	private int Gold_;

	public const int DailyExtraAddGoldInfosFieldNumber = 14;

	private static readonly FieldCodec<ProFengShenDailyExtraAddGoldEffectInfo> _repeated_DailyExtraAddGoldInfos_codec = FieldCodec.ForMessage(114u, ProFengShenDailyExtraAddGoldEffectInfo.Parser);

	private readonly RepeatedField<ProFengShenDailyExtraAddGoldEffectInfo> DailyExtraAddGoldInfos_ = new RepeatedField<ProFengShenDailyExtraAddGoldEffectInfo>();

	public const int TrainingInfoFieldNumber = 15;

	private ProFengShenTrainingInfo TrainingInfo_;

	public const int BattleScheduleEventsFieldNumber = 16;

	private static readonly FieldCodec<ProFengShenBattleScheduleInfo> _repeated_BattleScheduleEvents_codec = FieldCodec.ForMessage(130u, ProFengShenBattleScheduleInfo.Parser);

	private readonly RepeatedField<ProFengShenBattleScheduleInfo> BattleScheduleEvents_ = new RepeatedField<ProFengShenBattleScheduleInfo>();

	public const int SelectedAssistsFieldNumber = 17;

	private static readonly FieldCodec<int> _repeated_SelectedAssists_codec = FieldCodec.ForInt32(138u);

	private readonly RepeatedField<int> SelectedAssists_ = new RepeatedField<int>();

	public const int MapEventsFieldNumber = 18;

	private static readonly FieldCodec<ProFengShenMapEventInfo> _repeated_MapEvents_codec = FieldCodec.ForMessage(146u, ProFengShenMapEventInfo.Parser);

	private readonly RepeatedField<ProFengShenMapEventInfo> MapEvents_ = new RepeatedField<ProFengShenMapEventInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProFengShenRoundInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Round
	{
		get
		{
			return Round_;
		}
		set
		{
			Round_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Loop
	{
		get
		{
			return Loop_;
		}
		set
		{
			Loop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Schedule
	{
		get
		{
			return Schedule_;
		}
		set
		{
			Schedule_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChiefId
	{
		get
		{
			return ChiefId_;
		}
		set
		{
			ChiefId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AssistId
	{
		get
		{
			return AssistId_;
		}
		set
		{
			AssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamLevel
	{
		get
		{
			return TeamLevel_;
		}
		set
		{
			TeamLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Exp
	{
		get
		{
			return Exp_;
		}
		set
		{
			Exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsBattleWin
	{
		get
		{
			return IsBattleWin_;
		}
		set
		{
			IsBattleWin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProFengShenActorInfo> Actors => Actors_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedFaBao => SelectedFaBao_;

	[DebuggerNonUserCode]
	public RepeatedField<int> GainedFaBao => GainedFaBao_;

	[DebuggerNonUserCode]
	public RepeatedField<int> LearnedPracticeNodes => LearnedPracticeNodes_;

	[DebuggerNonUserCode]
	public int Gold
	{
		get
		{
			return Gold_;
		}
		set
		{
			Gold_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProFengShenDailyExtraAddGoldEffectInfo> DailyExtraAddGoldInfos => DailyExtraAddGoldInfos_;

	[DebuggerNonUserCode]
	public ProFengShenTrainingInfo TrainingInfo
	{
		get
		{
			return TrainingInfo_;
		}
		set
		{
			TrainingInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProFengShenBattleScheduleInfo> BattleScheduleEvents => BattleScheduleEvents_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedAssists => SelectedAssists_;

	[DebuggerNonUserCode]
	public RepeatedField<ProFengShenMapEventInfo> MapEvents => MapEvents_;

	[DebuggerNonUserCode]
	public ProFengShenRoundInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFengShenRoundInfo(ProFengShenRoundInfo p1)
		: this()
	{
		Round_ = p1.Round_;
		Loop_ = p1.Loop_;
		Schedule_ = p1.Schedule_;
		ChiefId_ = p1.ChiefId_;
		AssistId_ = p1.AssistId_;
		TeamLevel_ = p1.TeamLevel_;
		Exp_ = p1.Exp_;
		IsBattleWin_ = p1.IsBattleWin_;
		Actors_ = p1.Actors_.Clone();
		SelectedFaBao_ = p1.SelectedFaBao_.Clone();
		GainedFaBao_ = p1.GainedFaBao_.Clone();
		LearnedPracticeNodes_ = p1.LearnedPracticeNodes_.Clone();
		Gold_ = p1.Gold_;
		DailyExtraAddGoldInfos_ = p1.DailyExtraAddGoldInfos_.Clone();
		TrainingInfo_ = ((p1.TrainingInfo_ != null) ? p1.TrainingInfo_.Clone() : null);
		BattleScheduleEvents_ = p1.BattleScheduleEvents_.Clone();
		SelectedAssists_ = p1.SelectedAssists_.Clone();
		MapEvents_ = p1.MapEvents_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFengShenRoundInfo Clone()
	{
		return new ProFengShenRoundInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFengShenRoundInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFengShenRoundInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Round != p1.Round)
		{
			return false;
		}
		if (Loop != p1.Loop)
		{
			return false;
		}
		if (Schedule != p1.Schedule)
		{
			return false;
		}
		if (ChiefId != p1.ChiefId)
		{
			return false;
		}
		if (AssistId != p1.AssistId)
		{
			return false;
		}
		if (TeamLevel != p1.TeamLevel)
		{
			return false;
		}
		if (Exp != p1.Exp)
		{
			return false;
		}
		if (IsBattleWin != p1.IsBattleWin)
		{
			return false;
		}
		if (!Actors_.Equals(p1.Actors_))
		{
			return false;
		}
		if (!SelectedFaBao_.Equals(p1.SelectedFaBao_))
		{
			return false;
		}
		if (!GainedFaBao_.Equals(p1.GainedFaBao_))
		{
			return false;
		}
		if (!LearnedPracticeNodes_.Equals(p1.LearnedPracticeNodes_))
		{
			return false;
		}
		if (Gold != p1.Gold)
		{
			return false;
		}
		if (!DailyExtraAddGoldInfos_.Equals(p1.DailyExtraAddGoldInfos_))
		{
			return false;
		}
		if (!object.Equals(TrainingInfo, p1.TrainingInfo))
		{
			return false;
		}
		if (!BattleScheduleEvents_.Equals(p1.BattleScheduleEvents_))
		{
			return false;
		}
		if (!SelectedAssists_.Equals(p1.SelectedAssists_))
		{
			return false;
		}
		if (!MapEvents_.Equals(p1.MapEvents_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Round != 0)
		{
			num ^= Round.GetHashCode();
		}
		if (Loop != 0)
		{
			num ^= Loop.GetHashCode();
		}
		if (Schedule != 0)
		{
			num ^= Schedule.GetHashCode();
		}
		if (ChiefId != 0)
		{
			num ^= ChiefId.GetHashCode();
		}
		if (AssistId != 0)
		{
			num ^= AssistId.GetHashCode();
		}
		if (TeamLevel != 0)
		{
			num ^= TeamLevel.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		if (IsBattleWin)
		{
			num ^= IsBattleWin.GetHashCode();
		}
		num ^= Actors_.GetHashCode();
		num ^= SelectedFaBao_.GetHashCode();
		num ^= GainedFaBao_.GetHashCode();
		num ^= LearnedPracticeNodes_.GetHashCode();
		if (Gold != 0)
		{
			num ^= Gold.GetHashCode();
		}
		num ^= DailyExtraAddGoldInfos_.GetHashCode();
		if (TrainingInfo_ != null)
		{
			num ^= TrainingInfo.GetHashCode();
		}
		num ^= BattleScheduleEvents_.GetHashCode();
		num ^= SelectedAssists_.GetHashCode();
		num ^= MapEvents_.GetHashCode();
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
		if (Round != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Round);
		}
		if (Loop != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Loop);
		}
		if (Schedule != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Schedule);
		}
		if (ChiefId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ChiefId);
		}
		if (AssistId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(AssistId);
		}
		if (TeamLevel != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(TeamLevel);
		}
		if (Exp != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Exp);
		}
		if (IsBattleWin)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(IsBattleWin);
		}
		Actors_.WriteTo(p1, _repeated_Actors_codec);
		SelectedFaBao_.WriteTo(p1, _repeated_SelectedFaBao_codec);
		GainedFaBao_.WriteTo(p1, _repeated_GainedFaBao_codec);
		LearnedPracticeNodes_.WriteTo(p1, _repeated_LearnedPracticeNodes_codec);
		if (Gold != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(Gold);
		}
		DailyExtraAddGoldInfos_.WriteTo(p1, _repeated_DailyExtraAddGoldInfos_codec);
		if (TrainingInfo_ != null)
		{
			p1.WriteRawTag(122);
			p1.WriteMessage(TrainingInfo);
		}
		BattleScheduleEvents_.WriteTo(p1, _repeated_BattleScheduleEvents_codec);
		SelectedAssists_.WriteTo(p1, _repeated_SelectedAssists_codec);
		MapEvents_.WriteTo(p1, _repeated_MapEvents_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Round != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Round);
		}
		if (Loop != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Loop);
		}
		if (Schedule != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Schedule);
		}
		if (ChiefId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChiefId);
		}
		if (AssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AssistId);
		}
		if (TeamLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamLevel);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (IsBattleWin)
		{
			num += 2;
		}
		num += Actors_.CalculateSize(_repeated_Actors_codec);
		num += SelectedFaBao_.CalculateSize(_repeated_SelectedFaBao_codec);
		num += GainedFaBao_.CalculateSize(_repeated_GainedFaBao_codec);
		num += LearnedPracticeNodes_.CalculateSize(_repeated_LearnedPracticeNodes_codec);
		if (Gold != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Gold);
		}
		num += DailyExtraAddGoldInfos_.CalculateSize(_repeated_DailyExtraAddGoldInfos_codec);
		if (TrainingInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TrainingInfo);
		}
		num += BattleScheduleEvents_.CalculateSize(_repeated_BattleScheduleEvents_codec);
		num += SelectedAssists_.CalculateSize(_repeated_SelectedAssists_codec);
		num += MapEvents_.CalculateSize(_repeated_MapEvents_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFengShenRoundInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Round != 0)
		{
			Round = p1.Round;
		}
		if (p1.Loop != 0)
		{
			Loop = p1.Loop;
		}
		if (p1.Schedule != 0)
		{
			Schedule = p1.Schedule;
		}
		if (p1.ChiefId != 0)
		{
			ChiefId = p1.ChiefId;
		}
		if (p1.AssistId != 0)
		{
			AssistId = p1.AssistId;
		}
		if (p1.TeamLevel != 0)
		{
			TeamLevel = p1.TeamLevel;
		}
		if (p1.Exp != 0)
		{
			Exp = p1.Exp;
		}
		if (p1.IsBattleWin)
		{
			IsBattleWin = p1.IsBattleWin;
		}
		Actors_.Add(p1.Actors_);
		SelectedFaBao_.Add(p1.SelectedFaBao_);
		GainedFaBao_.Add(p1.GainedFaBao_);
		LearnedPracticeNodes_.Add(p1.LearnedPracticeNodes_);
		if (p1.Gold != 0)
		{
			Gold = p1.Gold;
		}
		DailyExtraAddGoldInfos_.Add(p1.DailyExtraAddGoldInfos_);
		if (p1.TrainingInfo_ != null)
		{
			if (TrainingInfo_ == null)
			{
				TrainingInfo_ = new ProFengShenTrainingInfo();
			}
			TrainingInfo.MergeFrom(p1.TrainingInfo);
		}
		BattleScheduleEvents_.Add(p1.BattleScheduleEvents_);
		SelectedAssists_.Add(p1.SelectedAssists_);
		MapEvents_.Add(p1.MapEvents_);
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
			case 8u:
				Round = p1.ReadInt32();
				break;
			case 16u:
				Loop = p1.ReadInt32();
				break;
			case 24u:
				Schedule = p1.ReadInt32();
				break;
			case 32u:
				ChiefId = p1.ReadInt32();
				break;
			case 40u:
				AssistId = p1.ReadInt32();
				break;
			case 48u:
				TeamLevel = p1.ReadInt32();
				break;
			case 56u:
				Exp = p1.ReadInt32();
				break;
			case 64u:
				IsBattleWin = p1.ReadBool();
				break;
			case 74u:
				Actors_.AddEntriesFrom(p1, _repeated_Actors_codec);
				break;
			case 80u:
			case 82u:
				SelectedFaBao_.AddEntriesFrom(p1, _repeated_SelectedFaBao_codec);
				break;
			case 88u:
			case 90u:
				GainedFaBao_.AddEntriesFrom(p1, _repeated_GainedFaBao_codec);
				break;
			case 96u:
			case 98u:
				LearnedPracticeNodes_.AddEntriesFrom(p1, _repeated_LearnedPracticeNodes_codec);
				break;
			case 104u:
				Gold = p1.ReadInt32();
				break;
			case 114u:
				DailyExtraAddGoldInfos_.AddEntriesFrom(p1, _repeated_DailyExtraAddGoldInfos_codec);
				break;
			case 122u:
				if (TrainingInfo_ == null)
				{
					TrainingInfo_ = new ProFengShenTrainingInfo();
				}
				p1.ReadMessage(TrainingInfo_);
				break;
			case 130u:
				BattleScheduleEvents_.AddEntriesFrom(p1, _repeated_BattleScheduleEvents_codec);
				break;
			case 136u:
			case 138u:
				SelectedAssists_.AddEntriesFrom(p1, _repeated_SelectedAssists_codec);
				break;
			case 146u:
				MapEvents_.AddEntriesFrom(p1, _repeated_MapEvents_codec);
				break;
			}
		}
	}
}
