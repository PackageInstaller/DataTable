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
	public ProSixXuanXuEntryInfo(ProSixXuanXuEntryInfo p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		CompletedLevelIds_ = p1.CompletedLevelIds_.Clone();
		LevelRecords_ = p1.LevelRecords_.Clone();
		UnlockedTalismanIds_ = p1.UnlockedTalismanIds_.Clone();
		EquippedTalismanIds_ = p1.EquippedTalismanIds_.Clone();
		ClaimedDamageRewardStageIds_ = p1.ClaimedDamageRewardStageIds_.Clone();
		LastRankScore_ = p1.LastRankScore_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSixXuanXuEntryInfo Clone()
	{
		return new ProSixXuanXuEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSixXuanXuEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSixXuanXuEntryInfo p1)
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
		if (!CompletedLevelIds_.Equals(p1.CompletedLevelIds_))
		{
			return false;
		}
		if (!LevelRecords_.Equals(p1.LevelRecords_))
		{
			return false;
		}
		if (!UnlockedTalismanIds_.Equals(p1.UnlockedTalismanIds_))
		{
			return false;
		}
		if (!EquippedTalismanIds_.Equals(p1.EquippedTalismanIds_))
		{
			return false;
		}
		if (!ClaimedDamageRewardStageIds_.Equals(p1.ClaimedDamageRewardStageIds_))
		{
			return false;
		}
		if (LastRankScore != p1.LastRankScore)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		CompletedLevelIds_.WriteTo(p1, _repeated_CompletedLevelIds_codec);
		LevelRecords_.WriteTo(p1, _repeated_LevelRecords_codec);
		UnlockedTalismanIds_.WriteTo(p1, _repeated_UnlockedTalismanIds_codec);
		EquippedTalismanIds_.WriteTo(p1, _repeated_EquippedTalismanIds_codec);
		ClaimedDamageRewardStageIds_.WriteTo(p1, _repeated_ClaimedDamageRewardStageIds_codec);
		if (LastRankScore != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(LastRankScore);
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
	public void MergeFrom(ProSixXuanXuEntryInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			CompletedLevelIds_.Add(p1.CompletedLevelIds_);
			LevelRecords_.Add(p1.LevelRecords_);
			UnlockedTalismanIds_.Add(p1.UnlockedTalismanIds_);
			EquippedTalismanIds_.Add(p1.EquippedTalismanIds_);
			ClaimedDamageRewardStageIds_.Add(p1.ClaimedDamageRewardStageIds_);
			if (p1.LastRankScore != 0)
			{
				LastRankScore = p1.LastRankScore;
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
			case 18u:
				CompletedLevelIds_.AddEntriesFrom(p1, _repeated_CompletedLevelIds_codec);
				break;
			case 26u:
				LevelRecords_.AddEntriesFrom(p1, _repeated_LevelRecords_codec);
				break;
			case 32u:
			case 34u:
				UnlockedTalismanIds_.AddEntriesFrom(p1, _repeated_UnlockedTalismanIds_codec);
				break;
			case 40u:
			case 42u:
				EquippedTalismanIds_.AddEntriesFrom(p1, _repeated_EquippedTalismanIds_codec);
				break;
			case 48u:
			case 50u:
				ClaimedDamageRewardStageIds_.AddEntriesFrom(p1, _repeated_ClaimedDamageRewardStageIds_codec);
				break;
			case 56u:
				LastRankScore = p1.ReadInt32();
				break;
			}
		}
	}
}
