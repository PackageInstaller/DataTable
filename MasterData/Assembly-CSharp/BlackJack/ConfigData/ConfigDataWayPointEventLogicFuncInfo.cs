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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataWayPointEventLogicFuncInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointEventLogicFuncInfo(ConfigDataWayPointEventLogicFuncInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NeedItems_ = _1.NeedItems_.Clone();
		TimesLimit_ = _1.TimesLimit_;
		RefreshType_ = _1.RefreshType_;
		RefreshParam1_ = _1.RefreshParam1_;
		IsSuperpositionReward_ = _1.IsSuperpositionReward_;
		UnLockHide_ = _1.UnLockHide_;
		CompleteShow_ = _1.CompleteShow_;
		Option_ = _1.Option_.Clone();
		IsCompleteOnceOptionDisappear_ = _1.IsCompleteOnceOptionDisappear_;
		OptionConsumeNeedItem_ = _1.OptionConsumeNeedItem_.Clone();
		DependEvent_ = _1.DependEvent_;
		ForborneEvent_ = _1.ForborneEvent_;
		IsSweep_ = _1.IsSweep_;
		ItemId_ = _1.ItemId_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointEventLogicFuncInfo Clone()
	{
		return new ConfigDataWayPointEventLogicFuncInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataWayPointEventLogicFuncInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWayPointEventLogicFuncInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (!NeedItems_.Equals(_1.NeedItems_))
		{
			return false;
		}
		if (TimesLimit != _1.TimesLimit)
		{
			return false;
		}
		if (RefreshType != _1.RefreshType)
		{
			return false;
		}
		if (RefreshParam1 != _1.RefreshParam1)
		{
			return false;
		}
		if (IsSuperpositionReward != _1.IsSuperpositionReward)
		{
			return false;
		}
		if (UnLockHide != _1.UnLockHide)
		{
			return false;
		}
		if (CompleteShow != _1.CompleteShow)
		{
			return false;
		}
		if (!Option_.Equals(_1.Option_))
		{
			return false;
		}
		if (IsCompleteOnceOptionDisappear != _1.IsCompleteOnceOptionDisappear)
		{
			return false;
		}
		if (!OptionConsumeNeedItem_.Equals(_1.OptionConsumeNeedItem_))
		{
			return false;
		}
		if (DependEvent != _1.DependEvent)
		{
			return false;
		}
		if (ForborneEvent != _1.ForborneEvent)
		{
			return false;
		}
		if (IsSweep != _1.IsSweep)
		{
			return false;
		}
		if (ItemId != _1.ItemId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		NeedItems_.WriteTo(_1, _repeated_NeedItems_codec);
		if (TimesLimit != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TimesLimit);
		}
		if (RefreshType != WayPointEventRefreshType.WayPointEventRefreshType_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)RefreshType);
		}
		if (RefreshParam1 != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(RefreshParam1);
		}
		if (IsSuperpositionReward)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(IsSuperpositionReward);
		}
		if (UnLockHide)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(UnLockHide);
		}
		if (CompleteShow)
		{
			_1.WriteRawTag(72);
			_1.WriteBool(CompleteShow);
		}
		Option_.WriteTo(_1, _repeated_Option_codec);
		if (IsCompleteOnceOptionDisappear)
		{
			_1.WriteRawTag(88);
			_1.WriteBool(IsCompleteOnceOptionDisappear);
		}
		OptionConsumeNeedItem_.WriteTo(_1, _repeated_OptionConsumeNeedItem_codec);
		if (DependEvent != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(DependEvent);
		}
		if (ForborneEvent != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(ForborneEvent);
		}
		if (IsSweep)
		{
			_1.WriteRawTag(120);
			_1.WriteBool(IsSweep);
		}
		if (ItemId != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(ItemId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataWayPointEventLogicFuncInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (NeedItems_ == CommonFields.DefaultItemInfos)
		{
			NeedItems_ = CommonFields.TempItemInfos;
			NeedItems_.Add(_1.NeedItems_);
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
			NeedItems_.Add(_1.NeedItems_);
		}
		if (_1.TimesLimit != 0)
		{
			TimesLimit = _1.TimesLimit;
		}
		if (_1.RefreshType != WayPointEventRefreshType.WayPointEventRefreshType_None)
		{
			RefreshType = _1.RefreshType;
		}
		if (_1.RefreshParam1 != 0)
		{
			RefreshParam1 = _1.RefreshParam1;
		}
		if (_1.IsSuperpositionReward)
		{
			IsSuperpositionReward = _1.IsSuperpositionReward;
		}
		if (_1.UnLockHide)
		{
			UnLockHide = _1.UnLockHide;
		}
		if (_1.CompleteShow)
		{
			CompleteShow = _1.CompleteShow;
		}
		if (Option_ == CommonFields.DefaultInts)
		{
			Option_ = CommonFields.TempInts;
			Option_.Add(_1.Option_);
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
			Option_.Add(_1.Option_);
		}
		if (_1.IsCompleteOnceOptionDisappear)
		{
			IsCompleteOnceOptionDisappear = _1.IsCompleteOnceOptionDisappear;
		}
		if (OptionConsumeNeedItem_ == CommonFields.DefaultInts)
		{
			OptionConsumeNeedItem_ = CommonFields.TempInts;
			OptionConsumeNeedItem_.Add(_1.OptionConsumeNeedItem_);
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
			OptionConsumeNeedItem_.Add(_1.OptionConsumeNeedItem_);
		}
		if (_1.DependEvent != 0)
		{
			DependEvent = _1.DependEvent;
		}
		if (_1.ForborneEvent != 0)
		{
			ForborneEvent = _1.ForborneEvent;
		}
		if (_1.IsSweep)
		{
			IsSweep = _1.IsSweep;
		}
		if (_1.ItemId != 0)
		{
			ItemId = _1.ItemId;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 26u:
				if (NeedItems_ == CommonFields.DefaultItemInfos)
				{
					NeedItems_ = CommonFields.TempItemInfos;
					NeedItems_.AddEntriesFrom(_1, _repeated_NeedItems_codec);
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
					NeedItems_.AddEntriesFrom(_1, _repeated_NeedItems_codec);
				}
				break;
			case 32u:
				TimesLimit = _1.ReadInt32();
				break;
			case 40u:
				RefreshType_ = (WayPointEventRefreshType)_1.ReadEnum();
				break;
			case 48u:
				RefreshParam1 = _1.ReadInt32();
				break;
			case 56u:
				IsSuperpositionReward = _1.ReadBool();
				break;
			case 64u:
				UnLockHide = _1.ReadBool();
				break;
			case 72u:
				CompleteShow = _1.ReadBool();
				break;
			case 80u:
			case 82u:
				if (Option_ == CommonFields.DefaultInts)
				{
					Option_ = CommonFields.TempInts;
					Option_.AddEntriesFrom(_1, _repeated_Option_codec);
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
					Option_.AddEntriesFrom(_1, _repeated_Option_codec);
				}
				break;
			case 88u:
				IsCompleteOnceOptionDisappear = _1.ReadBool();
				break;
			case 96u:
			case 98u:
				if (OptionConsumeNeedItem_ == CommonFields.DefaultInts)
				{
					OptionConsumeNeedItem_ = CommonFields.TempInts;
					OptionConsumeNeedItem_.AddEntriesFrom(_1, _repeated_OptionConsumeNeedItem_codec);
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
					OptionConsumeNeedItem_.AddEntriesFrom(_1, _repeated_OptionConsumeNeedItem_codec);
				}
				break;
			case 104u:
				DependEvent = _1.ReadInt32();
				break;
			case 112u:
				ForborneEvent = _1.ReadInt32();
				break;
			case 120u:
				IsSweep = _1.ReadBool();
				break;
			case 128u:
				ItemId = _1.ReadInt32();
				break;
			case 138u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
