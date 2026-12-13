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
	public ProWishJewelryPoolInfo(ProWishJewelryPoolInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		SingleSelectedTimes_ = _1.SingleSelectedTimes_;
		FiveSelectedTimes_ = _1.FiveSelectedTimes_;
		CurGuaranteedTimes_ = _1.CurGuaranteedTimes_;
		DoneGetTrackTimes_ = _1.DoneGetTrackTimes_;
		CurTrackItemId_ = _1.CurTrackItemId_;
		CurTrackSSRTimes_ = _1.CurTrackSSRTimes_;
		SelectedCoreItemIds_ = _1.SelectedCoreItemIds_.Clone();
		SelectedTrackItemIds_ = _1.SelectedTrackItemIds_.Clone();
		SelectedRecordInfos_ = _1.SelectedRecordInfos_.Clone();
		LastSelectedTime_ = _1.LastSelectedTime_;
		IsClosed_ = _1.IsClosed_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWishJewelryPoolInfo Clone()
	{
		return new ProWishJewelryPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProWishJewelryPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWishJewelryPoolInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (SingleSelectedTimes != _1.SingleSelectedTimes)
		{
			return false;
		}
		if (FiveSelectedTimes != _1.FiveSelectedTimes)
		{
			return false;
		}
		if (CurGuaranteedTimes != _1.CurGuaranteedTimes)
		{
			return false;
		}
		if (DoneGetTrackTimes != _1.DoneGetTrackTimes)
		{
			return false;
		}
		if (CurTrackItemId != _1.CurTrackItemId)
		{
			return false;
		}
		if (CurTrackSSRTimes != _1.CurTrackSSRTimes)
		{
			return false;
		}
		if (!SelectedCoreItemIds_.Equals(_1.SelectedCoreItemIds_))
		{
			return false;
		}
		if (!SelectedTrackItemIds_.Equals(_1.SelectedTrackItemIds_))
		{
			return false;
		}
		if (!SelectedRecordInfos_.Equals(_1.SelectedRecordInfos_))
		{
			return false;
		}
		if (LastSelectedTime != _1.LastSelectedTime)
		{
			return false;
		}
		if (IsClosed != _1.IsClosed)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (SingleSelectedTimes != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SingleSelectedTimes);
		}
		if (FiveSelectedTimes != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(FiveSelectedTimes);
		}
		if (CurGuaranteedTimes != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CurGuaranteedTimes);
		}
		if (DoneGetTrackTimes != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DoneGetTrackTimes);
		}
		if (CurTrackItemId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CurTrackItemId);
		}
		if (CurTrackSSRTimes != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(CurTrackSSRTimes);
		}
		SelectedCoreItemIds_.WriteTo(_1, _repeated_SelectedCoreItemIds_codec);
		SelectedTrackItemIds_.WriteTo(_1, _repeated_SelectedTrackItemIds_codec);
		SelectedRecordInfos_.WriteTo(_1, _repeated_SelectedRecordInfos_codec);
		if (LastSelectedTime != 0L)
		{
			_1.WriteRawTag(88);
			_1.WriteInt64(LastSelectedTime);
		}
		if (IsClosed)
		{
			_1.WriteRawTag(96);
			_1.WriteBool(IsClosed);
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
	public void MergeFrom(ProWishJewelryPoolInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.SingleSelectedTimes != 0)
			{
				SingleSelectedTimes = _1.SingleSelectedTimes;
			}
			if (_1.FiveSelectedTimes != 0)
			{
				FiveSelectedTimes = _1.FiveSelectedTimes;
			}
			if (_1.CurGuaranteedTimes != 0)
			{
				CurGuaranteedTimes = _1.CurGuaranteedTimes;
			}
			if (_1.DoneGetTrackTimes != 0)
			{
				DoneGetTrackTimes = _1.DoneGetTrackTimes;
			}
			if (_1.CurTrackItemId != 0)
			{
				CurTrackItemId = _1.CurTrackItemId;
			}
			if (_1.CurTrackSSRTimes != 0)
			{
				CurTrackSSRTimes = _1.CurTrackSSRTimes;
			}
			SelectedCoreItemIds_.Add(_1.SelectedCoreItemIds_);
			SelectedTrackItemIds_.Add(_1.SelectedTrackItemIds_);
			SelectedRecordInfos_.Add(_1.SelectedRecordInfos_);
			if (_1.LastSelectedTime != 0L)
			{
				LastSelectedTime = _1.LastSelectedTime;
			}
			if (_1.IsClosed)
			{
				IsClosed = _1.IsClosed;
			}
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
				Id = _1.ReadInt32();
				break;
			case 16u:
				SingleSelectedTimes = _1.ReadInt32();
				break;
			case 24u:
				FiveSelectedTimes = _1.ReadInt32();
				break;
			case 32u:
				CurGuaranteedTimes = _1.ReadInt32();
				break;
			case 40u:
				DoneGetTrackTimes = _1.ReadInt32();
				break;
			case 48u:
				CurTrackItemId = _1.ReadInt32();
				break;
			case 56u:
				CurTrackSSRTimes = _1.ReadInt32();
				break;
			case 64u:
			case 66u:
				SelectedCoreItemIds_.AddEntriesFrom(_1, _repeated_SelectedCoreItemIds_codec);
				break;
			case 72u:
			case 74u:
				SelectedTrackItemIds_.AddEntriesFrom(_1, _repeated_SelectedTrackItemIds_codec);
				break;
			case 82u:
				SelectedRecordInfos_.AddEntriesFrom(_1, _repeated_SelectedRecordInfos_codec);
				break;
			case 88u:
				LastSelectedTime = _1.ReadInt64();
				break;
			case 96u:
				IsClosed = _1.ReadBool();
				break;
			}
		}
	}
}
