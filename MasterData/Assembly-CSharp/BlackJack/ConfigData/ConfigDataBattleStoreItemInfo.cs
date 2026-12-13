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

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBattleStoreItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleStoreItemInfo(ConfigDataBattleStoreItemInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SellNumMax_ = _1.SellNumMax_;
		GetSceneActionGroup_ = _1.GetSceneActionGroup_;
		NeedBufId_ = _1.NeedBufId_;
		NeedBufLevel_ = _1.NeedBufLevel_;
		Icon_ = _1.Icon_;
		Rarity_ = _1.Rarity_;
		UnlockType_ = _1.UnlockType_;
		UnlockParamList_ = _1.UnlockParamList_.Clone();
		DescStrKey_ = _1.DescStrKey_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleStoreItemInfo Clone()
	{
		return new ConfigDataBattleStoreItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleStoreItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleStoreItemInfo _1)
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
		if (SellNumMax != _1.SellNumMax)
		{
			return false;
		}
		if (GetSceneActionGroup != _1.GetSceneActionGroup)
		{
			return false;
		}
		if (NeedBufId != _1.NeedBufId)
		{
			return false;
		}
		if (NeedBufLevel != _1.NeedBufLevel)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		if (UnlockType != _1.UnlockType)
		{
			return false;
		}
		if (!UnlockParamList_.Equals(_1.UnlockParamList_))
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SellNumMax != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SellNumMax);
		}
		if (GetSceneActionGroup != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(GetSceneActionGroup);
		}
		if (NeedBufId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(NeedBufId);
		}
		if (NeedBufLevel != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(NeedBufLevel);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(Icon);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			_1.WriteRawTag(64);
			_1.WriteEnum((int)Rarity);
		}
		if (UnlockType != BattleStoreItemUnlockType.BattleStoreItemUnlockType_None)
		{
			_1.WriteRawTag(72);
			_1.WriteEnum((int)UnlockType);
		}
		UnlockParamList_.WriteTo(_1, _repeated_UnlockParamList_codec);
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(DescStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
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
	public void MergeFrom(ConfigDataBattleStoreItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.SellNumMax != 0)
		{
			SellNumMax = _1.SellNumMax;
		}
		if (_1.GetSceneActionGroup != 0)
		{
			GetSceneActionGroup = _1.GetSceneActionGroup;
		}
		if (_1.NeedBufId != 0)
		{
			NeedBufId = _1.NeedBufId;
		}
		if (_1.NeedBufLevel != 0)
		{
			NeedBufLevel = _1.NeedBufLevel;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.Rarity != Rarity.Rarity_None)
		{
			Rarity = _1.Rarity;
		}
		if (_1.UnlockType != BattleStoreItemUnlockType.BattleStoreItemUnlockType_None)
		{
			UnlockType = _1.UnlockType;
		}
		if (UnlockParamList_ == CommonFields.DefaultInts)
		{
			UnlockParamList_ = CommonFields.TempInts;
			UnlockParamList_.Add(_1.UnlockParamList_);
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
			UnlockParamList_.Add(_1.UnlockParamList_);
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
			case 24u:
				SellNumMax = _1.ReadInt32();
				break;
			case 32u:
				GetSceneActionGroup = _1.ReadInt32();
				break;
			case 40u:
				NeedBufId = _1.ReadInt32();
				break;
			case 48u:
				NeedBufLevel = _1.ReadInt32();
				break;
			case 58u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 64u:
				Rarity_ = (Rarity)_1.ReadEnum();
				break;
			case 72u:
				UnlockType_ = (BattleStoreItemUnlockType)_1.ReadEnum();
				break;
			case 80u:
			case 82u:
				if (UnlockParamList_ == CommonFields.DefaultInts)
				{
					UnlockParamList_ = CommonFields.TempInts;
					UnlockParamList_.AddEntriesFrom(_1, _repeated_UnlockParamList_codec);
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
					UnlockParamList_.AddEntriesFrom(_1, _repeated_UnlockParamList_codec);
				}
				break;
			case 90u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 98u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
