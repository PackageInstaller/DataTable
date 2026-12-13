using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProExchangeStoreItemInfo : IMessage<ProExchangeStoreItemInfo>, IMessage, IEquatable<ProExchangeStoreItemInfo>, IDeepCloneable<ProExchangeStoreItemInfo>
{
	private static readonly MessageParser<ProExchangeStoreItemInfo> _parser = new MessageParser<ProExchangeStoreItemInfo>(() => new ProExchangeStoreItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int StoreItemIdFieldNumber = 1;

	private int StoreItemId_;

	public const int SellNumFieldNumber = 2;

	private int SellNum_;

	[DebuggerNonUserCode]
	public static MessageParser<ProExchangeStoreItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(198);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int StoreItemId
	{
		get
		{
			return StoreItemId_;
		}
		set
		{
			StoreItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SellNum
	{
		get
		{
			return SellNum_;
		}
		set
		{
			SellNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProExchangeStoreItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProExchangeStoreItemInfo(ProExchangeStoreItemInfo _1)
		: this()
	{
		StoreItemId_ = _1.StoreItemId_;
		SellNum_ = _1.SellNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProExchangeStoreItemInfo Clone()
	{
		return new ProExchangeStoreItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProExchangeStoreItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProExchangeStoreItemInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (StoreItemId != _1.StoreItemId)
		{
			return false;
		}
		if (SellNum != _1.SellNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StoreItemId != 0)
		{
			num ^= StoreItemId.GetHashCode();
		}
		if (SellNum != 0)
		{
			num ^= SellNum.GetHashCode();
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
		if (StoreItemId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(StoreItemId);
		}
		if (SellNum != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SellNum);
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
		if (StoreItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreItemId);
		}
		if (SellNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SellNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProExchangeStoreItemInfo _1)
	{
		if (_1 != null)
		{
			if (_1.StoreItemId != 0)
			{
				StoreItemId = _1.StoreItemId;
			}
			if (_1.SellNum != 0)
			{
				SellNum = _1.SellNum;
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
				StoreItemId = _1.ReadInt32();
				break;
			case 16u:
				SellNum = _1.ReadInt32();
				break;
			}
		}
	}
}
