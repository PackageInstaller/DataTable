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
	public GiftInfo(GiftInfo p1)
		: this()
	{
		GiftStoreId_ = p1.GiftStoreId_;
		GiftItemId_ = p1.GiftItemId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GiftInfo Clone()
	{
		return new GiftInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GiftInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(GiftInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GiftStoreId != p1.GiftStoreId)
		{
			return false;
		}
		if (GiftItemId != p1.GiftItemId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (GiftStoreId != StoreId.StoreId_None)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)GiftStoreId);
		}
		if (GiftItemId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(GiftItemId);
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
	public void MergeFrom(GiftInfo p1)
	{
		if (p1 != null)
		{
			if (p1.GiftStoreId != StoreId.StoreId_None)
			{
				GiftStoreId = p1.GiftStoreId;
			}
			if (p1.GiftItemId != 0)
			{
				GiftItemId = p1.GiftItemId;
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
				GiftStoreId_ = (StoreId)p1.ReadEnum();
				break;
			case 16u:
				GiftItemId = p1.ReadInt32();
				break;
			}
		}
	}
}
