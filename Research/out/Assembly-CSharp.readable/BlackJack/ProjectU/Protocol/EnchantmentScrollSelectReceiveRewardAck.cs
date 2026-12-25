using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class EnchantmentScrollSelectReceiveRewardAck : IMessage<EnchantmentScrollSelectReceiveRewardAck>, IMessage, IEquatable<EnchantmentScrollSelectReceiveRewardAck>, IDeepCloneable<EnchantmentScrollSelectReceiveRewardAck>
{
	private static readonly MessageParser<EnchantmentScrollSelectReceiveRewardAck> _parser = new MessageParser<EnchantmentScrollSelectReceiveRewardAck>(() => new EnchantmentScrollSelectReceiveRewardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SelectTimesRewardIndexFieldNumber = 2;

	private int SelectTimesRewardIndex_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<EnchantmentScrollSelectReceiveRewardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(39);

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
	public int SelectTimesRewardIndex
	{
		get
		{
			return SelectTimesRewardIndex_;
		}
		set
		{
			SelectTimesRewardIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public EnchantmentScrollSelectReceiveRewardAck()
	{
	}

	[DebuggerNonUserCode]
	public EnchantmentScrollSelectReceiveRewardAck(EnchantmentScrollSelectReceiveRewardAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SelectTimesRewardIndex_ = p1.SelectTimesRewardIndex_;
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EnchantmentScrollSelectReceiveRewardAck Clone()
	{
		return new EnchantmentScrollSelectReceiveRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as EnchantmentScrollSelectReceiveRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(EnchantmentScrollSelectReceiveRewardAck p1)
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
		if (SelectTimesRewardIndex != p1.SelectTimesRewardIndex)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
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
		if (SelectTimesRewardIndex != 0)
		{
			num ^= SelectTimesRewardIndex.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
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
		if (SelectTimesRewardIndex != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SelectTimesRewardIndex);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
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
		if (SelectTimesRewardIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectTimesRewardIndex);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EnchantmentScrollSelectReceiveRewardAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.SelectTimesRewardIndex != 0)
			{
				SelectTimesRewardIndex = p1.SelectTimesRewardIndex;
			}
			Rewards_.Add(p1.Rewards_);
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
				SelectTimesRewardIndex = p1.ReadInt32();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
