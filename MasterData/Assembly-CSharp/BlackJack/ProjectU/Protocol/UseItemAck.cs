using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UseItemAck : IMessage<UseItemAck>, IMessage, IEquatable<UseItemAck>, IDeepCloneable<UseItemAck>
{
	private static readonly MessageParser<UseItemAck> _parser = new MessageParser<UseItemAck>(() => new UseItemAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ItemTypeFieldNumber = 2;

	private int ItemType_;

	public const int ItemIdFieldNumber = 3;

	private int ItemId_;

	public const int InstanceIdFieldNumber = 4;

	private long InstanceId_;

	public const int CountFieldNumber = 5;

	private int Count_;

	public const int ParamsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_Params_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> Params_ = new RepeatedField<int>();

	public const int BagItemInfosFieldNumber = 7;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_BagItemInfos_codec = FieldCodec.ForMessage(58u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> BagItemInfos_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<UseItemAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(1);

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
	public int ItemType
	{
		get
		{
			return ItemType_;
		}
		set
		{
			ItemType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Params => Params_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> BagItemInfos => BagItemInfos_;

	[DebuggerNonUserCode]
	public UseItemAck()
	{
	}

	[DebuggerNonUserCode]
	public UseItemAck(UseItemAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ItemType_ = _1.ItemType_;
		ItemId_ = _1.ItemId_;
		InstanceId_ = _1.InstanceId_;
		Count_ = _1.Count_;
		Params_ = _1.Params_.Clone();
		BagItemInfos_ = _1.BagItemInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UseItemAck Clone()
	{
		return new UseItemAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as UseItemAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(UseItemAck _1)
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
		if (ItemType != _1.ItemType)
		{
			return false;
		}
		if (ItemId != _1.ItemId)
		{
			return false;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (Count != _1.Count)
		{
			return false;
		}
		if (!Params_.Equals(_1.Params_))
		{
			return false;
		}
		if (!BagItemInfos_.Equals(_1.BagItemInfos_))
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
		if (ItemType != 0)
		{
			num ^= ItemType.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		num ^= Params_.GetHashCode();
		num ^= BagItemInfos_.GetHashCode();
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
		if (ItemType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ItemType);
		}
		if (ItemId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ItemId);
		}
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(InstanceId);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Count);
		}
		Params_.WriteTo(_1, _repeated_Params_codec);
		BagItemInfos_.WriteTo(_1, _repeated_BagItemInfos_codec);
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
		if (ItemType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemType);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InstanceId);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		num += Params_.CalculateSize(_repeated_Params_codec);
		num += BagItemInfos_.CalculateSize(_repeated_BagItemInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UseItemAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.ItemType != 0)
			{
				ItemType = _1.ItemType;
			}
			if (_1.ItemId != 0)
			{
				ItemId = _1.ItemId;
			}
			if (_1.InstanceId != 0L)
			{
				InstanceId = _1.InstanceId;
			}
			if (_1.Count != 0)
			{
				Count = _1.Count;
			}
			Params_.Add(_1.Params_);
			BagItemInfos_.Add(_1.BagItemInfos_);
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
				ItemType = _1.ReadInt32();
				break;
			case 24u:
				ItemId = _1.ReadInt32();
				break;
			case 32u:
				InstanceId = _1.ReadInt64();
				break;
			case 40u:
				Count = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				Params_.AddEntriesFrom(_1, _repeated_Params_codec);
				break;
			case 58u:
				BagItemInfos_.AddEntriesFrom(_1, _repeated_BagItemInfos_codec);
				break;
			}
		}
	}
}
