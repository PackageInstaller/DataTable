using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProWuDaoCupEntryInfo : IMessage<ProWuDaoCupEntryInfo>, IMessage, IEquatable<ProWuDaoCupEntryInfo>, IDeepCloneable<ProWuDaoCupEntryInfo>
{
	private static readonly MessageParser<ProWuDaoCupEntryInfo> _parser = new MessageParser<ProWuDaoCupEntryInfo>(() => new ProWuDaoCupEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int CurrentDifficultyFieldNumber = 2;

	private int CurrentDifficulty_;

	public const int ProsperityLevelFieldNumber = 3;

	private int ProsperityLevel_;

	public const int FinishedLevelsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_FinishedLevels_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> FinishedLevels_ = new RepeatedField<int>();

	public const int PassedSectMaxFieldNumber = 5;

	private static readonly FieldCodec<ProWuDaoCupSectPassRecord> _repeated_PassedSectMax_codec = FieldCodec.ForMessage(42u, ProWuDaoCupSectPassRecord.Parser);

	private readonly RepeatedField<ProWuDaoCupSectPassRecord> PassedSectMax_ = new RepeatedField<ProWuDaoCupSectPassRecord>();

	public const int RewardedSlotsFieldNumber = 6;

	private static readonly FieldCodec<ProWuDaoCupRewardSlot> _repeated_RewardedSlots_codec = FieldCodec.ForMessage(50u, ProWuDaoCupRewardSlot.Parser);

	private readonly RepeatedField<ProWuDaoCupRewardSlot> RewardedSlots_ = new RepeatedField<ProWuDaoCupRewardSlot>();

	public const int ChampionsFieldNumber = 7;

	private static readonly FieldCodec<ProWuDaoCupChampion> _repeated_Champions_codec = FieldCodec.ForMessage(58u, ProWuDaoCupChampion.Parser);

	private readonly RepeatedField<ProWuDaoCupChampion> Champions_ = new RepeatedField<ProWuDaoCupChampion>();

	[DebuggerNonUserCode]
	public static MessageParser<ProWuDaoCupEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(106);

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
	public int CurrentDifficulty
	{
		get
		{
			return CurrentDifficulty_;
		}
		set
		{
			CurrentDifficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ProsperityLevel
	{
		get
		{
			return ProsperityLevel_;
		}
		set
		{
			ProsperityLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FinishedLevels => FinishedLevels_;

	[DebuggerNonUserCode]
	public RepeatedField<ProWuDaoCupSectPassRecord> PassedSectMax => PassedSectMax_;

	[DebuggerNonUserCode]
	public RepeatedField<ProWuDaoCupRewardSlot> RewardedSlots => RewardedSlots_;

	[DebuggerNonUserCode]
	public RepeatedField<ProWuDaoCupChampion> Champions => Champions_;

	[DebuggerNonUserCode]
	public ProWuDaoCupEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProWuDaoCupEntryInfo(ProWuDaoCupEntryInfo p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		CurrentDifficulty_ = p1.CurrentDifficulty_;
		ProsperityLevel_ = p1.ProsperityLevel_;
		FinishedLevels_ = p1.FinishedLevels_.Clone();
		PassedSectMax_ = p1.PassedSectMax_.Clone();
		RewardedSlots_ = p1.RewardedSlots_.Clone();
		Champions_ = p1.Champions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWuDaoCupEntryInfo Clone()
	{
		return new ProWuDaoCupEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProWuDaoCupEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWuDaoCupEntryInfo p1)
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
		if (CurrentDifficulty != p1.CurrentDifficulty)
		{
			return false;
		}
		if (ProsperityLevel != p1.ProsperityLevel)
		{
			return false;
		}
		if (!FinishedLevels_.Equals(p1.FinishedLevels_))
		{
			return false;
		}
		if (!PassedSectMax_.Equals(p1.PassedSectMax_))
		{
			return false;
		}
		if (!RewardedSlots_.Equals(p1.RewardedSlots_))
		{
			return false;
		}
		if (!Champions_.Equals(p1.Champions_))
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
		if (CurrentDifficulty != 0)
		{
			num ^= CurrentDifficulty.GetHashCode();
		}
		if (ProsperityLevel != 0)
		{
			num ^= ProsperityLevel.GetHashCode();
		}
		num ^= FinishedLevels_.GetHashCode();
		num ^= PassedSectMax_.GetHashCode();
		num ^= RewardedSlots_.GetHashCode();
		num ^= Champions_.GetHashCode();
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
		if (CurrentDifficulty != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CurrentDifficulty);
		}
		if (ProsperityLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ProsperityLevel);
		}
		FinishedLevels_.WriteTo(p1, _repeated_FinishedLevels_codec);
		PassedSectMax_.WriteTo(p1, _repeated_PassedSectMax_codec);
		RewardedSlots_.WriteTo(p1, _repeated_RewardedSlots_codec);
		Champions_.WriteTo(p1, _repeated_Champions_codec);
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
		if (CurrentDifficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentDifficulty);
		}
		if (ProsperityLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProsperityLevel);
		}
		num += FinishedLevels_.CalculateSize(_repeated_FinishedLevels_codec);
		num += PassedSectMax_.CalculateSize(_repeated_PassedSectMax_codec);
		num += RewardedSlots_.CalculateSize(_repeated_RewardedSlots_codec);
		num += Champions_.CalculateSize(_repeated_Champions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProWuDaoCupEntryInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.CurrentDifficulty != 0)
			{
				CurrentDifficulty = p1.CurrentDifficulty;
			}
			if (p1.ProsperityLevel != 0)
			{
				ProsperityLevel = p1.ProsperityLevel;
			}
			FinishedLevels_.Add(p1.FinishedLevels_);
			PassedSectMax_.Add(p1.PassedSectMax_);
			RewardedSlots_.Add(p1.RewardedSlots_);
			Champions_.Add(p1.Champions_);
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
				CurrentDifficulty = p1.ReadInt32();
				break;
			case 24u:
				ProsperityLevel = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				FinishedLevels_.AddEntriesFrom(p1, _repeated_FinishedLevels_codec);
				break;
			case 42u:
				PassedSectMax_.AddEntriesFrom(p1, _repeated_PassedSectMax_codec);
				break;
			case 50u:
				RewardedSlots_.AddEntriesFrom(p1, _repeated_RewardedSlots_codec);
				break;
			case 58u:
				Champions_.AddEntriesFrom(p1, _repeated_Champions_codec);
				break;
			}
		}
	}
}
