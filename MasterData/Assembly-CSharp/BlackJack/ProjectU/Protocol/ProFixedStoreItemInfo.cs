using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFixedStoreItemInfo : IMessage<ProFixedStoreItemInfo>, IMessage, IEquatable<ProFixedStoreItemInfo>, IDeepCloneable<ProFixedStoreItemInfo>
{
	private static readonly MessageParser<ProFixedStoreItemInfo> _parser = new MessageParser<ProFixedStoreItemInfo>(() => new ProFixedStoreItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int StoreItemIdFieldNumber = 1;

	private int StoreItemId_;

	public const int SellNumFieldNumber = 2;

	private int SellNum_;

	public const int NextRefreshTimeFieldNumber = 3;

	private long NextRefreshTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProFixedStoreItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(111);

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
	public long NextRefreshTime
	{
		get
		{
			return NextRefreshTime_;
		}
		set
		{
			NextRefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFixedStoreItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFixedStoreItemInfo(ProFixedStoreItemInfo _1)
		: this()
	{
		StoreItemId_ = _1.StoreItemId_;
		SellNum_ = _1.SellNum_;
		NextRefreshTime_ = _1.NextRefreshTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFixedStoreItemInfo Clone()
	{
		return new ProFixedStoreItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFixedStoreItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFixedStoreItemInfo _1)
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
		if (NextRefreshTime != _1.NextRefreshTime)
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
		if (NextRefreshTime != 0L)
		{
			num ^= NextRefreshTime.GetHashCode();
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
		if (NextRefreshTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(NextRefreshTime);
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
		if (NextRefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextRefreshTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFixedStoreItemInfo _1)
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
			if (_1.NextRefreshTime != 0L)
			{
				NextRefreshTime = _1.NextRefreshTime;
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
			case 24u:
				NextRefreshTime = _1.ReadInt64();
				break;
			}
		}
	}
}
