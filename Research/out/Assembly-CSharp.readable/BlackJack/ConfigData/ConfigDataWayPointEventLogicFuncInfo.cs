using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWayPointEventLogicFuncInfo : IMessage<ConfigDataWayPointEventLogicFuncInfo>, IMessage, IEquatable<ConfigDataWayPointEventLogicFuncInfo>, IDeepCloneable<ConfigDataWayPointEventLogicFuncInfo>
{
	private static readonly MessageParser<ConfigDataWayPointEventLogicFuncInfo> _parser = new MessageParser<ConfigDataWayPointEventLogicFuncInfo>(() => new ConfigDataWayPointEventLogicFuncInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NeedItemsFieldNumber = 3;

	private static readonly FieldCodec<ItemInfo> _repeated_NeedItems_codec = FieldCodec.ForMessage(26u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> NeedItems_ = CommonFields.DefaultItemInfos;

	public const int TimesLimitFieldNumber = 4;

	private int TimesLimit_;

	public const int RefreshTypeFieldNumber = 5;

	private WayPointEventRefreshType RefreshType_;

	public const int RefreshParam1FieldNumber = 6;

	private int RefreshParam1_;

	public const int IsSuperpositionRewardFieldNumber = 7;

	private bool IsSuperpositionReward_;

	public const int UnLockHideFieldNumber = 8;

	private bool UnLockHide_;

	public const int CompleteShowFieldNumber = 9;

	private bool CompleteShow_;

	public const int OptionFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_Option_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> Option_ = CommonFields.DefaultInts;

	public const int IsCompleteOnceOptionDisappearFieldNumber = 11;

	private bool IsCompleteOnceOptionDisappear_;

	public const int OptionConsumeNeedItemFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_OptionConsumeNeedItem_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> OptionConsumeNeedItem_ = CommonFields.DefaultInts;

	public const int DependEventFieldNumber = 13;

	private int DependEvent_;

	public const int ForborneEventFieldNumber = 14;

	private int ForborneEvent_;

	public const int IsSweepFieldNumber = 15;

	private bool IsSweep_;

	public const int ItemIdFieldNumber = 16;

	private int ItemId_;

	public const int NameStrKeyFieldNumber = 17;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWayPointEventLogicFuncInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWayPointEventLogicFuncInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> NeedItems => NeedItems_;

	[DebuggerNonUserCode]
	public int TimesLimit
	{
		get
		{
			return TimesLimit_;
		}
		set
		{
			TimesLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public WayPointEventRefreshType RefreshType
	{
		get
		{
			return RefreshType_;
		}
		set
		{
			RefreshType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RefreshParam1
	{
		get
		{
			return RefreshParam1_;
		}
		set
		{
			RefreshParam1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsSuperpositionReward
	{
		get
		{
			return IsSuperpositionReward_;
		}
		set
		{
			IsSuperpositionReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool UnLockHide
	{
		get
		{
			return UnLockHide_;
		}
		set
		{
			UnLockHide_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CompleteShow
	{
		get
		{
			return CompleteShow_;
		}
		set
		{
			CompleteShow_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Option => Option_;

	[DebuggerNonUserCode]
	public bool IsCompleteOnceOptionDisappear
	{
		get
		{
			return IsCompleteOnceOptionDisappear_;
		}
		set
		{
			IsCompleteOnceOptionDisappear_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OptionConsumeNeedItem => OptionConsumeNeedItem_;

	[DebuggerNonUserCode]
	public int DependEvent
	{
		get
		{
			return DependEvent_;
		}
		set
		{
			DependEvent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ForborneEvent
	{
		get
		{
			return ForborneEvent_;
		}
		set
		{
			ForborneEvent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsSweep
	{
		get
		{
			return IsSweep_;
		}
		set
		{
			IsSweep_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataWayPointEventLogicFuncInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointEventLogicFuncInfo(ConfigDataWayPointEventLogicFuncInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NeedItems_ = p1.NeedItems_.Clone();
		TimesLimit_ = p1.TimesLimit_;
		RefreshType_ = p1.RefreshType_;
		RefreshParam1_ = p1.RefreshParam1_;
		IsSuperpositionReward_ = p1.IsSuperpositionReward_;
		UnLockHide_ = p1.UnLockHide_;
		CompleteShow_ = p1.CompleteShow_;
		Option_ = p1.Option_.Clone();
		IsCompleteOnceOptionDisappear_ = p1.IsCompleteOnceOptionDisappear_;
		OptionConsumeNeedItem_ = p1.OptionConsumeNeedItem_.Clone();
		DependEvent_ = p1.DependEvent_;
		ForborneEvent_ = p1.ForborneEvent_;
		IsSweep_ = p1.IsSweep_;
		ItemId_ = p1.ItemId_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointEventLogicFuncInfo Clone()
	{
		return new ConfigDataWayPointEventLogicFuncInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataWayPointEventLogicFuncInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWayPointEventLogicFuncInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (!NeedItems_.Equals(p1.NeedItems_))
		{
			return false;
		}
		if (TimesLimit != p1.TimesLimit)
		{
			return false;
		}
		if (RefreshType != p1.RefreshType)
		{
			return false;
		}
		if (RefreshParam1 != p1.RefreshParam1)
		{
			return false;
		}
		if (IsSuperpositionReward != p1.IsSuperpositionReward)
		{
			return false;
		}
		if (UnLockHide != p1.UnLockHide)
		{
			return false;
		}
		if (CompleteShow != p1.CompleteShow)
		{
			return false;
		}
		if (!Option_.Equals(p1.Option_))
		{
			return false;
		}
		if (IsCompleteOnceOptionDisappear != p1.IsCompleteOnceOptionDisappear)
		{
			return false;
		}
		if (!OptionConsumeNeedItem_.Equals(p1.OptionConsumeNeedItem_))
		{
			return false;
		}
		if (DependEvent != p1.DependEvent)
		{
			return false;
		}
		if (ForborneEvent != p1.ForborneEvent)
		{
			return false;
		}
		if (IsSweep != p1.IsSweep)
		{
			return false;
		}
		if (ItemId != p1.ItemId)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		num ^= NeedItems_.GetHashCode();
		if (TimesLimit != 0)
		{
			num ^= TimesLimit.GetHashCode();
		}
		if (RefreshType != WayPointEventRefreshType.WayPointEventRefreshType_None)
		{
			num ^= RefreshType.GetHashCode();
		}
		if (RefreshParam1 != 0)
		{
			num ^= RefreshParam1.GetHashCode();
		}
		if (IsSuperpositionReward)
		{
			num ^= IsSuperpositionReward.GetHashCode();
		}
		if (UnLockHide)
		{
			num ^= UnLockHide.GetHashCode();
		}
		if (CompleteShow)
		{
			num ^= CompleteShow.GetHashCode();
		}
		num ^= Option_.GetHashCode();
		if (IsCompleteOnceOptionDisappear)
		{
			num ^= IsCompleteOnceOptionDisappear.GetHashCode();
		}
		num ^= OptionConsumeNeedItem_.GetHashCode();
		if (DependEvent != 0)
		{
			num ^= DependEvent.GetHashCode();
		}
		if (ForborneEvent != 0)
		{
			num ^= ForborneEvent.GetHashCode();
		}
		if (IsSweep)
		{
			num ^= IsSweep.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		NeedItems_.WriteTo(p1, _repeated_NeedItems_codec);
		if (TimesLimit != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TimesLimit);
		}
		if (RefreshType != WayPointEventRefreshType.WayPointEventRefreshType_None)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)RefreshType);
		}
		if (RefreshParam1 != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(RefreshParam1);
		}
		if (IsSuperpositionReward)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(IsSuperpositionReward);
		}
		if (UnLockHide)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(UnLockHide);
		}
		if (CompleteShow)
		{
			p1.WriteRawTag(72);
			p1.WriteBool(CompleteShow);
		}
		Option_.WriteTo(p1, _repeated_Option_codec);
		if (IsCompleteOnceOptionDisappear)
		{
			p1.WriteRawTag(88);
			p1.WriteBool(IsCompleteOnceOptionDisappear);
		}
		OptionConsumeNeedItem_.WriteTo(p1, _repeated_OptionConsumeNeedItem_codec);
		if (DependEvent != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(DependEvent);
		}
		if (ForborneEvent != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(ForborneEvent);
		}
		if (IsSweep)
		{
			p1.WriteRawTag(120);
			p1.WriteBool(IsSweep);
		}
		if (ItemId != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(ItemId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(NameStrKey);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		num += NeedItems_.CalculateSize(_repeated_NeedItems_codec);
		if (TimesLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimesLimit);
		}
		if (RefreshType != WayPointEventRefreshType.WayPointEventRefreshType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RefreshType);
		}
		if (RefreshParam1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefreshParam1);
		}
		if (IsSuperpositionReward)
		{
			num += 2;
		}
		if (UnLockHide)
		{
			num += 2;
		}
		if (CompleteShow)
		{
			num += 2;
		}
		num += Option_.CalculateSize(_repeated_Option_codec);
		if (IsCompleteOnceOptionDisappear)
		{
			num += 2;
		}
		num += OptionConsumeNeedItem_.CalculateSize(_repeated_OptionConsumeNeedItem_codec);
		if (DependEvent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DependEvent);
		}
		if (ForborneEvent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ForborneEvent);
		}
		if (IsSweep)
		{
			num += 2;
		}
		if (ItemId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWayPointEventLogicFuncInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (NeedItems_ == CommonFields.DefaultItemInfos)
		{
			NeedItems_ = CommonFields.TempItemInfos;
			NeedItems_.Add(p1.NeedItems_);
			if (NeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				NeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			NeedItems_.Add(p1.NeedItems_);
		}
		if (p1.TimesLimit != 0)
		{
			TimesLimit = p1.TimesLimit;
		}
		if (p1.RefreshType != WayPointEventRefreshType.WayPointEventRefreshType_None)
		{
			RefreshType = p1.RefreshType;
		}
		if (p1.RefreshParam1 != 0)
		{
			RefreshParam1 = p1.RefreshParam1;
		}
		if (p1.IsSuperpositionReward)
		{
			IsSuperpositionReward = p1.IsSuperpositionReward;
		}
		if (p1.UnLockHide)
		{
			UnLockHide = p1.UnLockHide;
		}
		if (p1.CompleteShow)
		{
			CompleteShow = p1.CompleteShow;
		}
		if (Option_ == CommonFields.DefaultInts)
		{
			Option_ = CommonFields.TempInts;
			Option_.Add(p1.Option_);
			if (Option_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Option_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Option_.Add(p1.Option_);
		}
		if (p1.IsCompleteOnceOptionDisappear)
		{
			IsCompleteOnceOptionDisappear = p1.IsCompleteOnceOptionDisappear;
		}
		if (OptionConsumeNeedItem_ == CommonFields.DefaultInts)
		{
			OptionConsumeNeedItem_ = CommonFields.TempInts;
			OptionConsumeNeedItem_.Add(p1.OptionConsumeNeedItem_);
			if (OptionConsumeNeedItem_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OptionConsumeNeedItem_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OptionConsumeNeedItem_.Add(p1.OptionConsumeNeedItem_);
		}
		if (p1.DependEvent != 0)
		{
			DependEvent = p1.DependEvent;
		}
		if (p1.ForborneEvent != 0)
		{
			ForborneEvent = p1.ForborneEvent;
		}
		if (p1.IsSweep)
		{
			IsSweep = p1.IsSweep;
		}
		if (p1.ItemId != 0)
		{
			ItemId = p1.ItemId;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 26u:
				if (NeedItems_ == CommonFields.DefaultItemInfos)
				{
					NeedItems_ = CommonFields.TempItemInfos;
					NeedItems_.AddEntriesFrom(p1, _repeated_NeedItems_codec);
					if (NeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						NeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					NeedItems_.AddEntriesFrom(p1, _repeated_NeedItems_codec);
				}
				break;
			case 32u:
				TimesLimit = p1.ReadInt32();
				break;
			case 40u:
				RefreshType_ = (WayPointEventRefreshType)p1.ReadEnum();
				break;
			case 48u:
				RefreshParam1 = p1.ReadInt32();
				break;
			case 56u:
				IsSuperpositionReward = p1.ReadBool();
				break;
			case 64u:
				UnLockHide = p1.ReadBool();
				break;
			case 72u:
				CompleteShow = p1.ReadBool();
				break;
			case 80u:
			case 82u:
				if (Option_ == CommonFields.DefaultInts)
				{
					Option_ = CommonFields.TempInts;
					Option_.AddEntriesFrom(p1, _repeated_Option_codec);
					if (Option_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Option_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Option_.AddEntriesFrom(p1, _repeated_Option_codec);
				}
				break;
			case 88u:
				IsCompleteOnceOptionDisappear = p1.ReadBool();
				break;
			case 96u:
			case 98u:
				if (OptionConsumeNeedItem_ == CommonFields.DefaultInts)
				{
					OptionConsumeNeedItem_ = CommonFields.TempInts;
					OptionConsumeNeedItem_.AddEntriesFrom(p1, _repeated_OptionConsumeNeedItem_codec);
					if (OptionConsumeNeedItem_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OptionConsumeNeedItem_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OptionConsumeNeedItem_.AddEntriesFrom(p1, _repeated_OptionConsumeNeedItem_codec);
				}
				break;
			case 104u:
				DependEvent = p1.ReadInt32();
				break;
			case 112u:
				ForborneEvent = p1.ReadInt32();
				break;
			case 120u:
				IsSweep = p1.ReadBool();
				break;
			case 128u:
				ItemId = p1.ReadInt32();
				break;
			case 138u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
