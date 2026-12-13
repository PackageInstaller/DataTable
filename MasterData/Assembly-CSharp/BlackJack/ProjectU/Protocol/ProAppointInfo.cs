using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProAppointInfo : IMessage<ProAppointInfo>, IMessage, IEquatable<ProAppointInfo>, IDeepCloneable<ProAppointInfo>
{
	private static readonly MessageParser<ProAppointInfo> _parser = new MessageParser<ProAppointInfo>(() => new ProAppointInfo());

	private UnknownFieldSet _unknownFields;

	public const int AppointInfoIdFieldNumber = 1;

	private int AppointInfoId_;

	public const int StartTimeFieldNumber = 2;

	private long StartTime_;

	public const int LeftCompleteTimeSecFieldNumber = 3;

	private int LeftCompleteTimeSec_;

	public const int CompleteTimeSecPerRoundFieldNumber = 4;

	private int CompleteTimeSecPerRound_;

	public const int LeftRoundFieldNumber = 5;

	private int LeftRound_;

	public const int TotalRoundFieldNumber = 6;

	private int TotalRound_;

	public const int CharIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_CharIds_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> CharIds_ = new RepeatedField<int>();

	public const int RewardListFieldNumber = 8;

	private static readonly FieldCodec<ProAppointRewardInfo> _repeated_RewardList_codec = FieldCodec.ForMessage(66u, ProAppointRewardInfo.Parser);

	private readonly RepeatedField<ProAppointRewardInfo> RewardList_ = new RepeatedField<ProAppointRewardInfo>();

	public const int OriginPlayerLevelFieldNumber = 9;

	private int OriginPlayerLevel_;

	public const int OriginPlayerExpFieldNumber = 10;

	private int OriginPlayerExp_;

	public const int StateFieldNumber = 11;

	private int State_;

	public const int CompleteRoundFieldNumber = 12;

	private int CompleteRound_;

	[DebuggerNonUserCode]
	public static MessageParser<ProAppointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(73);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int AppointInfoId
	{
		get
		{
			return AppointInfoId_;
		}
		set
		{
			AppointInfoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LeftCompleteTimeSec
	{
		get
		{
			return LeftCompleteTimeSec_;
		}
		set
		{
			LeftCompleteTimeSec_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CompleteTimeSecPerRound
	{
		get
		{
			return CompleteTimeSecPerRound_;
		}
		set
		{
			CompleteTimeSecPerRound_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LeftRound
	{
		get
		{
			return LeftRound_;
		}
		set
		{
			LeftRound_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalRound
	{
		get
		{
			return TotalRound_;
		}
		set
		{
			TotalRound_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CharIds => CharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProAppointRewardInfo> RewardList => RewardList_;

	[DebuggerNonUserCode]
	public int OriginPlayerLevel
	{
		get
		{
			return OriginPlayerLevel_;
		}
		set
		{
			OriginPlayerLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OriginPlayerExp
	{
		get
		{
			return OriginPlayerExp_;
		}
		set
		{
			OriginPlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int State
	{
		get
		{
			return State_;
		}
		set
		{
			State_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CompleteRound
	{
		get
		{
			return CompleteRound_;
		}
		set
		{
			CompleteRound_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProAppointInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProAppointInfo(ProAppointInfo _1)
		: this()
	{
		AppointInfoId_ = _1.AppointInfoId_;
		StartTime_ = _1.StartTime_;
		LeftCompleteTimeSec_ = _1.LeftCompleteTimeSec_;
		CompleteTimeSecPerRound_ = _1.CompleteTimeSecPerRound_;
		LeftRound_ = _1.LeftRound_;
		TotalRound_ = _1.TotalRound_;
		CharIds_ = _1.CharIds_.Clone();
		RewardList_ = _1.RewardList_.Clone();
		OriginPlayerLevel_ = _1.OriginPlayerLevel_;
		OriginPlayerExp_ = _1.OriginPlayerExp_;
		State_ = _1.State_;
		CompleteRound_ = _1.CompleteRound_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAppointInfo Clone()
	{
		return new ProAppointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProAppointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAppointInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (AppointInfoId != _1.AppointInfoId)
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (LeftCompleteTimeSec != _1.LeftCompleteTimeSec)
		{
			return false;
		}
		if (CompleteTimeSecPerRound != _1.CompleteTimeSecPerRound)
		{
			return false;
		}
		if (LeftRound != _1.LeftRound)
		{
			return false;
		}
		if (TotalRound != _1.TotalRound)
		{
			return false;
		}
		if (!CharIds_.Equals(_1.CharIds_))
		{
			return false;
		}
		if (!RewardList_.Equals(_1.RewardList_))
		{
			return false;
		}
		if (OriginPlayerLevel != _1.OriginPlayerLevel)
		{
			return false;
		}
		if (OriginPlayerExp != _1.OriginPlayerExp)
		{
			return false;
		}
		if (State != _1.State)
		{
			return false;
		}
		if (CompleteRound != _1.CompleteRound)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AppointInfoId != 0)
		{
			num ^= AppointInfoId.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (LeftCompleteTimeSec != 0)
		{
			num ^= LeftCompleteTimeSec.GetHashCode();
		}
		if (CompleteTimeSecPerRound != 0)
		{
			num ^= CompleteTimeSecPerRound.GetHashCode();
		}
		if (LeftRound != 0)
		{
			num ^= LeftRound.GetHashCode();
		}
		if (TotalRound != 0)
		{
			num ^= TotalRound.GetHashCode();
		}
		num ^= CharIds_.GetHashCode();
		num ^= RewardList_.GetHashCode();
		if (OriginPlayerLevel != 0)
		{
			num ^= OriginPlayerLevel.GetHashCode();
		}
		if (OriginPlayerExp != 0)
		{
			num ^= OriginPlayerExp.GetHashCode();
		}
		if (State != 0)
		{
			num ^= State.GetHashCode();
		}
		if (CompleteRound != 0)
		{
			num ^= CompleteRound.GetHashCode();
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
		if (AppointInfoId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(AppointInfoId);
		}
		if (StartTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(StartTime);
		}
		if (LeftCompleteTimeSec != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LeftCompleteTimeSec);
		}
		if (CompleteTimeSecPerRound != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CompleteTimeSecPerRound);
		}
		if (LeftRound != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(LeftRound);
		}
		if (TotalRound != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(TotalRound);
		}
		CharIds_.WriteTo(_1, _repeated_CharIds_codec);
		RewardList_.WriteTo(_1, _repeated_RewardList_codec);
		if (OriginPlayerLevel != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(OriginPlayerLevel);
		}
		if (OriginPlayerExp != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(OriginPlayerExp);
		}
		if (State != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(State);
		}
		if (CompleteRound != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(CompleteRound);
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
		if (AppointInfoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AppointInfoId);
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (LeftCompleteTimeSec != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeftCompleteTimeSec);
		}
		if (CompleteTimeSecPerRound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompleteTimeSecPerRound);
		}
		if (LeftRound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeftRound);
		}
		if (TotalRound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalRound);
		}
		num += CharIds_.CalculateSize(_repeated_CharIds_codec);
		num += RewardList_.CalculateSize(_repeated_RewardList_codec);
		if (OriginPlayerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OriginPlayerLevel);
		}
		if (OriginPlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OriginPlayerExp);
		}
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
		}
		if (CompleteRound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompleteRound);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProAppointInfo _1)
	{
		if (_1 != null)
		{
			if (_1.AppointInfoId != 0)
			{
				AppointInfoId = _1.AppointInfoId;
			}
			if (_1.StartTime != 0L)
			{
				StartTime = _1.StartTime;
			}
			if (_1.LeftCompleteTimeSec != 0)
			{
				LeftCompleteTimeSec = _1.LeftCompleteTimeSec;
			}
			if (_1.CompleteTimeSecPerRound != 0)
			{
				CompleteTimeSecPerRound = _1.CompleteTimeSecPerRound;
			}
			if (_1.LeftRound != 0)
			{
				LeftRound = _1.LeftRound;
			}
			if (_1.TotalRound != 0)
			{
				TotalRound = _1.TotalRound;
			}
			CharIds_.Add(_1.CharIds_);
			RewardList_.Add(_1.RewardList_);
			if (_1.OriginPlayerLevel != 0)
			{
				OriginPlayerLevel = _1.OriginPlayerLevel;
			}
			if (_1.OriginPlayerExp != 0)
			{
				OriginPlayerExp = _1.OriginPlayerExp;
			}
			if (_1.State != 0)
			{
				State = _1.State;
			}
			if (_1.CompleteRound != 0)
			{
				CompleteRound = _1.CompleteRound;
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
				AppointInfoId = _1.ReadInt32();
				break;
			case 16u:
				StartTime = _1.ReadInt64();
				break;
			case 24u:
				LeftCompleteTimeSec = _1.ReadInt32();
				break;
			case 32u:
				CompleteTimeSecPerRound = _1.ReadInt32();
				break;
			case 40u:
				LeftRound = _1.ReadInt32();
				break;
			case 48u:
				TotalRound = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				CharIds_.AddEntriesFrom(_1, _repeated_CharIds_codec);
				break;
			case 66u:
				RewardList_.AddEntriesFrom(_1, _repeated_RewardList_codec);
				break;
			case 72u:
				OriginPlayerLevel = _1.ReadInt32();
				break;
			case 80u:
				OriginPlayerExp = _1.ReadInt32();
				break;
			case 88u:
				State = _1.ReadInt32();
				break;
			case 96u:
				CompleteRound = _1.ReadInt32();
				break;
			}
		}
	}
}
