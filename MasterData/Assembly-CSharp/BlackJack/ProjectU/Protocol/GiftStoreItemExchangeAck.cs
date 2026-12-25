using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GiftStoreItemExchangeAck : IMessage<GiftStoreItemExchangeAck>, IMessage, IEquatable<GiftStoreItemExchangeAck>, IDeepCloneable<GiftStoreItemExchangeAck>
{
	private static readonly MessageParser<GiftStoreItemExchangeAck> _parser = new MessageParser<GiftStoreItemExchangeAck>(() => new GiftStoreItemExchangeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int IdFieldNumber = 2;

	private int Id_;

	public const int ChangedItemsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_ChangedItems_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> ChangedItems_ = new RepeatedField<ProBagItemInfo>();

	public const int MonthCardExpiredTimeFieldNumber = 4;

	private long MonthCardExpiredTime_;

	[DebuggerNonUserCode]
	public static MessageParser<GiftStoreItemExchangeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GiftStoreReflection.Descriptor.MessageTypes.get_Item(8);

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
	public RepeatedField<ProBagItemInfo> ChangedItems => ChangedItems_;

	[DebuggerNonUserCode]
	public long MonthCardExpiredTime
	{
		get
		{
			return MonthCardExpiredTime_;
		}
		set
		{
			MonthCardExpiredTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GiftStoreItemExchangeAck()
	{
	}

	[DebuggerNonUserCode]
	public GiftStoreItemExchangeAck(GiftStoreItemExchangeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Id_ = p1.Id_;
		ChangedItems_ = p1.ChangedItems_.Clone();
		MonthCardExpiredTime_ = p1.MonthCardExpiredTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GiftStoreItemExchangeAck Clone()
	{
		return new GiftStoreItemExchangeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GiftStoreItemExchangeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GiftStoreItemExchangeAck p1)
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
		if (Id != p1.Id)
		{
			return false;
		}
		if (!ChangedItems_.Equals(p1.ChangedItems_))
		{
			return false;
		}
		if (MonthCardExpiredTime != p1.MonthCardExpiredTime)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= ChangedItems_.GetHashCode();
		if (MonthCardExpiredTime != 0L)
		{
			num ^= MonthCardExpiredTime.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (Id != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Id);
		}
		ChangedItems_.WriteTo(p1, _repeated_ChangedItems_codec);
		if (MonthCardExpiredTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(MonthCardExpiredTime);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += ChangedItems_.CalculateSize(_repeated_ChangedItems_codec);
		if (MonthCardExpiredTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MonthCardExpiredTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GiftStoreItemExchangeAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			ChangedItems_.Add(p1.ChangedItems_);
			if (p1.MonthCardExpiredTime != 0L)
			{
				MonthCardExpiredTime = p1.MonthCardExpiredTime;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				Id = p1.ReadInt32();
				break;
			case 26u:
				ChangedItems_.AddEntriesFrom(p1, _repeated_ChangedItems_codec);
				break;
			case 32u:
				MonthCardExpiredTime = p1.ReadInt64();
				break;
			}
		}
	}
}
