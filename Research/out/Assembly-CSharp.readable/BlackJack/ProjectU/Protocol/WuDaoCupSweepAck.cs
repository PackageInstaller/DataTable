using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WuDaoCupSweepAck : IMessage<WuDaoCupSweepAck>, IMessage, IEquatable<WuDaoCupSweepAck>, IDeepCloneable<WuDaoCupSweepAck>
{
	private static readonly MessageParser<WuDaoCupSweepAck> _parser = new MessageParser<WuDaoCupSweepAck>(() => new WuDaoCupSweepAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int LevelIdFieldNumber = 3;

	private int LevelId_;

	public const int RewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int RewardSlotsFieldNumber = 5;

	private static readonly FieldCodec<ProWuDaoCupRewardSlot> _repeated_RewardSlots_codec = FieldCodec.ForMessage(42u, ProWuDaoCupRewardSlot.Parser);

	private readonly RepeatedField<ProWuDaoCupRewardSlot> RewardSlots_ = new RepeatedField<ProWuDaoCupRewardSlot>();

	public const int FinishedLevelsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_FinishedLevels_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> FinishedLevels_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<WuDaoCupSweepAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WuDaoCupReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProWuDaoCupRewardSlot> RewardSlots => RewardSlots_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FinishedLevels => FinishedLevels_;

	[DebuggerNonUserCode]
	public WuDaoCupSweepAck()
	{
	}

	[DebuggerNonUserCode]
	public WuDaoCupSweepAck(WuDaoCupSweepAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		LevelId_ = p1.LevelId_;
		Rewards_ = p1.Rewards_.Clone();
		RewardSlots_ = p1.RewardSlots_.Clone();
		FinishedLevels_ = p1.FinishedLevels_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WuDaoCupSweepAck Clone()
	{
		return new WuDaoCupSweepAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as WuDaoCupSweepAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(WuDaoCupSweepAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
		{
			return false;
		}
		if (!RewardSlots_.Equals(p1.RewardSlots_))
		{
			return false;
		}
		if (!FinishedLevels_.Equals(p1.FinishedLevels_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
		num ^= RewardSlots_.GetHashCode();
		num ^= FinishedLevels_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		if (LevelId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LevelId);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		RewardSlots_.WriteTo(p1, _repeated_RewardSlots_codec);
		FinishedLevels_.WriteTo(p1, _repeated_FinishedLevels_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		num += RewardSlots_.CalculateSize(_repeated_RewardSlots_codec);
		num += FinishedLevels_.CalculateSize(_repeated_FinishedLevels_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WuDaoCupSweepAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			Rewards_.Add(p1.Rewards_);
			RewardSlots_.Add(p1.RewardSlots_);
			FinishedLevels_.Add(p1.FinishedLevels_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				EntryId = p1.ReadInt32();
				break;
			case 24u:
				LevelId = p1.ReadInt32();
				break;
			case 34u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			case 42u:
				RewardSlots_.AddEntriesFrom(p1, _repeated_RewardSlots_codec);
				break;
			case 48u:
			case 50u:
				FinishedLevels_.AddEntriesFrom(p1, _repeated_FinishedLevels_codec);
				break;
			}
		}
	}
}
