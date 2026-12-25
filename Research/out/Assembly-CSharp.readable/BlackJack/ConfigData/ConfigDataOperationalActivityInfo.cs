using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataOperationalActivityInfo : IMessage<ConfigDataOperationalActivityInfo>, IMessage, IEquatable<ConfigDataOperationalActivityInfo>, IDeepCloneable<ConfigDataOperationalActivityInfo>
{
	private static List<ConfigDataOperationalActivityInfo> s_activeForevers = new List<ConfigDataOperationalActivityInfo>();

	private static readonly MessageParser<ConfigDataOperationalActivityInfo> _parser = new MessageParser<ConfigDataOperationalActivityInfo>(() => new ConfigDataOperationalActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityTypeFieldNumber = 3;

	private OperationalActivityType ActivityType_;

	public const int ActivityClientTypeFieldNumber = 4;

	private OperationalActivityType ActivityClientType_;

	public const int ActivityBigTypeFieldNumber = 5;

	private OperationalActivityBigType ActivityBigType_;

	public const int OperationalActivityParmsFieldNumber = 6;

	private static readonly FieldCodec<ActivityParam> _repeated_OperationalActivityParms_codec = FieldCodec.ForMessage(50u, ActivityParam.Parser);

	private RepeatedField<ActivityParam> OperationalActivityParms_ = CommonFields.DefaultActivityParams;

	public const int RewardFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_Reward_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> Reward_ = CommonFields.DefaultInts;

	public const int SortIDFieldNumber = 8;

	private int SortID_;

	public const int ShowPlayerLevelFieldNumber = 9;

	private int ShowPlayerLevel_;

	public const int PanelParamFieldNumber = 10;

	private int PanelParam_;

	public const int ImageFieldNumber = 11;

	private string Image_ = "";

	public const int AdvertisingImageFieldNumber = 12;

	private string AdvertisingImage_ = "";

	public const int JoinPlatformFieldNumber = 13;

	private static readonly FieldCodec<string> _repeated_JoinPlatform_codec = FieldCodec.ForString(106u);

	private RepeatedField<string> JoinPlatform_ = CommonFields.DefaultStrings;

	public const int NotOpenPlatformFieldNumber = 14;

	private static readonly FieldCodec<string> _repeated_NotOpenPlatform_codec = FieldCodec.ForString(114u);

	private RepeatedField<string> NotOpenPlatform_ = CommonFields.DefaultStrings;

	public const int ActivitionTypeFieldNumber = 15;

	private OperationalActivityActivitionType ActivitionType_;

	public const int ActivitionParam1FieldNumber = 16;

	private int ActivitionParam1_;

	public const int ActivitionParam2FieldNumber = 17;

	private int ActivitionParam2_;

	public const int IsResidentFieldNumber = 18;

	private bool IsResident_;

	public const int ResidentUnlockItemFieldNumber = 19;

	private static readonly FieldCodec<ItemInfo> _repeated_ResidentUnlockItem_codec = FieldCodec.ForMessage(154u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> ResidentUnlockItem_ = CommonFields.DefaultItemInfos;

	public const int TitleStrKeyFieldNumber = 20;

	private string TitleStrKey_ = "";

	public const int ContentStrKeyFieldNumber = 21;

	private string ContentStrKey_ = "";

	public const int ResidentRewardStrKeyFieldNumber = 22;

	private string ResidentRewardStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataOperationalActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataOperationalActivityInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public OperationalActivityType ActivityType
	{
		get
		{
			return ActivityType_;
		}
		set
		{
			ActivityType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public OperationalActivityType ActivityClientType
	{
		get
		{
			return ActivityClientType_;
		}
		set
		{
			ActivityClientType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public OperationalActivityBigType ActivityBigType
	{
		get
		{
			return ActivityBigType_;
		}
		set
		{
			ActivityBigType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ActivityParam> OperationalActivityParms => OperationalActivityParms_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Reward => Reward_;

	[DebuggerNonUserCode]
	public int SortID
	{
		get
		{
			return SortID_;
		}
		set
		{
			SortID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ShowPlayerLevel
	{
		get
		{
			return ShowPlayerLevel_;
		}
		set
		{
			ShowPlayerLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PanelParam
	{
		get
		{
			return PanelParam_;
		}
		set
		{
			PanelParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Image
	{
		get
		{
			return Image_;
		}
		set
		{
			Image_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AdvertisingImage
	{
		get
		{
			return AdvertisingImage_;
		}
		set
		{
			AdvertisingImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> JoinPlatform => JoinPlatform_;

	[DebuggerNonUserCode]
	public RepeatedField<string> NotOpenPlatform => NotOpenPlatform_;

	[DebuggerNonUserCode]
	public OperationalActivityActivitionType ActivitionType
	{
		get
		{
			return ActivitionType_;
		}
		set
		{
			ActivitionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivitionParam1
	{
		get
		{
			return ActivitionParam1_;
		}
		set
		{
			ActivitionParam1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivitionParam2
	{
		get
		{
			return ActivitionParam2_;
		}
		set
		{
			ActivitionParam2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsResident
	{
		get
		{
			return IsResident_;
		}
		set
		{
			IsResident_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> ResidentUnlockItem => ResidentUnlockItem_;

	[DebuggerNonUserCode]
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024Shb(TitleStrKey);

	[DebuggerNonUserCode]
	public string ContentStrKey
	{
		get
		{
			return ContentStrKey_;
		}
		set
		{
			ContentStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Content => ConfigDataUtils._0024Shb(ContentStrKey);

	[DebuggerNonUserCode]
	public string ResidentRewardStrKey
	{
		get
		{
			return ResidentRewardStrKey_;
		}
		set
		{
			ResidentRewardStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ResidentReward => ConfigDataUtils._0024Shb(ResidentRewardStrKey);

	public bool IsRechargeRebatesMultiRewardMode(int p1)
	{
		if (ActivityType != OperationalActivityType.OperationalActivityType_RechargeRebates)
		{
			return false;
		}
		if (p1 < 0 || p1 >= OperationalActivityParms.Count)
		{
			return false;
		}
		return OperationalActivityParms.get_Item(p1).P2 == 1;
	}

	public int GetRechargeRebatesMultiRewards(int p1)
	{
		if (!IsRechargeRebatesMultiRewardMode(p1))
		{
			return 0;
		}
		return Reward.get_Item(p1);
	}

	public static IEnumerable<ConfigDataOperationalActivityInfo> GetAllActiveForevers()
	{
		return s_activeForevers;
	}

	public static void RegistActiveForever(ConfigDataOperationalActivityInfo p1)
	{
		s_activeForevers.Add(p1);
	}

	[DebuggerNonUserCode]
	public ConfigDataOperationalActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataOperationalActivityInfo(ConfigDataOperationalActivityInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActivityType_ = p1.ActivityType_;
		ActivityClientType_ = p1.ActivityClientType_;
		ActivityBigType_ = p1.ActivityBigType_;
		OperationalActivityParms_ = p1.OperationalActivityParms_.Clone();
		Reward_ = p1.Reward_.Clone();
		SortID_ = p1.SortID_;
		ShowPlayerLevel_ = p1.ShowPlayerLevel_;
		PanelParam_ = p1.PanelParam_;
		Image_ = p1.Image_;
		AdvertisingImage_ = p1.AdvertisingImage_;
		JoinPlatform_ = p1.JoinPlatform_.Clone();
		NotOpenPlatform_ = p1.NotOpenPlatform_.Clone();
		ActivitionType_ = p1.ActivitionType_;
		ActivitionParam1_ = p1.ActivitionParam1_;
		ActivitionParam2_ = p1.ActivitionParam2_;
		IsResident_ = p1.IsResident_;
		ResidentUnlockItem_ = p1.ResidentUnlockItem_.Clone();
		TitleStrKey_ = p1.TitleStrKey_;
		ContentStrKey_ = p1.ContentStrKey_;
		ResidentRewardStrKey_ = p1.ResidentRewardStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataOperationalActivityInfo Clone()
	{
		return new ConfigDataOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataOperationalActivityInfo p1)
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
		if (ActivityType != p1.ActivityType)
		{
			return false;
		}
		if (ActivityClientType != p1.ActivityClientType)
		{
			return false;
		}
		if (ActivityBigType != p1.ActivityBigType)
		{
			return false;
		}
		if (!OperationalActivityParms_.Equals(p1.OperationalActivityParms_))
		{
			return false;
		}
		if (!Reward_.Equals(p1.Reward_))
		{
			return false;
		}
		if (SortID != p1.SortID)
		{
			return false;
		}
		if (ShowPlayerLevel != p1.ShowPlayerLevel)
		{
			return false;
		}
		if (PanelParam != p1.PanelParam)
		{
			return false;
		}
		if (Image != p1.Image)
		{
			return false;
		}
		if (AdvertisingImage != p1.AdvertisingImage)
		{
			return false;
		}
		if (!JoinPlatform_.Equals(p1.JoinPlatform_))
		{
			return false;
		}
		if (!NotOpenPlatform_.Equals(p1.NotOpenPlatform_))
		{
			return false;
		}
		if (ActivitionType != p1.ActivitionType)
		{
			return false;
		}
		if (ActivitionParam1 != p1.ActivitionParam1)
		{
			return false;
		}
		if (ActivitionParam2 != p1.ActivitionParam2)
		{
			return false;
		}
		if (IsResident != p1.IsResident)
		{
			return false;
		}
		if (!ResidentUnlockItem_.Equals(p1.ResidentUnlockItem_))
		{
			return false;
		}
		if (TitleStrKey != p1.TitleStrKey)
		{
			return false;
		}
		if (ContentStrKey != p1.ContentStrKey)
		{
			return false;
		}
		if (ResidentRewardStrKey != p1.ResidentRewardStrKey)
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
		if (ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			num ^= ActivityType.GetHashCode();
		}
		if (ActivityClientType != OperationalActivityType.OperationalActivityType_None)
		{
			num ^= ActivityClientType.GetHashCode();
		}
		if (ActivityBigType != OperationalActivityBigType.OperationalActivityBigType_None)
		{
			num ^= ActivityBigType.GetHashCode();
		}
		num ^= OperationalActivityParms_.GetHashCode();
		num ^= Reward_.GetHashCode();
		if (SortID != 0)
		{
			num ^= SortID.GetHashCode();
		}
		if (ShowPlayerLevel != 0)
		{
			num ^= ShowPlayerLevel.GetHashCode();
		}
		if (PanelParam != 0)
		{
			num ^= PanelParam.GetHashCode();
		}
		if (Image.Length != 0)
		{
			num ^= Image.GetHashCode();
		}
		if (AdvertisingImage.Length != 0)
		{
			num ^= AdvertisingImage.GetHashCode();
		}
		num ^= JoinPlatform_.GetHashCode();
		num ^= NotOpenPlatform_.GetHashCode();
		if (ActivitionType != OperationalActivityActivitionType.OperationalActivityActivitionType_None)
		{
			num ^= ActivitionType.GetHashCode();
		}
		if (ActivitionParam1 != 0)
		{
			num ^= ActivitionParam1.GetHashCode();
		}
		if (ActivitionParam2 != 0)
		{
			num ^= ActivitionParam2.GetHashCode();
		}
		if (IsResident)
		{
			num ^= IsResident.GetHashCode();
		}
		num ^= ResidentUnlockItem_.GetHashCode();
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
		}
		if (ContentStrKey.Length != 0)
		{
			num ^= ContentStrKey.GetHashCode();
		}
		if (ResidentRewardStrKey.Length != 0)
		{
			num ^= ResidentRewardStrKey.GetHashCode();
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
		if (ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ActivityType);
		}
		if (ActivityClientType != OperationalActivityType.OperationalActivityType_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)ActivityClientType);
		}
		if (ActivityBigType != OperationalActivityBigType.OperationalActivityBigType_None)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)ActivityBigType);
		}
		OperationalActivityParms_.WriteTo(p1, _repeated_OperationalActivityParms_codec);
		Reward_.WriteTo(p1, _repeated_Reward_codec);
		if (SortID != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(SortID);
		}
		if (ShowPlayerLevel != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(ShowPlayerLevel);
		}
		if (PanelParam != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(PanelParam);
		}
		if (Image.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(Image);
		}
		if (AdvertisingImage.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(AdvertisingImage);
		}
		JoinPlatform_.WriteTo(p1, _repeated_JoinPlatform_codec);
		NotOpenPlatform_.WriteTo(p1, _repeated_NotOpenPlatform_codec);
		if (ActivitionType != OperationalActivityActivitionType.OperationalActivityActivitionType_None)
		{
			p1.WriteRawTag(120);
			p1.WriteEnum((int)ActivitionType);
		}
		if (ActivitionParam1 != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(ActivitionParam1);
		}
		if (ActivitionParam2 != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(ActivitionParam2);
		}
		if (IsResident)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteBool(IsResident);
		}
		ResidentUnlockItem_.WriteTo(p1, _repeated_ResidentUnlockItem_codec);
		if (TitleStrKey.Length != 0)
		{
			p1.WriteRawTag(162, 1);
			p1.WriteString(TitleStrKey);
		}
		if (ContentStrKey.Length != 0)
		{
			p1.WriteRawTag(170, 1);
			p1.WriteString(ContentStrKey);
		}
		if (ResidentRewardStrKey.Length != 0)
		{
			p1.WriteRawTag(178, 1);
			p1.WriteString(ResidentRewardStrKey);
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
		if (ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActivityType);
		}
		if (ActivityClientType != OperationalActivityType.OperationalActivityType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActivityClientType);
		}
		if (ActivityBigType != OperationalActivityBigType.OperationalActivityBigType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActivityBigType);
		}
		num += OperationalActivityParms_.CalculateSize(_repeated_OperationalActivityParms_codec);
		num += Reward_.CalculateSize(_repeated_Reward_codec);
		if (SortID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SortID);
		}
		if (ShowPlayerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowPlayerLevel);
		}
		if (PanelParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PanelParam);
		}
		if (Image.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Image);
		}
		if (AdvertisingImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AdvertisingImage);
		}
		num += JoinPlatform_.CalculateSize(_repeated_JoinPlatform_codec);
		num += NotOpenPlatform_.CalculateSize(_repeated_NotOpenPlatform_codec);
		if (ActivitionType != OperationalActivityActivitionType.OperationalActivityActivitionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActivitionType);
		}
		if (ActivitionParam1 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ActivitionParam1);
		}
		if (ActivitionParam2 != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ActivitionParam2);
		}
		if (IsResident)
		{
			num += 3;
		}
		num += ResidentUnlockItem_.CalculateSize(_repeated_ResidentUnlockItem_codec);
		if (TitleStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (ContentStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ContentStrKey);
		}
		if (ResidentRewardStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ResidentRewardStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataOperationalActivityInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			ActivityType = p1.ActivityType;
		}
		if (p1.ActivityClientType != OperationalActivityType.OperationalActivityType_None)
		{
			ActivityClientType = p1.ActivityClientType;
		}
		if (p1.ActivityBigType != OperationalActivityBigType.OperationalActivityBigType_None)
		{
			ActivityBigType = p1.ActivityBigType;
		}
		if (OperationalActivityParms_ == CommonFields.DefaultActivityParams)
		{
			OperationalActivityParms_ = CommonFields.TempActivityParams;
			OperationalActivityParms_.Add(p1.OperationalActivityParms_);
			if (OperationalActivityParms_.Count != 0)
			{
				CommonFields.TempActivityParams = new RepeatedField<ActivityParam>();
			}
			else
			{
				OperationalActivityParms_ = CommonFields.DefaultActivityParams;
			}
		}
		else
		{
			OperationalActivityParms_.Add(p1.OperationalActivityParms_);
		}
		if (Reward_ == CommonFields.DefaultInts)
		{
			Reward_ = CommonFields.TempInts;
			Reward_.Add(p1.Reward_);
			if (Reward_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Reward_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Reward_.Add(p1.Reward_);
		}
		if (p1.SortID != 0)
		{
			SortID = p1.SortID;
		}
		if (p1.ShowPlayerLevel != 0)
		{
			ShowPlayerLevel = p1.ShowPlayerLevel;
		}
		if (p1.PanelParam != 0)
		{
			PanelParam = p1.PanelParam;
		}
		if (p1.Image.Length != 0)
		{
			Image = p1.Image;
		}
		if (p1.AdvertisingImage.Length != 0)
		{
			AdvertisingImage = p1.AdvertisingImage;
		}
		if (JoinPlatform_ == CommonFields.DefaultStrings)
		{
			JoinPlatform_ = CommonFields.TempStrings;
			JoinPlatform_.Add(p1.JoinPlatform_);
			if (JoinPlatform_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				JoinPlatform_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			JoinPlatform_.Add(p1.JoinPlatform_);
		}
		if (NotOpenPlatform_ == CommonFields.DefaultStrings)
		{
			NotOpenPlatform_ = CommonFields.TempStrings;
			NotOpenPlatform_.Add(p1.NotOpenPlatform_);
			if (NotOpenPlatform_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				NotOpenPlatform_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			NotOpenPlatform_.Add(p1.NotOpenPlatform_);
		}
		if (p1.ActivitionType != OperationalActivityActivitionType.OperationalActivityActivitionType_None)
		{
			ActivitionType = p1.ActivitionType;
		}
		if (p1.ActivitionParam1 != 0)
		{
			ActivitionParam1 = p1.ActivitionParam1;
		}
		if (p1.ActivitionParam2 != 0)
		{
			ActivitionParam2 = p1.ActivitionParam2;
		}
		if (p1.IsResident)
		{
			IsResident = p1.IsResident;
		}
		if (ResidentUnlockItem_ == CommonFields.DefaultItemInfos)
		{
			ResidentUnlockItem_ = CommonFields.TempItemInfos;
			ResidentUnlockItem_.Add(p1.ResidentUnlockItem_);
			if (ResidentUnlockItem_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				ResidentUnlockItem_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			ResidentUnlockItem_.Add(p1.ResidentUnlockItem_);
		}
		if (p1.TitleStrKey.Length != 0)
		{
			TitleStrKey = p1.TitleStrKey;
		}
		if (p1.ContentStrKey.Length != 0)
		{
			ContentStrKey = p1.ContentStrKey;
		}
		if (p1.ResidentRewardStrKey.Length != 0)
		{
			ResidentRewardStrKey = p1.ResidentRewardStrKey;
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
			case 24u:
				ActivityType_ = (OperationalActivityType)p1.ReadEnum();
				break;
			case 32u:
				ActivityClientType_ = (OperationalActivityType)p1.ReadEnum();
				break;
			case 40u:
				ActivityBigType_ = (OperationalActivityBigType)p1.ReadEnum();
				break;
			case 50u:
				if (OperationalActivityParms_ == CommonFields.DefaultActivityParams)
				{
					OperationalActivityParms_ = CommonFields.TempActivityParams;
					OperationalActivityParms_.AddEntriesFrom(p1, _repeated_OperationalActivityParms_codec);
					if (OperationalActivityParms_.Count != 0)
					{
						CommonFields.TempActivityParams = new RepeatedField<ActivityParam>();
					}
					else
					{
						OperationalActivityParms_ = CommonFields.DefaultActivityParams;
					}
				}
				else
				{
					OperationalActivityParms_.AddEntriesFrom(p1, _repeated_OperationalActivityParms_codec);
				}
				break;
			case 56u:
			case 58u:
				if (Reward_ == CommonFields.DefaultInts)
				{
					Reward_ = CommonFields.TempInts;
					Reward_.AddEntriesFrom(p1, _repeated_Reward_codec);
					if (Reward_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Reward_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Reward_.AddEntriesFrom(p1, _repeated_Reward_codec);
				}
				break;
			case 64u:
				SortID = p1.ReadInt32();
				break;
			case 72u:
				ShowPlayerLevel = p1.ReadInt32();
				break;
			case 80u:
				PanelParam = p1.ReadInt32();
				break;
			case 90u:
				Image = string.Intern(p1.ReadString());
				break;
			case 98u:
				AdvertisingImage = string.Intern(p1.ReadString());
				break;
			case 106u:
				if (JoinPlatform_ == CommonFields.DefaultStrings)
				{
					JoinPlatform_ = CommonFields.TempStrings;
					JoinPlatform_.AddEntriesFrom(p1, _repeated_JoinPlatform_codec);
					if (JoinPlatform_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						JoinPlatform_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					JoinPlatform_.AddEntriesFrom(p1, _repeated_JoinPlatform_codec);
				}
				break;
			case 114u:
				if (NotOpenPlatform_ == CommonFields.DefaultStrings)
				{
					NotOpenPlatform_ = CommonFields.TempStrings;
					NotOpenPlatform_.AddEntriesFrom(p1, _repeated_NotOpenPlatform_codec);
					if (NotOpenPlatform_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						NotOpenPlatform_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					NotOpenPlatform_.AddEntriesFrom(p1, _repeated_NotOpenPlatform_codec);
				}
				break;
			case 120u:
				ActivitionType_ = (OperationalActivityActivitionType)p1.ReadEnum();
				break;
			case 128u:
				ActivitionParam1 = p1.ReadInt32();
				break;
			case 136u:
				ActivitionParam2 = p1.ReadInt32();
				break;
			case 144u:
				IsResident = p1.ReadBool();
				break;
			case 154u:
				if (ResidentUnlockItem_ == CommonFields.DefaultItemInfos)
				{
					ResidentUnlockItem_ = CommonFields.TempItemInfos;
					ResidentUnlockItem_.AddEntriesFrom(p1, _repeated_ResidentUnlockItem_codec);
					if (ResidentUnlockItem_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						ResidentUnlockItem_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					ResidentUnlockItem_.AddEntriesFrom(p1, _repeated_ResidentUnlockItem_codec);
				}
				break;
			case 162u:
				TitleStrKey = string.Intern(p1.ReadString());
				break;
			case 170u:
				ContentStrKey = string.Intern(p1.ReadString());
				break;
			case 178u:
				ResidentRewardStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
