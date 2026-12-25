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
	public ShrineDataSectionNtf(ShrineDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		LastTributePeriod_ = p1.LastTributePeriod_;
		DailyTributeTimes_ = p1.DailyTributeTimes_;
		AccumulateTributeTimes_ = p1.AccumulateTributeTimes_;
		DailyRewardList_ = p1.DailyRewardList_.Clone();
		AccumulateRewardList_ = p1.AccumulateRewardList_.Clone();
		LastTributeTimes_ = p1.LastTributeTimes_;
		ShrineState_ = p1.ShrineState_;
		BonusRewardDic_ = p1.BonusRewardDic_.Clone();
		LastShrineState_ = p1.LastShrineState_;
		StartDateTime_ = p1.StartDateTime_;
		ShrineShowId_ = p1.ShrineShowId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ShrineDataSectionNtf Clone()
	{
		return new ShrineDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ShrineDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ShrineDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (LastTributePeriod != p1.LastTributePeriod)
		{
			return false;
		}
		if (DailyTributeTimes != p1.DailyTributeTimes)
		{
			return false;
		}
		if (AccumulateTributeTimes != p1.AccumulateTributeTimes)
		{
			return false;
		}
		if (!DailyRewardList_.Equals(p1.DailyRewardList_))
		{
			return false;
		}
		if (!AccumulateRewardList_.Equals(p1.AccumulateRewardList_))
		{
			return false;
		}
		if (LastTributeTimes != p1.LastTributeTimes)
		{
			return false;
		}
		if (ShrineState != p1.ShrineState)
		{
			return false;
		}
		if (!BonusRewardDic_.Equals(p1.BonusRewardDic_))
		{
			return false;
		}
		if (LastShrineState != p1.LastShrineState)
		{
			return false;
		}
		if (StartDateTime != p1.StartDateTime)
		{
			return false;
		}
		if (ShrineShowId != p1.ShrineShowId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Version);
		}
		if (LastTributePeriod != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LastTributePeriod);
		}
		if (DailyTributeTimes != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(DailyTributeTimes);
		}
		if (AccumulateTributeTimes != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(AccumulateTributeTimes);
		}
		DailyRewardList_.WriteTo(p1, _repeated_DailyRewardList_codec);
		AccumulateRewardList_.WriteTo(p1, _repeated_AccumulateRewardList_codec);
		if (LastTributeTimes != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(LastTributeTimes);
		}
		if (ShrineState != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(ShrineState);
		}
		BonusRewardDic_.WriteTo(p1, _repeated_BonusRewardDic_codec);
		if (LastShrineState != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(LastShrineState);
		}
		if (StartDateTime != 0L)
		{
			p1.WriteRawTag(88);
			p1.WriteInt64(StartDateTime);
		}
		if (ShrineShowId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(ShrineShowId);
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
	public void MergeFrom(ShrineDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			if (p1.LastTributePeriod != 0)
			{
				LastTributePeriod = p1.LastTributePeriod;
			}
			if (p1.DailyTributeTimes != 0)
			{
				DailyTributeTimes = p1.DailyTributeTimes;
			}
			if (p1.AccumulateTributeTimes != 0)
			{
				AccumulateTributeTimes = p1.AccumulateTributeTimes;
			}
			DailyRewardList_.Add(p1.DailyRewardList_);
			AccumulateRewardList_.Add(p1.AccumulateRewardList_);
			if (p1.LastTributeTimes != 0)
			{
				LastTributeTimes = p1.LastTributeTimes;
			}
			if (p1.ShrineState != 0)
			{
				ShrineState = p1.ShrineState;
			}
			BonusRewardDic_.Add(p1.BonusRewardDic_);
			if (p1.LastShrineState != 0)
			{
				LastShrineState = p1.LastShrineState;
			}
			if (p1.StartDateTime != 0L)
			{
				StartDateTime = p1.StartDateTime;
			}
			if (p1.ShrineShowId != 0)
			{
				ShrineShowId = p1.ShrineShowId;
			}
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
			case 8u:
				Version = p1.ReadInt32();
				break;
			case 16u:
				LastTributePeriod = p1.ReadInt32();
				break;
			case 24u:
				DailyTributeTimes = p1.ReadInt32();
				break;
			case 32u:
				AccumulateTributeTimes = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				DailyRewardList_.AddEntriesFrom(p1, _repeated_DailyRewardList_codec);
				break;
			case 48u:
			case 50u:
				AccumulateRewardList_.AddEntriesFrom(p1, _repeated_AccumulateRewardList_codec);
				break;
			case 56u:
				LastTributeTimes = p1.ReadInt32();
				break;
			case 64u:
				ShrineState = p1.ReadInt32();
				break;
			case 74u:
				BonusRewardDic_.AddEntriesFrom(p1, _repeated_BonusRewardDic_codec);
				break;
			case 80u:
				LastShrineState = p1.ReadInt32();
				break;
			case 88u:
				StartDateTime = p1.ReadInt64();
				break;
			case 96u:
				ShrineShowId = p1.ReadInt32();
				break;
			}
		}
	}
}
