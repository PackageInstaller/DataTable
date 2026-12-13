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
	public ProCloudGalleryEntryInfo(ProCloudGalleryEntryInfo _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		DifficultyId_ = _1.DifficultyId_;
		LevelInfoList_ = _1.LevelInfoList_.Clone();
		CompletedDifficultyIdList_ = _1.CompletedDifficultyIdList_.Clone();
		ClaimedTopScoreRewardId_ = _1.ClaimedTopScoreRewardId_;
		TotalScore_ = _1.TotalScore_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCloudGalleryEntryInfo Clone()
	{
		return new ProCloudGalleryEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCloudGalleryEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCloudGalleryEntryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (DifficultyId != _1.DifficultyId)
		{
			return false;
		}
		if (!LevelInfoList_.Equals(_1.LevelInfoList_))
		{
			return false;
		}
		if (!CompletedDifficultyIdList_.Equals(_1.CompletedDifficultyIdList_))
		{
			return false;
		}
		if (ClaimedTopScoreRewardId != _1.ClaimedTopScoreRewardId)
		{
			return false;
		}
		if (TotalScore != _1.TotalScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (EntryId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EntryId);
		}
		if (DifficultyId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(DifficultyId);
		}
		LevelInfoList_.WriteTo(_1, _repeated_LevelInfoList_codec);
		CompletedDifficultyIdList_.WriteTo(_1, _repeated_CompletedDifficultyIdList_codec);
		if (ClaimedTopScoreRewardId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ClaimedTopScoreRewardId);
		}
		if (TotalScore != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(TotalScore);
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
	public void MergeFrom(ProCloudGalleryEntryInfo _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.DifficultyId != 0)
			{
				DifficultyId = _1.DifficultyId;
			}
			LevelInfoList_.Add(_1.LevelInfoList_);
			CompletedDifficultyIdList_.Add(_1.CompletedDifficultyIdList_);
			if (_1.ClaimedTopScoreRewardId != 0)
			{
				ClaimedTopScoreRewardId = _1.ClaimedTopScoreRewardId;
			}
			if (_1.TotalScore != 0)
			{
				TotalScore = _1.TotalScore;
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
				EntryId = _1.ReadInt32();
				break;
			case 16u:
				DifficultyId = _1.ReadInt32();
				break;
			case 26u:
				LevelInfoList_.AddEntriesFrom(_1, _repeated_LevelInfoList_codec);
				break;
			case 32u:
			case 34u:
				CompletedDifficultyIdList_.AddEntriesFrom(_1, _repeated_CompletedDifficultyIdList_codec);
				break;
			case 40u:
				ClaimedTopScoreRewardId = _1.ReadInt32();
				break;
			case 48u:
				TotalScore = _1.ReadInt32();
				break;
			}
		}
	}
}
