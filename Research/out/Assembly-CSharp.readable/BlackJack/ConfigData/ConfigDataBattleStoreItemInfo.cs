using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleStoreItemInfo : IMessage<ConfigDataBattleStoreItemInfo>, IMessage, IEquatable<ConfigDataBattleStoreItemInfo>, IDeepCloneable<ConfigDataBattleStoreItemInfo>
{
	private static readonly MessageParser<ConfigDataBattleStoreItemInfo> _parser = new MessageParser<ConfigDataBattleStoreItemInfo>(() => new ConfigDataBattleStoreItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SellNumMaxFieldNumber = 3;

	private int SellNumMax_;

	public const int GetSceneActionGroupFieldNumber = 4;

	private int GetSceneActionGroup_;

	public const int NeedBufIdFieldNumber = 5;

	private int NeedBufId_;

	public const int NeedBufLevelFieldNumber = 6;

	private int NeedBufLevel_;

	public const int IconFieldNumber = 7;

	private string Icon_ = "";

	public const int RarityFieldNumber = 8;

	private Rarity Rarity_;

	public const int UnlockTypeFieldNumber = 9;

	private BattleStoreItemUnlockType UnlockType_;

	public const int UnlockParamListFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_UnlockParamList_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> UnlockParamList_ = CommonFields.DefaultInts;

	public const int DescStrKeyFieldNumber = 11;

	private string DescStrKey_ = "";

	public const int NameStrKeyFieldNumber = 12;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleStoreItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleStoreItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SellNumMax
	{
		get
		{
			return SellNumMax_;
		}
		set
		{
			SellNumMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GetSceneActionGroup
	{
		get
		{
			return GetSceneActionGroup_;
		}
		set
		{
			GetSceneActionGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NeedBufId
	{
		get
		{
			return NeedBufId_;
		}
		set
		{
			NeedBufId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NeedBufLevel
	{
		get
		{
			return NeedBufLevel_;
		}
		set
		{
			NeedBufLevel_ = value;
		}
	}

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
	public Rarity Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattleStoreItemUnlockType UnlockType
	{
		get
		{
			return UnlockType_;
		}
		set
		{
			UnlockType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockParamList => UnlockParamList_;

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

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
	public ConfigDataBattleStoreItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleStoreItemInfo(ConfigDataBattleStoreItemInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SellNumMax_ = p1.SellNumMax_;
		GetSceneActionGroup_ = p1.GetSceneActionGroup_;
		NeedBufId_ = p1.NeedBufId_;
		NeedBufLevel_ = p1.NeedBufLevel_;
		Icon_ = p1.Icon_;
		Rarity_ = p1.Rarity_;
		UnlockType_ = p1.UnlockType_;
		UnlockParamList_ = p1.UnlockParamList_.Clone();
		DescStrKey_ = p1.DescStrKey_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleStoreItemInfo Clone()
	{
		return new ConfigDataBattleStoreItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleStoreItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleStoreItemInfo p1)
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
		if (SellNumMax != p1.SellNumMax)
		{
			return false;
		}
		if (GetSceneActionGroup != p1.GetSceneActionGroup)
		{
			return false;
		}
		if (NeedBufId != p1.NeedBufId)
		{
			return false;
		}
		if (NeedBufLevel != p1.NeedBufLevel)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (UnlockType != p1.UnlockType)
		{
			return false;
		}
		if (!UnlockParamList_.Equals(p1.UnlockParamList_))
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		if (SellNumMax != 0)
		{
			num ^= SellNumMax.GetHashCode();
		}
		if (GetSceneActionGroup != 0)
		{
			num ^= GetSceneActionGroup.GetHashCode();
		}
		if (NeedBufId != 0)
		{
			num ^= NeedBufId.GetHashCode();
		}
		if (NeedBufLevel != 0)
		{
			num ^= NeedBufLevel.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		if (UnlockType != BattleStoreItemUnlockType.BattleStoreItemUnlockType_None)
		{
			num ^= UnlockType.GetHashCode();
		}
		num ^= UnlockParamList_.GetHashCode();
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (SellNumMax != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SellNumMax);
		}
		if (GetSceneActionGroup != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(GetSceneActionGroup);
		}
		if (NeedBufId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(NeedBufId);
		}
		if (NeedBufLevel != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(NeedBufLevel);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(Icon);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			p1.WriteRawTag(64);
			p1.WriteEnum((int)Rarity);
		}
		if (UnlockType != BattleStoreItemUnlockType.BattleStoreItemUnlockType_None)
		{
			p1.WriteRawTag(72);
			p1.WriteEnum((int)UnlockType);
		}
		UnlockParamList_.WriteTo(p1, _repeated_UnlockParamList_codec);
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(DescStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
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
		if (SellNumMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SellNumMax);
		}
		if (GetSceneActionGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GetSceneActionGroup);
		}
		if (NeedBufId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedBufId);
		}
		if (NeedBufLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedBufLevel);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		if (UnlockType != BattleStoreItemUnlockType.BattleStoreItemUnlockType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)UnlockType);
		}
		num += UnlockParamList_.CalculateSize(_repeated_UnlockParamList_codec);
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleStoreItemInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.SellNumMax != 0)
		{
			SellNumMax = p1.SellNumMax;
		}
		if (p1.GetSceneActionGroup != 0)
		{
			GetSceneActionGroup = p1.GetSceneActionGroup;
		}
		if (p1.NeedBufId != 0)
		{
			NeedBufId = p1.NeedBufId;
		}
		if (p1.NeedBufLevel != 0)
		{
			NeedBufLevel = p1.NeedBufLevel;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.Rarity != Rarity.Rarity_None)
		{
			Rarity = p1.Rarity;
		}
		if (p1.UnlockType != BattleStoreItemUnlockType.BattleStoreItemUnlockType_None)
		{
			UnlockType = p1.UnlockType;
		}
		if (UnlockParamList_ == CommonFields.DefaultInts)
		{
			UnlockParamList_ = CommonFields.TempInts;
			UnlockParamList_.Add(p1.UnlockParamList_);
			if (UnlockParamList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnlockParamList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnlockParamList_.Add(p1.UnlockParamList_);
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
			case 24u:
				SellNumMax = p1.ReadInt32();
				break;
			case 32u:
				GetSceneActionGroup = p1.ReadInt32();
				break;
			case 40u:
				NeedBufId = p1.ReadInt32();
				break;
			case 48u:
				NeedBufLevel = p1.ReadInt32();
				break;
			case 58u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 64u:
				Rarity_ = (Rarity)p1.ReadEnum();
				break;
			case 72u:
				UnlockType_ = (BattleStoreItemUnlockType)p1.ReadEnum();
				break;
			case 80u:
			case 82u:
				if (UnlockParamList_ == CommonFields.DefaultInts)
				{
					UnlockParamList_ = CommonFields.TempInts;
					UnlockParamList_.AddEntriesFrom(p1, _repeated_UnlockParamList_codec);
					if (UnlockParamList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnlockParamList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnlockParamList_.AddEntriesFrom(p1, _repeated_UnlockParamList_codec);
				}
				break;
			case 90u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 98u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
