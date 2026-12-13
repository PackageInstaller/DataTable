using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBadgeTypeInfo : IMessage<ConfigDataBadgeTypeInfo>, IMessage, IEquatable<ConfigDataBadgeTypeInfo>, IDeepCloneable<ConfigDataBadgeTypeInfo>
{
	private static readonly MessageParser<ConfigDataBadgeTypeInfo> _parser = new MessageParser<ConfigDataBadgeTypeInfo>(() => new ConfigDataBadgeTypeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MissionSetsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_MissionSets_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> MissionSets_ = CommonFields.DefaultInts;

	public const int SubTypesFieldNumber = 4;

	private static readonly FieldCodec<BadgeType> _repeated_SubTypes_codec = FieldCodec.ForEnum(34u, (BadgeType result) => (int)result, (int result) => (BadgeType)result);

	private RepeatedField<BadgeType> SubTypes_ = CommonFields.DefaultBadgeTypes;

	public const int BadgeListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_BadgeList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> BadgeList_ = CommonFields.DefaultInts;

	public const int TotalBadgeFieldNumber = 6;

	private int TotalBadge_;

	public const int TotalPrizeSSRFieldNumber = 7;

	private int TotalPrizeSSR_;

	public const int TotalPrizeSRFieldNumber = 8;

	private int TotalPrizeSR_;

	public const int TotalPrizeRFieldNumber = 9;

	private int TotalPrizeR_;

	public const int TotalPrizeNFieldNumber = 10;

	private int TotalPrizeN_;

	public const int MonthGapFieldNumber = 11;

	private int MonthGap_;

	public const int GrowNameStrKeyFieldNumber = 12;

	private string GrowNameStrKey_ = "";

	public const int CampaignNameStrKeyFieldNumber = 13;

	private string CampaignNameStrKey_ = "";

	public const int ArenaNameStrKeyFieldNumber = 14;

	private string ArenaNameStrKey_ = "";

	public const int CollectionNameStrKeyFieldNumber = 15;

	private string CollectionNameStrKey_ = "";

	public const int ActivityNameStrKeyFieldNumber = 16;

	private string ActivityNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBadgeTypeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBadgeTypeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> MissionSets => MissionSets_;

	[DebuggerNonUserCode]
	public RepeatedField<BadgeType> SubTypes => SubTypes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BadgeList => BadgeList_;

	[DebuggerNonUserCode]
	public int TotalBadge
	{
		get
		{
			return TotalBadge_;
		}
		set
		{
			TotalBadge_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalPrizeSSR
	{
		get
		{
			return TotalPrizeSSR_;
		}
		set
		{
			TotalPrizeSSR_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalPrizeSR
	{
		get
		{
			return TotalPrizeSR_;
		}
		set
		{
			TotalPrizeSR_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalPrizeR
	{
		get
		{
			return TotalPrizeR_;
		}
		set
		{
			TotalPrizeR_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalPrizeN
	{
		get
		{
			return TotalPrizeN_;
		}
		set
		{
			TotalPrizeN_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MonthGap
	{
		get
		{
			return MonthGap_;
		}
		set
		{
			MonthGap_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string GrowNameStrKey
	{
		get
		{
			return GrowNameStrKey_;
		}
		set
		{
			GrowNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string GrowName => ConfigDataUtils._0024MGb(GrowNameStrKey);

	[DebuggerNonUserCode]
	public string CampaignNameStrKey
	{
		get
		{
			return CampaignNameStrKey_;
		}
		set
		{
			CampaignNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CampaignName => ConfigDataUtils._0024MGb(CampaignNameStrKey);

	[DebuggerNonUserCode]
	public string ArenaNameStrKey
	{
		get
		{
			return ArenaNameStrKey_;
		}
		set
		{
			ArenaNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ArenaName => ConfigDataUtils._0024MGb(ArenaNameStrKey);

	[DebuggerNonUserCode]
	public string CollectionNameStrKey
	{
		get
		{
			return CollectionNameStrKey_;
		}
		set
		{
			CollectionNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CollectionName => ConfigDataUtils._0024MGb(CollectionNameStrKey);

	[DebuggerNonUserCode]
	public string ActivityNameStrKey
	{
		get
		{
			return ActivityNameStrKey_;
		}
		set
		{
			ActivityNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ActivityName => ConfigDataUtils._0024MGb(ActivityNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBadgeTypeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBadgeTypeInfo(ConfigDataBadgeTypeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MissionSets_ = _1.MissionSets_.Clone();
		SubTypes_ = _1.SubTypes_.Clone();
		BadgeList_ = _1.BadgeList_.Clone();
		TotalBadge_ = _1.TotalBadge_;
		TotalPrizeSSR_ = _1.TotalPrizeSSR_;
		TotalPrizeSR_ = _1.TotalPrizeSR_;
		TotalPrizeR_ = _1.TotalPrizeR_;
		TotalPrizeN_ = _1.TotalPrizeN_;
		MonthGap_ = _1.MonthGap_;
		GrowNameStrKey_ = _1.GrowNameStrKey_;
		CampaignNameStrKey_ = _1.CampaignNameStrKey_;
		ArenaNameStrKey_ = _1.ArenaNameStrKey_;
		CollectionNameStrKey_ = _1.CollectionNameStrKey_;
		ActivityNameStrKey_ = _1.ActivityNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBadgeTypeInfo Clone()
	{
		return new ConfigDataBadgeTypeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBadgeTypeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBadgeTypeInfo _1)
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
		if (!MissionSets_.Equals(_1.MissionSets_))
		{
			return false;
		}
		if (!SubTypes_.Equals(_1.SubTypes_))
		{
			return false;
		}
		if (!BadgeList_.Equals(_1.BadgeList_))
		{
			return false;
		}
		if (TotalBadge != _1.TotalBadge)
		{
			return false;
		}
		if (TotalPrizeSSR != _1.TotalPrizeSSR)
		{
			return false;
		}
		if (TotalPrizeSR != _1.TotalPrizeSR)
		{
			return false;
		}
		if (TotalPrizeR != _1.TotalPrizeR)
		{
			return false;
		}
		if (TotalPrizeN != _1.TotalPrizeN)
		{
			return false;
		}
		if (MonthGap != _1.MonthGap)
		{
			return false;
		}
		if (GrowNameStrKey != _1.GrowNameStrKey)
		{
			return false;
		}
		if (CampaignNameStrKey != _1.CampaignNameStrKey)
		{
			return false;
		}
		if (ArenaNameStrKey != _1.ArenaNameStrKey)
		{
			return false;
		}
		if (CollectionNameStrKey != _1.CollectionNameStrKey)
		{
			return false;
		}
		if (ActivityNameStrKey != _1.ActivityNameStrKey)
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
		num ^= MissionSets_.GetHashCode();
		num ^= SubTypes_.GetHashCode();
		num ^= BadgeList_.GetHashCode();
		if (TotalBadge != 0)
		{
			num ^= TotalBadge.GetHashCode();
		}
		if (TotalPrizeSSR != 0)
		{
			num ^= TotalPrizeSSR.GetHashCode();
		}
		if (TotalPrizeSR != 0)
		{
			num ^= TotalPrizeSR.GetHashCode();
		}
		if (TotalPrizeR != 0)
		{
			num ^= TotalPrizeR.GetHashCode();
		}
		if (TotalPrizeN != 0)
		{
			num ^= TotalPrizeN.GetHashCode();
		}
		if (MonthGap != 0)
		{
			num ^= MonthGap.GetHashCode();
		}
		if (GrowNameStrKey.Length != 0)
		{
			num ^= GrowNameStrKey.GetHashCode();
		}
		if (CampaignNameStrKey.Length != 0)
		{
			num ^= CampaignNameStrKey.GetHashCode();
		}
		if (ArenaNameStrKey.Length != 0)
		{
			num ^= ArenaNameStrKey.GetHashCode();
		}
		if (CollectionNameStrKey.Length != 0)
		{
			num ^= CollectionNameStrKey.GetHashCode();
		}
		if (ActivityNameStrKey.Length != 0)
		{
			num ^= ActivityNameStrKey.GetHashCode();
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
		MissionSets_.WriteTo(_1, _repeated_MissionSets_codec);
		SubTypes_.WriteTo(_1, _repeated_SubTypes_codec);
		BadgeList_.WriteTo(_1, _repeated_BadgeList_codec);
		if (TotalBadge != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(TotalBadge);
		}
		if (TotalPrizeSSR != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(TotalPrizeSSR);
		}
		if (TotalPrizeSR != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(TotalPrizeSR);
		}
		if (TotalPrizeR != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(TotalPrizeR);
		}
		if (TotalPrizeN != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(TotalPrizeN);
		}
		if (MonthGap != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(MonthGap);
		}
		if (GrowNameStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(GrowNameStrKey);
		}
		if (CampaignNameStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(CampaignNameStrKey);
		}
		if (ArenaNameStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(ArenaNameStrKey);
		}
		if (CollectionNameStrKey.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(CollectionNameStrKey);
		}
		if (ActivityNameStrKey.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(ActivityNameStrKey);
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
		num += MissionSets_.CalculateSize(_repeated_MissionSets_codec);
		num += SubTypes_.CalculateSize(_repeated_SubTypes_codec);
		num += BadgeList_.CalculateSize(_repeated_BadgeList_codec);
		if (TotalBadge != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalBadge);
		}
		if (TotalPrizeSSR != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalPrizeSSR);
		}
		if (TotalPrizeSR != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalPrizeSR);
		}
		if (TotalPrizeR != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalPrizeR);
		}
		if (TotalPrizeN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalPrizeN);
		}
		if (MonthGap != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonthGap);
		}
		if (GrowNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GrowNameStrKey);
		}
		if (CampaignNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CampaignNameStrKey);
		}
		if (ArenaNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ArenaNameStrKey);
		}
		if (CollectionNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CollectionNameStrKey);
		}
		if (ActivityNameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ActivityNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBadgeTypeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (MissionSets_ == CommonFields.DefaultInts)
		{
			MissionSets_ = CommonFields.TempInts;
			MissionSets_.Add(_1.MissionSets_);
			if (MissionSets_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MissionSets_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MissionSets_.Add(_1.MissionSets_);
		}
		if (SubTypes_ == CommonFields.DefaultBadgeTypes)
		{
			SubTypes_ = CommonFields.TempBadgeTypes;
			SubTypes_.Add(_1.SubTypes_);
			if (SubTypes_.Count != 0)
			{
				CommonFields.TempBadgeTypes = new RepeatedField<BadgeType>();
			}
			else
			{
				SubTypes_ = CommonFields.DefaultBadgeTypes;
			}
		}
		else
		{
			SubTypes_.Add(_1.SubTypes_);
		}
		if (BadgeList_ == CommonFields.DefaultInts)
		{
			BadgeList_ = CommonFields.TempInts;
			BadgeList_.Add(_1.BadgeList_);
			if (BadgeList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BadgeList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BadgeList_.Add(_1.BadgeList_);
		}
		if (_1.TotalBadge != 0)
		{
			TotalBadge = _1.TotalBadge;
		}
		if (_1.TotalPrizeSSR != 0)
		{
			TotalPrizeSSR = _1.TotalPrizeSSR;
		}
		if (_1.TotalPrizeSR != 0)
		{
			TotalPrizeSR = _1.TotalPrizeSR;
		}
		if (_1.TotalPrizeR != 0)
		{
			TotalPrizeR = _1.TotalPrizeR;
		}
		if (_1.TotalPrizeN != 0)
		{
			TotalPrizeN = _1.TotalPrizeN;
		}
		if (_1.MonthGap != 0)
		{
			MonthGap = _1.MonthGap;
		}
		if (_1.GrowNameStrKey.Length != 0)
		{
			GrowNameStrKey = _1.GrowNameStrKey;
		}
		if (_1.CampaignNameStrKey.Length != 0)
		{
			CampaignNameStrKey = _1.CampaignNameStrKey;
		}
		if (_1.ArenaNameStrKey.Length != 0)
		{
			ArenaNameStrKey = _1.ArenaNameStrKey;
		}
		if (_1.CollectionNameStrKey.Length != 0)
		{
			CollectionNameStrKey = _1.CollectionNameStrKey;
		}
		if (_1.ActivityNameStrKey.Length != 0)
		{
			ActivityNameStrKey = _1.ActivityNameStrKey;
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
			case 24u:
			case 26u:
				if (MissionSets_ == CommonFields.DefaultInts)
				{
					MissionSets_ = CommonFields.TempInts;
					MissionSets_.AddEntriesFrom(_1, _repeated_MissionSets_codec);
					if (MissionSets_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MissionSets_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MissionSets_.AddEntriesFrom(_1, _repeated_MissionSets_codec);
				}
				break;
			case 32u:
			case 34u:
				if (SubTypes_ == CommonFields.DefaultBadgeTypes)
				{
					SubTypes_ = CommonFields.TempBadgeTypes;
					SubTypes_.AddEntriesFrom(_1, _repeated_SubTypes_codec);
					if (SubTypes_.Count != 0)
					{
						CommonFields.TempBadgeTypes = new RepeatedField<BadgeType>();
					}
					else
					{
						SubTypes_ = CommonFields.DefaultBadgeTypes;
					}
				}
				else
				{
					SubTypes_.AddEntriesFrom(_1, _repeated_SubTypes_codec);
				}
				break;
			case 40u:
			case 42u:
				if (BadgeList_ == CommonFields.DefaultInts)
				{
					BadgeList_ = CommonFields.TempInts;
					BadgeList_.AddEntriesFrom(_1, _repeated_BadgeList_codec);
					if (BadgeList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BadgeList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BadgeList_.AddEntriesFrom(_1, _repeated_BadgeList_codec);
				}
				break;
			case 48u:
				TotalBadge = _1.ReadInt32();
				break;
			case 56u:
				TotalPrizeSSR = _1.ReadInt32();
				break;
			case 64u:
				TotalPrizeSR = _1.ReadInt32();
				break;
			case 72u:
				TotalPrizeR = _1.ReadInt32();
				break;
			case 80u:
				TotalPrizeN = _1.ReadInt32();
				break;
			case 88u:
				MonthGap = _1.ReadInt32();
				break;
			case 98u:
				GrowNameStrKey = string.Intern(_1.ReadString());
				break;
			case 106u:
				CampaignNameStrKey = string.Intern(_1.ReadString());
				break;
			case 114u:
				ArenaNameStrKey = string.Intern(_1.ReadString());
				break;
			case 122u:
				CollectionNameStrKey = string.Intern(_1.ReadString());
				break;
			case 130u:
				ActivityNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
