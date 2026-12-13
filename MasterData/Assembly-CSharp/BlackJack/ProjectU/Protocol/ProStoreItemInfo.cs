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
	public ProStoreItemInfo(ProStoreItemInfo _1)
		: this()
	{
		StoreItemId_ = _1.StoreItemId_;
		StoreItemCount_ = _1.StoreItemCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProStoreItemInfo Clone()
	{
		return new ProStoreItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProStoreItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProStoreItemInfo _1)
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
		if (StoreItemCount != _1.StoreItemCount)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (StoreItemId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(StoreItemId);
		}
		if (StoreItemCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(StoreItemCount);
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
	public void MergeFrom(ProStoreItemInfo _1)
	{
		if (_1 != null)
		{
			if (_1.StoreItemId != 0)
			{
				StoreItemId = _1.StoreItemId;
			}
			if (_1.StoreItemCount != 0)
			{
				StoreItemCount = _1.StoreItemCount;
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
				StoreItemCount = _1.ReadInt32();
				break;
			}
		}
	}
}
