using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RiftBattleSectionRaidAck : IMessage<RiftBattleSectionRaidAck>, IMessage, IEquatable<RiftBattleSectionRaidAck>, IDeepCloneable<RiftBattleSectionRaidAck>
{
	private static readonly MessageParser<RiftBattleSectionRaidAck> _parser = new MessageParser<RiftBattleSectionRaidAck>(() => new RiftBattleSectionRaidAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SectionIdFieldNumber = 2;

	private int SectionId_;

	public const int NumsFieldNumber = 3;

	private int Nums_;

	public const int RewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int NoviceSpeedRewardsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_NoviceSpeedRewards_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> NoviceSpeedRewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<RiftBattleSectionRaidAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RiftReflection.Descriptor.MessageTypes.get_Item(5);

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
	public int SectionId
	{
		get
		{
			return SectionId_;
		}
		set
		{
			SectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Nums
	{
		get
		{
			return Nums_;
		}
		set
		{
			Nums_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> NoviceSpeedRewards => NoviceSpeedRewards_;

	[DebuggerNonUserCode]
	public RiftBattleSectionRaidAck()
	{
	}

	[DebuggerNonUserCode]
	public RiftBattleSectionRaidAck(RiftBattleSectionRaidAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SectionId_ = _1.SectionId_;
		Nums_ = _1.Nums_;
		Rewards_ = _1.Rewards_.Clone();
		NoviceSpeedRewards_ = _1.NoviceSpeedRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftBattleSectionRaidAck Clone()
	{
		return new RiftBattleSectionRaidAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RiftBattleSectionRaidAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftBattleSectionRaidAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (SectionId != _1.SectionId)
		{
			return false;
		}
		if (Nums != _1.Nums)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		if (!NoviceSpeedRewards_.Equals(_1.NoviceSpeedRewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (SectionId != 0)
		{
			num ^= SectionId.GetHashCode();
		}
		if (Nums != 0)
		{
			num ^= Nums.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
		num ^= NoviceSpeedRewards_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (SectionId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SectionId);
		}
		if (Nums != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Nums);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		NoviceSpeedRewards_.WriteTo(_1, _repeated_NoviceSpeedRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		if (SectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectionId);
		}
		if (Nums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Nums);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		num += NoviceSpeedRewards_.CalculateSize(_repeated_NoviceSpeedRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RiftBattleSectionRaidAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.SectionId != 0)
			{
				SectionId = _1.SectionId;
			}
			if (_1.Nums != 0)
			{
				Nums = _1.Nums;
			}
			Rewards_.Add(_1.Rewards_);
			NoviceSpeedRewards_.Add(_1.NoviceSpeedRewards_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				SectionId = _1.ReadInt32();
				break;
			case 24u:
				Nums = _1.ReadInt32();
				break;
			case 34u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			case 42u:
				NoviceSpeedRewards_.AddEntriesFrom(_1, _repeated_NoviceSpeedRewards_codec);
				break;
			}
		}
	}
}
