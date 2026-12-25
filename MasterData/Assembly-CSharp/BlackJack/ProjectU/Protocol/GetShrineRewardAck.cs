using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetShrineRewardAck : IMessage<GetShrineRewardAck>, IMessage, IEquatable<GetShrineRewardAck>, IDeepCloneable<GetShrineRewardAck>
{
	private static readonly MessageParser<GetShrineRewardAck> _parser = new MessageParser<GetShrineRewardAck>(() => new GetShrineRewardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RewardTypeFieldNumber = 2;

	private int RewardType_;

	public const int BonusRewardIdFieldNumber = 3;

	private int BonusRewardId_;

	public const int DailyRewardFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_DailyReward_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> DailyReward_ = new RepeatedField<ProBagItemInfo>();

	public const int BonusRewardFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_BonusReward_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> BonusReward_ = new RepeatedField<ProBagItemInfo>();

	public const int AccumulateRewardFieldNumber = 6;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_AccumulateReward_codec = FieldCodec.ForMessage(50u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> AccumulateReward_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GetShrineRewardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShrineReflection.Descriptor.MessageTypes.get_Item(3);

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
	public int RewardType
	{
		get
		{
			return RewardType_;
		}
		set
		{
			RewardType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BonusRewardId
	{
		get
		{
			return BonusRewardId_;
		}
		set
		{
			BonusRewardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> DailyReward => DailyReward_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> BonusReward => BonusReward_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> AccumulateReward => AccumulateReward_;

	[DebuggerNonUserCode]
	public GetShrineRewardAck()
	{
	}

	[DebuggerNonUserCode]
	public GetShrineRewardAck(GetShrineRewardAck p1)
		: this()
	{
		Result_ = p1.Result_;
		RewardType_ = p1.RewardType_;
		BonusRewardId_ = p1.BonusRewardId_;
		DailyReward_ = p1.DailyReward_.Clone();
		BonusReward_ = p1.BonusReward_.Clone();
		AccumulateReward_ = p1.AccumulateReward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetShrineRewardAck Clone()
	{
		return new GetShrineRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GetShrineRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetShrineRewardAck p1)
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
		if (RewardType != p1.RewardType)
		{
			return false;
		}
		if (BonusRewardId != p1.BonusRewardId)
		{
			return false;
		}
		if (!DailyReward_.Equals(p1.DailyReward_))
		{
			return false;
		}
		if (!BonusReward_.Equals(p1.BonusReward_))
		{
			return false;
		}
		if (!AccumulateReward_.Equals(p1.AccumulateReward_))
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
		if (RewardType != 0)
		{
			num ^= RewardType.GetHashCode();
		}
		if (BonusRewardId != 0)
		{
			num ^= BonusRewardId.GetHashCode();
		}
		num ^= DailyReward_.GetHashCode();
		num ^= BonusReward_.GetHashCode();
		num ^= AccumulateReward_.GetHashCode();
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
		if (RewardType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RewardType);
		}
		if (BonusRewardId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BonusRewardId);
		}
		DailyReward_.WriteTo(p1, _repeated_DailyReward_codec);
		BonusReward_.WriteTo(p1, _repeated_BonusReward_codec);
		AccumulateReward_.WriteTo(p1, _repeated_AccumulateReward_codec);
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
		if (RewardType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardType);
		}
		if (BonusRewardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BonusRewardId);
		}
		num += DailyReward_.CalculateSize(_repeated_DailyReward_codec);
		num += BonusReward_.CalculateSize(_repeated_BonusReward_codec);
		num += AccumulateReward_.CalculateSize(_repeated_AccumulateReward_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetShrineRewardAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.RewardType != 0)
			{
				RewardType = p1.RewardType;
			}
			if (p1.BonusRewardId != 0)
			{
				BonusRewardId = p1.BonusRewardId;
			}
			DailyReward_.Add(p1.DailyReward_);
			BonusReward_.Add(p1.BonusReward_);
			AccumulateReward_.Add(p1.AccumulateReward_);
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
				RewardType = p1.ReadInt32();
				break;
			case 24u:
				BonusRewardId = p1.ReadInt32();
				break;
			case 34u:
				DailyReward_.AddEntriesFrom(p1, _repeated_DailyReward_codec);
				break;
			case 42u:
				BonusReward_.AddEntriesFrom(p1, _repeated_BonusReward_codec);
				break;
			case 50u:
				AccumulateReward_.AddEntriesFrom(p1, _repeated_AccumulateReward_codec);
				break;
			}
		}
	}
}
