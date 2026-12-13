using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProAbysslChallengeLevelInfo : IMessage<ProAbysslChallengeLevelInfo>, IMessage, IEquatable<ProAbysslChallengeLevelInfo>, IDeepCloneable<ProAbysslChallengeLevelInfo>
{
	private static readonly MessageParser<ProAbysslChallengeLevelInfo> _parser = new MessageParser<ProAbysslChallengeLevelInfo>(() => new ProAbysslChallengeLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	public const int IsCompletedFieldNumber = 2;

	private bool IsCompleted_;

	public const int TopDamageFieldNumber = 3;

	private int TopDamage_;

	public const int TopDamageCompletedInfoFieldNumber = 5;

	private ProAbysslChallengeLevelCompletedInfo TopDamageCompletedInfo_;

	public const int AffixIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_AffixIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> AffixIds_ = new RepeatedField<int>();

	public const int StartTimeFieldNumber = 7;

	private long StartTime_;

	public const int EndTimeFieldNumber = 8;

	private long EndTime_;

	public const int IsOpenFieldNumber = 9;

	private bool IsOpen_;

	public const int RewardTopStageIndexFieldNumber = 10;

	private int RewardTopStageIndex_;

	public const int VersionFieldNumber = 11;

	private long Version_;

	public const int RankTopDamageFieldNumber = 12;

	private int RankTopDamage_;

	public const int RankIndexFieldNumber = 13;

	private int RankIndex_;

	public const int OldTopDamageFieldNumber = 14;

	private int OldTopDamage_;

	[DebuggerNonUserCode]
	public static MessageParser<ProAbysslChallengeLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(310);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsCompleted
	{
		get
		{
			return IsCompleted_;
		}
		set
		{
			IsCompleted_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TopDamage
	{
		get
		{
			return TopDamage_;
		}
		set
		{
			TopDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeLevelCompletedInfo TopDamageCompletedInfo
	{
		get
		{
			return TopDamageCompletedInfo_;
		}
		set
		{
			TopDamageCompletedInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AffixIds => AffixIds_;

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
	public long EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsOpen
	{
		get
		{
			return IsOpen_;
		}
		set
		{
			IsOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardTopStageIndex
	{
		get
		{
			return RewardTopStageIndex_;
		}
		set
		{
			RewardTopStageIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long Version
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
	public int RankTopDamage
	{
		get
		{
			return RankTopDamage_;
		}
		set
		{
			RankTopDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RankIndex
	{
		get
		{
			return RankIndex_;
		}
		set
		{
			RankIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OldTopDamage
	{
		get
		{
			return OldTopDamage_;
		}
		set
		{
			OldTopDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeLevelInfo(ProAbysslChallengeLevelInfo _1)
		: this()
	{
		LevelId_ = _1.LevelId_;
		IsCompleted_ = _1.IsCompleted_;
		TopDamage_ = _1.TopDamage_;
		TopDamageCompletedInfo_ = ((_1.TopDamageCompletedInfo_ != null) ? _1.TopDamageCompletedInfo_.Clone() : null);
		AffixIds_ = _1.AffixIds_.Clone();
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		IsOpen_ = _1.IsOpen_;
		RewardTopStageIndex_ = _1.RewardTopStageIndex_;
		Version_ = _1.Version_;
		RankTopDamage_ = _1.RankTopDamage_;
		RankIndex_ = _1.RankIndex_;
		OldTopDamage_ = _1.OldTopDamage_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeLevelInfo Clone()
	{
		return new ProAbysslChallengeLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProAbysslChallengeLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAbysslChallengeLevelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (IsCompleted != _1.IsCompleted)
		{
			return false;
		}
		if (TopDamage != _1.TopDamage)
		{
			return false;
		}
		if (!object.Equals(TopDamageCompletedInfo, _1.TopDamageCompletedInfo))
		{
			return false;
		}
		if (!AffixIds_.Equals(_1.AffixIds_))
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		if (IsOpen != _1.IsOpen)
		{
			return false;
		}
		if (RewardTopStageIndex != _1.RewardTopStageIndex)
		{
			return false;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (RankTopDamage != _1.RankTopDamage)
		{
			return false;
		}
		if (RankIndex != _1.RankIndex)
		{
			return false;
		}
		if (OldTopDamage != _1.OldTopDamage)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (IsCompleted)
		{
			num ^= IsCompleted.GetHashCode();
		}
		if (TopDamage != 0)
		{
			num ^= TopDamage.GetHashCode();
		}
		if (TopDamageCompletedInfo_ != null)
		{
			num ^= TopDamageCompletedInfo.GetHashCode();
		}
		num ^= AffixIds_.GetHashCode();
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (IsOpen)
		{
			num ^= IsOpen.GetHashCode();
		}
		if (RewardTopStageIndex != 0)
		{
			num ^= RewardTopStageIndex.GetHashCode();
		}
		if (Version != 0L)
		{
			num ^= Version.GetHashCode();
		}
		if (RankTopDamage != 0)
		{
			num ^= RankTopDamage.GetHashCode();
		}
		if (RankIndex != 0)
		{
			num ^= RankIndex.GetHashCode();
		}
		if (OldTopDamage != 0)
		{
			num ^= OldTopDamage.GetHashCode();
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
		if (LevelId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LevelId);
		}
		if (IsCompleted)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsCompleted);
		}
		if (TopDamage != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(TopDamage);
		}
		if (TopDamageCompletedInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(TopDamageCompletedInfo);
		}
		AffixIds_.WriteTo(_1, _repeated_AffixIds_codec);
		if (StartTime != 0L)
		{
			_1.WriteRawTag(56);
			_1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			_1.WriteRawTag(64);
			_1.WriteInt64(EndTime);
		}
		if (IsOpen)
		{
			_1.WriteRawTag(72);
			_1.WriteBool(IsOpen);
		}
		if (RewardTopStageIndex != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(RewardTopStageIndex);
		}
		if (Version != 0L)
		{
			_1.WriteRawTag(88);
			_1.WriteInt64(Version);
		}
		if (RankTopDamage != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(RankTopDamage);
		}
		if (RankIndex != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(RankIndex);
		}
		if (OldTopDamage != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(OldTopDamage);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (IsCompleted)
		{
			num += 2;
		}
		if (TopDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TopDamage);
		}
		if (TopDamageCompletedInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TopDamageCompletedInfo);
		}
		num += AffixIds_.CalculateSize(_repeated_AffixIds_codec);
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (IsOpen)
		{
			num += 2;
		}
		if (RewardTopStageIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardTopStageIndex);
		}
		if (Version != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Version);
		}
		if (RankTopDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankTopDamage);
		}
		if (RankIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankIndex);
		}
		if (OldTopDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OldTopDamage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProAbysslChallengeLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.LevelId != 0)
		{
			LevelId = _1.LevelId;
		}
		if (_1.IsCompleted)
		{
			IsCompleted = _1.IsCompleted;
		}
		if (_1.TopDamage != 0)
		{
			TopDamage = _1.TopDamage;
		}
		if (_1.TopDamageCompletedInfo_ != null)
		{
			if (TopDamageCompletedInfo_ == null)
			{
				TopDamageCompletedInfo_ = new ProAbysslChallengeLevelCompletedInfo();
			}
			TopDamageCompletedInfo.MergeFrom(_1.TopDamageCompletedInfo);
		}
		AffixIds_.Add(_1.AffixIds_);
		if (_1.StartTime != 0L)
		{
			StartTime = _1.StartTime;
		}
		if (_1.EndTime != 0L)
		{
			EndTime = _1.EndTime;
		}
		if (_1.IsOpen)
		{
			IsOpen = _1.IsOpen;
		}
		if (_1.RewardTopStageIndex != 0)
		{
			RewardTopStageIndex = _1.RewardTopStageIndex;
		}
		if (_1.Version != 0L)
		{
			Version = _1.Version;
		}
		if (_1.RankTopDamage != 0)
		{
			RankTopDamage = _1.RankTopDamage;
		}
		if (_1.RankIndex != 0)
		{
			RankIndex = _1.RankIndex;
		}
		if (_1.OldTopDamage != 0)
		{
			OldTopDamage = _1.OldTopDamage;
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
			case 8u:
				LevelId = _1.ReadInt32();
				break;
			case 16u:
				IsCompleted = _1.ReadBool();
				break;
			case 24u:
				TopDamage = _1.ReadInt32();
				break;
			case 42u:
				if (TopDamageCompletedInfo_ == null)
				{
					TopDamageCompletedInfo_ = new ProAbysslChallengeLevelCompletedInfo();
				}
				_1.ReadMessage(TopDamageCompletedInfo_);
				break;
			case 48u:
			case 50u:
				AffixIds_.AddEntriesFrom(_1, _repeated_AffixIds_codec);
				break;
			case 56u:
				StartTime = _1.ReadInt64();
				break;
			case 64u:
				EndTime = _1.ReadInt64();
				break;
			case 72u:
				IsOpen = _1.ReadBool();
				break;
			case 80u:
				RewardTopStageIndex = _1.ReadInt32();
				break;
			case 88u:
				Version = _1.ReadInt64();
				break;
			case 96u:
				RankTopDamage = _1.ReadInt32();
				break;
			case 104u:
				RankIndex = _1.ReadInt32();
				break;
			case 112u:
				OldTopDamage = _1.ReadInt32();
				break;
			}
		}
	}
}
