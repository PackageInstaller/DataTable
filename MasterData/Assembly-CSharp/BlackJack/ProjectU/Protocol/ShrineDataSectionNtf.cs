using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ShrineDataSectionNtf : IMessage<ShrineDataSectionNtf>, IMessage, IEquatable<ShrineDataSectionNtf>, IDeepCloneable<ShrineDataSectionNtf>
{
	private static readonly MessageParser<ShrineDataSectionNtf> _parser = new MessageParser<ShrineDataSectionNtf>(() => new ShrineDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int LastTributePeriodFieldNumber = 2;

	private int LastTributePeriod_;

	public const int DailyTributeTimesFieldNumber = 3;

	private int DailyTributeTimes_;

	public const int AccumulateTributeTimesFieldNumber = 4;

	private int AccumulateTributeTimes_;

	public const int DailyRewardListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_DailyRewardList_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> DailyRewardList_ = new RepeatedField<int>();

	public const int AccumulateRewardListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_AccumulateRewardList_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> AccumulateRewardList_ = new RepeatedField<int>();

	public const int LastTributeTimesFieldNumber = 7;

	private int LastTributeTimes_;

	public const int ShrineStateFieldNumber = 8;

	private int ShrineState_;

	public const int BonusRewardDicFieldNumber = 9;

	private static readonly FieldCodec<ProDictionary> _repeated_BonusRewardDic_codec = FieldCodec.ForMessage(74u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> BonusRewardDic_ = new RepeatedField<ProDictionary>();

	public const int LastShrineStateFieldNumber = 10;

	private int LastShrineState_;

	public const int StartDateTimeFieldNumber = 11;

	private long StartDateTime_;

	public const int ShrineShowIdFieldNumber = 12;

	private int ShrineShowId_;

	[DebuggerNonUserCode]
	public static MessageParser<ShrineDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(26);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastTributePeriod
	{
		get
		{
			return LastTributePeriod_;
		}
		set
		{
			LastTributePeriod_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DailyTributeTimes
	{
		get
		{
			return DailyTributeTimes_;
		}
		set
		{
			DailyTributeTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AccumulateTributeTimes
	{
		get
		{
			return AccumulateTributeTimes_;
		}
		set
		{
			AccumulateTributeTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DailyRewardList => DailyRewardList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AccumulateRewardList => AccumulateRewardList_;

	[DebuggerNonUserCode]
	public int LastTributeTimes
	{
		get
		{
			return LastTributeTimes_;
		}
		set
		{
			LastTributeTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ShrineState
	{
		get
		{
			return ShrineState_;
		}
		set
		{
			ShrineState_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> BonusRewardDic => BonusRewardDic_;

	[DebuggerNonUserCode]
	public int LastShrineState
	{
		get
		{
			return LastShrineState_;
		}
		set
		{
			LastShrineState_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long StartDateTime
	{
		get
		{
			return StartDateTime_;
		}
		set
		{
			StartDateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ShrineShowId
	{
		get
		{
			return ShrineShowId_;
		}
		set
		{
			ShrineShowId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ShrineDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public ShrineDataSectionNtf(ShrineDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		LastTributePeriod_ = _1.LastTributePeriod_;
		DailyTributeTimes_ = _1.DailyTributeTimes_;
		AccumulateTributeTimes_ = _1.AccumulateTributeTimes_;
		DailyRewardList_ = _1.DailyRewardList_.Clone();
		AccumulateRewardList_ = _1.AccumulateRewardList_.Clone();
		LastTributeTimes_ = _1.LastTributeTimes_;
		ShrineState_ = _1.ShrineState_;
		BonusRewardDic_ = _1.BonusRewardDic_.Clone();
		LastShrineState_ = _1.LastShrineState_;
		StartDateTime_ = _1.StartDateTime_;
		ShrineShowId_ = _1.ShrineShowId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ShrineDataSectionNtf Clone()
	{
		return new ShrineDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ShrineDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ShrineDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (LastTributePeriod != _1.LastTributePeriod)
		{
			return false;
		}
		if (DailyTributeTimes != _1.DailyTributeTimes)
		{
			return false;
		}
		if (AccumulateTributeTimes != _1.AccumulateTributeTimes)
		{
			return false;
		}
		if (!DailyRewardList_.Equals(_1.DailyRewardList_))
		{
			return false;
		}
		if (!AccumulateRewardList_.Equals(_1.AccumulateRewardList_))
		{
			return false;
		}
		if (LastTributeTimes != _1.LastTributeTimes)
		{
			return false;
		}
		if (ShrineState != _1.ShrineState)
		{
			return false;
		}
		if (!BonusRewardDic_.Equals(_1.BonusRewardDic_))
		{
			return false;
		}
		if (LastShrineState != _1.LastShrineState)
		{
			return false;
		}
		if (StartDateTime != _1.StartDateTime)
		{
			return false;
		}
		if (ShrineShowId != _1.ShrineShowId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (LastTributePeriod != 0)
		{
			num ^= LastTributePeriod.GetHashCode();
		}
		if (DailyTributeTimes != 0)
		{
			num ^= DailyTributeTimes.GetHashCode();
		}
		if (AccumulateTributeTimes != 0)
		{
			num ^= AccumulateTributeTimes.GetHashCode();
		}
		num ^= DailyRewardList_.GetHashCode();
		num ^= AccumulateRewardList_.GetHashCode();
		if (LastTributeTimes != 0)
		{
			num ^= LastTributeTimes.GetHashCode();
		}
		if (ShrineState != 0)
		{
			num ^= ShrineState.GetHashCode();
		}
		num ^= BonusRewardDic_.GetHashCode();
		if (LastShrineState != 0)
		{
			num ^= LastShrineState.GetHashCode();
		}
		if (StartDateTime != 0L)
		{
			num ^= StartDateTime.GetHashCode();
		}
		if (ShrineShowId != 0)
		{
			num ^= ShrineShowId.GetHashCode();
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Version);
		}
		if (LastTributePeriod != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LastTributePeriod);
		}
		if (DailyTributeTimes != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(DailyTributeTimes);
		}
		if (AccumulateTributeTimes != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(AccumulateTributeTimes);
		}
		DailyRewardList_.WriteTo(_1, _repeated_DailyRewardList_codec);
		AccumulateRewardList_.WriteTo(_1, _repeated_AccumulateRewardList_codec);
		if (LastTributeTimes != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(LastTributeTimes);
		}
		if (ShrineState != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(ShrineState);
		}
		BonusRewardDic_.WriteTo(_1, _repeated_BonusRewardDic_codec);
		if (LastShrineState != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(LastShrineState);
		}
		if (StartDateTime != 0L)
		{
			_1.WriteRawTag(88);
			_1.WriteInt64(StartDateTime);
		}
		if (ShrineShowId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(ShrineShowId);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (LastTributePeriod != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastTributePeriod);
		}
		if (DailyTributeTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyTributeTimes);
		}
		if (AccumulateTributeTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AccumulateTributeTimes);
		}
		num += DailyRewardList_.CalculateSize(_repeated_DailyRewardList_codec);
		num += AccumulateRewardList_.CalculateSize(_repeated_AccumulateRewardList_codec);
		if (LastTributeTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastTributeTimes);
		}
		if (ShrineState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShrineState);
		}
		num += BonusRewardDic_.CalculateSize(_repeated_BonusRewardDic_codec);
		if (LastShrineState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastShrineState);
		}
		if (StartDateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartDateTime);
		}
		if (ShrineShowId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShrineShowId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ShrineDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			if (_1.LastTributePeriod != 0)
			{
				LastTributePeriod = _1.LastTributePeriod;
			}
			if (_1.DailyTributeTimes != 0)
			{
				DailyTributeTimes = _1.DailyTributeTimes;
			}
			if (_1.AccumulateTributeTimes != 0)
			{
				AccumulateTributeTimes = _1.AccumulateTributeTimes;
			}
			DailyRewardList_.Add(_1.DailyRewardList_);
			AccumulateRewardList_.Add(_1.AccumulateRewardList_);
			if (_1.LastTributeTimes != 0)
			{
				LastTributeTimes = _1.LastTributeTimes;
			}
			if (_1.ShrineState != 0)
			{
				ShrineState = _1.ShrineState;
			}
			BonusRewardDic_.Add(_1.BonusRewardDic_);
			if (_1.LastShrineState != 0)
			{
				LastShrineState = _1.LastShrineState;
			}
			if (_1.StartDateTime != 0L)
			{
				StartDateTime = _1.StartDateTime;
			}
			if (_1.ShrineShowId != 0)
			{
				ShrineShowId = _1.ShrineShowId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				Version = _1.ReadInt32();
				break;
			case 16u:
				LastTributePeriod = _1.ReadInt32();
				break;
			case 24u:
				DailyTributeTimes = _1.ReadInt32();
				break;
			case 32u:
				AccumulateTributeTimes = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				DailyRewardList_.AddEntriesFrom(_1, _repeated_DailyRewardList_codec);
				break;
			case 48u:
			case 50u:
				AccumulateRewardList_.AddEntriesFrom(_1, _repeated_AccumulateRewardList_codec);
				break;
			case 56u:
				LastTributeTimes = _1.ReadInt32();
				break;
			case 64u:
				ShrineState = _1.ReadInt32();
				break;
			case 74u:
				BonusRewardDic_.AddEntriesFrom(_1, _repeated_BonusRewardDic_codec);
				break;
			case 80u:
				LastShrineState = _1.ReadInt32();
				break;
			case 88u:
				StartDateTime = _1.ReadInt64();
				break;
			case 96u:
				ShrineShowId = _1.ReadInt32();
				break;
			}
		}
	}
}
