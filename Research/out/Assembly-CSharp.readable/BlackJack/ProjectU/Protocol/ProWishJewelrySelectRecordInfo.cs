using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProWishJewelrySelectRecordInfo : IMessage<ProWishJewelrySelectRecordInfo>, IMessage, IEquatable<ProWishJewelrySelectRecordInfo>, IDeepCloneable<ProWishJewelrySelectRecordInfo>
{
	private static readonly MessageParser<ProWishJewelrySelectRecordInfo> _parser = new MessageParser<ProWishJewelrySelectRecordInfo>(() => new ProWishJewelrySelectRecordInfo());

	private UnknownFieldSet _unknownFields;

	public const int WishJewelryItemIdFieldNumber = 1;

	private int WishJewelryItemId_;

	public const int GroupIdFieldNumber = 2;

	private int GroupId_;

	public const int SelectedTimeFieldNumber = 3;

	private long SelectedTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProWishJewelrySelectRecordInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectWishJewelryReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int WishJewelryItemId
	{
		get
		{
			return WishJewelryItemId_;
		}
		set
		{
			WishJewelryItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long SelectedTime
	{
		get
		{
			return SelectedTime_;
		}
		set
		{
			SelectedTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProWishJewelrySelectRecordInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProWishJewelrySelectRecordInfo(ProWishJewelrySelectRecordInfo p1)
		: this()
	{
		WishJewelryItemId_ = p1.WishJewelryItemId_;
		GroupId_ = p1.GroupId_;
		SelectedTime_ = p1.SelectedTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWishJewelrySelectRecordInfo Clone()
	{
		return new ProWishJewelrySelectRecordInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProWishJewelrySelectRecordInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWishJewelrySelectRecordInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (WishJewelryItemId != p1.WishJewelryItemId)
		{
			return false;
		}
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (SelectedTime != p1.SelectedTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (WishJewelryItemId != 0)
		{
			num ^= WishJewelryItemId.GetHashCode();
		}
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (SelectedTime != 0L)
		{
			num ^= SelectedTime.GetHashCode();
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
		if (WishJewelryItemId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(WishJewelryItemId);
		}
		if (GroupId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(GroupId);
		}
		if (SelectedTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(SelectedTime);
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
		if (WishJewelryItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WishJewelryItemId);
		}
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (SelectedTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SelectedTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProWishJewelrySelectRecordInfo p1)
	{
		if (p1 != null)
		{
			if (p1.WishJewelryItemId != 0)
			{
				WishJewelryItemId = p1.WishJewelryItemId;
			}
			if (p1.GroupId != 0)
			{
				GroupId = p1.GroupId;
			}
			if (p1.SelectedTime != 0L)
			{
				SelectedTime = p1.SelectedTime;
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
				WishJewelryItemId = p1.ReadInt32();
				break;
			case 16u:
				GroupId = p1.ReadInt32();
				break;
			case 24u:
				SelectedTime = p1.ReadInt64();
				break;
			}
		}
	}
}
