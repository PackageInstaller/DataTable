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
	public GetShrineRewardAck(GetShrineRewardAck _1)
		: this()
	{
		Result_ = _1.Result_;
		RewardType_ = _1.RewardType_;
		BonusRewardId_ = _1.BonusRewardId_;
		DailyReward_ = _1.DailyReward_.Clone();
		BonusReward_ = _1.BonusReward_.Clone();
		AccumulateReward_ = _1.AccumulateReward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetShrineRewardAck Clone()
	{
		return new GetShrineRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GetShrineRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetShrineRewardAck _1)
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
		if (RewardType != _1.RewardType)
		{
			return false;
		}
		if (BonusRewardId != _1.BonusRewardId)
		{
			return false;
		}
		if (!DailyReward_.Equals(_1.DailyReward_))
		{
			return false;
		}
		if (!BonusReward_.Equals(_1.BonusReward_))
		{
			return false;
		}
		if (!AccumulateReward_.Equals(_1.AccumulateReward_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (RewardType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(RewardType);
		}
		if (BonusRewardId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BonusRewardId);
		}
		DailyReward_.WriteTo(_1, _repeated_DailyReward_codec);
		BonusReward_.WriteTo(_1, _repeated_BonusReward_codec);
		AccumulateReward_.WriteTo(_1, _repeated_AccumulateReward_codec);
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
	public void MergeFrom(GetShrineRewardAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.RewardType != 0)
			{
				RewardType = _1.RewardType;
			}
			if (_1.BonusRewardId != 0)
			{
				BonusRewardId = _1.BonusRewardId;
			}
			DailyReward_.Add(_1.DailyReward_);
			BonusReward_.Add(_1.BonusReward_);
			AccumulateReward_.Add(_1.AccumulateReward_);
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
				RewardType = _1.ReadInt32();
				break;
			case 24u:
				BonusRewardId = _1.ReadInt32();
				break;
			case 34u:
				DailyReward_.AddEntriesFrom(_1, _repeated_DailyReward_codec);
				break;
			case 42u:
				BonusReward_.AddEntriesFrom(_1, _repeated_BonusReward_codec);
				break;
			case 50u:
				AccumulateReward_.AddEntriesFrom(_1, _repeated_AccumulateReward_codec);
				break;
			}
		}
	}
}
