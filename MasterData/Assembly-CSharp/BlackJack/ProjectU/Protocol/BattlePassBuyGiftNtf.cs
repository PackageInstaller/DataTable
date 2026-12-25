using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BattlePassBuyGiftNtf : IMessage<BattlePassBuyGiftNtf>, IMessage, IEquatable<BattlePassBuyGiftNtf>, IDeepCloneable<BattlePassBuyGiftNtf>
{
	private static readonly MessageParser<BattlePassBuyGiftNtf> _parser = new MessageParser<BattlePassBuyGiftNtf>(() => new BattlePassBuyGiftNtf());

	private UnknownFieldSet _unknownFields;

	public const int GiftStoreItemIdFieldNumber = 1;

	private int GiftStoreItemId_;

	public const int IsActivatedFieldNumber = 2;

	private bool IsActivated_;

	public const int BagItemListFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_BagItemList_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> BagItemList_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<BattlePassBuyGiftNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattlePassReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GiftStoreItemId
	{
		get
		{
			return GiftStoreItemId_;
		}
		set
		{
			GiftStoreItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsActivated
	{
		get
		{
			return IsActivated_;
		}
		set
		{
			IsActivated_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> BagItemList => BagItemList_;

	[DebuggerNonUserCode]
	public BattlePassBuyGiftNtf()
	{
	}

	[DebuggerNonUserCode]
	public BattlePassBuyGiftNtf(BattlePassBuyGiftNtf p1)
		: this()
	{
		GiftStoreItemId_ = p1.GiftStoreItemId_;
		IsActivated_ = p1.IsActivated_;
		BagItemList_ = p1.BagItemList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattlePassBuyGiftNtf Clone()
	{
		return new BattlePassBuyGiftNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BattlePassBuyGiftNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattlePassBuyGiftNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GiftStoreItemId != p1.GiftStoreItemId)
		{
			return false;
		}
		if (IsActivated != p1.IsActivated)
		{
			return false;
		}
		if (!BagItemList_.Equals(p1.BagItemList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GiftStoreItemId != 0)
		{
			num ^= GiftStoreItemId.GetHashCode();
		}
		if (IsActivated)
		{
			num ^= IsActivated.GetHashCode();
		}
		num ^= BagItemList_.GetHashCode();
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
		if (GiftStoreItemId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GiftStoreItemId);
		}
		if (IsActivated)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsActivated);
		}
		BagItemList_.WriteTo(p1, _repeated_BagItemList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GiftStoreItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GiftStoreItemId);
		}
		if (IsActivated)
		{
			num += 2;
		}
		num += BagItemList_.CalculateSize(_repeated_BagItemList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattlePassBuyGiftNtf p1)
	{
		if (p1 != null)
		{
			if (p1.GiftStoreItemId != 0)
			{
				GiftStoreItemId = p1.GiftStoreItemId;
			}
			if (p1.IsActivated)
			{
				IsActivated = p1.IsActivated;
			}
			BagItemList_.Add(p1.BagItemList_);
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
				GiftStoreItemId = p1.ReadInt32();
				break;
			case 16u:
				IsActivated = p1.ReadBool();
				break;
			case 26u:
				BagItemList_.AddEntriesFrom(p1, _repeated_BagItemList_codec);
				break;
			}
		}
	}
}
