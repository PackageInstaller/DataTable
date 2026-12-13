using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSixXuanXuEntryInfo : IMessage<ProSixXuanXuEntryInfo>, IMessage, IEquatable<ProSixXuanXuEntryInfo>, IDeepCloneable<ProSixXuanXuEntryInfo>
{
	private static readonly MessageParser<ProSixXuanXuEntryInfo> _parser = new MessageParser<ProSixXuanXuEntryInfo>(() => new ProSixXuanXuEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int CompletedLevelIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CompletedLevelIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CompletedLevelIds_ = new RepeatedField<int>();

	public const int LevelRecordsFieldNumber = 3;

	private static readonly FieldCodec<ProSixXuanXuLevelRecordInfo> _repeated_LevelRecords_codec = FieldCodec.ForMessage(26u, ProSixXuanXuLevelRecordInfo.Parser);

	private readonly RepeatedField<ProSixXuanXuLevelRecordInfo> LevelRecords_ = new RepeatedField<ProSixXuanXuLevelRecordInfo>();

	public const int UnlockedTalismanIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_UnlockedTalismanIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> UnlockedTalismanIds_ = new RepeatedField<int>();

	public const int EquippedTalismanIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_EquippedTalismanIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> EquippedTalismanIds_ = new RepeatedField<int>();

	public const int ClaimedDamageRewardStageIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_ClaimedDamageRewardStageIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> ClaimedDamageRewardStageIds_ = new RepeatedField<int>();

	public const int LastRankScoreFieldNumber = 7;

	private int LastRankScore_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSixXuanXuEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SixXuanXuReflection.Descriptor.MessageTypes.get_Item(2);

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
	public RepeatedField<int> CompletedLevelIds => CompletedLevelIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProSixXuanXuLevelRecordInfo> LevelRecords => LevelRecords_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockedTalismanIds => UnlockedTalismanIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EquippedTalismanIds => EquippedTalismanIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ClaimedDamageRewardStageIds => ClaimedDamageRewardStageIds_;

	[DebuggerNonUserCode]
	public int LastRankScore
	{
		get
		{
			return LastRankScore_;
		}
		set
		{
			LastRankScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSixXuanXuEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSixXuanXuEntryInfo(ProSixXuanXuEntryInfo _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		CompletedLevelIds_ = _1.CompletedLevelIds_.Clone();
		LevelRecords_ = _1.LevelRecords_.Clone();
		UnlockedTalismanIds_ = _1.UnlockedTalismanIds_.Clone();
		EquippedTalismanIds_ = _1.EquippedTalismanIds_.Clone();
		ClaimedDamageRewardStageIds_ = _1.ClaimedDamageRewardStageIds_.Clone();
		LastRankScore_ = _1.LastRankScore_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSixXuanXuEntryInfo Clone()
	{
		return new ProSixXuanXuEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSixXuanXuEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSixXuanXuEntryInfo _1)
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
		if (!CompletedLevelIds_.Equals(_1.CompletedLevelIds_))
		{
			return false;
		}
		if (!LevelRecords_.Equals(_1.LevelRecords_))
		{
			return false;
		}
		if (!UnlockedTalismanIds_.Equals(_1.UnlockedTalismanIds_))
		{
			return false;
		}
		if (!EquippedTalismanIds_.Equals(_1.EquippedTalismanIds_))
		{
			return false;
		}
		if (!ClaimedDamageRewardStageIds_.Equals(_1.ClaimedDamageRewardStageIds_))
		{
			return false;
		}
		if (LastRankScore != _1.LastRankScore)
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
		num ^= CompletedLevelIds_.GetHashCode();
		num ^= LevelRecords_.GetHashCode();
		num ^= UnlockedTalismanIds_.GetHashCode();
		num ^= EquippedTalismanIds_.GetHashCode();
		num ^= ClaimedDamageRewardStageIds_.GetHashCode();
		if (LastRankScore != 0)
		{
			num ^= LastRankScore.GetHashCode();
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
		CompletedLevelIds_.WriteTo(_1, _repeated_CompletedLevelIds_codec);
		LevelRecords_.WriteTo(_1, _repeated_LevelRecords_codec);
		UnlockedTalismanIds_.WriteTo(_1, _repeated_UnlockedTalismanIds_codec);
		EquippedTalismanIds_.WriteTo(_1, _repeated_EquippedTalismanIds_codec);
		ClaimedDamageRewardStageIds_.WriteTo(_1, _repeated_ClaimedDamageRewardStageIds_codec);
		if (LastRankScore != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(LastRankScore);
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
		num += CompletedLevelIds_.CalculateSize(_repeated_CompletedLevelIds_codec);
		num += LevelRecords_.CalculateSize(_repeated_LevelRecords_codec);
		num += UnlockedTalismanIds_.CalculateSize(_repeated_UnlockedTalismanIds_codec);
		num += EquippedTalismanIds_.CalculateSize(_repeated_EquippedTalismanIds_codec);
		num += ClaimedDamageRewardStageIds_.CalculateSize(_repeated_ClaimedDamageRewardStageIds_codec);
		if (LastRankScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastRankScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSixXuanXuEntryInfo _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			CompletedLevelIds_.Add(_1.CompletedLevelIds_);
			LevelRecords_.Add(_1.LevelRecords_);
			UnlockedTalismanIds_.Add(_1.UnlockedTalismanIds_);
			EquippedTalismanIds_.Add(_1.EquippedTalismanIds_);
			ClaimedDamageRewardStageIds_.Add(_1.ClaimedDamageRewardStageIds_);
			if (_1.LastRankScore != 0)
			{
				LastRankScore = _1.LastRankScore;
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
			case 18u:
				CompletedLevelIds_.AddEntriesFrom(_1, _repeated_CompletedLevelIds_codec);
				break;
			case 26u:
				LevelRecords_.AddEntriesFrom(_1, _repeated_LevelRecords_codec);
				break;
			case 32u:
			case 34u:
				UnlockedTalismanIds_.AddEntriesFrom(_1, _repeated_UnlockedTalismanIds_codec);
				break;
			case 40u:
			case 42u:
				EquippedTalismanIds_.AddEntriesFrom(_1, _repeated_EquippedTalismanIds_codec);
				break;
			case 48u:
			case 50u:
				ClaimedDamageRewardStageIds_.AddEntriesFrom(_1, _repeated_ClaimedDamageRewardStageIds_codec);
				break;
			case 56u:
				LastRankScore = _1.ReadInt32();
				break;
			}
		}
	}
}
