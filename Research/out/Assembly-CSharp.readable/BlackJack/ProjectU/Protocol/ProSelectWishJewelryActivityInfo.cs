using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSelectWishJewelryActivityInfo : IMessage<ProSelectWishJewelryActivityInfo>, IMessage, IEquatable<ProSelectWishJewelryActivityInfo>, IDeepCloneable<ProSelectWishJewelryActivityInfo>
{
	private static readonly MessageParser<ProSelectWishJewelryActivityInfo> _parser = new MessageParser<ProSelectWishJewelryActivityInfo>(() => new ProSelectWishJewelryActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int UsedExtSelectTimeFieldNumber = 1;

	private int UsedExtSelectTime_;

	public const int GiftItemsClaimedFieldNumber = 2;

	private bool GiftItemsClaimed_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSelectWishJewelryActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(167);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int UsedExtSelectTime
	{
		get
		{
			return UsedExtSelectTime_;
		}
		set
		{
			UsedExtSelectTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool GiftItemsClaimed
	{
		get
		{
			return GiftItemsClaimed_;
		}
		set
		{
			GiftItemsClaimed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSelectWishJewelryActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSelectWishJewelryActivityInfo(ProSelectWishJewelryActivityInfo p1)
		: this()
	{
		UsedExtSelectTime_ = p1.UsedExtSelectTime_;
		GiftItemsClaimed_ = p1.GiftItemsClaimed_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSelectWishJewelryActivityInfo Clone()
	{
		return new ProSelectWishJewelryActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSelectWishJewelryActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSelectWishJewelryActivityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UsedExtSelectTime != p1.UsedExtSelectTime)
		{
			return false;
		}
		if (GiftItemsClaimed != p1.GiftItemsClaimed)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UsedExtSelectTime != 0)
		{
			num ^= UsedExtSelectTime.GetHashCode();
		}
		if (GiftItemsClaimed)
		{
			num ^= GiftItemsClaimed.GetHashCode();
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
		if (UsedExtSelectTime != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(UsedExtSelectTime);
		}
		if (GiftItemsClaimed)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(GiftItemsClaimed);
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
		if (UsedExtSelectTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UsedExtSelectTime);
		}
		if (GiftItemsClaimed)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSelectWishJewelryActivityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.UsedExtSelectTime != 0)
			{
				UsedExtSelectTime = p1.UsedExtSelectTime;
			}
			if (p1.GiftItemsClaimed)
			{
				GiftItemsClaimed = p1.GiftItemsClaimed;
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
				UsedExtSelectTime = p1.ReadInt32();
				break;
			case 16u:
				GiftItemsClaimed = p1.ReadBool();
				break;
			}
		}
	}
}
