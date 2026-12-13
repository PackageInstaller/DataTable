using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProWishJewelrySelectResultInfo : IMessage<ProWishJewelrySelectResultInfo>, IMessage, IEquatable<ProWishJewelrySelectResultInfo>, IDeepCloneable<ProWishJewelrySelectResultInfo>
{
	private static readonly MessageParser<ProWishJewelrySelectResultInfo> _parser = new MessageParser<ProWishJewelrySelectResultInfo>(() => new ProWishJewelrySelectResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int CurGuaranteedTimesFieldNumber = 1;

	private int CurGuaranteedTimes_;

	public const int DoneGetTrackTimesFieldNumber = 2;

	private int DoneGetTrackTimes_;

	public const int CurTrackSSRTimesFieldNumber = 3;

	private int CurTrackSSRTimes_;

	public const int IncSelectedCoreItemIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_IncSelectedCoreItemIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> IncSelectedCoreItemIds_ = new RepeatedField<int>();

	public const int IncSelectedTrackItemIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_IncSelectedTrackItemIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> IncSelectedTrackItemIds_ = new RepeatedField<int>();

	public const int IncSelectedFillItemIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_IncSelectedFillItemIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> IncSelectedFillItemIds_ = new RepeatedField<int>();

	public const int IncSelectedRecordInfosFieldNumber = 7;

	private static readonly FieldCodec<ProWishJewelrySelectRecordInfo> _repeated_IncSelectedRecordInfos_codec = FieldCodec.ForMessage(58u, ProWishJewelrySelectRecordInfo.Parser);

	private readonly RepeatedField<ProWishJewelrySelectRecordInfo> IncSelectedRecordInfos_ = new RepeatedField<ProWishJewelrySelectRecordInfo>();

	public const int IsClosedFieldNumber = 8;

	private bool IsClosed_;

	public const int LastSelectedTimeFieldNumber = 9;

	private long LastSelectedTime_;

	public const int GetItemsFieldNumber = 10;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_GetItems_codec = FieldCodec.ForMessage(82u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> GetItems_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProWishJewelrySelectResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectWishJewelryReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CurGuaranteedTimes
	{
		get
		{
			return CurGuaranteedTimes_;
		}
		set
		{
			CurGuaranteedTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DoneGetTrackTimes
	{
		get
		{
			return DoneGetTrackTimes_;
		}
		set
		{
			DoneGetTrackTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurTrackSSRTimes
	{
		get
		{
			return CurTrackSSRTimes_;
		}
		set
		{
			CurTrackSSRTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> IncSelectedCoreItemIds => IncSelectedCoreItemIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> IncSelectedTrackItemIds => IncSelectedTrackItemIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> IncSelectedFillItemIds => IncSelectedFillItemIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProWishJewelrySelectRecordInfo> IncSelectedRecordInfos => IncSelectedRecordInfos_;

	[DebuggerNonUserCode]
	public bool IsClosed
	{
		get
		{
			return IsClosed_;
		}
		set
		{
			IsClosed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long LastSelectedTime
	{
		get
		{
			return LastSelectedTime_;
		}
		set
		{
			LastSelectedTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> GetItems => GetItems_;

	[DebuggerNonUserCode]
	public ProWishJewelrySelectResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProWishJewelrySelectResultInfo(ProWishJewelrySelectResultInfo _1)
		: this()
	{
		CurGuaranteedTimes_ = _1.CurGuaranteedTimes_;
		DoneGetTrackTimes_ = _1.DoneGetTrackTimes_;
		CurTrackSSRTimes_ = _1.CurTrackSSRTimes_;
		IncSelectedCoreItemIds_ = _1.IncSelectedCoreItemIds_.Clone();
		IncSelectedTrackItemIds_ = _1.IncSelectedTrackItemIds_.Clone();
		IncSelectedFillItemIds_ = _1.IncSelectedFillItemIds_.Clone();
		IncSelectedRecordInfos_ = _1.IncSelectedRecordInfos_.Clone();
		IsClosed_ = _1.IsClosed_;
		LastSelectedTime_ = _1.LastSelectedTime_;
		GetItems_ = _1.GetItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWishJewelrySelectResultInfo Clone()
	{
		return new ProWishJewelrySelectResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProWishJewelrySelectResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWishJewelrySelectResultInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CurGuaranteedTimes != _1.CurGuaranteedTimes)
		{
			return false;
		}
		if (DoneGetTrackTimes != _1.DoneGetTrackTimes)
		{
			return false;
		}
		if (CurTrackSSRTimes != _1.CurTrackSSRTimes)
		{
			return false;
		}
		if (!IncSelectedCoreItemIds_.Equals(_1.IncSelectedCoreItemIds_))
		{
			return false;
		}
		if (!IncSelectedTrackItemIds_.Equals(_1.IncSelectedTrackItemIds_))
		{
			return false;
		}
		if (!IncSelectedFillItemIds_.Equals(_1.IncSelectedFillItemIds_))
		{
			return false;
		}
		if (!IncSelectedRecordInfos_.Equals(_1.IncSelectedRecordInfos_))
		{
			return false;
		}
		if (IsClosed != _1.IsClosed)
		{
			return false;
		}
		if (LastSelectedTime != _1.LastSelectedTime)
		{
			return false;
		}
		if (!GetItems_.Equals(_1.GetItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CurGuaranteedTimes != 0)
		{
			num ^= CurGuaranteedTimes.GetHashCode();
		}
		if (DoneGetTrackTimes != 0)
		{
			num ^= DoneGetTrackTimes.GetHashCode();
		}
		if (CurTrackSSRTimes != 0)
		{
			num ^= CurTrackSSRTimes.GetHashCode();
		}
		num ^= IncSelectedCoreItemIds_.GetHashCode();
		num ^= IncSelectedTrackItemIds_.GetHashCode();
		num ^= IncSelectedFillItemIds_.GetHashCode();
		num ^= IncSelectedRecordInfos_.GetHashCode();
		if (IsClosed)
		{
			num ^= IsClosed.GetHashCode();
		}
		if (LastSelectedTime != 0L)
		{
			num ^= LastSelectedTime.GetHashCode();
		}
		num ^= GetItems_.GetHashCode();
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
		if (CurGuaranteedTimes != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CurGuaranteedTimes);
		}
		if (DoneGetTrackTimes != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(DoneGetTrackTimes);
		}
		if (CurTrackSSRTimes != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CurTrackSSRTimes);
		}
		IncSelectedCoreItemIds_.WriteTo(_1, _repeated_IncSelectedCoreItemIds_codec);
		IncSelectedTrackItemIds_.WriteTo(_1, _repeated_IncSelectedTrackItemIds_codec);
		IncSelectedFillItemIds_.WriteTo(_1, _repeated_IncSelectedFillItemIds_codec);
		IncSelectedRecordInfos_.WriteTo(_1, _repeated_IncSelectedRecordInfos_codec);
		if (IsClosed)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(IsClosed);
		}
		if (LastSelectedTime != 0L)
		{
			_1.WriteRawTag(72);
			_1.WriteInt64(LastSelectedTime);
		}
		GetItems_.WriteTo(_1, _repeated_GetItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CurGuaranteedTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurGuaranteedTimes);
		}
		if (DoneGetTrackTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DoneGetTrackTimes);
		}
		if (CurTrackSSRTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurTrackSSRTimes);
		}
		num += IncSelectedCoreItemIds_.CalculateSize(_repeated_IncSelectedCoreItemIds_codec);
		num += IncSelectedTrackItemIds_.CalculateSize(_repeated_IncSelectedTrackItemIds_codec);
		num += IncSelectedFillItemIds_.CalculateSize(_repeated_IncSelectedFillItemIds_codec);
		num += IncSelectedRecordInfos_.CalculateSize(_repeated_IncSelectedRecordInfos_codec);
		if (IsClosed)
		{
			num += 2;
		}
		if (LastSelectedTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastSelectedTime);
		}
		num += GetItems_.CalculateSize(_repeated_GetItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProWishJewelrySelectResultInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CurGuaranteedTimes != 0)
			{
				CurGuaranteedTimes = _1.CurGuaranteedTimes;
			}
			if (_1.DoneGetTrackTimes != 0)
			{
				DoneGetTrackTimes = _1.DoneGetTrackTimes;
			}
			if (_1.CurTrackSSRTimes != 0)
			{
				CurTrackSSRTimes = _1.CurTrackSSRTimes;
			}
			IncSelectedCoreItemIds_.Add(_1.IncSelectedCoreItemIds_);
			IncSelectedTrackItemIds_.Add(_1.IncSelectedTrackItemIds_);
			IncSelectedFillItemIds_.Add(_1.IncSelectedFillItemIds_);
			IncSelectedRecordInfos_.Add(_1.IncSelectedRecordInfos_);
			if (_1.IsClosed)
			{
				IsClosed = _1.IsClosed;
			}
			if (_1.LastSelectedTime != 0L)
			{
				LastSelectedTime = _1.LastSelectedTime;
			}
			GetItems_.Add(_1.GetItems_);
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
				CurGuaranteedTimes = _1.ReadInt32();
				break;
			case 16u:
				DoneGetTrackTimes = _1.ReadInt32();
				break;
			case 24u:
				CurTrackSSRTimes = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				IncSelectedCoreItemIds_.AddEntriesFrom(_1, _repeated_IncSelectedCoreItemIds_codec);
				break;
			case 40u:
			case 42u:
				IncSelectedTrackItemIds_.AddEntriesFrom(_1, _repeated_IncSelectedTrackItemIds_codec);
				break;
			case 48u:
			case 50u:
				IncSelectedFillItemIds_.AddEntriesFrom(_1, _repeated_IncSelectedFillItemIds_codec);
				break;
			case 58u:
				IncSelectedRecordInfos_.AddEntriesFrom(_1, _repeated_IncSelectedRecordInfos_codec);
				break;
			case 64u:
				IsClosed = _1.ReadBool();
				break;
			case 72u:
				LastSelectedTime = _1.ReadInt64();
				break;
			case 82u:
				GetItems_.AddEntriesFrom(_1, _repeated_GetItems_codec);
				break;
			}
		}
	}
}
