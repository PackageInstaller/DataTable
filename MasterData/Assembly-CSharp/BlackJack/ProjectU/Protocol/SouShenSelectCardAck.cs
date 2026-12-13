using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenSelectCardAck : IMessage<SouShenSelectCardAck>, IMessage, IEquatable<SouShenSelectCardAck>, IDeepCloneable<SouShenSelectCardAck>
{
	private static readonly MessageParser<SouShenSelectCardAck> _parser = new MessageParser<SouShenSelectCardAck>(() => new SouShenSelectCardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CardPoolIdFieldNumber = 2;

	private int CardPoolId_;

	public const int CardNumFieldNumber = 3;

	private int CardNum_;

	public const int PoolInfoFieldNumber = 4;

	private ProSouShenCardPoolInfo PoolInfo_;

	public const int CardIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_CardIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> CardIds_ = new RepeatedField<int>();

	public const int DecomposeCardIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_DecomposeCardIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> DecomposeCardIds_ = new RepeatedField<int>();

	public const int DecomposeItemNumFieldNumber = 7;

	private int DecomposeItemNum_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenSelectCardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(65);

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
	public int CardPoolId
	{
		get
		{
			return CardPoolId_;
		}
		set
		{
			CardPoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CardNum
	{
		get
		{
			return CardNum_;
		}
		set
		{
			CardNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenCardPoolInfo PoolInfo
	{
		get
		{
			return PoolInfo_;
		}
		set
		{
			PoolInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CardIds => CardIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DecomposeCardIds => DecomposeCardIds_;

	[DebuggerNonUserCode]
	public int DecomposeItemNum
	{
		get
		{
			return DecomposeItemNum_;
		}
		set
		{
			DecomposeItemNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenSelectCardAck()
	{
	}

	[DebuggerNonUserCode]
	public SouShenSelectCardAck(SouShenSelectCardAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CardPoolId_ = _1.CardPoolId_;
		CardNum_ = _1.CardNum_;
		PoolInfo_ = ((_1.PoolInfo_ != null) ? _1.PoolInfo_.Clone() : null);
		CardIds_ = _1.CardIds_.Clone();
		DecomposeCardIds_ = _1.DecomposeCardIds_.Clone();
		DecomposeItemNum_ = _1.DecomposeItemNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenSelectCardAck Clone()
	{
		return new SouShenSelectCardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenSelectCardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenSelectCardAck _1)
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
		if (CardPoolId != _1.CardPoolId)
		{
			return false;
		}
		if (CardNum != _1.CardNum)
		{
			return false;
		}
		if (!object.Equals(PoolInfo, _1.PoolInfo))
		{
			return false;
		}
		if (!CardIds_.Equals(_1.CardIds_))
		{
			return false;
		}
		if (!DecomposeCardIds_.Equals(_1.DecomposeCardIds_))
		{
			return false;
		}
		if (DecomposeItemNum != _1.DecomposeItemNum)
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
		if (CardPoolId != 0)
		{
			num ^= CardPoolId.GetHashCode();
		}
		if (CardNum != 0)
		{
			num ^= CardNum.GetHashCode();
		}
		if (PoolInfo_ != null)
		{
			num ^= PoolInfo.GetHashCode();
		}
		num ^= CardIds_.GetHashCode();
		num ^= DecomposeCardIds_.GetHashCode();
		if (DecomposeItemNum != 0)
		{
			num ^= DecomposeItemNum.GetHashCode();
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
		if (CardPoolId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CardPoolId);
		}
		if (CardNum != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CardNum);
		}
		if (PoolInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(PoolInfo);
		}
		CardIds_.WriteTo(_1, _repeated_CardIds_codec);
		DecomposeCardIds_.WriteTo(_1, _repeated_DecomposeCardIds_codec);
		if (DecomposeItemNum != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(DecomposeItemNum);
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
		if (CardPoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardPoolId);
		}
		if (CardNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardNum);
		}
		if (PoolInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PoolInfo);
		}
		num += CardIds_.CalculateSize(_repeated_CardIds_codec);
		num += DecomposeCardIds_.CalculateSize(_repeated_DecomposeCardIds_codec);
		if (DecomposeItemNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DecomposeItemNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenSelectCardAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.CardPoolId != 0)
		{
			CardPoolId = _1.CardPoolId;
		}
		if (_1.CardNum != 0)
		{
			CardNum = _1.CardNum;
		}
		if (_1.PoolInfo_ != null)
		{
			if (PoolInfo_ == null)
			{
				PoolInfo_ = new ProSouShenCardPoolInfo();
			}
			PoolInfo.MergeFrom(_1.PoolInfo);
		}
		CardIds_.Add(_1.CardIds_);
		DecomposeCardIds_.Add(_1.DecomposeCardIds_);
		if (_1.DecomposeItemNum != 0)
		{
			DecomposeItemNum = _1.DecomposeItemNum;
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
				CardPoolId = _1.ReadInt32();
				break;
			case 24u:
				CardNum = _1.ReadInt32();
				break;
			case 34u:
				if (PoolInfo_ == null)
				{
					PoolInfo_ = new ProSouShenCardPoolInfo();
				}
				_1.ReadMessage(PoolInfo_);
				break;
			case 40u:
			case 42u:
				CardIds_.AddEntriesFrom(_1, _repeated_CardIds_codec);
				break;
			case 48u:
			case 50u:
				DecomposeCardIds_.AddEntriesFrom(_1, _repeated_DecomposeCardIds_codec);
				break;
			case 56u:
				DecomposeItemNum = _1.ReadInt32();
				break;
			}
		}
	}
}
