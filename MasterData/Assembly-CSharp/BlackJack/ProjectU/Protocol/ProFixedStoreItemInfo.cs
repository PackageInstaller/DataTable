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
	public ProFixedStoreItemInfo(ProFixedStoreItemInfo p1)
		: this()
	{
		StoreItemId_ = p1.StoreItemId_;
		SellNum_ = p1.SellNum_;
		NextRefreshTime_ = p1.NextRefreshTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFixedStoreItemInfo Clone()
	{
		return new ProFixedStoreItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFixedStoreItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFixedStoreItemInfo p1)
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
		if (SellNum != p1.SellNum)
		{
			return false;
		}
		if (NextRefreshTime != p1.NextRefreshTime)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (StoreItemId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(StoreItemId);
		}
		if (SellNum != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SellNum);
		}
		if (NextRefreshTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(NextRefreshTime);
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
	public void MergeFrom(ProFixedStoreItemInfo p1)
	{
		if (p1 != null)
		{
			if (p1.StoreItemId != 0)
			{
				StoreItemId = p1.StoreItemId;
			}
			if (p1.SellNum != 0)
			{
				SellNum = p1.SellNum;
			}
			if (p1.NextRefreshTime != 0L)
			{
				NextRefreshTime = p1.NextRefreshTime;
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
				SellNum = p1.ReadInt32();
				break;
			case 24u:
				NextRefreshTime = p1.ReadInt64();
				break;
			}
		}
	}
}
