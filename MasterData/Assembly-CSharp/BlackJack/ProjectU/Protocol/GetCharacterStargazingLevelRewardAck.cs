using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetCharacterStargazingLevelRewardAck : IMessage<GetCharacterStargazingLevelRewardAck>, IMessage, IEquatable<GetCharacterStargazingLevelRewardAck>, IDeepCloneable<GetCharacterStargazingLevelRewardAck>
{
	private static readonly MessageParser<GetCharacterStargazingLevelRewardAck> _parser = new MessageParser<GetCharacterStargazingLevelRewardAck>(() => new GetCharacterStargazingLevelRewardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharIdFieldNumber = 2;

	private int CharId_;

	public const int RewardLevelFieldNumber = 3;

	private int RewardLevel_;

	public const int RewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GetCharacterStargazingLevelRewardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(49);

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
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardLevel
	{
		get
		{
			return RewardLevel_;
		}
		set
		{
			RewardLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public GetCharacterStargazingLevelRewardAck()
	{
	}

	[DebuggerNonUserCode]
	public GetCharacterStargazingLevelRewardAck(GetCharacterStargazingLevelRewardAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CharId_ = _1.CharId_;
		RewardLevel_ = _1.RewardLevel_;
		Rewards_ = _1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetCharacterStargazingLevelRewardAck Clone()
	{
		return new GetCharacterStargazingLevelRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GetCharacterStargazingLevelRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetCharacterStargazingLevelRewardAck _1)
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
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (RewardLevel != _1.RewardLevel)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (RewardLevel != 0)
		{
			num ^= RewardLevel.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CharId);
		}
		if (RewardLevel != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RewardLevel);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (RewardLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardLevel);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetCharacterStargazingLevelRewardAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.RewardLevel != 0)
			{
				RewardLevel = _1.RewardLevel;
			}
			Rewards_.Add(_1.Rewards_);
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
				CharId = _1.ReadInt32();
				break;
			case 24u:
				RewardLevel = _1.ReadInt32();
				break;
			case 34u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
