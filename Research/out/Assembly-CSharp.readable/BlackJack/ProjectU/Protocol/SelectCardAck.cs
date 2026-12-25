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
	public SelectCardAck(SelectCardAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CardPoolId_ = p1.CardPoolId_;
		IsSingle_ = p1.IsSingle_;
		ChangedItems_ = p1.ChangedItems_.Clone();
		NewCharacters_ = p1.NewCharacters_.Clone();
		GuaranteedTimesInfo_ = ((p1.GuaranteedTimesInfo_ != null) ? p1.GuaranteedTimesInfo_.Clone() : null);
		ExtraDrop_ = p1.ExtraDrop_.Clone();
		SelectDateTime_ = p1.SelectDateTime_;
		CostResult_ = ((p1.CostResult_ != null) ? p1.CostResult_.Clone() : null);
		TeXuanFengLiItems_ = p1.TeXuanFengLiItems_.Clone();
		LiYuZhaoHuanItems_ = p1.LiYuZhaoHuanItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectCardAck Clone()
	{
		return new SelectCardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SelectCardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectCardAck p1)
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
		if (IsSingle != p1.IsSingle)
		{
			return false;
		}
		if (!ChangedItems_.Equals(p1.ChangedItems_))
		{
			return false;
		}
		if (!NewCharacters_.Equals(p1.NewCharacters_))
		{
			return false;
		}
		if (!object.Equals(GuaranteedTimesInfo, p1.GuaranteedTimesInfo))
		{
			return false;
		}
		if (!ExtraDrop_.Equals(p1.ExtraDrop_))
		{
			return false;
		}
		if (SelectDateTime != p1.SelectDateTime)
		{
			return false;
		}
		if (!object.Equals(CostResult, p1.CostResult))
		{
			return false;
		}
		if (!TeXuanFengLiItems_.Equals(p1.TeXuanFengLiItems_))
		{
			return false;
		}
		if (!LiYuZhaoHuanItems_.Equals(p1.LiYuZhaoHuanItems_))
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
		if (IsSingle)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsSingle);
		}
		ChangedItems_.WriteTo(p1, _repeated_ChangedItems_codec);
		NewCharacters_.WriteTo(p1, _repeated_NewCharacters_codec);
		if (GuaranteedTimesInfo_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(GuaranteedTimesInfo);
		}
		ExtraDrop_.WriteTo(p1, _repeated_ExtraDrop_codec);
		if (SelectDateTime != 0L)
		{
			p1.WriteRawTag(64);
			p1.WriteInt64(SelectDateTime);
		}
		if (CostResult_ != null)
		{
			p1.WriteRawTag(82);
			p1.WriteMessage(CostResult);
		}
		TeXuanFengLiItems_.WriteTo(p1, _repeated_TeXuanFengLiItems_codec);
		LiYuZhaoHuanItems_.WriteTo(p1, _repeated_LiYuZhaoHuanItems_codec);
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
	public void MergeFrom(SelectCardAck p1)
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
		if (p1.IsSingle)
		{
			IsSingle = p1.IsSingle;
		}
		ChangedItems_.Add(p1.ChangedItems_);
		NewCharacters_.Add(p1.NewCharacters_);
		if (p1.GuaranteedTimesInfo_ != null)
		{
			if (GuaranteedTimesInfo_ == null)
			{
				GuaranteedTimesInfo_ = new ProCardGuaranteeTimesInfo();
			}
			GuaranteedTimesInfo.MergeFrom(p1.GuaranteedTimesInfo);
		}
		ExtraDrop_.Add(p1.ExtraDrop_);
		if (p1.SelectDateTime != 0L)
		{
			SelectDateTime = p1.SelectDateTime;
		}
		if (p1.CostResult_ != null)
		{
			if (CostResult_ == null)
			{
				CostResult_ = new ProSelectCardCostTypeResultInfo();
			}
			CostResult.MergeFrom(p1.CostResult);
		}
		TeXuanFengLiItems_.Add(p1.TeXuanFengLiItems_);
		LiYuZhaoHuanItems_.Add(p1.LiYuZhaoHuanItems_);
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
				IsSingle = p1.ReadBool();
				break;
			case 34u:
				ChangedItems_.AddEntriesFrom(p1, _repeated_ChangedItems_codec);
				break;
			case 40u:
			case 42u:
				NewCharacters_.AddEntriesFrom(p1, _repeated_NewCharacters_codec);
				break;
			case 50u:
				if (GuaranteedTimesInfo_ == null)
				{
					GuaranteedTimesInfo_ = new ProCardGuaranteeTimesInfo();
				}
				p1.ReadMessage(GuaranteedTimesInfo_);
				break;
			case 58u:
				ExtraDrop_.AddEntriesFrom(p1, _repeated_ExtraDrop_codec);
				break;
			case 64u:
				SelectDateTime = p1.ReadInt64();
				break;
			case 82u:
				if (CostResult_ == null)
				{
					CostResult_ = new ProSelectCardCostTypeResultInfo();
				}
				p1.ReadMessage(CostResult_);
				break;
			case 90u:
				TeXuanFengLiItems_.AddEntriesFrom(p1, _repeated_TeXuanFengLiItems_codec);
				break;
			case 98u:
				LiYuZhaoHuanItems_.AddEntriesFrom(p1, _repeated_LiYuZhaoHuanItems_codec);
				break;
			}
		}
	}
}
