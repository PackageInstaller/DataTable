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
	public ProSelectWishJewelryActivityInfo(ProSelectWishJewelryActivityInfo _1)
		: this()
	{
		UsedExtSelectTime_ = _1.UsedExtSelectTime_;
		GiftItemsClaimed_ = _1.GiftItemsClaimed_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSelectWishJewelryActivityInfo Clone()
	{
		return new ProSelectWishJewelryActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSelectWishJewelryActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSelectWishJewelryActivityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UsedExtSelectTime != _1.UsedExtSelectTime)
		{
			return false;
		}
		if (GiftItemsClaimed != _1.GiftItemsClaimed)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (UsedExtSelectTime != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(UsedExtSelectTime);
		}
		if (GiftItemsClaimed)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(GiftItemsClaimed);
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
	public void MergeFrom(ProSelectWishJewelryActivityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.UsedExtSelectTime != 0)
			{
				UsedExtSelectTime = _1.UsedExtSelectTime;
			}
			if (_1.GiftItemsClaimed)
			{
				GiftItemsClaimed = _1.GiftItemsClaimed;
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
				UsedExtSelectTime = _1.ReadInt32();
				break;
			case 16u:
				GiftItemsClaimed = _1.ReadBool();
				break;
			}
		}
	}
}
