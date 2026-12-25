using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProStoreItemInfo : IMessage<ProStoreItemInfo>, IMessage, IEquatable<ProStoreItemInfo>, IDeepCloneable<ProStoreItemInfo>
{
	private static readonly MessageParser<ProStoreItemInfo> _parser = new MessageParser<ProStoreItemInfo>(() => new ProStoreItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int StoreItemIdFieldNumber = 1;

	private int StoreItemId_;

	public const int StoreItemCountFieldNumber = 2;

	private int StoreItemCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProStoreItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(328);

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
	public int StoreItemCount
	{
		get
		{
			return StoreItemCount_;
		}
		set
		{
			StoreItemCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProStoreItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProStoreItemInfo(ProStoreItemInfo p1)
		: this()
	{
		StoreItemId_ = p1.StoreItemId_;
		StoreItemCount_ = p1.StoreItemCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProStoreItemInfo Clone()
	{
		return new ProStoreItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProStoreItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProStoreItemInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (StoreItemId != p1.StoreItemId)
		{
			return false;
		}
		if (StoreItemCount != p1.StoreItemCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StoreItemId != 0)
		{
			num ^= StoreItemId.GetHashCode();
		}
		if (StoreItemCount != 0)
		{
			num ^= StoreItemCount.GetHashCode();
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
		if (StoreItemId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(StoreItemId);
		}
		if (StoreItemCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(StoreItemCount);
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
		if (StoreItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreItemId);
		}
		if (StoreItemCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreItemCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProStoreItemInfo p1)
	{
		if (p1 != null)
		{
			if (p1.StoreItemId != 0)
			{
				StoreItemId = p1.StoreItemId;
			}
			if (p1.StoreItemCount != 0)
			{
				StoreItemCount = p1.StoreItemCount;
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
				StoreItemId = p1.ReadInt32();
				break;
			case 16u:
				StoreItemCount = p1.ReadInt32();
				break;
			}
		}
	}
}
