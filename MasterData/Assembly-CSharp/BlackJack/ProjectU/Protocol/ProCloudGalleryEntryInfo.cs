using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCloudGalleryEntryInfo : IMessage<ProCloudGalleryEntryInfo>, IMessage, IEquatable<ProCloudGalleryEntryInfo>, IDeepCloneable<ProCloudGalleryEntryInfo>
{
	private static readonly MessageParser<ProCloudGalleryEntryInfo> _parser = new MessageParser<ProCloudGalleryEntryInfo>(() => new ProCloudGalleryEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int DifficultyIdFieldNumber = 2;

	private int DifficultyId_;

	public const int LevelInfoListFieldNumber = 3;

	private static readonly FieldCodec<ProCloudGalleryLevelInfo> _repeated_LevelInfoList_codec = FieldCodec.ForMessage(26u, ProCloudGalleryLevelInfo.Parser);

	private readonly RepeatedField<ProCloudGalleryLevelInfo> LevelInfoList_ = new RepeatedField<ProCloudGalleryLevelInfo>();

	public const int CompletedDifficultyIdListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_CompletedDifficultyIdList_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> CompletedDifficultyIdList_ = new RepeatedField<int>();

	public const int ClaimedTopScoreRewardIdFieldNumber = 5;

	private int ClaimedTopScoreRewardId_;

	public const int TotalScoreFieldNumber = 6;

	private int TotalScore_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCloudGalleryEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(386);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DifficultyId
	{
		get
		{
			return DifficultyId_;
		}
		set
		{
			DifficultyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProCloudGalleryLevelInfo> LevelInfoList => LevelInfoList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CompletedDifficultyIdList => CompletedDifficultyIdList_;

	[DebuggerNonUserCode]
	public int ClaimedTopScoreRewardId
	{
		get
		{
			return ClaimedTopScoreRewardId_;
		}
		set
		{
			ClaimedTopScoreRewardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalScore
	{
		get
		{
			return TotalScore_;
		}
		set
		{
			TotalScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCloudGalleryEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCloudGalleryEntryInfo(ProCloudGalleryEntryInfo p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		DifficultyId_ = p1.DifficultyId_;
		LevelInfoList_ = p1.LevelInfoList_.Clone();
		CompletedDifficultyIdList_ = p1.CompletedDifficultyIdList_.Clone();
		ClaimedTopScoreRewardId_ = p1.ClaimedTopScoreRewardId_;
		TotalScore_ = p1.TotalScore_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCloudGalleryEntryInfo Clone()
	{
		return new ProCloudGalleryEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCloudGalleryEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCloudGalleryEntryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (DifficultyId != p1.DifficultyId)
		{
			return false;
		}
		if (!LevelInfoList_.Equals(p1.LevelInfoList_))
		{
			return false;
		}
		if (!CompletedDifficultyIdList_.Equals(p1.CompletedDifficultyIdList_))
		{
			return false;
		}
		if (ClaimedTopScoreRewardId != p1.ClaimedTopScoreRewardId)
		{
			return false;
		}
		if (TotalScore != p1.TotalScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (DifficultyId != 0)
		{
			num ^= DifficultyId.GetHashCode();
		}
		num ^= LevelInfoList_.GetHashCode();
		num ^= CompletedDifficultyIdList_.GetHashCode();
		if (ClaimedTopScoreRewardId != 0)
		{
			num ^= ClaimedTopScoreRewardId.GetHashCode();
		}
		if (TotalScore != 0)
		{
			num ^= TotalScore.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (DifficultyId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(DifficultyId);
		}
		LevelInfoList_.WriteTo(p1, _repeated_LevelInfoList_codec);
		CompletedDifficultyIdList_.WriteTo(p1, _repeated_CompletedDifficultyIdList_codec);
		if (ClaimedTopScoreRewardId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ClaimedTopScoreRewardId);
		}
		if (TotalScore != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(TotalScore);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (DifficultyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DifficultyId);
		}
		num += LevelInfoList_.CalculateSize(_repeated_LevelInfoList_codec);
		num += CompletedDifficultyIdList_.CalculateSize(_repeated_CompletedDifficultyIdList_codec);
		if (ClaimedTopScoreRewardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ClaimedTopScoreRewardId);
		}
		if (TotalScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCloudGalleryEntryInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.DifficultyId != 0)
			{
				DifficultyId = p1.DifficultyId;
			}
			LevelInfoList_.Add(p1.LevelInfoList_);
			CompletedDifficultyIdList_.Add(p1.CompletedDifficultyIdList_);
			if (p1.ClaimedTopScoreRewardId != 0)
			{
				ClaimedTopScoreRewardId = p1.ClaimedTopScoreRewardId;
			}
			if (p1.TotalScore != 0)
			{
				TotalScore = p1.TotalScore;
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
				EntryId = p1.ReadInt32();
				break;
			case 16u:
				DifficultyId = p1.ReadInt32();
				break;
			case 26u:
				LevelInfoList_.AddEntriesFrom(p1, _repeated_LevelInfoList_codec);
				break;
			case 32u:
			case 34u:
				CompletedDifficultyIdList_.AddEntriesFrom(p1, _repeated_CompletedDifficultyIdList_codec);
				break;
			case 40u:
				ClaimedTopScoreRewardId = p1.ReadInt32();
				break;
			case 48u:
				TotalScore = p1.ReadInt32();
				break;
			}
		}
	}
}
