using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProWishJewelryPoolInfo : IMessage<ProWishJewelryPoolInfo>, IMessage, IEquatable<ProWishJewelryPoolInfo>, IDeepCloneable<ProWishJewelryPoolInfo>
{
	private static readonly MessageParser<ProWishJewelryPoolInfo> _parser = new MessageParser<ProWishJewelryPoolInfo>(() => new ProWishJewelryPoolInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int SingleSelectedTimesFieldNumber = 2;

	private int SingleSelectedTimes_;

	public const int FiveSelectedTimesFieldNumber = 3;

	private int FiveSelectedTimes_;

	public const int CurGuaranteedTimesFieldNumber = 4;

	private int CurGuaranteedTimes_;

	public const int DoneGetTrackTimesFieldNumber = 5;

	private int DoneGetTrackTimes_;

	public const int CurTrackItemIdFieldNumber = 6;

	private int CurTrackItemId_;

	public const int CurTrackSSRTimesFieldNumber = 7;

	private int CurTrackSSRTimes_;

	public const int SelectedCoreItemIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_SelectedCoreItemIds_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> SelectedCoreItemIds_ = new RepeatedField<int>();

	public const int SelectedTrackItemIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_SelectedTrackItemIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> SelectedTrackItemIds_ = new RepeatedField<int>();

	public const int SelectedRecordInfosFieldNumber = 10;

	private static readonly FieldCodec<ProWishJewelrySelectRecordInfo> _repeated_SelectedRecordInfos_codec = FieldCodec.ForMessage(82u, ProWishJewelrySelectRecordInfo.Parser);

	private readonly RepeatedField<ProWishJewelrySelectRecordInfo> SelectedRecordInfos_ = new RepeatedField<ProWishJewelrySelectRecordInfo>();

	public const int LastSelectedTimeFieldNumber = 11;

	private long LastSelectedTime_;

	public const int IsClosedFieldNumber = 12;

	private bool IsClosed_;

	[DebuggerNonUserCode]
	public static MessageParser<ProWishJewelryPoolInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectWishJewelryReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SingleSelectedTimes
	{
		get
		{
			return SingleSelectedTimes_;
		}
		set
		{
			SingleSelectedTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FiveSelectedTimes
	{
		get
		{
			return FiveSelectedTimes_;
		}
		set
		{
			FiveSelectedTimes_ = value;
		}
	}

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
	public int CurTrackItemId
	{
		get
		{
			return CurTrackItemId_;
		}
		set
		{
			CurTrackItemId_ = value;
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
	public RepeatedField<int> SelectedCoreItemIds => SelectedCoreItemIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedTrackItemIds => SelectedTrackItemIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProWishJewelrySelectRecordInfo> SelectedRecordInfos => SelectedRecordInfos_;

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
	public ProWishJewelryPoolInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProWishJewelryPoolInfo(ProWishJewelryPoolInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		SingleSelectedTimes_ = p1.SingleSelectedTimes_;
		FiveSelectedTimes_ = p1.FiveSelectedTimes_;
		CurGuaranteedTimes_ = p1.CurGuaranteedTimes_;
		DoneGetTrackTimes_ = p1.DoneGetTrackTimes_;
		CurTrackItemId_ = p1.CurTrackItemId_;
		CurTrackSSRTimes_ = p1.CurTrackSSRTimes_;
		SelectedCoreItemIds_ = p1.SelectedCoreItemIds_.Clone();
		SelectedTrackItemIds_ = p1.SelectedTrackItemIds_.Clone();
		SelectedRecordInfos_ = p1.SelectedRecordInfos_.Clone();
		LastSelectedTime_ = p1.LastSelectedTime_;
		IsClosed_ = p1.IsClosed_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWishJewelryPoolInfo Clone()
	{
		return new ProWishJewelryPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProWishJewelryPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWishJewelryPoolInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (SingleSelectedTimes != p1.SingleSelectedTimes)
		{
			return false;
		}
		if (FiveSelectedTimes != p1.FiveSelectedTimes)
		{
			return false;
		}
		if (CurGuaranteedTimes != p1.CurGuaranteedTimes)
		{
			return false;
		}
		if (DoneGetTrackTimes != p1.DoneGetTrackTimes)
		{
			return false;
		}
		if (CurTrackItemId != p1.CurTrackItemId)
		{
			return false;
		}
		if (CurTrackSSRTimes != p1.CurTrackSSRTimes)
		{
			return false;
		}
		if (!SelectedCoreItemIds_.Equals(p1.SelectedCoreItemIds_))
		{
			return false;
		}
		if (!SelectedTrackItemIds_.Equals(p1.SelectedTrackItemIds_))
		{
			return false;
		}
		if (!SelectedRecordInfos_.Equals(p1.SelectedRecordInfos_))
		{
			return false;
		}
		if (LastSelectedTime != p1.LastSelectedTime)
		{
			return false;
		}
		if (IsClosed != p1.IsClosed)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (SingleSelectedTimes != 0)
		{
			num ^= SingleSelectedTimes.GetHashCode();
		}
		if (FiveSelectedTimes != 0)
		{
			num ^= FiveSelectedTimes.GetHashCode();
		}
		if (CurGuaranteedTimes != 0)
		{
			num ^= CurGuaranteedTimes.GetHashCode();
		}
		if (DoneGetTrackTimes != 0)
		{
			num ^= DoneGetTrackTimes.GetHashCode();
		}
		if (CurTrackItemId != 0)
		{
			num ^= CurTrackItemId.GetHashCode();
		}
		if (CurTrackSSRTimes != 0)
		{
			num ^= CurTrackSSRTimes.GetHashCode();
		}
		num ^= SelectedCoreItemIds_.GetHashCode();
		num ^= SelectedTrackItemIds_.GetHashCode();
		num ^= SelectedRecordInfos_.GetHashCode();
		if (LastSelectedTime != 0L)
		{
			num ^= LastSelectedTime.GetHashCode();
		}
		if (IsClosed)
		{
			num ^= IsClosed.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (SingleSelectedTimes != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SingleSelectedTimes);
		}
		if (FiveSelectedTimes != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FiveSelectedTimes);
		}
		if (CurGuaranteedTimes != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CurGuaranteedTimes);
		}
		if (DoneGetTrackTimes != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DoneGetTrackTimes);
		}
		if (CurTrackItemId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(CurTrackItemId);
		}
		if (CurTrackSSRTimes != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(CurTrackSSRTimes);
		}
		SelectedCoreItemIds_.WriteTo(p1, _repeated_SelectedCoreItemIds_codec);
		SelectedTrackItemIds_.WriteTo(p1, _repeated_SelectedTrackItemIds_codec);
		SelectedRecordInfos_.WriteTo(p1, _repeated_SelectedRecordInfos_codec);
		if (LastSelectedTime != 0L)
		{
			p1.WriteRawTag(88);
			p1.WriteInt64(LastSelectedTime);
		}
		if (IsClosed)
		{
			p1.WriteRawTag(96);
			p1.WriteBool(IsClosed);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (SingleSelectedTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SingleSelectedTimes);
		}
		if (FiveSelectedTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FiveSelectedTimes);
		}
		if (CurGuaranteedTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurGuaranteedTimes);
		}
		if (DoneGetTrackTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DoneGetTrackTimes);
		}
		if (CurTrackItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurTrackItemId);
		}
		if (CurTrackSSRTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurTrackSSRTimes);
		}
		num += SelectedCoreItemIds_.CalculateSize(_repeated_SelectedCoreItemIds_codec);
		num += SelectedTrackItemIds_.CalculateSize(_repeated_SelectedTrackItemIds_codec);
		num += SelectedRecordInfos_.CalculateSize(_repeated_SelectedRecordInfos_codec);
		if (LastSelectedTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastSelectedTime);
		}
		if (IsClosed)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProWishJewelryPoolInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.SingleSelectedTimes != 0)
			{
				SingleSelectedTimes = p1.SingleSelectedTimes;
			}
			if (p1.FiveSelectedTimes != 0)
			{
				FiveSelectedTimes = p1.FiveSelectedTimes;
			}
			if (p1.CurGuaranteedTimes != 0)
			{
				CurGuaranteedTimes = p1.CurGuaranteedTimes;
			}
			if (p1.DoneGetTrackTimes != 0)
			{
				DoneGetTrackTimes = p1.DoneGetTrackTimes;
			}
			if (p1.CurTrackItemId != 0)
			{
				CurTrackItemId = p1.CurTrackItemId;
			}
			if (p1.CurTrackSSRTimes != 0)
			{
				CurTrackSSRTimes = p1.CurTrackSSRTimes;
			}
			SelectedCoreItemIds_.Add(p1.SelectedCoreItemIds_);
			SelectedTrackItemIds_.Add(p1.SelectedTrackItemIds_);
			SelectedRecordInfos_.Add(p1.SelectedRecordInfos_);
			if (p1.LastSelectedTime != 0L)
			{
				LastSelectedTime = p1.LastSelectedTime;
			}
			if (p1.IsClosed)
			{
				IsClosed = p1.IsClosed;
			}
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				SingleSelectedTimes = p1.ReadInt32();
				break;
			case 24u:
				FiveSelectedTimes = p1.ReadInt32();
				break;
			case 32u:
				CurGuaranteedTimes = p1.ReadInt32();
				break;
			case 40u:
				DoneGetTrackTimes = p1.ReadInt32();
				break;
			case 48u:
				CurTrackItemId = p1.ReadInt32();
				break;
			case 56u:
				CurTrackSSRTimes = p1.ReadInt32();
				break;
			case 64u:
			case 66u:
				SelectedCoreItemIds_.AddEntriesFrom(p1, _repeated_SelectedCoreItemIds_codec);
				break;
			case 72u:
			case 74u:
				SelectedTrackItemIds_.AddEntriesFrom(p1, _repeated_SelectedTrackItemIds_codec);
				break;
			case 82u:
				SelectedRecordInfos_.AddEntriesFrom(p1, _repeated_SelectedRecordInfos_codec);
				break;
			case 88u:
				LastSelectedTime = p1.ReadInt64();
				break;
			case 96u:
				IsClosed = p1.ReadBool();
				break;
			}
		}
	}
}
