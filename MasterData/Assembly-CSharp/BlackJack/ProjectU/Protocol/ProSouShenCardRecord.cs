using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSouShenCardRecord : IMessage<ProSouShenCardRecord>, IMessage, IEquatable<ProSouShenCardRecord>, IDeepCloneable<ProSouShenCardRecord>
{
	private static readonly MessageParser<ProSouShenCardRecord> _parser = new MessageParser<ProSouShenCardRecord>(() => new ProSouShenCardRecord());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int ExchangeCardListFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_ExchangeCardList_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> ExchangeCardList_ = new RepeatedField<int>();

	public const int InitHandCardListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_InitHandCardList_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> InitHandCardList_ = new RepeatedField<int>();

	public const int AfterExchangeHandCardListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_AfterExchangeHandCardList_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> AfterExchangeHandCardList_ = new RepeatedField<int>();

	public const int EachTurnCardRecordListFieldNumber = 5;

	private static readonly FieldCodec<ProSouShenCardTurnRecord> _repeated_EachTurnCardRecordList_codec = FieldCodec.ForMessage(42u, ProSouShenCardTurnRecord.Parser);

	private readonly RepeatedField<ProSouShenCardTurnRecord> EachTurnCardRecordList_ = new RepeatedField<ProSouShenCardTurnRecord>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSouShenCardRecord> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(354);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ControllerId
	{
		get
		{
			return ControllerId_;
		}
		set
		{
			ControllerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ExchangeCardList => ExchangeCardList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> InitHandCardList => InitHandCardList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AfterExchangeHandCardList => AfterExchangeHandCardList_;

	[DebuggerNonUserCode]
	public RepeatedField<ProSouShenCardTurnRecord> EachTurnCardRecordList => EachTurnCardRecordList_;

	[DebuggerNonUserCode]
	public ProSouShenCardRecord()
	{
	}

	[DebuggerNonUserCode]
	public ProSouShenCardRecord(ProSouShenCardRecord _1)
		: this()
	{
		ControllerId_ = _1.ControllerId_;
		ExchangeCardList_ = _1.ExchangeCardList_.Clone();
		InitHandCardList_ = _1.InitHandCardList_.Clone();
		AfterExchangeHandCardList_ = _1.AfterExchangeHandCardList_.Clone();
		EachTurnCardRecordList_ = _1.EachTurnCardRecordList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenCardRecord Clone()
	{
		return new ProSouShenCardRecord(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSouShenCardRecord);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenCardRecord _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ControllerId != _1.ControllerId)
		{
			return false;
		}
		if (!ExchangeCardList_.Equals(_1.ExchangeCardList_))
		{
			return false;
		}
		if (!InitHandCardList_.Equals(_1.InitHandCardList_))
		{
			return false;
		}
		if (!AfterExchangeHandCardList_.Equals(_1.AfterExchangeHandCardList_))
		{
			return false;
		}
		if (!EachTurnCardRecordList_.Equals(_1.EachTurnCardRecordList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ControllerId != 0)
		{
			num ^= ControllerId.GetHashCode();
		}
		num ^= ExchangeCardList_.GetHashCode();
		num ^= InitHandCardList_.GetHashCode();
		num ^= AfterExchangeHandCardList_.GetHashCode();
		num ^= EachTurnCardRecordList_.GetHashCode();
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
		if (ControllerId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ControllerId);
		}
		ExchangeCardList_.WriteTo(_1, _repeated_ExchangeCardList_codec);
		InitHandCardList_.WriteTo(_1, _repeated_InitHandCardList_codec);
		AfterExchangeHandCardList_.WriteTo(_1, _repeated_AfterExchangeHandCardList_codec);
		EachTurnCardRecordList_.WriteTo(_1, _repeated_EachTurnCardRecordList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ControllerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControllerId);
		}
		num += ExchangeCardList_.CalculateSize(_repeated_ExchangeCardList_codec);
		num += InitHandCardList_.CalculateSize(_repeated_InitHandCardList_codec);
		num += AfterExchangeHandCardList_.CalculateSize(_repeated_AfterExchangeHandCardList_codec);
		num += EachTurnCardRecordList_.CalculateSize(_repeated_EachTurnCardRecordList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSouShenCardRecord _1)
	{
		if (_1 != null)
		{
			if (_1.ControllerId != 0)
			{
				ControllerId = _1.ControllerId;
			}
			ExchangeCardList_.Add(_1.ExchangeCardList_);
			InitHandCardList_.Add(_1.InitHandCardList_);
			AfterExchangeHandCardList_.Add(_1.AfterExchangeHandCardList_);
			EachTurnCardRecordList_.Add(_1.EachTurnCardRecordList_);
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
				ControllerId = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				ExchangeCardList_.AddEntriesFrom(_1, _repeated_ExchangeCardList_codec);
				break;
			case 24u:
			case 26u:
				InitHandCardList_.AddEntriesFrom(_1, _repeated_InitHandCardList_codec);
				break;
			case 32u:
			case 34u:
				AfterExchangeHandCardList_.AddEntriesFrom(_1, _repeated_AfterExchangeHandCardList_codec);
				break;
			case 42u:
				EachTurnCardRecordList_.AddEntriesFrom(_1, _repeated_EachTurnCardRecordList_codec);
				break;
			}
		}
	}
}
