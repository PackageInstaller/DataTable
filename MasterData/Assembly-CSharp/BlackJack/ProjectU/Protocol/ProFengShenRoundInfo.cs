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
	public ProFengShenRoundInfo(ProFengShenRoundInfo _1)
		: this()
	{
		Round_ = _1.Round_;
		Loop_ = _1.Loop_;
		Schedule_ = _1.Schedule_;
		ChiefId_ = _1.ChiefId_;
		AssistId_ = _1.AssistId_;
		TeamLevel_ = _1.TeamLevel_;
		Exp_ = _1.Exp_;
		IsBattleWin_ = _1.IsBattleWin_;
		Actors_ = _1.Actors_.Clone();
		SelectedFaBao_ = _1.SelectedFaBao_.Clone();
		GainedFaBao_ = _1.GainedFaBao_.Clone();
		LearnedPracticeNodes_ = _1.LearnedPracticeNodes_.Clone();
		Gold_ = _1.Gold_;
		DailyExtraAddGoldInfos_ = _1.DailyExtraAddGoldInfos_.Clone();
		TrainingInfo_ = ((_1.TrainingInfo_ != null) ? _1.TrainingInfo_.Clone() : null);
		BattleScheduleEvents_ = _1.BattleScheduleEvents_.Clone();
		SelectedAssists_ = _1.SelectedAssists_.Clone();
		MapEvents_ = _1.MapEvents_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFengShenRoundInfo Clone()
	{
		return new ProFengShenRoundInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFengShenRoundInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFengShenRoundInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Round != _1.Round)
		{
			return false;
		}
		if (Loop != _1.Loop)
		{
			return false;
		}
		if (Schedule != _1.Schedule)
		{
			return false;
		}
		if (ChiefId != _1.ChiefId)
		{
			return false;
		}
		if (AssistId != _1.AssistId)
		{
			return false;
		}
		if (TeamLevel != _1.TeamLevel)
		{
			return false;
		}
		if (Exp != _1.Exp)
		{
			return false;
		}
		if (IsBattleWin != _1.IsBattleWin)
		{
			return false;
		}
		if (!Actors_.Equals(_1.Actors_))
		{
			return false;
		}
		if (!SelectedFaBao_.Equals(_1.SelectedFaBao_))
		{
			return false;
		}
		if (!GainedFaBao_.Equals(_1.GainedFaBao_))
		{
			return false;
		}
		if (!LearnedPracticeNodes_.Equals(_1.LearnedPracticeNodes_))
		{
			return false;
		}
		if (Gold != _1.Gold)
		{
			return false;
		}
		if (!DailyExtraAddGoldInfos_.Equals(_1.DailyExtraAddGoldInfos_))
		{
			return false;
		}
		if (!object.Equals(TrainingInfo, _1.TrainingInfo))
		{
			return false;
		}
		if (!BattleScheduleEvents_.Equals(_1.BattleScheduleEvents_))
		{
			return false;
		}
		if (!SelectedAssists_.Equals(_1.SelectedAssists_))
		{
			return false;
		}
		if (!MapEvents_.Equals(_1.MapEvents_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Round != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Round);
		}
		if (Loop != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Loop);
		}
		if (Schedule != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Schedule);
		}
		if (ChiefId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ChiefId);
		}
		if (AssistId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(AssistId);
		}
		if (TeamLevel != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(TeamLevel);
		}
		if (Exp != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Exp);
		}
		if (IsBattleWin)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(IsBattleWin);
		}
		Actors_.WriteTo(_1, _repeated_Actors_codec);
		SelectedFaBao_.WriteTo(_1, _repeated_SelectedFaBao_codec);
		GainedFaBao_.WriteTo(_1, _repeated_GainedFaBao_codec);
		LearnedPracticeNodes_.WriteTo(_1, _repeated_LearnedPracticeNodes_codec);
		if (Gold != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(Gold);
		}
		DailyExtraAddGoldInfos_.WriteTo(_1, _repeated_DailyExtraAddGoldInfos_codec);
		if (TrainingInfo_ != null)
		{
			_1.WriteRawTag(122);
			_1.WriteMessage(TrainingInfo);
		}
		BattleScheduleEvents_.WriteTo(_1, _repeated_BattleScheduleEvents_codec);
		SelectedAssists_.WriteTo(_1, _repeated_SelectedAssists_codec);
		MapEvents_.WriteTo(_1, _repeated_MapEvents_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProFengShenRoundInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Round != 0)
		{
			Round = _1.Round;
		}
		if (_1.Loop != 0)
		{
			Loop = _1.Loop;
		}
		if (_1.Schedule != 0)
		{
			Schedule = _1.Schedule;
		}
		if (_1.ChiefId != 0)
		{
			ChiefId = _1.ChiefId;
		}
		if (_1.AssistId != 0)
		{
			AssistId = _1.AssistId;
		}
		if (_1.TeamLevel != 0)
		{
			TeamLevel = _1.TeamLevel;
		}
		if (_1.Exp != 0)
		{
			Exp = _1.Exp;
		}
		if (_1.IsBattleWin)
		{
			IsBattleWin = _1.IsBattleWin;
		}
		Actors_.Add(_1.Actors_);
		SelectedFaBao_.Add(_1.SelectedFaBao_);
		GainedFaBao_.Add(_1.GainedFaBao_);
		LearnedPracticeNodes_.Add(_1.LearnedPracticeNodes_);
		if (_1.Gold != 0)
		{
			Gold = _1.Gold;
		}
		DailyExtraAddGoldInfos_.Add(_1.DailyExtraAddGoldInfos_);
		if (_1.TrainingInfo_ != null)
		{
			if (TrainingInfo_ == null)
			{
				TrainingInfo_ = new ProFengShenTrainingInfo();
			}
			TrainingInfo.MergeFrom(_1.TrainingInfo);
		}
		BattleScheduleEvents_.Add(_1.BattleScheduleEvents_);
		SelectedAssists_.Add(_1.SelectedAssists_);
		MapEvents_.Add(_1.MapEvents_);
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
			case 8u:
				Round = _1.ReadInt32();
				break;
			case 16u:
				Loop = _1.ReadInt32();
				break;
			case 24u:
				Schedule = _1.ReadInt32();
				break;
			case 32u:
				ChiefId = _1.ReadInt32();
				break;
			case 40u:
				AssistId = _1.ReadInt32();
				break;
			case 48u:
				TeamLevel = _1.ReadInt32();
				break;
			case 56u:
				Exp = _1.ReadInt32();
				break;
			case 64u:
				IsBattleWin = _1.ReadBool();
				break;
			case 74u:
				Actors_.AddEntriesFrom(_1, _repeated_Actors_codec);
				break;
			case 80u:
			case 82u:
				SelectedFaBao_.AddEntriesFrom(_1, _repeated_SelectedFaBao_codec);
				break;
			case 88u:
			case 90u:
				GainedFaBao_.AddEntriesFrom(_1, _repeated_GainedFaBao_codec);
				break;
			case 96u:
			case 98u:
				LearnedPracticeNodes_.AddEntriesFrom(_1, _repeated_LearnedPracticeNodes_codec);
				break;
			case 104u:
				Gold = _1.ReadInt32();
				break;
			case 114u:
				DailyExtraAddGoldInfos_.AddEntriesFrom(_1, _repeated_DailyExtraAddGoldInfos_codec);
				break;
			case 122u:
				if (TrainingInfo_ == null)
				{
					TrainingInfo_ = new ProFengShenTrainingInfo();
				}
				_1.ReadMessage(TrainingInfo_);
				break;
			case 130u:
				BattleScheduleEvents_.AddEntriesFrom(_1, _repeated_BattleScheduleEvents_codec);
				break;
			case 136u:
			case 138u:
				SelectedAssists_.AddEntriesFrom(_1, _repeated_SelectedAssists_codec);
				break;
			case 146u:
				MapEvents_.AddEntriesFrom(_1, _repeated_MapEvents_codec);
				break;
			}
		}
	}
}
