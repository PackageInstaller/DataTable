using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomeTravelCompleteAck : IMessage<HomeTravelCompleteAck>, IMessage, IEquatable<HomeTravelCompleteAck>, IDeepCloneable<HomeTravelCompleteAck>
{
	private static readonly MessageParser<HomeTravelCompleteAck> _parser = new MessageParser<HomeTravelCompleteAck>(() => new HomeTravelCompleteAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CityIdFieldNumber = 2;

	private int CityId_;

	public const int RewardFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Reward_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Reward_ = new RepeatedField<ProBagItemInfo>();

	public const int CityExpFieldNumber = 4;

	private int CityExp_;

	public const int CharacterExpFieldNumber = 5;

	private int CharacterExp_;

	public const int TravelHistoryFieldNumber = 6;

	private ProHomeTravelHistoryInfo TravelHistory_;

	[DebuggerNonUserCode]
	public static MessageParser<HomeTravelCompleteAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(43);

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
	public int CityId
	{
		get
		{
			return CityId_;
		}
		set
		{
			CityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Reward => Reward_;

	[DebuggerNonUserCode]
	public int CityExp
	{
		get
		{
			return CityExp_;
		}
		set
		{
			CityExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterExp
	{
		get
		{
			return CharacterExp_;
		}
		set
		{
			CharacterExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProHomeTravelHistoryInfo TravelHistory
	{
		get
		{
			return TravelHistory_;
		}
		set
		{
			TravelHistory_ = value;
		}
	}

	[DebuggerNonUserCode]
	public HomeTravelCompleteAck()
	{
	}

	[DebuggerNonUserCode]
	public HomeTravelCompleteAck(HomeTravelCompleteAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CityId_ = _1.CityId_;
		Reward_ = _1.Reward_.Clone();
		CityExp_ = _1.CityExp_;
		CharacterExp_ = _1.CharacterExp_;
		TravelHistory_ = ((_1.TravelHistory_ != null) ? _1.TravelHistory_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeTravelCompleteAck Clone()
	{
		return new HomeTravelCompleteAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HomeTravelCompleteAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeTravelCompleteAck _1)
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
		if (CityId != _1.CityId)
		{
			return false;
		}
		if (!Reward_.Equals(_1.Reward_))
		{
			return false;
		}
		if (CityExp != _1.CityExp)
		{
			return false;
		}
		if (CharacterExp != _1.CharacterExp)
		{
			return false;
		}
		if (!object.Equals(TravelHistory, _1.TravelHistory))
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
		if (CityId != 0)
		{
			num ^= CityId.GetHashCode();
		}
		num ^= Reward_.GetHashCode();
		if (CityExp != 0)
		{
			num ^= CityExp.GetHashCode();
		}
		if (CharacterExp != 0)
		{
			num ^= CharacterExp.GetHashCode();
		}
		if (TravelHistory_ != null)
		{
			num ^= TravelHistory.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (CityId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CityId);
		}
		Reward_.WriteTo(_1, _repeated_Reward_codec);
		if (CityExp != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CityExp);
		}
		if (CharacterExp != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CharacterExp);
		}
		if (TravelHistory_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(TravelHistory);
		}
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
		if (CityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityId);
		}
		num += Reward_.CalculateSize(_repeated_Reward_codec);
		if (CityExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityExp);
		}
		if (CharacterExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterExp);
		}
		if (TravelHistory_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TravelHistory);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeTravelCompleteAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.CityId != 0)
		{
			CityId = _1.CityId;
		}
		Reward_.Add(_1.Reward_);
		if (_1.CityExp != 0)
		{
			CityExp = _1.CityExp;
		}
		if (_1.CharacterExp != 0)
		{
			CharacterExp = _1.CharacterExp;
		}
		if (_1.TravelHistory_ != null)
		{
			if (TravelHistory_ == null)
			{
				TravelHistory_ = new ProHomeTravelHistoryInfo();
			}
			TravelHistory.MergeFrom(_1.TravelHistory);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				CityId = _1.ReadInt32();
				break;
			case 26u:
				Reward_.AddEntriesFrom(_1, _repeated_Reward_codec);
				break;
			case 32u:
				CityExp = _1.ReadInt32();
				break;
			case 40u:
				CharacterExp = _1.ReadInt32();
				break;
			case 50u:
				if (TravelHistory_ == null)
				{
					TravelHistory_ = new ProHomeTravelHistoryInfo();
				}
				_1.ReadMessage(TravelHistory_);
				break;
			}
		}
	}
}
