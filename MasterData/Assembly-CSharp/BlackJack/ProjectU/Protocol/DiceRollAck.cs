using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DiceRollAck : IMessage<DiceRollAck>, IMessage, IEquatable<DiceRollAck>, IDeepCloneable<DiceRollAck>
{
	private static readonly MessageParser<DiceRollAck> _parser = new MessageParser<DiceRollAck>(() => new DiceRollAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ActivityIdFieldNumber = 2;

	private int ActivityId_;

	public const int IsTenFieldNumber = 3;

	private bool IsTen_;

	public const int StopSlotFieldNumber = 4;

	private int StopSlot_;

	public const int DiceRoundFieldNumber = 5;

	private int DiceRound_;

	public const int LuckyValueFieldNumber = 6;

	private int LuckyValue_;

	public const int RollNumFieldNumber = 7;

	private int RollNum_;

	public const int IsLuckyFieldNumber = 8;

	private bool IsLucky_;

	public const int RewardsFieldNumber = 9;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(74u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int RewardTicksFieldNumber = 10;

	private long RewardTicks_;

	[DebuggerNonUserCode]
	public static MessageParser<DiceRollAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DiceReflection.Descriptor.MessageTypes.get_Item(2);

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
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsTen
	{
		get
		{
			return IsTen_;
		}
		set
		{
			IsTen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StopSlot
	{
		get
		{
			return StopSlot_;
		}
		set
		{
			StopSlot_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DiceRound
	{
		get
		{
			return DiceRound_;
		}
		set
		{
			DiceRound_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LuckyValue
	{
		get
		{
			return LuckyValue_;
		}
		set
		{
			LuckyValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RollNum
	{
		get
		{
			return RollNum_;
		}
		set
		{
			RollNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsLucky
	{
		get
		{
			return IsLucky_;
		}
		set
		{
			IsLucky_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public long RewardTicks
	{
		get
		{
			return RewardTicks_;
		}
		set
		{
			RewardTicks_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DiceRollAck()
	{
	}

	[DebuggerNonUserCode]
	public DiceRollAck(DiceRollAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ActivityId_ = p1.ActivityId_;
		IsTen_ = p1.IsTen_;
		StopSlot_ = p1.StopSlot_;
		DiceRound_ = p1.DiceRound_;
		LuckyValue_ = p1.LuckyValue_;
		RollNum_ = p1.RollNum_;
		IsLucky_ = p1.IsLucky_;
		Rewards_ = p1.Rewards_.Clone();
		RewardTicks_ = p1.RewardTicks_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DiceRollAck Clone()
	{
		return new DiceRollAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DiceRollAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(DiceRollAck p1)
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
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (IsTen != p1.IsTen)
		{
			return false;
		}
		if (StopSlot != p1.StopSlot)
		{
			return false;
		}
		if (DiceRound != p1.DiceRound)
		{
			return false;
		}
		if (LuckyValue != p1.LuckyValue)
		{
			return false;
		}
		if (RollNum != p1.RollNum)
		{
			return false;
		}
		if (IsLucky != p1.IsLucky)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
		{
			return false;
		}
		if (RewardTicks != p1.RewardTicks)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (IsTen)
		{
			num ^= IsTen.GetHashCode();
		}
		if (StopSlot != 0)
		{
			num ^= StopSlot.GetHashCode();
		}
		if (DiceRound != 0)
		{
			num ^= DiceRound.GetHashCode();
		}
		if (LuckyValue != 0)
		{
			num ^= LuckyValue.GetHashCode();
		}
		if (RollNum != 0)
		{
			num ^= RollNum.GetHashCode();
		}
		if (IsLucky)
		{
			num ^= IsLucky.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
		if (RewardTicks != 0L)
		{
			num ^= RewardTicks.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (ActivityId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ActivityId);
		}
		if (IsTen)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsTen);
		}
		if (StopSlot != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(StopSlot);
		}
		if (DiceRound != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DiceRound);
		}
		if (LuckyValue != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(LuckyValue);
		}
		if (RollNum != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(RollNum);
		}
		if (IsLucky)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(IsLucky);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		if (RewardTicks != 0L)
		{
			p1.WriteRawTag(80);
			p1.WriteInt64(RewardTicks);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (IsTen)
		{
			num += 2;
		}
		if (StopSlot != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StopSlot);
		}
		if (DiceRound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DiceRound);
		}
		if (LuckyValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LuckyValue);
		}
		if (RollNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RollNum);
		}
		if (IsLucky)
		{
			num += 2;
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (RewardTicks != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RewardTicks);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DiceRollAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
			}
			if (p1.IsTen)
			{
				IsTen = p1.IsTen;
			}
			if (p1.StopSlot != 0)
			{
				StopSlot = p1.StopSlot;
			}
			if (p1.DiceRound != 0)
			{
				DiceRound = p1.DiceRound;
			}
			if (p1.LuckyValue != 0)
			{
				LuckyValue = p1.LuckyValue;
			}
			if (p1.RollNum != 0)
			{
				RollNum = p1.RollNum;
			}
			if (p1.IsLucky)
			{
				IsLucky = p1.IsLucky;
			}
			Rewards_.Add(p1.Rewards_);
			if (p1.RewardTicks != 0L)
			{
				RewardTicks = p1.RewardTicks;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				ActivityId = p1.ReadInt32();
				break;
			case 24u:
				IsTen = p1.ReadBool();
				break;
			case 32u:
				StopSlot = p1.ReadInt32();
				break;
			case 40u:
				DiceRound = p1.ReadInt32();
				break;
			case 48u:
				LuckyValue = p1.ReadInt32();
				break;
			case 56u:
				RollNum = p1.ReadInt32();
				break;
			case 64u:
				IsLucky = p1.ReadBool();
				break;
			case 74u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			case 80u:
				RewardTicks = p1.ReadInt64();
				break;
			}
		}
	}
}
