using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DustOfTimeRecycleCharacterFragmentsAck : IMessage<DustOfTimeRecycleCharacterFragmentsAck>, IMessage, IEquatable<DustOfTimeRecycleCharacterFragmentsAck>, IDeepCloneable<DustOfTimeRecycleCharacterFragmentsAck>
{
	private static readonly MessageParser<DustOfTimeRecycleCharacterFragmentsAck> _parser = new MessageParser<DustOfTimeRecycleCharacterFragmentsAck>(() => new DustOfTimeRecycleCharacterFragmentsAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int FragmentIdFieldNumber = 2;

	private int FragmentId_;

	public const int BatchCountFieldNumber = 3;

	private int BatchCount_;

	public const int ProductCurrencyCountFieldNumber = 4;

	private long ProductCurrencyCount_;

	[DebuggerNonUserCode]
	public static MessageParser<DustOfTimeRecycleCharacterFragmentsAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(33);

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
	public int FragmentId
	{
		get
		{
			return FragmentId_;
		}
		set
		{
			FragmentId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BatchCount
	{
		get
		{
			return BatchCount_;
		}
		set
		{
			BatchCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ProductCurrencyCount
	{
		get
		{
			return ProductCurrencyCount_;
		}
		set
		{
			ProductCurrencyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DustOfTimeRecycleCharacterFragmentsAck()
	{
	}

	[DebuggerNonUserCode]
	public DustOfTimeRecycleCharacterFragmentsAck(DustOfTimeRecycleCharacterFragmentsAck p1)
		: this()
	{
		Result_ = p1.Result_;
		FragmentId_ = p1.FragmentId_;
		BatchCount_ = p1.BatchCount_;
		ProductCurrencyCount_ = p1.ProductCurrencyCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DustOfTimeRecycleCharacterFragmentsAck Clone()
	{
		return new DustOfTimeRecycleCharacterFragmentsAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DustOfTimeRecycleCharacterFragmentsAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(DustOfTimeRecycleCharacterFragmentsAck p1)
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
		if (FragmentId != p1.FragmentId)
		{
			return false;
		}
		if (BatchCount != p1.BatchCount)
		{
			return false;
		}
		if (ProductCurrencyCount != p1.ProductCurrencyCount)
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
		if (FragmentId != 0)
		{
			num ^= FragmentId.GetHashCode();
		}
		if (BatchCount != 0)
		{
			num ^= BatchCount.GetHashCode();
		}
		if (ProductCurrencyCount != 0L)
		{
			num ^= ProductCurrencyCount.GetHashCode();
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
		if (FragmentId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(FragmentId);
		}
		if (BatchCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BatchCount);
		}
		if (ProductCurrencyCount != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(ProductCurrencyCount);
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
		if (FragmentId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FragmentId);
		}
		if (BatchCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BatchCount);
		}
		if (ProductCurrencyCount != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ProductCurrencyCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DustOfTimeRecycleCharacterFragmentsAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.FragmentId != 0)
			{
				FragmentId = p1.FragmentId;
			}
			if (p1.BatchCount != 0)
			{
				BatchCount = p1.BatchCount;
			}
			if (p1.ProductCurrencyCount != 0L)
			{
				ProductCurrencyCount = p1.ProductCurrencyCount;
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
				FragmentId = p1.ReadInt32();
				break;
			case 24u:
				BatchCount = p1.ReadInt32();
				break;
			case 32u:
				ProductCurrencyCount = p1.ReadInt64();
				break;
			}
		}
	}
}
