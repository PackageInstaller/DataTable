using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UseItemReq : IMessage<UseItemReq>, IMessage, IEquatable<UseItemReq>, IDeepCloneable<UseItemReq>
{
	private static readonly MessageParser<UseItemReq> _parser = new MessageParser<UseItemReq>(() => new UseItemReq());

	private UnknownFieldSet _unknownFields;

	public const int ItemTypeFieldNumber = 1;

	private int ItemType_;

	public const int ItemIdFieldNumber = 2;

	private int ItemId_;

	public const int InstanceIdFieldNumber = 3;

	private long InstanceId_;

	public const int CountFieldNumber = 4;

	private int Count_;

	public const int ParamsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_Params_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> Params_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<UseItemReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public UseItemReq()
	{
	}

	[DebuggerNonUserCode]
	public UseItemReq(UseItemReq p1)
		: this()
	{
		ItemType_ = p1.ItemType_;
		ItemId_ = p1.ItemId_;
		InstanceId_ = p1.InstanceId_;
		Count_ = p1.Count_;
		Params_ = p1.Params_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UseItemReq Clone()
	{
		return new UseItemReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as UseItemReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(UseItemReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ItemType != p1.ItemType)
		{
			return false;
		}
		if (ItemId != p1.ItemId)
		{
			return false;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (Count != p1.Count)
		{
			return false;
		}
		if (!Params_.Equals(p1.Params_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (ItemType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ItemType);
		}
		if (ItemId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ItemId);
		}
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(InstanceId);
		}
		if (Count != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Count);
		}
		Params_.WriteTo(p1, _repeated_Params_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UseItemReq p1)
	{
		if (p1 != null)
		{
			if (p1.ItemType != 0)
			{
				ItemType = p1.ItemType;
			}
			if (p1.ItemId != 0)
			{
				ItemId = p1.ItemId;
			}
			if (p1.InstanceId != 0L)
			{
				InstanceId = p1.InstanceId;
			}
			if (p1.Count != 0)
			{
				Count = p1.Count;
			}
			Params_.Add(p1.Params_);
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
				ItemType = p1.ReadInt32();
				break;
			case 16u:
				ItemId = p1.ReadInt32();
				break;
			case 24u:
				InstanceId = p1.ReadInt64();
				break;
			case 32u:
				Count = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				Params_.AddEntriesFrom(p1, _repeated_Params_codec);
				break;
			}
		}
	}
}
