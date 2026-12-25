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
	public ProAbysslChallengeLevelInfo(ProAbysslChallengeLevelInfo p1)
		: this()
	{
		LevelId_ = p1.LevelId_;
		IsCompleted_ = p1.IsCompleted_;
		TopDamage_ = p1.TopDamage_;
		TopDamageCompletedInfo_ = ((p1.TopDamageCompletedInfo_ != null) ? p1.TopDamageCompletedInfo_.Clone() : null);
		AffixIds_ = p1.AffixIds_.Clone();
		StartTime_ = p1.StartTime_;
		EndTime_ = p1.EndTime_;
		IsOpen_ = p1.IsOpen_;
		RewardTopStageIndex_ = p1.RewardTopStageIndex_;
		Version_ = p1.Version_;
		RankTopDamage_ = p1.RankTopDamage_;
		RankIndex_ = p1.RankIndex_;
		OldTopDamage_ = p1.OldTopDamage_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeLevelInfo Clone()
	{
		return new ProAbysslChallengeLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProAbysslChallengeLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAbysslChallengeLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (IsCompleted != p1.IsCompleted)
		{
			return false;
		}
		if (TopDamage != p1.TopDamage)
		{
			return false;
		}
		if (!object.Equals(TopDamageCompletedInfo, p1.TopDamageCompletedInfo))
		{
			return false;
		}
		if (!AffixIds_.Equals(p1.AffixIds_))
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		if (IsOpen != p1.IsOpen)
		{
			return false;
		}
		if (RewardTopStageIndex != p1.RewardTopStageIndex)
		{
			return false;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (RankTopDamage != p1.RankTopDamage)
		{
			return false;
		}
		if (RankIndex != p1.RankIndex)
		{
			return false;
		}
		if (OldTopDamage != p1.OldTopDamage)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (LevelId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelId);
		}
		if (IsCompleted)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsCompleted);
		}
		if (TopDamage != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(TopDamage);
		}
		if (TopDamageCompletedInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(TopDamageCompletedInfo);
		}
		AffixIds_.WriteTo(p1, _repeated_AffixIds_codec);
		if (StartTime != 0L)
		{
			p1.WriteRawTag(56);
			p1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			p1.WriteRawTag(64);
			p1.WriteInt64(EndTime);
		}
		if (IsOpen)
		{
			p1.WriteRawTag(72);
			p1.WriteBool(IsOpen);
		}
		if (RewardTopStageIndex != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(RewardTopStageIndex);
		}
		if (Version != 0L)
		{
			p1.WriteRawTag(88);
			p1.WriteInt64(Version);
		}
		if (RankTopDamage != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(RankTopDamage);
		}
		if (RankIndex != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(RankIndex);
		}
		if (OldTopDamage != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(OldTopDamage);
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
	public void MergeFrom(ProAbysslChallengeLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.LevelId != 0)
		{
			LevelId = p1.LevelId;
		}
		if (p1.IsCompleted)
		{
			IsCompleted = p1.IsCompleted;
		}
		if (p1.TopDamage != 0)
		{
			TopDamage = p1.TopDamage;
		}
		if (p1.TopDamageCompletedInfo_ != null)
		{
			if (TopDamageCompletedInfo_ == null)
			{
				TopDamageCompletedInfo_ = new ProAbysslChallengeLevelCompletedInfo();
			}
			TopDamageCompletedInfo.MergeFrom(p1.TopDamageCompletedInfo);
		}
		AffixIds_.Add(p1.AffixIds_);
		if (p1.StartTime != 0L)
		{
			StartTime = p1.StartTime;
		}
		if (p1.EndTime != 0L)
		{
			EndTime = p1.EndTime;
		}
		if (p1.IsOpen)
		{
			IsOpen = p1.IsOpen;
		}
		if (p1.RewardTopStageIndex != 0)
		{
			RewardTopStageIndex = p1.RewardTopStageIndex;
		}
		if (p1.Version != 0L)
		{
			Version = p1.Version;
		}
		if (p1.RankTopDamage != 0)
		{
			RankTopDamage = p1.RankTopDamage;
		}
		if (p1.RankIndex != 0)
		{
			RankIndex = p1.RankIndex;
		}
		if (p1.OldTopDamage != 0)
		{
			OldTopDamage = p1.OldTopDamage;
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
			case 8u:
				LevelId = p1.ReadInt32();
				break;
			case 16u:
				IsCompleted = p1.ReadBool();
				break;
			case 24u:
				TopDamage = p1.ReadInt32();
				break;
			case 42u:
				if (TopDamageCompletedInfo_ == null)
				{
					TopDamageCompletedInfo_ = new ProAbysslChallengeLevelCompletedInfo();
				}
				p1.ReadMessage(TopDamageCompletedInfo_);
				break;
			case 48u:
			case 50u:
				AffixIds_.AddEntriesFrom(p1, _repeated_AffixIds_codec);
				break;
			case 56u:
				StartTime = p1.ReadInt64();
				break;
			case 64u:
				EndTime = p1.ReadInt64();
				break;
			case 72u:
				IsOpen = p1.ReadBool();
				break;
			case 80u:
				RewardTopStageIndex = p1.ReadInt32();
				break;
			case 88u:
				Version = p1.ReadInt64();
				break;
			case 96u:
				RankTopDamage = p1.ReadInt32();
				break;
			case 104u:
				RankIndex = p1.ReadInt32();
				break;
			case 112u:
				OldTopDamage = p1.ReadInt32();
				break;
			}
		}
	}
}
