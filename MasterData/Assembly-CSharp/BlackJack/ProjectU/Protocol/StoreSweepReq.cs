using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class StoreSweepReq : IMessage<StoreSweepReq>, IMessage, IEquatable<StoreSweepReq>, IDeepCloneable<StoreSweepReq>
{
	private static readonly MessageParser<StoreSweepReq> _parser = new MessageParser<StoreSweepReq>(() => new StoreSweepReq());

	private UnknownFieldSet _unknownFields;

	public const int StoreIdFieldNumber = 1;

	private int StoreId_;

	[DebuggerNonUserCode]
	public static MessageParser<StoreSweepReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ExchangeStoreReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int StoreId
	{
		get
		{
			return StoreId_;
		}
		set
		{
			StoreId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public StoreSweepReq()
	{
	}

	[DebuggerNonUserCode]
	public StoreSweepReq(StoreSweepReq _1)
		: this()
	{
		StoreId_ = _1.StoreId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public StoreSweepReq Clone()
	{
		return new StoreSweepReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as StoreSweepReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(StoreSweepReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (StoreId != _1.StoreId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StoreId != 0)
		{
			num ^= StoreId.GetHashCode();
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
		if (StoreId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(StoreId);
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
		if (StoreId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(StoreSweepReq _1)
	{
		if (_1 != null)
		{
			if (_1.StoreId != 0)
			{
				StoreId = _1.StoreId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				StoreId = _1.ReadInt32();
			}
		}
	}
}
