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
	public ProWishJewelrySelectRecordInfo(ProWishJewelrySelectRecordInfo _1)
		: this()
	{
		WishJewelryItemId_ = _1.WishJewelryItemId_;
		GroupId_ = _1.GroupId_;
		SelectedTime_ = _1.SelectedTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWishJewelrySelectRecordInfo Clone()
	{
		return new ProWishJewelrySelectRecordInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProWishJewelrySelectRecordInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWishJewelrySelectRecordInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (WishJewelryItemId != _1.WishJewelryItemId)
		{
			return false;
		}
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (SelectedTime != _1.SelectedTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (WishJewelryItemId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(WishJewelryItemId);
		}
		if (GroupId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(GroupId);
		}
		if (SelectedTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(SelectedTime);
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
	public void MergeFrom(ProWishJewelrySelectRecordInfo _1)
	{
		if (_1 != null)
		{
			if (_1.WishJewelryItemId != 0)
			{
				WishJewelryItemId = _1.WishJewelryItemId;
			}
			if (_1.GroupId != 0)
			{
				GroupId = _1.GroupId;
			}
			if (_1.SelectedTime != 0L)
			{
				SelectedTime = _1.SelectedTime;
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
				WishJewelryItemId = _1.ReadInt32();
				break;
			case 16u:
				GroupId = _1.ReadInt32();
				break;
			case 24u:
				SelectedTime = _1.ReadInt64();
				break;
			}
		}
	}
}
