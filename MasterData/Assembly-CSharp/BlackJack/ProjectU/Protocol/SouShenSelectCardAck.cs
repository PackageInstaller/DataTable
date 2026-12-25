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
	public SouShenSelectCardAck(SouShenSelectCardAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CardPoolId_ = p1.CardPoolId_;
		CardNum_ = p1.CardNum_;
		PoolInfo_ = ((p1.PoolInfo_ != null) ? p1.PoolInfo_.Clone() : null);
		CardIds_ = p1.CardIds_.Clone();
		DecomposeCardIds_ = p1.DecomposeCardIds_.Clone();
		DecomposeItemNum_ = p1.DecomposeItemNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenSelectCardAck Clone()
	{
		return new SouShenSelectCardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenSelectCardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenSelectCardAck p1)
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
		if (CardPoolId != p1.CardPoolId)
		{
			return false;
		}
		if (CardNum != p1.CardNum)
		{
			return false;
		}
		if (!object.Equals(PoolInfo, p1.PoolInfo))
		{
			return false;
		}
		if (!CardIds_.Equals(p1.CardIds_))
		{
			return false;
		}
		if (!DecomposeCardIds_.Equals(p1.DecomposeCardIds_))
		{
			return false;
		}
		if (DecomposeItemNum != p1.DecomposeItemNum)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (CardPoolId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CardPoolId);
		}
		if (CardNum != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CardNum);
		}
		if (PoolInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(PoolInfo);
		}
		CardIds_.WriteTo(p1, _repeated_CardIds_codec);
		DecomposeCardIds_.WriteTo(p1, _repeated_DecomposeCardIds_codec);
		if (DecomposeItemNum != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(DecomposeItemNum);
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
	public void MergeFrom(SouShenSelectCardAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.CardPoolId != 0)
		{
			CardPoolId = p1.CardPoolId;
		}
		if (p1.CardNum != 0)
		{
			CardNum = p1.CardNum;
		}
		if (p1.PoolInfo_ != null)
		{
			if (PoolInfo_ == null)
			{
				PoolInfo_ = new ProSouShenCardPoolInfo();
			}
			PoolInfo.MergeFrom(p1.PoolInfo);
		}
		CardIds_.Add(p1.CardIds_);
		DecomposeCardIds_.Add(p1.DecomposeCardIds_);
		if (p1.DecomposeItemNum != 0)
		{
			DecomposeItemNum = p1.DecomposeItemNum;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				CardPoolId = p1.ReadInt32();
				break;
			case 24u:
				CardNum = p1.ReadInt32();
				break;
			case 34u:
				if (PoolInfo_ == null)
				{
					PoolInfo_ = new ProSouShenCardPoolInfo();
				}
				p1.ReadMessage(PoolInfo_);
				break;
			case 40u:
			case 42u:
				CardIds_.AddEntriesFrom(p1, _repeated_CardIds_codec);
				break;
			case 48u:
			case 50u:
				DecomposeCardIds_.AddEntriesFrom(p1, _repeated_DecomposeCardIds_codec);
				break;
			case 56u:
				DecomposeItemNum = p1.ReadInt32();
				break;
			}
		}
	}
}
