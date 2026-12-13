using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomeAutoAllMutexPlantCancelAck : IMessage<HomeAutoAllMutexPlantCancelAck>, IMessage, IEquatable<HomeAutoAllMutexPlantCancelAck>, IDeepCloneable<HomeAutoAllMutexPlantCancelAck>
{
	private static readonly MessageParser<HomeAutoAllMutexPlantCancelAck> _parser = new MessageParser<HomeAutoAllMutexPlantCancelAck>(() => new HomeAutoAllMutexPlantCancelAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CompletedIndexListFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CompletedIndexList_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CompletedIndexList_ = new RepeatedField<int>();

	public const int CancelIndexListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CancelIndexList_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> CancelIndexList_ = new RepeatedField<int>();

	public const int PlantRewardInfosFieldNumber = 4;

	private static readonly FieldCodec<ProHomePlantRewardInfo> _repeated_PlantRewardInfos_codec = FieldCodec.ForMessage(34u, ProHomePlantRewardInfo.Parser);

	private readonly RepeatedField<ProHomePlantRewardInfo> PlantRewardInfos_ = new RepeatedField<ProHomePlantRewardInfo>();

	public const int BackItemsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_BackItems_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> BackItems_ = new RepeatedField<ProBagItemInfo>();

	public const int BuildingIdFieldNumber = 6;

	private int BuildingId_;

	[DebuggerNonUserCode]
	public static MessageParser<HomeAutoAllMutexPlantCancelAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(30);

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
	public RepeatedField<int> CompletedIndexList => CompletedIndexList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CancelIndexList => CancelIndexList_;

	[DebuggerNonUserCode]
	public RepeatedField<ProHomePlantRewardInfo> PlantRewardInfos => PlantRewardInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> BackItems => BackItems_;

	[DebuggerNonUserCode]
	public int BuildingId
	{
		get
		{
			return BuildingId_;
		}
		set
		{
			BuildingId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public HomeAutoAllMutexPlantCancelAck()
	{
	}

	[DebuggerNonUserCode]
	public HomeAutoAllMutexPlantCancelAck(HomeAutoAllMutexPlantCancelAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CompletedIndexList_ = _1.CompletedIndexList_.Clone();
		CancelIndexList_ = _1.CancelIndexList_.Clone();
		PlantRewardInfos_ = _1.PlantRewardInfos_.Clone();
		BackItems_ = _1.BackItems_.Clone();
		BuildingId_ = _1.BuildingId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeAutoAllMutexPlantCancelAck Clone()
	{
		return new HomeAutoAllMutexPlantCancelAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HomeAutoAllMutexPlantCancelAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeAutoAllMutexPlantCancelAck _1)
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
		if (!CompletedIndexList_.Equals(_1.CompletedIndexList_))
		{
			return false;
		}
		if (!CancelIndexList_.Equals(_1.CancelIndexList_))
		{
			return false;
		}
		if (!PlantRewardInfos_.Equals(_1.PlantRewardInfos_))
		{
			return false;
		}
		if (!BackItems_.Equals(_1.BackItems_))
		{
			return false;
		}
		if (BuildingId != _1.BuildingId)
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
		num ^= CompletedIndexList_.GetHashCode();
		num ^= CancelIndexList_.GetHashCode();
		num ^= PlantRewardInfos_.GetHashCode();
		num ^= BackItems_.GetHashCode();
		if (BuildingId != 0)
		{
			num ^= BuildingId.GetHashCode();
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
		CompletedIndexList_.WriteTo(_1, _repeated_CompletedIndexList_codec);
		CancelIndexList_.WriteTo(_1, _repeated_CancelIndexList_codec);
		PlantRewardInfos_.WriteTo(_1, _repeated_PlantRewardInfos_codec);
		BackItems_.WriteTo(_1, _repeated_BackItems_codec);
		if (BuildingId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BuildingId);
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
		num += CompletedIndexList_.CalculateSize(_repeated_CompletedIndexList_codec);
		num += CancelIndexList_.CalculateSize(_repeated_CancelIndexList_codec);
		num += PlantRewardInfos_.CalculateSize(_repeated_PlantRewardInfos_codec);
		num += BackItems_.CalculateSize(_repeated_BackItems_codec);
		if (BuildingId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuildingId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeAutoAllMutexPlantCancelAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			CompletedIndexList_.Add(_1.CompletedIndexList_);
			CancelIndexList_.Add(_1.CancelIndexList_);
			PlantRewardInfos_.Add(_1.PlantRewardInfos_);
			BackItems_.Add(_1.BackItems_);
			if (_1.BuildingId != 0)
			{
				BuildingId = _1.BuildingId;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CompletedIndexList_.AddEntriesFrom(_1, _repeated_CompletedIndexList_codec);
				break;
			case 24u:
			case 26u:
				CancelIndexList_.AddEntriesFrom(_1, _repeated_CancelIndexList_codec);
				break;
			case 34u:
				PlantRewardInfos_.AddEntriesFrom(_1, _repeated_PlantRewardInfos_codec);
				break;
			case 42u:
				BackItems_.AddEntriesFrom(_1, _repeated_BackItems_codec);
				break;
			case 48u:
				BuildingId = _1.ReadInt32();
				break;
			}
		}
	}
}
