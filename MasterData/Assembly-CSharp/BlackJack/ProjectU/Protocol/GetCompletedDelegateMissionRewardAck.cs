using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetCompletedDelegateMissionRewardAck : IMessage<GetCompletedDelegateMissionRewardAck>, IMessage, IEquatable<GetCompletedDelegateMissionRewardAck>, IDeepCloneable<GetCompletedDelegateMissionRewardAck>
{
	private static readonly MessageParser<GetCompletedDelegateMissionRewardAck> _parser = new MessageParser<GetCompletedDelegateMissionRewardAck>(() => new GetCompletedDelegateMissionRewardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ConfigIdFieldNumber = 2;

	private int ConfigId_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int BonusRewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_BonusRewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> BonusRewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GetCompletedDelegateMissionRewardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DelegateMissionReflection.Descriptor.MessageTypes.get_Item(5);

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
	public int ConfigId
	{
		get
		{
			return ConfigId_;
		}
		set
		{
			ConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> BonusRewards => BonusRewards_;

	[DebuggerNonUserCode]
	public GetCompletedDelegateMissionRewardAck()
	{
	}

	[DebuggerNonUserCode]
	public GetCompletedDelegateMissionRewardAck(GetCompletedDelegateMissionRewardAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ConfigId_ = _1.ConfigId_;
		Rewards_ = _1.Rewards_.Clone();
		BonusRewards_ = _1.BonusRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetCompletedDelegateMissionRewardAck Clone()
	{
		return new GetCompletedDelegateMissionRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GetCompletedDelegateMissionRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetCompletedDelegateMissionRewardAck _1)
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
		if (ConfigId != _1.ConfigId)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		if (!BonusRewards_.Equals(_1.BonusRewards_))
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
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
		num ^= BonusRewards_.GetHashCode();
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
		if (ConfigId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ConfigId);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		BonusRewards_.WriteTo(_1, _repeated_BonusRewards_codec);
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
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		num += BonusRewards_.CalculateSize(_repeated_BonusRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetCompletedDelegateMissionRewardAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.ConfigId != 0)
			{
				ConfigId = _1.ConfigId;
			}
			Rewards_.Add(_1.Rewards_);
			BonusRewards_.Add(_1.BonusRewards_);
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
				ConfigId = _1.ReadInt32();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			case 34u:
				BonusRewards_.AddEntriesFrom(_1, _repeated_BonusRewards_codec);
				break;
			}
		}
	}
}
