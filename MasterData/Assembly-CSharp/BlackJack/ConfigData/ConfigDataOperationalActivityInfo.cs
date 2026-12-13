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

	public string Title => ConfigDataUtils._0024kGb(TitleStrKey);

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

	public string Content => ConfigDataUtils._0024kGb(ContentStrKey);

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

	public string ResidentReward => ConfigDataUtils._0024kGb(ResidentRewardStrKey);

	public bool IsRechargeRebatesMultiRewardMode(int _1)
	{
		if (ActivityType != OperationalActivityType.OperationalActivityType_RechargeRebates)
		{
			return false;
		}
		if (_1 < 0 || _1 >= OperationalActivityParms.Count)
		{
			return false;
		}
		return OperationalActivityParms.get_Item(_1).P2 == 1;
	}

	public int GetRechargeRebatesMultiRewards(int _1)
	{
		if (!IsRechargeRebatesMultiRewardMode(_1))
		{
			return 0;
		}
		return Reward.get_Item(_1);
	}

	public static IEnumerable<ConfigDataOperationalActivityInfo> GetAllActiveForevers()
	{
		return s_activeForevers;
	}

	public static void RegistActiveForever(ConfigDataOperationalActivityInfo _1)
	{
		s_activeForevers.Add(_1);
	}

	[DebuggerNonUserCode]
	public ConfigDataOperationalActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataOperationalActivityInfo(ConfigDataOperationalActivityInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActivityType_ = _1.ActivityType_;
		ActivityClientType_ = _1.ActivityClientType_;
		ActivityBigType_ = _1.ActivityBigType_;
		OperationalActivityParms_ = _1.OperationalActivityParms_.Clone();
		Reward_ = _1.Reward_.Clone();
		SortID_ = _1.SortID_;
		ShowPlayerLevel_ = _1.ShowPlayerLevel_;
		PanelParam_ = _1.PanelParam_;
		Image_ = _1.Image_;
		AdvertisingImage_ = _1.AdvertisingImage_;
		JoinPlatform_ = _1.JoinPlatform_.Clone();
		NotOpenPlatform_ = _1.NotOpenPlatform_.Clone();
		ActivitionType_ = _1.ActivitionType_;
		ActivitionParam1_ = _1.ActivitionParam1_;
		ActivitionParam2_ = _1.ActivitionParam2_;
		IsResident_ = _1.IsResident_;
		ResidentUnlockItem_ = _1.ResidentUnlockItem_.Clone();
		TitleStrKey_ = _1.TitleStrKey_;
		ContentStrKey_ = _1.ContentStrKey_;
		ResidentRewardStrKey_ = _1.ResidentRewardStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataOperationalActivityInfo Clone()
	{
		return new ConfigDataOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataOperationalActivityInfo _1)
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
		if (ActivityType != _1.ActivityType)
		{
			return false;
		}
		if (ActivityClientType != _1.ActivityClientType)
		{
			return false;
		}
		if (ActivityBigType != _1.ActivityBigType)
		{
			return false;
		}
		if (!OperationalActivityParms_.Equals(_1.OperationalActivityParms_))
		{
			return false;
		}
		if (!Reward_.Equals(_1.Reward_))
		{
			return false;
		}
		if (SortID != _1.SortID)
		{
			return false;
		}
		if (ShowPlayerLevel != _1.ShowPlayerLevel)
		{
			return false;
		}
		if (PanelParam != _1.PanelParam)
		{
			return false;
		}
		if (Image != _1.Image)
		{
			return false;
		}
		if (AdvertisingImage != _1.AdvertisingImage)
		{
			return false;
		}
		if (!JoinPlatform_.Equals(_1.JoinPlatform_))
		{
			return false;
		}
		if (!NotOpenPlatform_.Equals(_1.NotOpenPlatform_))
		{
			return false;
		}
		if (ActivitionType != _1.ActivitionType)
		{
			return false;
		}
		if (ActivitionParam1 != _1.ActivitionParam1)
		{
			return false;
		}
		if (ActivitionParam2 != _1.ActivitionParam2)
		{
			return false;
		}
		if (IsResident != _1.IsResident)
		{
			return false;
		}
		if (!ResidentUnlockItem_.Equals(_1.ResidentUnlockItem_))
		{
			return false;
		}
		if (TitleStrKey != _1.TitleStrKey)
		{
			return false;
		}
		if (ContentStrKey != _1.ContentStrKey)
		{
			return false;
		}
		if (ResidentRewardStrKey != _1.ResidentRewardStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)ActivityType);
		}
		if (ActivityClientType != OperationalActivityType.OperationalActivityType_None)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)ActivityClientType);
		}
		if (ActivityBigType != OperationalActivityBigType.OperationalActivityBigType_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)ActivityBigType);
		}
		OperationalActivityParms_.WriteTo(_1, _repeated_OperationalActivityParms_codec);
		Reward_.WriteTo(_1, _repeated_Reward_codec);
		if (SortID != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SortID);
		}
		if (ShowPlayerLevel != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(ShowPlayerLevel);
		}
		if (PanelParam != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(PanelParam);
		}
		if (Image.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(Image);
		}
		if (AdvertisingImage.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(AdvertisingImage);
		}
		JoinPlatform_.WriteTo(_1, _repeated_JoinPlatform_codec);
		NotOpenPlatform_.WriteTo(_1, _repeated_NotOpenPlatform_codec);
		if (ActivitionType != OperationalActivityActivitionType.OperationalActivityActivitionType_None)
		{
			_1.WriteRawTag(120);
			_1.WriteEnum((int)ActivitionType);
		}
		if (ActivitionParam1 != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(ActivitionParam1);
		}
		if (ActivitionParam2 != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(ActivitionParam2);
		}
		if (IsResident)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteBool(IsResident);
		}
		ResidentUnlockItem_.WriteTo(_1, _repeated_ResidentUnlockItem_codec);
		if (TitleStrKey.Length != 0)
		{
			_1.WriteRawTag(162, 1);
			_1.WriteString(TitleStrKey);
		}
		if (ContentStrKey.Length != 0)
		{
			_1.WriteRawTag(170, 1);
			_1.WriteString(ContentStrKey);
		}
		if (ResidentRewardStrKey.Length != 0)
		{
			_1.WriteRawTag(178, 1);
			_1.WriteString(ResidentRewardStrKey);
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
	public void MergeFrom(ConfigDataOperationalActivityInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ActivityType != OperationalActivityType.OperationalActivityType_None)
		{
			ActivityType = _1.ActivityType;
		}
		if (_1.ActivityClientType != OperationalActivityType.OperationalActivityType_None)
		{
			ActivityClientType = _1.ActivityClientType;
		}
		if (_1.ActivityBigType != OperationalActivityBigType.OperationalActivityBigType_None)
		{
			ActivityBigType = _1.ActivityBigType;
		}
		if (OperationalActivityParms_ == CommonFields.DefaultActivityParams)
		{
			OperationalActivityParms_ = CommonFields.TempActivityParams;
			OperationalActivityParms_.Add(_1.OperationalActivityParms_);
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
			OperationalActivityParms_.Add(_1.OperationalActivityParms_);
		}
		if (Reward_ == CommonFields.DefaultInts)
		{
			Reward_ = CommonFields.TempInts;
			Reward_.Add(_1.Reward_);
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
			Reward_.Add(_1.Reward_);
		}
		if (_1.SortID != 0)
		{
			SortID = _1.SortID;
		}
		if (_1.ShowPlayerLevel != 0)
		{
			ShowPlayerLevel = _1.ShowPlayerLevel;
		}
		if (_1.PanelParam != 0)
		{
			PanelParam = _1.PanelParam;
		}
		if (_1.Image.Length != 0)
		{
			Image = _1.Image;
		}
		if (_1.AdvertisingImage.Length != 0)
		{
			AdvertisingImage = _1.AdvertisingImage;
		}
		if (JoinPlatform_ == CommonFields.DefaultStrings)
		{
			JoinPlatform_ = CommonFields.TempStrings;
			JoinPlatform_.Add(_1.JoinPlatform_);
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
			JoinPlatform_.Add(_1.JoinPlatform_);
		}
		if (NotOpenPlatform_ == CommonFields.DefaultStrings)
		{
			NotOpenPlatform_ = CommonFields.TempStrings;
			NotOpenPlatform_.Add(_1.NotOpenPlatform_);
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
			NotOpenPlatform_.Add(_1.NotOpenPlatform_);
		}
		if (_1.ActivitionType != OperationalActivityActivitionType.OperationalActivityActivitionType_None)
		{
			ActivitionType = _1.ActivitionType;
		}
		if (_1.ActivitionParam1 != 0)
		{
			ActivitionParam1 = _1.ActivitionParam1;
		}
		if (_1.ActivitionParam2 != 0)
		{
			ActivitionParam2 = _1.ActivitionParam2;
		}
		if (_1.IsResident)
		{
			IsResident = _1.IsResident;
		}
		if (ResidentUnlockItem_ == CommonFields.DefaultItemInfos)
		{
			ResidentUnlockItem_ = CommonFields.TempItemInfos;
			ResidentUnlockItem_.Add(_1.ResidentUnlockItem_);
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
			ResidentUnlockItem_.Add(_1.ResidentUnlockItem_);
		}
		if (_1.TitleStrKey.Length != 0)
		{
			TitleStrKey = _1.TitleStrKey;
		}
		if (_1.ContentStrKey.Length != 0)
		{
			ContentStrKey = _1.ContentStrKey;
		}
		if (_1.ResidentRewardStrKey.Length != 0)
		{
			ResidentRewardStrKey = _1.ResidentRewardStrKey;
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
				ActivityType_ = (OperationalActivityType)_1.ReadEnum();
				break;
			case 32u:
				ActivityClientType_ = (OperationalActivityType)_1.ReadEnum();
				break;
			case 40u:
				ActivityBigType_ = (OperationalActivityBigType)_1.ReadEnum();
				break;
			case 50u:
				if (OperationalActivityParms_ == CommonFields.DefaultActivityParams)
				{
					OperationalActivityParms_ = CommonFields.TempActivityParams;
					OperationalActivityParms_.AddEntriesFrom(_1, _repeated_OperationalActivityParms_codec);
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
					OperationalActivityParms_.AddEntriesFrom(_1, _repeated_OperationalActivityParms_codec);
				}
				break;
			case 56u:
			case 58u:
				if (Reward_ == CommonFields.DefaultInts)
				{
					Reward_ = CommonFields.TempInts;
					Reward_.AddEntriesFrom(_1, _repeated_Reward_codec);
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
					Reward_.AddEntriesFrom(_1, _repeated_Reward_codec);
				}
				break;
			case 64u:
				SortID = _1.ReadInt32();
				break;
			case 72u:
				ShowPlayerLevel = _1.ReadInt32();
				break;
			case 80u:
				PanelParam = _1.ReadInt32();
				break;
			case 90u:
				Image = string.Intern(_1.ReadString());
				break;
			case 98u:
				AdvertisingImage = string.Intern(_1.ReadString());
				break;
			case 106u:
				if (JoinPlatform_ == CommonFields.DefaultStrings)
				{
					JoinPlatform_ = CommonFields.TempStrings;
					JoinPlatform_.AddEntriesFrom(_1, _repeated_JoinPlatform_codec);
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
					JoinPlatform_.AddEntriesFrom(_1, _repeated_JoinPlatform_codec);
				}
				break;
			case 114u:
				if (NotOpenPlatform_ == CommonFields.DefaultStrings)
				{
					NotOpenPlatform_ = CommonFields.TempStrings;
					NotOpenPlatform_.AddEntriesFrom(_1, _repeated_NotOpenPlatform_codec);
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
					NotOpenPlatform_.AddEntriesFrom(_1, _repeated_NotOpenPlatform_codec);
				}
				break;
			case 120u:
				ActivitionType_ = (OperationalActivityActivitionType)_1.ReadEnum();
				break;
			case 128u:
				ActivitionParam1 = _1.ReadInt32();
				break;
			case 136u:
				ActivitionParam2 = _1.ReadInt32();
				break;
			case 144u:
				IsResident = _1.ReadBool();
				break;
			case 154u:
				if (ResidentUnlockItem_ == CommonFields.DefaultItemInfos)
				{
					ResidentUnlockItem_ = CommonFields.TempItemInfos;
					ResidentUnlockItem_.AddEntriesFrom(_1, _repeated_ResidentUnlockItem_codec);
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
					ResidentUnlockItem_.AddEntriesFrom(_1, _repeated_ResidentUnlockItem_codec);
				}
				break;
			case 162u:
				TitleStrKey = string.Intern(_1.ReadString());
				break;
			case 170u:
				ContentStrKey = string.Intern(_1.ReadString());
				break;
			case 178u:
				ResidentRewardStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
