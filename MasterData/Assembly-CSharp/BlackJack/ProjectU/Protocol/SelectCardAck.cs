using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SelectCardAck : IMessage<SelectCardAck>, IMessage, IEquatable<SelectCardAck>, IDeepCloneable<SelectCardAck>
{
	private static readonly MessageParser<SelectCardAck> _parser = new MessageParser<SelectCardAck>(() => new SelectCardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CardPoolIdFieldNumber = 2;

	private int CardPoolId_;

	public const int IsSingleFieldNumber = 3;

	private bool IsSingle_;

	public const int ChangedItemsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_ChangedItems_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> ChangedItems_ = new RepeatedField<ProBagItemInfo>();

	public const int NewCharactersFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_NewCharacters_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> NewCharacters_ = new RepeatedField<int>();

	public const int GuaranteedTimesInfoFieldNumber = 6;

	private ProCardGuaranteeTimesInfo GuaranteedTimesInfo_;

	public const int ExtraDropFieldNumber = 7;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_ExtraDrop_codec = FieldCodec.ForMessage(58u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> ExtraDrop_ = new RepeatedField<ProBagItemInfo>();

	public const int SelectDateTimeFieldNumber = 8;

	private long SelectDateTime_;

	public const int CostResultFieldNumber = 10;

	private ProSelectCardCostTypeResultInfo CostResult_;

	public const int TeXuanFengLiItemsFieldNumber = 11;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_TeXuanFengLiItems_codec = FieldCodec.ForMessage(90u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> TeXuanFengLiItems_ = new RepeatedField<ProBagItemInfo>();

	public const int LiYuZhaoHuanItemsFieldNumber = 12;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_LiYuZhaoHuanItems_codec = FieldCodec.ForMessage(98u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> LiYuZhaoHuanItems_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SelectCardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectCardReflection.Descriptor.MessageTypes.get_Item(1);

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
	public bool IsSingle
	{
		get
		{
			return IsSingle_;
		}
		set
		{
			IsSingle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> ChangedItems => ChangedItems_;

	[DebuggerNonUserCode]
	public RepeatedField<int> NewCharacters => NewCharacters_;

	[DebuggerNonUserCode]
	public ProCardGuaranteeTimesInfo GuaranteedTimesInfo
	{
		get
		{
			return GuaranteedTimesInfo_;
		}
		set
		{
			GuaranteedTimesInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> ExtraDrop => ExtraDrop_;

	[DebuggerNonUserCode]
	public long SelectDateTime
	{
		get
		{
			return SelectDateTime_;
		}
		set
		{
			SelectDateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSelectCardCostTypeResultInfo CostResult
	{
		get
		{
			return CostResult_;
		}
		set
		{
			CostResult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> TeXuanFengLiItems => TeXuanFengLiItems_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> LiYuZhaoHuanItems => LiYuZhaoHuanItems_;

	[DebuggerNonUserCode]
	public SelectCardAck()
	{
	}

	[DebuggerNonUserCode]
	public SelectCardAck(SelectCardAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CardPoolId_ = _1.CardPoolId_;
		IsSingle_ = _1.IsSingle_;
		ChangedItems_ = _1.ChangedItems_.Clone();
		NewCharacters_ = _1.NewCharacters_.Clone();
		GuaranteedTimesInfo_ = ((_1.GuaranteedTimesInfo_ != null) ? _1.GuaranteedTimesInfo_.Clone() : null);
		ExtraDrop_ = _1.ExtraDrop_.Clone();
		SelectDateTime_ = _1.SelectDateTime_;
		CostResult_ = ((_1.CostResult_ != null) ? _1.CostResult_.Clone() : null);
		TeXuanFengLiItems_ = _1.TeXuanFengLiItems_.Clone();
		LiYuZhaoHuanItems_ = _1.LiYuZhaoHuanItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectCardAck Clone()
	{
		return new SelectCardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SelectCardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectCardAck _1)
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
		if (IsSingle != _1.IsSingle)
		{
			return false;
		}
		if (!ChangedItems_.Equals(_1.ChangedItems_))
		{
			return false;
		}
		if (!NewCharacters_.Equals(_1.NewCharacters_))
		{
			return false;
		}
		if (!object.Equals(GuaranteedTimesInfo, _1.GuaranteedTimesInfo))
		{
			return false;
		}
		if (!ExtraDrop_.Equals(_1.ExtraDrop_))
		{
			return false;
		}
		if (SelectDateTime != _1.SelectDateTime)
		{
			return false;
		}
		if (!object.Equals(CostResult, _1.CostResult))
		{
			return false;
		}
		if (!TeXuanFengLiItems_.Equals(_1.TeXuanFengLiItems_))
		{
			return false;
		}
		if (!LiYuZhaoHuanItems_.Equals(_1.LiYuZhaoHuanItems_))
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
		if (IsSingle)
		{
			num ^= IsSingle.GetHashCode();
		}
		num ^= ChangedItems_.GetHashCode();
		num ^= NewCharacters_.GetHashCode();
		if (GuaranteedTimesInfo_ != null)
		{
			num ^= GuaranteedTimesInfo.GetHashCode();
		}
		num ^= ExtraDrop_.GetHashCode();
		if (SelectDateTime != 0L)
		{
			num ^= SelectDateTime.GetHashCode();
		}
		if (CostResult_ != null)
		{
			num ^= CostResult.GetHashCode();
		}
		num ^= TeXuanFengLiItems_.GetHashCode();
		num ^= LiYuZhaoHuanItems_.GetHashCode();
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
		if (IsSingle)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsSingle);
		}
		ChangedItems_.WriteTo(_1, _repeated_ChangedItems_codec);
		NewCharacters_.WriteTo(_1, _repeated_NewCharacters_codec);
		if (GuaranteedTimesInfo_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(GuaranteedTimesInfo);
		}
		ExtraDrop_.WriteTo(_1, _repeated_ExtraDrop_codec);
		if (SelectDateTime != 0L)
		{
			_1.WriteRawTag(64);
			_1.WriteInt64(SelectDateTime);
		}
		if (CostResult_ != null)
		{
			_1.WriteRawTag(82);
			_1.WriteMessage(CostResult);
		}
		TeXuanFengLiItems_.WriteTo(_1, _repeated_TeXuanFengLiItems_codec);
		LiYuZhaoHuanItems_.WriteTo(_1, _repeated_LiYuZhaoHuanItems_codec);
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
		if (IsSingle)
		{
			num += 2;
		}
		num += ChangedItems_.CalculateSize(_repeated_ChangedItems_codec);
		num += NewCharacters_.CalculateSize(_repeated_NewCharacters_codec);
		if (GuaranteedTimesInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GuaranteedTimesInfo);
		}
		num += ExtraDrop_.CalculateSize(_repeated_ExtraDrop_codec);
		if (SelectDateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SelectDateTime);
		}
		if (CostResult_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CostResult);
		}
		num += TeXuanFengLiItems_.CalculateSize(_repeated_TeXuanFengLiItems_codec);
		num += LiYuZhaoHuanItems_.CalculateSize(_repeated_LiYuZhaoHuanItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SelectCardAck _1)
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
		if (_1.IsSingle)
		{
			IsSingle = _1.IsSingle;
		}
		ChangedItems_.Add(_1.ChangedItems_);
		NewCharacters_.Add(_1.NewCharacters_);
		if (_1.GuaranteedTimesInfo_ != null)
		{
			if (GuaranteedTimesInfo_ == null)
			{
				GuaranteedTimesInfo_ = new ProCardGuaranteeTimesInfo();
			}
			GuaranteedTimesInfo.MergeFrom(_1.GuaranteedTimesInfo);
		}
		ExtraDrop_.Add(_1.ExtraDrop_);
		if (_1.SelectDateTime != 0L)
		{
			SelectDateTime = _1.SelectDateTime;
		}
		if (_1.CostResult_ != null)
		{
			if (CostResult_ == null)
			{
				CostResult_ = new ProSelectCardCostTypeResultInfo();
			}
			CostResult.MergeFrom(_1.CostResult);
		}
		TeXuanFengLiItems_.Add(_1.TeXuanFengLiItems_);
		LiYuZhaoHuanItems_.Add(_1.LiYuZhaoHuanItems_);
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
				IsSingle = _1.ReadBool();
				break;
			case 34u:
				ChangedItems_.AddEntriesFrom(_1, _repeated_ChangedItems_codec);
				break;
			case 40u:
			case 42u:
				NewCharacters_.AddEntriesFrom(_1, _repeated_NewCharacters_codec);
				break;
			case 50u:
				if (GuaranteedTimesInfo_ == null)
				{
					GuaranteedTimesInfo_ = new ProCardGuaranteeTimesInfo();
				}
				_1.ReadMessage(GuaranteedTimesInfo_);
				break;
			case 58u:
				ExtraDrop_.AddEntriesFrom(_1, _repeated_ExtraDrop_codec);
				break;
			case 64u:
				SelectDateTime = _1.ReadInt64();
				break;
			case 82u:
				if (CostResult_ == null)
				{
					CostResult_ = new ProSelectCardCostTypeResultInfo();
				}
				_1.ReadMessage(CostResult_);
				break;
			case 90u:
				TeXuanFengLiItems_.AddEntriesFrom(_1, _repeated_TeXuanFengLiItems_codec);
				break;
			case 98u:
				LiYuZhaoHuanItems_.AddEntriesFrom(_1, _repeated_LiYuZhaoHuanItems_codec);
				break;
			}
		}
	}
}
