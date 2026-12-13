using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSelectedCardUnit : IMessage<ProSelectedCardUnit>, IMessage, IEquatable<ProSelectedCardUnit>, IDeepCloneable<ProSelectedCardUnit>
{
	private static readonly MessageParser<ProSelectedCardUnit> _parser = new MessageParser<ProSelectedCardUnit>(() => new ProSelectedCardUnit());

	private UnknownFieldSet _unknownFields;

	public const int PoolIdFieldNumber = 1;

	private int PoolId_;

	public const int TimesFieldNumber = 2;

	private int Times_;

	public const int TenGuaranteeFieldNumber = 3;

	private bool TenGuarantee_;

	public const int IsSingleFieldNumber = 4;

	private bool IsSingle_;

	public const int SelectedGroupIdFieldNumber = 5;

	private int SelectedGroupId_;

	public const int SelectCardItemsIdFieldNumber = 6;

	private int SelectCardItemsId_;

	public const int GroupId2RatesFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_GroupId2Rates_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> GroupId2Rates_ = new RepeatedField<int>();

	public const int CardItemsId2RatesFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_CardItemsId2Rates_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> CardItemsId2Rates_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSelectedCardUnit> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectCardReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PoolId
	{
		get
		{
			return PoolId_;
		}
		set
		{
			PoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Times
	{
		get
		{
			return Times_;
		}
		set
		{
			Times_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool TenGuarantee
	{
		get
		{
			return TenGuarantee_;
		}
		set
		{
			TenGuarantee_ = value;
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
	public int SelectedGroupId
	{
		get
		{
			return SelectedGroupId_;
		}
		set
		{
			SelectedGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SelectCardItemsId
	{
		get
		{
			return SelectCardItemsId_;
		}
		set
		{
			SelectCardItemsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GroupId2Rates => GroupId2Rates_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CardItemsId2Rates => CardItemsId2Rates_;

	[DebuggerNonUserCode]
	public ProSelectedCardUnit()
	{
	}

	[DebuggerNonUserCode]
	public ProSelectedCardUnit(ProSelectedCardUnit _1)
		: this()
	{
		PoolId_ = _1.PoolId_;
		Times_ = _1.Times_;
		TenGuarantee_ = _1.TenGuarantee_;
		IsSingle_ = _1.IsSingle_;
		SelectedGroupId_ = _1.SelectedGroupId_;
		SelectCardItemsId_ = _1.SelectCardItemsId_;
		GroupId2Rates_ = _1.GroupId2Rates_.Clone();
		CardItemsId2Rates_ = _1.CardItemsId2Rates_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSelectedCardUnit Clone()
	{
		return new ProSelectedCardUnit(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSelectedCardUnit);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSelectedCardUnit _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PoolId != _1.PoolId)
		{
			return false;
		}
		if (Times != _1.Times)
		{
			return false;
		}
		if (TenGuarantee != _1.TenGuarantee)
		{
			return false;
		}
		if (IsSingle != _1.IsSingle)
		{
			return false;
		}
		if (SelectedGroupId != _1.SelectedGroupId)
		{
			return false;
		}
		if (SelectCardItemsId != _1.SelectCardItemsId)
		{
			return false;
		}
		if (!GroupId2Rates_.Equals(_1.GroupId2Rates_))
		{
			return false;
		}
		if (!CardItemsId2Rates_.Equals(_1.CardItemsId2Rates_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PoolId != 0)
		{
			num ^= PoolId.GetHashCode();
		}
		if (Times != 0)
		{
			num ^= Times.GetHashCode();
		}
		if (TenGuarantee)
		{
			num ^= TenGuarantee.GetHashCode();
		}
		if (IsSingle)
		{
			num ^= IsSingle.GetHashCode();
		}
		if (SelectedGroupId != 0)
		{
			num ^= SelectedGroupId.GetHashCode();
		}
		if (SelectCardItemsId != 0)
		{
			num ^= SelectCardItemsId.GetHashCode();
		}
		num ^= GroupId2Rates_.GetHashCode();
		num ^= CardItemsId2Rates_.GetHashCode();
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
		if (PoolId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PoolId);
		}
		if (Times != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Times);
		}
		if (TenGuarantee)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(TenGuarantee);
		}
		if (IsSingle)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsSingle);
		}
		if (SelectedGroupId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SelectedGroupId);
		}
		if (SelectCardItemsId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SelectCardItemsId);
		}
		GroupId2Rates_.WriteTo(_1, _repeated_GroupId2Rates_codec);
		CardItemsId2Rates_.WriteTo(_1, _repeated_CardItemsId2Rates_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PoolId);
		}
		if (Times != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Times);
		}
		if (TenGuarantee)
		{
			num += 2;
		}
		if (IsSingle)
		{
			num += 2;
		}
		if (SelectedGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectedGroupId);
		}
		if (SelectCardItemsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectCardItemsId);
		}
		num += GroupId2Rates_.CalculateSize(_repeated_GroupId2Rates_codec);
		num += CardItemsId2Rates_.CalculateSize(_repeated_CardItemsId2Rates_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSelectedCardUnit _1)
	{
		if (_1 != null)
		{
			if (_1.PoolId != 0)
			{
				PoolId = _1.PoolId;
			}
			if (_1.Times != 0)
			{
				Times = _1.Times;
			}
			if (_1.TenGuarantee)
			{
				TenGuarantee = _1.TenGuarantee;
			}
			if (_1.IsSingle)
			{
				IsSingle = _1.IsSingle;
			}
			if (_1.SelectedGroupId != 0)
			{
				SelectedGroupId = _1.SelectedGroupId;
			}
			if (_1.SelectCardItemsId != 0)
			{
				SelectCardItemsId = _1.SelectCardItemsId;
			}
			GroupId2Rates_.Add(_1.GroupId2Rates_);
			CardItemsId2Rates_.Add(_1.CardItemsId2Rates_);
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
				PoolId = _1.ReadInt32();
				break;
			case 16u:
				Times = _1.ReadInt32();
				break;
			case 24u:
				TenGuarantee = _1.ReadBool();
				break;
			case 32u:
				IsSingle = _1.ReadBool();
				break;
			case 40u:
				SelectedGroupId = _1.ReadInt32();
				break;
			case 48u:
				SelectCardItemsId = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				GroupId2Rates_.AddEntriesFrom(_1, _repeated_GroupId2Rates_codec);
				break;
			case 64u:
			case 66u:
				CardItemsId2Rates_.AddEntriesFrom(_1, _repeated_CardItemsId2Rates_codec);
				break;
			}
		}
	}
}
