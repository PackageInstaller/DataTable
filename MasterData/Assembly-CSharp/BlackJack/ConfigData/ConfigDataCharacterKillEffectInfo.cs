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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string UnLockDesText => ConfigDataUtils._0024Shb(UnLockDesTextStrKey);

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

	public string VerticalLabel => ConfigDataUtils._0024Shb(VerticalLabelStrKey);

	public static bool KillEffectIdGetByUnlockItemId(int p1, out int p2)
	{
		if (!s_unlockItemId2EffectIdDict.ContainsKey(p1))
		{
			p2 = 0;
			return false;
		}
		p2 = s_unlockItemId2EffectIdDict.get_Item(p1);
		return true;
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterKillEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterKillEffectInfo(ConfigDataCharacterKillEffectInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		KillEffectType_ = p1.KillEffectType_;
		UnlockItemId_ = p1.UnlockItemId_;
		MaxSlotCount_ = p1.MaxSlotCount_;
		DecomposeDropId_ = p1.DecomposeDropId_;
		DecomposeMailId_ = p1.DecomposeMailId_;
		SellInGiftInfos_ = p1.SellInGiftInfos_.Clone();
		OwnerCharIdList_ = p1.OwnerCharIdList_.Clone();
		Icon_ = p1.Icon_;
		EfxConfigId_ = p1.EfxConfigId_;
		WaitTimeBeforeSceneDeadEffect_ = p1.WaitTimeBeforeSceneDeadEffect_;
		WaitTimeBeforeSceneDeadActorRemove_ = p1.WaitTimeBeforeSceneDeadActorRemove_;
		KillEffectDurationTime_ = p1.KillEffectDurationTime_;
		ShowTimeinePath_ = p1.ShowTimeinePath_;
		IsChampion_ = p1.IsChampion_;
		NameStrKey_ = p1.NameStrKey_;
		UnLockDesTextStrKey_ = p1.UnLockDesTextStrKey_;
		VerticalLabelStrKey_ = p1.VerticalLabelStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterKillEffectInfo Clone()
	{
		return new ConfigDataCharacterKillEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterKillEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterKillEffectInfo p1)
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
		if (KillEffectType != p1.KillEffectType)
		{
			return false;
		}
		if (UnlockItemId != p1.UnlockItemId)
		{
			return false;
		}
		if (MaxSlotCount != p1.MaxSlotCount)
		{
			return false;
		}
		if (DecomposeDropId != p1.DecomposeDropId)
		{
			return false;
		}
		if (DecomposeMailId != p1.DecomposeMailId)
		{
			return false;
		}
		if (!SellInGiftInfos_.Equals(p1.SellInGiftInfos_))
		{
			return false;
		}
		if (!OwnerCharIdList_.Equals(p1.OwnerCharIdList_))
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (EfxConfigId != p1.EfxConfigId)
		{
			return false;
		}
		if (WaitTimeBeforeSceneDeadEffect != p1.WaitTimeBeforeSceneDeadEffect)
		{
			return false;
		}
		if (WaitTimeBeforeSceneDeadActorRemove != p1.WaitTimeBeforeSceneDeadActorRemove)
		{
			return false;
		}
		if (KillEffectDurationTime != p1.KillEffectDurationTime)
		{
			return false;
		}
		if (ShowTimeinePath != p1.ShowTimeinePath)
		{
			return false;
		}
		if (IsChampion != p1.IsChampion)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (UnLockDesTextStrKey != p1.UnLockDesTextStrKey)
		{
			return false;
		}
		if (VerticalLabelStrKey != p1.VerticalLabelStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (KillEffectType != KillEffectType.KillEffectType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)KillEffectType);
		}
		if (UnlockItemId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(UnlockItemId);
		}
		if (MaxSlotCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(MaxSlotCount);
		}
		if (DecomposeDropId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DecomposeDropId);
		}
		if (DecomposeMailId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(DecomposeMailId);
		}
		SellInGiftInfos_.WriteTo(p1, _repeated_SellInGiftInfos_codec);
		OwnerCharIdList_.WriteTo(p1, _repeated_OwnerCharIdList_codec);
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(Icon);
		}
		if (EfxConfigId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(EfxConfigId);
		}
		if (WaitTimeBeforeSceneDeadEffect != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(WaitTimeBeforeSceneDeadEffect);
		}
		if (WaitTimeBeforeSceneDeadActorRemove != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(WaitTimeBeforeSceneDeadActorRemove);
		}
		if (KillEffectDurationTime != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(KillEffectDurationTime);
		}
		if (ShowTimeinePath.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(ShowTimeinePath);
		}
		if (IsChampion != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(IsChampion);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(NameStrKey);
		}
		if (UnLockDesTextStrKey.Length != 0)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteString(UnLockDesTextStrKey);
		}
		if (VerticalLabelStrKey.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(VerticalLabelStrKey);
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
	public void MergeFrom(ConfigDataCharacterKillEffectInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.KillEffectType != KillEffectType.KillEffectType_Unknow)
		{
			KillEffectType = p1.KillEffectType;
		}
		if (p1.UnlockItemId != 0)
		{
			UnlockItemId = p1.UnlockItemId;
		}
		if (p1.MaxSlotCount != 0)
		{
			MaxSlotCount = p1.MaxSlotCount;
		}
		if (p1.DecomposeDropId != 0)
		{
			DecomposeDropId = p1.DecomposeDropId;
		}
		if (p1.DecomposeMailId != 0)
		{
			DecomposeMailId = p1.DecomposeMailId;
		}
		if (SellInGiftInfos_ == CommonFields.DefaultGiftInfos)
		{
			SellInGiftInfos_ = CommonFields.TempGiftInfos;
			SellInGiftInfos_.Add(p1.SellInGiftInfos_);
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
			SellInGiftInfos_.Add(p1.SellInGiftInfos_);
		}
		if (OwnerCharIdList_ == CommonFields.DefaultInts)
		{
			OwnerCharIdList_ = CommonFields.TempInts;
			OwnerCharIdList_.Add(p1.OwnerCharIdList_);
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
			OwnerCharIdList_.Add(p1.OwnerCharIdList_);
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.EfxConfigId != 0)
		{
			EfxConfigId = p1.EfxConfigId;
		}
		if (p1.WaitTimeBeforeSceneDeadEffect != 0)
		{
			WaitTimeBeforeSceneDeadEffect = p1.WaitTimeBeforeSceneDeadEffect;
		}
		if (p1.WaitTimeBeforeSceneDeadActorRemove != 0)
		{
			WaitTimeBeforeSceneDeadActorRemove = p1.WaitTimeBeforeSceneDeadActorRemove;
		}
		if (p1.KillEffectDurationTime != 0)
		{
			KillEffectDurationTime = p1.KillEffectDurationTime;
		}
		if (p1.ShowTimeinePath.Length != 0)
		{
			ShowTimeinePath = p1.ShowTimeinePath;
		}
		if (p1.IsChampion != 0)
		{
			IsChampion = p1.IsChampion;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.UnLockDesTextStrKey.Length != 0)
		{
			UnLockDesTextStrKey = p1.UnLockDesTextStrKey;
		}
		if (p1.VerticalLabelStrKey.Length != 0)
		{
			VerticalLabelStrKey = p1.VerticalLabelStrKey;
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
				KillEffectType_ = (KillEffectType)p1.ReadEnum();
				break;
			case 32u:
				UnlockItemId = p1.ReadInt32();
				break;
			case 40u:
				MaxSlotCount = p1.ReadInt32();
				break;
			case 48u:
				DecomposeDropId = p1.ReadInt32();
				break;
			case 56u:
				DecomposeMailId = p1.ReadInt32();
				break;
			case 66u:
				if (SellInGiftInfos_ == CommonFields.DefaultGiftInfos)
				{
					SellInGiftInfos_ = CommonFields.TempGiftInfos;
					SellInGiftInfos_.AddEntriesFrom(p1, _repeated_SellInGiftInfos_codec);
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
					SellInGiftInfos_.AddEntriesFrom(p1, _repeated_SellInGiftInfos_codec);
				}
				break;
			case 72u:
			case 74u:
				if (OwnerCharIdList_ == CommonFields.DefaultInts)
				{
					OwnerCharIdList_ = CommonFields.TempInts;
					OwnerCharIdList_.AddEntriesFrom(p1, _repeated_OwnerCharIdList_codec);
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
					OwnerCharIdList_.AddEntriesFrom(p1, _repeated_OwnerCharIdList_codec);
				}
				break;
			case 82u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 88u:
				EfxConfigId = p1.ReadInt32();
				break;
			case 96u:
				WaitTimeBeforeSceneDeadEffect = p1.ReadInt32();
				break;
			case 104u:
				WaitTimeBeforeSceneDeadActorRemove = p1.ReadInt32();
				break;
			case 112u:
				KillEffectDurationTime = p1.ReadInt32();
				break;
			case 122u:
				ShowTimeinePath = string.Intern(p1.ReadString());
				break;
			case 128u:
				IsChampion = p1.ReadInt32();
				break;
			case 138u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 146u:
				UnLockDesTextStrKey = string.Intern(p1.ReadString());
				break;
			case 154u:
				VerticalLabelStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
