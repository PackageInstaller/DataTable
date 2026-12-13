using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class GiftInfo : IMessage<GiftInfo>, IMessage, IEquatable<GiftInfo>, IDeepCloneable<GiftInfo>
{
	private static readonly MessageParser<GiftInfo> _parser = new MessageParser<GiftInfo>(() => new GiftInfo());

	private UnknownFieldSet _unknownFields;

	public const int GiftStoreIdFieldNumber = 1;

	private StoreId GiftStoreId_;

	public const int GiftItemIdFieldNumber = 2;

	private int GiftItemId_;

	[DebuggerNonUserCode]
	public static MessageParser<GiftInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(108);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public StoreId GiftStoreId
	{
		get
		{
			return GiftStoreId_;
		}
		set
		{
			GiftStoreId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GiftItemId
	{
		get
		{
			return GiftItemId_;
		}
		set
		{
			GiftItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GiftInfo()
	{
	}

	[DebuggerNonUserCode]
	public GiftInfo(GiftInfo _1)
		: this()
	{
		GiftStoreId_ = _1.GiftStoreId_;
		GiftItemId_ = _1.GiftItemId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GiftInfo Clone()
	{
		return new GiftInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GiftInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(GiftInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GiftStoreId != _1.GiftStoreId)
		{
			return false;
		}
		if (GiftItemId != _1.GiftItemId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GiftStoreId != StoreId.StoreId_None)
		{
			num ^= GiftStoreId.GetHashCode();
		}
		if (GiftItemId != 0)
		{
			num ^= GiftItemId.GetHashCode();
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
		if (GiftStoreId != StoreId.StoreId_None)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)GiftStoreId);
		}
		if (GiftItemId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(GiftItemId);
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
		if (GiftStoreId != StoreId.StoreId_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GiftStoreId);
		}
		if (GiftItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GiftItemId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GiftInfo _1)
	{
		if (_1 != null)
		{
			if (_1.GiftStoreId != StoreId.StoreId_None)
			{
				GiftStoreId = _1.GiftStoreId;
			}
			if (_1.GiftItemId != 0)
			{
				GiftItemId = _1.GiftItemId;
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
				GiftStoreId_ = (StoreId)_1.ReadEnum();
				break;
			case 16u:
				GiftItemId = _1.ReadInt32();
				break;
			}
		}
	}
}
