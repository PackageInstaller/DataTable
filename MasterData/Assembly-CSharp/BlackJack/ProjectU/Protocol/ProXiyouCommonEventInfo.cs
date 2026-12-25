using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouCommonEventInfo : IMessage<ProXiyouCommonEventInfo>, IMessage, IEquatable<ProXiyouCommonEventInfo>, IDeepCloneable<ProXiyouCommonEventInfo>
{
	private static readonly MessageParser<ProXiyouCommonEventInfo> _parser = new MessageParser<ProXiyouCommonEventInfo>(() => new ProXiyouCommonEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int EventTypeFieldNumber = 1;

	private int EventType_;

	public const int EventInfoFieldNumber = 10;

	private ProXiyouEventInfo EventInfo_;

	public const int ChooseEventInfoFieldNumber = 11;

	private ProXiyouChooseEventInfo ChooseEventInfo_;

	public const int ShopEventInfoFieldNumber = 12;

	private ProXiyouShopEventInfo ShopEventInfo_;

	public const int RewardEventInfoFieldNumber = 13;

	private ProXiyouRewardEventInfo RewardEventInfo_;

	public const int BattleEventInfoFieldNumber = 14;

	private ProXiyouBattleEventInfo BattleEventInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouCommonEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(367);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EventType
	{
		get
		{
			return EventType_;
		}
		set
		{
			EventType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouEventInfo EventInfo
	{
		get
		{
			return EventInfo_;
		}
		set
		{
			EventInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouChooseEventInfo ChooseEventInfo
	{
		get
		{
			return ChooseEventInfo_;
		}
		set
		{
			ChooseEventInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouShopEventInfo ShopEventInfo
	{
		get
		{
			return ShopEventInfo_;
		}
		set
		{
			ShopEventInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouRewardEventInfo RewardEventInfo
	{
		get
		{
			return RewardEventInfo_;
		}
		set
		{
			RewardEventInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouBattleEventInfo BattleEventInfo
	{
		get
		{
			return BattleEventInfo_;
		}
		set
		{
			BattleEventInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouCommonEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouCommonEventInfo(ProXiyouCommonEventInfo p1)
		: this()
	{
		EventType_ = p1.EventType_;
		EventInfo_ = ((p1.EventInfo_ != null) ? p1.EventInfo_.Clone() : null);
		ChooseEventInfo_ = ((p1.ChooseEventInfo_ != null) ? p1.ChooseEventInfo_.Clone() : null);
		ShopEventInfo_ = ((p1.ShopEventInfo_ != null) ? p1.ShopEventInfo_.Clone() : null);
		RewardEventInfo_ = ((p1.RewardEventInfo_ != null) ? p1.RewardEventInfo_.Clone() : null);
		BattleEventInfo_ = ((p1.BattleEventInfo_ != null) ? p1.BattleEventInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouCommonEventInfo Clone()
	{
		return new ProXiyouCommonEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProXiyouCommonEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouCommonEventInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EventType != p1.EventType)
		{
			return false;
		}
		if (!object.Equals(EventInfo, p1.EventInfo))
		{
			return false;
		}
		if (!object.Equals(ChooseEventInfo, p1.ChooseEventInfo))
		{
			return false;
		}
		if (!object.Equals(ShopEventInfo, p1.ShopEventInfo))
		{
			return false;
		}
		if (!object.Equals(RewardEventInfo, p1.RewardEventInfo))
		{
			return false;
		}
		if (!object.Equals(BattleEventInfo, p1.BattleEventInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EventType != 0)
		{
			num ^= EventType.GetHashCode();
		}
		if (EventInfo_ != null)
		{
			num ^= EventInfo.GetHashCode();
		}
		if (ChooseEventInfo_ != null)
		{
			num ^= ChooseEventInfo.GetHashCode();
		}
		if (ShopEventInfo_ != null)
		{
			num ^= ShopEventInfo.GetHashCode();
		}
		if (RewardEventInfo_ != null)
		{
			num ^= RewardEventInfo.GetHashCode();
		}
		if (BattleEventInfo_ != null)
		{
			num ^= BattleEventInfo.GetHashCode();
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
		if (EventType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EventType);
		}
		if (EventInfo_ != null)
		{
			p1.WriteRawTag(82);
			p1.WriteMessage(EventInfo);
		}
		if (ChooseEventInfo_ != null)
		{
			p1.WriteRawTag(90);
			p1.WriteMessage(ChooseEventInfo);
		}
		if (ShopEventInfo_ != null)
		{
			p1.WriteRawTag(98);
			p1.WriteMessage(ShopEventInfo);
		}
		if (RewardEventInfo_ != null)
		{
			p1.WriteRawTag(106);
			p1.WriteMessage(RewardEventInfo);
		}
		if (BattleEventInfo_ != null)
		{
			p1.WriteRawTag(114);
			p1.WriteMessage(BattleEventInfo);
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
		if (EventType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventType);
		}
		if (EventInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EventInfo);
		}
		if (ChooseEventInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChooseEventInfo);
		}
		if (ShopEventInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ShopEventInfo);
		}
		if (RewardEventInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RewardEventInfo);
		}
		if (BattleEventInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleEventInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouCommonEventInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.EventType != 0)
		{
			EventType = p1.EventType;
		}
		if (p1.EventInfo_ != null)
		{
			if (EventInfo_ == null)
			{
				EventInfo_ = new ProXiyouEventInfo();
			}
			EventInfo.MergeFrom(p1.EventInfo);
		}
		if (p1.ChooseEventInfo_ != null)
		{
			if (ChooseEventInfo_ == null)
			{
				ChooseEventInfo_ = new ProXiyouChooseEventInfo();
			}
			ChooseEventInfo.MergeFrom(p1.ChooseEventInfo);
		}
		if (p1.ShopEventInfo_ != null)
		{
			if (ShopEventInfo_ == null)
			{
				ShopEventInfo_ = new ProXiyouShopEventInfo();
			}
			ShopEventInfo.MergeFrom(p1.ShopEventInfo);
		}
		if (p1.RewardEventInfo_ != null)
		{
			if (RewardEventInfo_ == null)
			{
				RewardEventInfo_ = new ProXiyouRewardEventInfo();
			}
			RewardEventInfo.MergeFrom(p1.RewardEventInfo);
		}
		if (p1.BattleEventInfo_ != null)
		{
			if (BattleEventInfo_ == null)
			{
				BattleEventInfo_ = new ProXiyouBattleEventInfo();
			}
			BattleEventInfo.MergeFrom(p1.BattleEventInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				EventType = p1.ReadInt32();
				break;
			case 82u:
				if (EventInfo_ == null)
				{
					EventInfo_ = new ProXiyouEventInfo();
				}
				p1.ReadMessage(EventInfo_);
				break;
			case 90u:
				if (ChooseEventInfo_ == null)
				{
					ChooseEventInfo_ = new ProXiyouChooseEventInfo();
				}
				p1.ReadMessage(ChooseEventInfo_);
				break;
			case 98u:
				if (ShopEventInfo_ == null)
				{
					ShopEventInfo_ = new ProXiyouShopEventInfo();
				}
				p1.ReadMessage(ShopEventInfo_);
				break;
			case 106u:
				if (RewardEventInfo_ == null)
				{
					RewardEventInfo_ = new ProXiyouRewardEventInfo();
				}
				p1.ReadMessage(RewardEventInfo_);
				break;
			case 114u:
				if (BattleEventInfo_ == null)
				{
					BattleEventInfo_ = new ProXiyouBattleEventInfo();
				}
				p1.ReadMessage(BattleEventInfo_);
				break;
			}
		}
	}
}
