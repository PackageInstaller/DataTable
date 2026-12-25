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
	public ProWishJewelrySelectResultInfo(ProWishJewelrySelectResultInfo p1)
		: this()
	{
		CurGuaranteedTimes_ = p1.CurGuaranteedTimes_;
		DoneGetTrackTimes_ = p1.DoneGetTrackTimes_;
		CurTrackSSRTimes_ = p1.CurTrackSSRTimes_;
		IncSelectedCoreItemIds_ = p1.IncSelectedCoreItemIds_.Clone();
		IncSelectedTrackItemIds_ = p1.IncSelectedTrackItemIds_.Clone();
		IncSelectedFillItemIds_ = p1.IncSelectedFillItemIds_.Clone();
		IncSelectedRecordInfos_ = p1.IncSelectedRecordInfos_.Clone();
		IsClosed_ = p1.IsClosed_;
		LastSelectedTime_ = p1.LastSelectedTime_;
		GetItems_ = p1.GetItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWishJewelrySelectResultInfo Clone()
	{
		return new ProWishJewelrySelectResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProWishJewelrySelectResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWishJewelrySelectResultInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CurGuaranteedTimes != p1.CurGuaranteedTimes)
		{
			return false;
		}
		if (DoneGetTrackTimes != p1.DoneGetTrackTimes)
		{
			return false;
		}
		if (CurTrackSSRTimes != p1.CurTrackSSRTimes)
		{
			return false;
		}
		if (!IncSelectedCoreItemIds_.Equals(p1.IncSelectedCoreItemIds_))
		{
			return false;
		}
		if (!IncSelectedTrackItemIds_.Equals(p1.IncSelectedTrackItemIds_))
		{
			return false;
		}
		if (!IncSelectedFillItemIds_.Equals(p1.IncSelectedFillItemIds_))
		{
			return false;
		}
		if (!IncSelectedRecordInfos_.Equals(p1.IncSelectedRecordInfos_))
		{
			return false;
		}
		if (IsClosed != p1.IsClosed)
		{
			return false;
		}
		if (LastSelectedTime != p1.LastSelectedTime)
		{
			return false;
		}
		if (!GetItems_.Equals(p1.GetItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CurGuaranteedTimes != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CurGuaranteedTimes);
		}
		if (DoneGetTrackTimes != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(DoneGetTrackTimes);
		}
		if (CurTrackSSRTimes != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CurTrackSSRTimes);
		}
		IncSelectedCoreItemIds_.WriteTo(p1, _repeated_IncSelectedCoreItemIds_codec);
		IncSelectedTrackItemIds_.WriteTo(p1, _repeated_IncSelectedTrackItemIds_codec);
		IncSelectedFillItemIds_.WriteTo(p1, _repeated_IncSelectedFillItemIds_codec);
		IncSelectedRecordInfos_.WriteTo(p1, _repeated_IncSelectedRecordInfos_codec);
		if (IsClosed)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(IsClosed);
		}
		if (LastSelectedTime != 0L)
		{
			p1.WriteRawTag(72);
			p1.WriteInt64(LastSelectedTime);
		}
		GetItems_.WriteTo(p1, _repeated_GetItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProWishJewelrySelectResultInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CurGuaranteedTimes != 0)
			{
				CurGuaranteedTimes = p1.CurGuaranteedTimes;
			}
			if (p1.DoneGetTrackTimes != 0)
			{
				DoneGetTrackTimes = p1.DoneGetTrackTimes;
			}
			if (p1.CurTrackSSRTimes != 0)
			{
				CurTrackSSRTimes = p1.CurTrackSSRTimes;
			}
			IncSelectedCoreItemIds_.Add(p1.IncSelectedCoreItemIds_);
			IncSelectedTrackItemIds_.Add(p1.IncSelectedTrackItemIds_);
			IncSelectedFillItemIds_.Add(p1.IncSelectedFillItemIds_);
			IncSelectedRecordInfos_.Add(p1.IncSelectedRecordInfos_);
			if (p1.IsClosed)
			{
				IsClosed = p1.IsClosed;
			}
			if (p1.LastSelectedTime != 0L)
			{
				LastSelectedTime = p1.LastSelectedTime;
			}
			GetItems_.Add(p1.GetItems_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				CurGuaranteedTimes = p1.ReadInt32();
				break;
			case 16u:
				DoneGetTrackTimes = p1.ReadInt32();
				break;
			case 24u:
				CurTrackSSRTimes = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				IncSelectedCoreItemIds_.AddEntriesFrom(p1, _repeated_IncSelectedCoreItemIds_codec);
				break;
			case 40u:
			case 42u:
				IncSelectedTrackItemIds_.AddEntriesFrom(p1, _repeated_IncSelectedTrackItemIds_codec);
				break;
			case 48u:
			case 50u:
				IncSelectedFillItemIds_.AddEntriesFrom(p1, _repeated_IncSelectedFillItemIds_codec);
				break;
			case 58u:
				IncSelectedRecordInfos_.AddEntriesFrom(p1, _repeated_IncSelectedRecordInfos_codec);
				break;
			case 64u:
				IsClosed = p1.ReadBool();
				break;
			case 72u:
				LastSelectedTime = p1.ReadInt64();
				break;
			case 82u:
				GetItems_.AddEntriesFrom(p1, _repeated_GetItems_codec);
				break;
			}
		}
	}
}
