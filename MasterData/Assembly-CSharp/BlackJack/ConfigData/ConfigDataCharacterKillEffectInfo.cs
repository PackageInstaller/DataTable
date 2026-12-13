using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterKillEffectInfo : IMessage<ConfigDataCharacterKillEffectInfo>, IMessage, IEquatable<ConfigDataCharacterKillEffectInfo>, IDeepCloneable<ConfigDataCharacterKillEffectInfo>
{
	public static Dictionary<int, int> s_unlockItemId2EffectIdDict = new Dictionary<int, int>();

	private static readonly MessageParser<ConfigDataCharacterKillEffectInfo> _parser = new MessageParser<ConfigDataCharacterKillEffectInfo>(() => new ConfigDataCharacterKillEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int KillEffectTypeFieldNumber = 3;

	private KillEffectType KillEffectType_;

	public const int UnlockItemIdFieldNumber = 4;

	private int UnlockItemId_;

	public const int MaxSlotCountFieldNumber = 5;

	private int MaxSlotCount_;

	public const int DecomposeDropIdFieldNumber = 6;

	private int DecomposeDropId_;

	public const int DecomposeMailIdFieldNumber = 7;

	private int DecomposeMailId_;

	public const int SellInGiftInfosFieldNumber = 8;

	private static readonly FieldCodec<GiftInfo> _repeated_SellInGiftInfos_codec = FieldCodec.ForMessage(66u, GiftInfo.Parser);

	private RepeatedField<GiftInfo> SellInGiftInfos_ = CommonFields.DefaultGiftInfos;

	public const int OwnerCharIdListFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_OwnerCharIdList_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> OwnerCharIdList_ = CommonFields.DefaultInts;

	public const int IconFieldNumber = 10;

	private string Icon_ = "";

	public const int EfxConfigIdFieldNumber = 11;

	private int EfxConfigId_;

	public const int WaitTimeBeforeSceneDeadEffectFieldNumber = 12;

	private int WaitTimeBeforeSceneDeadEffect_;

	public const int WaitTimeBeforeSceneDeadActorRemoveFieldNumber = 13;

	private int WaitTimeBeforeSceneDeadActorRemove_;

	public const int KillEffectDurationTimeFieldNumber = 14;

	private int KillEffectDurationTime_;

	public const int ShowTimeinePathFieldNumber = 15;

	private string ShowTimeinePath_ = "";

	public const int IsChampionFieldNumber = 16;

	private int IsChampion_;

	public const int NameStrKeyFieldNumber = 17;

	private string NameStrKey_ = "";

	public const int UnLockDesTextStrKeyFieldNumber = 18;

	private string UnLockDesTextStrKey_ = "";

	public const int VerticalLabelStrKeyFieldNumber = 19;

	private string VerticalLabelStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterKillEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterKillEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public KillEffectType KillEffectType
	{
		get
		{
			return KillEffectType_;
		}
		set
		{
			KillEffectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockItemId
	{
		get
		{
			return UnlockItemId_;
		}
		set
		{
			UnlockItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxSlotCount
	{
		get
		{
			return MaxSlotCount_;
		}
		set
		{
			MaxSlotCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DecomposeDropId
	{
		get
		{
			return DecomposeDropId_;
		}
		set
		{
			DecomposeDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DecomposeMailId
	{
		get
		{
			return DecomposeMailId_;
		}
		set
		{
			DecomposeMailId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<GiftInfo> SellInGiftInfos => SellInGiftInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> OwnerCharIdList => OwnerCharIdList_;

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int EfxConfigId
	{
		get
		{
			return EfxConfigId_;
		}
		set
		{
			EfxConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WaitTimeBeforeSceneDeadEffect
	{
		get
		{
			return WaitTimeBeforeSceneDeadEffect_;
		}
		set
		{
			WaitTimeBeforeSceneDeadEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WaitTimeBeforeSceneDeadActorRemove
	{
		get
		{
			return WaitTimeBeforeSceneDeadActorRemove_;
		}
		set
		{
			WaitTimeBeforeSceneDeadActorRemove_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KillEffectDurationTime
	{
		get
		{
			return KillEffectDurationTime_;
		}
		set
		{
			KillEffectDurationTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ShowTimeinePath
	{
		get
		{
			return ShowTimeinePath_;
		}
		set
		{
			ShowTimeinePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int IsChampion
	{
		get
		{
			return IsChampion_;
		}
		set
		{
			IsChampion_ = value;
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
	public string UnLockDesTextStrKey
	{
		get
		{
			return UnLockDesTextStrKey_;
		}
		set
		{
			UnLockDesTextStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnLockDesText => ConfigDataUtils._0024MGb(UnLockDesTextStrKey);

	[DebuggerNonUserCode]
	public string VerticalLabelStrKey
	{
		get
		{
			return VerticalLabelStrKey_;
		}
		set
		{
			VerticalLabelStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string VerticalLabel => ConfigDataUtils._0024MGb(VerticalLabelStrKey);

	public static bool KillEffectIdGetByUnlockItemId(int _1, out int _1)
	{
		if (!s_unlockItemId2EffectIdDict.ContainsKey(_1))
		{
			_1 = 0;
			return false;
		}
		_1 = s_unlockItemId2EffectIdDict.get_Item(_1);
		return true;
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterKillEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterKillEffectInfo(ConfigDataCharacterKillEffectInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		KillEffectType_ = _1.KillEffectType_;
		UnlockItemId_ = _1.UnlockItemId_;
		MaxSlotCount_ = _1.MaxSlotCount_;
		DecomposeDropId_ = _1.DecomposeDropId_;
		DecomposeMailId_ = _1.DecomposeMailId_;
		SellInGiftInfos_ = _1.SellInGiftInfos_.Clone();
		OwnerCharIdList_ = _1.OwnerCharIdList_.Clone();
		Icon_ = _1.Icon_;
		EfxConfigId_ = _1.EfxConfigId_;
		WaitTimeBeforeSceneDeadEffect_ = _1.WaitTimeBeforeSceneDeadEffect_;
		WaitTimeBeforeSceneDeadActorRemove_ = _1.WaitTimeBeforeSceneDeadActorRemove_;
		KillEffectDurationTime_ = _1.KillEffectDurationTime_;
		ShowTimeinePath_ = _1.ShowTimeinePath_;
		IsChampion_ = _1.IsChampion_;
		NameStrKey_ = _1.NameStrKey_;
		UnLockDesTextStrKey_ = _1.UnLockDesTextStrKey_;
		VerticalLabelStrKey_ = _1.VerticalLabelStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterKillEffectInfo Clone()
	{
		return new ConfigDataCharacterKillEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterKillEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterKillEffectInfo _1)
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
		if (KillEffectType != _1.KillEffectType)
		{
			return false;
		}
		if (UnlockItemId != _1.UnlockItemId)
		{
			return false;
		}
		if (MaxSlotCount != _1.MaxSlotCount)
		{
			return false;
		}
		if (DecomposeDropId != _1.DecomposeDropId)
		{
			return false;
		}
		if (DecomposeMailId != _1.DecomposeMailId)
		{
			return false;
		}
		if (!SellInGiftInfos_.Equals(_1.SellInGiftInfos_))
		{
			return false;
		}
		if (!OwnerCharIdList_.Equals(_1.OwnerCharIdList_))
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (EfxConfigId != _1.EfxConfigId)
		{
			return false;
		}
		if (WaitTimeBeforeSceneDeadEffect != _1.WaitTimeBeforeSceneDeadEffect)
		{
			return false;
		}
		if (WaitTimeBeforeSceneDeadActorRemove != _1.WaitTimeBeforeSceneDeadActorRemove)
		{
			return false;
		}
		if (KillEffectDurationTime != _1.KillEffectDurationTime)
		{
			return false;
		}
		if (ShowTimeinePath != _1.ShowTimeinePath)
		{
			return false;
		}
		if (IsChampion != _1.IsChampion)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (UnLockDesTextStrKey != _1.UnLockDesTextStrKey)
		{
			return false;
		}
		if (VerticalLabelStrKey != _1.VerticalLabelStrKey)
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
		if (KillEffectType != KillEffectType.KillEffectType_Unknow)
		{
			num ^= KillEffectType.GetHashCode();
		}
		if (UnlockItemId != 0)
		{
			num ^= UnlockItemId.GetHashCode();
		}
		if (MaxSlotCount != 0)
		{
			num ^= MaxSlotCount.GetHashCode();
		}
		if (DecomposeDropId != 0)
		{
			num ^= DecomposeDropId.GetHashCode();
		}
		if (DecomposeMailId != 0)
		{
			num ^= DecomposeMailId.GetHashCode();
		}
		num ^= SellInGiftInfos_.GetHashCode();
		num ^= OwnerCharIdList_.GetHashCode();
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (EfxConfigId != 0)
		{
			num ^= EfxConfigId.GetHashCode();
		}
		if (WaitTimeBeforeSceneDeadEffect != 0)
		{
			num ^= WaitTimeBeforeSceneDeadEffect.GetHashCode();
		}
		if (WaitTimeBeforeSceneDeadActorRemove != 0)
		{
			num ^= WaitTimeBeforeSceneDeadActorRemove.GetHashCode();
		}
		if (KillEffectDurationTime != 0)
		{
			num ^= KillEffectDurationTime.GetHashCode();
		}
		if (ShowTimeinePath.Length != 0)
		{
			num ^= ShowTimeinePath.GetHashCode();
		}
		if (IsChampion != 0)
		{
			num ^= IsChampion.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (UnLockDesTextStrKey.Length != 0)
		{
			num ^= UnLockDesTextStrKey.GetHashCode();
		}
		if (VerticalLabelStrKey.Length != 0)
		{
			num ^= VerticalLabelStrKey.GetHashCode();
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
		if (KillEffectType != KillEffectType.KillEffectType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)KillEffectType);
		}
		if (UnlockItemId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(UnlockItemId);
		}
		if (MaxSlotCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(MaxSlotCount);
		}
		if (DecomposeDropId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DecomposeDropId);
		}
		if (DecomposeMailId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(DecomposeMailId);
		}
		SellInGiftInfos_.WriteTo(_1, _repeated_SellInGiftInfos_codec);
		OwnerCharIdList_.WriteTo(_1, _repeated_OwnerCharIdList_codec);
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(Icon);
		}
		if (EfxConfigId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(EfxConfigId);
		}
		if (WaitTimeBeforeSceneDeadEffect != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(WaitTimeBeforeSceneDeadEffect);
		}
		if (WaitTimeBeforeSceneDeadActorRemove != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(WaitTimeBeforeSceneDeadActorRemove);
		}
		if (KillEffectDurationTime != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(KillEffectDurationTime);
		}
		if (ShowTimeinePath.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(ShowTimeinePath);
		}
		if (IsChampion != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(IsChampion);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(NameStrKey);
		}
		if (UnLockDesTextStrKey.Length != 0)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteString(UnLockDesTextStrKey);
		}
		if (VerticalLabelStrKey.Length != 0)
		{
			_1.WriteRawTag(154, 1);
			_1.WriteString(VerticalLabelStrKey);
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
		if (KillEffectType != KillEffectType.KillEffectType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)KillEffectType);
		}
		if (UnlockItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockItemId);
		}
		if (MaxSlotCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxSlotCount);
		}
		if (DecomposeDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DecomposeDropId);
		}
		if (DecomposeMailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DecomposeMailId);
		}
		num += SellInGiftInfos_.CalculateSize(_repeated_SellInGiftInfos_codec);
		num += OwnerCharIdList_.CalculateSize(_repeated_OwnerCharIdList_codec);
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (EfxConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EfxConfigId);
		}
		if (WaitTimeBeforeSceneDeadEffect != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WaitTimeBeforeSceneDeadEffect);
		}
		if (WaitTimeBeforeSceneDeadActorRemove != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WaitTimeBeforeSceneDeadActorRemove);
		}
		if (KillEffectDurationTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillEffectDurationTime);
		}
		if (ShowTimeinePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ShowTimeinePath);
		}
		if (IsChampion != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(IsChampion);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (UnLockDesTextStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(UnLockDesTextStrKey);
		}
		if (VerticalLabelStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(VerticalLabelStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterKillEffectInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.KillEffectType != KillEffectType.KillEffectType_Unknow)
		{
			KillEffectType = _1.KillEffectType;
		}
		if (_1.UnlockItemId != 0)
		{
			UnlockItemId = _1.UnlockItemId;
		}
		if (_1.MaxSlotCount != 0)
		{
			MaxSlotCount = _1.MaxSlotCount;
		}
		if (_1.DecomposeDropId != 0)
		{
			DecomposeDropId = _1.DecomposeDropId;
		}
		if (_1.DecomposeMailId != 0)
		{
			DecomposeMailId = _1.DecomposeMailId;
		}
		if (SellInGiftInfos_ == CommonFields.DefaultGiftInfos)
		{
			SellInGiftInfos_ = CommonFields.TempGiftInfos;
			SellInGiftInfos_.Add(_1.SellInGiftInfos_);
			if (SellInGiftInfos_.Count != 0)
			{
				CommonFields.TempGiftInfos = new RepeatedField<GiftInfo>();
			}
			else
			{
				SellInGiftInfos_ = CommonFields.DefaultGiftInfos;
			}
		}
		else
		{
			SellInGiftInfos_.Add(_1.SellInGiftInfos_);
		}
		if (OwnerCharIdList_ == CommonFields.DefaultInts)
		{
			OwnerCharIdList_ = CommonFields.TempInts;
			OwnerCharIdList_.Add(_1.OwnerCharIdList_);
			if (OwnerCharIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OwnerCharIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OwnerCharIdList_.Add(_1.OwnerCharIdList_);
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.EfxConfigId != 0)
		{
			EfxConfigId = _1.EfxConfigId;
		}
		if (_1.WaitTimeBeforeSceneDeadEffect != 0)
		{
			WaitTimeBeforeSceneDeadEffect = _1.WaitTimeBeforeSceneDeadEffect;
		}
		if (_1.WaitTimeBeforeSceneDeadActorRemove != 0)
		{
			WaitTimeBeforeSceneDeadActorRemove = _1.WaitTimeBeforeSceneDeadActorRemove;
		}
		if (_1.KillEffectDurationTime != 0)
		{
			KillEffectDurationTime = _1.KillEffectDurationTime;
		}
		if (_1.ShowTimeinePath.Length != 0)
		{
			ShowTimeinePath = _1.ShowTimeinePath;
		}
		if (_1.IsChampion != 0)
		{
			IsChampion = _1.IsChampion;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.UnLockDesTextStrKey.Length != 0)
		{
			UnLockDesTextStrKey = _1.UnLockDesTextStrKey;
		}
		if (_1.VerticalLabelStrKey.Length != 0)
		{
			VerticalLabelStrKey = _1.VerticalLabelStrKey;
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
				KillEffectType_ = (KillEffectType)_1.ReadEnum();
				break;
			case 32u:
				UnlockItemId = _1.ReadInt32();
				break;
			case 40u:
				MaxSlotCount = _1.ReadInt32();
				break;
			case 48u:
				DecomposeDropId = _1.ReadInt32();
				break;
			case 56u:
				DecomposeMailId = _1.ReadInt32();
				break;
			case 66u:
				if (SellInGiftInfos_ == CommonFields.DefaultGiftInfos)
				{
					SellInGiftInfos_ = CommonFields.TempGiftInfos;
					SellInGiftInfos_.AddEntriesFrom(_1, _repeated_SellInGiftInfos_codec);
					if (SellInGiftInfos_.Count != 0)
					{
						CommonFields.TempGiftInfos = new RepeatedField<GiftInfo>();
					}
					else
					{
						SellInGiftInfos_ = CommonFields.DefaultGiftInfos;
					}
				}
				else
				{
					SellInGiftInfos_.AddEntriesFrom(_1, _repeated_SellInGiftInfos_codec);
				}
				break;
			case 72u:
			case 74u:
				if (OwnerCharIdList_ == CommonFields.DefaultInts)
				{
					OwnerCharIdList_ = CommonFields.TempInts;
					OwnerCharIdList_.AddEntriesFrom(_1, _repeated_OwnerCharIdList_codec);
					if (OwnerCharIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OwnerCharIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OwnerCharIdList_.AddEntriesFrom(_1, _repeated_OwnerCharIdList_codec);
				}
				break;
			case 82u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 88u:
				EfxConfigId = _1.ReadInt32();
				break;
			case 96u:
				WaitTimeBeforeSceneDeadEffect = _1.ReadInt32();
				break;
			case 104u:
				WaitTimeBeforeSceneDeadActorRemove = _1.ReadInt32();
				break;
			case 112u:
				KillEffectDurationTime = _1.ReadInt32();
				break;
			case 122u:
				ShowTimeinePath = string.Intern(_1.ReadString());
				break;
			case 128u:
				IsChampion = _1.ReadInt32();
				break;
			case 138u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 146u:
				UnLockDesTextStrKey = string.Intern(_1.ReadString());
				break;
			case 154u:
				VerticalLabelStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
