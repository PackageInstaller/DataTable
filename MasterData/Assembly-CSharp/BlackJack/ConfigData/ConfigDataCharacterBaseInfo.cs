using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterBaseInfo : IMessage<ConfigDataCharacterBaseInfo>, IMessage, IEquatable<ConfigDataCharacterBaseInfo>, IDeepCloneable<ConfigDataCharacterBaseInfo>
{
	public Dictionary<CharacterEquipType, ConfigDataCharacterEquipInfo> EquipType2Infos = new Dictionary<CharacterEquipType, ConfigDataCharacterEquipInfo>();

	public ConfigDataCharacterWeaponInfo Weapon;

	public static ConfigDataCharacterBaseInfo Empty = new ConfigDataCharacterBaseInfo();

	public List<int> AllSkin = new List<int>();

	public List<int> RecommendSoulSuitGroupIds = new List<int>();

	private static readonly MessageParser<ConfigDataCharacterBaseInfo> _parser = new MessageParser<ConfigDataCharacterBaseInfo>(() => new ConfigDataCharacterBaseInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int InitStarFieldNumber = 4;

	private int InitStar_;

	public const int EquipIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_EquipIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> EquipIds_ = CommonFields.DefaultInts;

	public const int EquipSuitIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_EquipSuitIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> EquipSuitIds_ = CommonFields.DefaultInts;

	public const int WeaponIdFieldNumber = 7;

	private int WeaponId_;

	public const int DropGroupFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_DropGroup_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> DropGroup_ = CommonFields.DefaultInts;

	public const int DualDropFieldNumber = 9;

	private int DualDrop_;

	public const int SrcFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_Src_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> Src_ = CommonFields.DefaultInts;

	public const int FragmentItem_IDFieldNumber = 11;

	private int FragmentItem_ID_;

	public const int BattlePowerRatioFieldNumber = 12;

	private int BattlePowerRatio_;

	public const int SkinsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_Skins_codec = FieldCodec.ForInt32(106u);

	private RepeatedField<int> Skins_ = CommonFields.DefaultInts;

	public const int DefaultShowIdFieldNumber = 14;

	private int DefaultShowId_;

	public const int RecommendSoulFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_RecommendSoul_codec = FieldCodec.ForInt32(122u);

	private RepeatedField<int> RecommendSoul_ = CommonFields.DefaultInts;

	public const int CharacterPropertyQuaFieldNumber = 16;

	private static readonly FieldCodec<CharacterPropertyInfo> _repeated_CharacterPropertyQua_codec = FieldCodec.ForMessage(130u, CharacterPropertyInfo.Parser);

	private RepeatedField<CharacterPropertyInfo> CharacterPropertyQua_ = CommonFields.DefaultCharacterPropertyInfos;

	public const int AtlasPriorityFieldNumber = 17;

	private int AtlasPriority_;

	public const int IsCollectionFieldNumber = 18;

	private bool IsCollection_;

	public const int LocationsFieldNumber = 19;

	private static readonly FieldCodec<int> _repeated_Locations_codec = FieldCodec.ForInt32(154u);

	private RepeatedField<int> Locations_ = CommonFields.DefaultInts;

	public const int SearchKeyStrKeyFieldNumber = 20;

	private string SearchKeyStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterBaseInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterBaseInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitStar
	{
		get
		{
			return InitStar_;
		}
		set
		{
			InitStar_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EquipIds => EquipIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EquipSuitIds => EquipSuitIds_;

	[DebuggerNonUserCode]
	public int WeaponId
	{
		get
		{
			return WeaponId_;
		}
		set
		{
			WeaponId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DropGroup => DropGroup_;

	[DebuggerNonUserCode]
	public int DualDrop
	{
		get
		{
			return DualDrop_;
		}
		set
		{
			DualDrop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Src => Src_;

	[DebuggerNonUserCode]
	public int FragmentItem_ID
	{
		get
		{
			return FragmentItem_ID_;
		}
		set
		{
			FragmentItem_ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattlePowerRatio
	{
		get
		{
			return BattlePowerRatio_;
		}
		set
		{
			BattlePowerRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Skins => Skins_;

	[DebuggerNonUserCode]
	public int DefaultShowId
	{
		get
		{
			return DefaultShowId_;
		}
		set
		{
			DefaultShowId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RecommendSoul => RecommendSoul_;

	[DebuggerNonUserCode]
	public RepeatedField<CharacterPropertyInfo> CharacterPropertyQua => CharacterPropertyQua_;

	[DebuggerNonUserCode]
	public int AtlasPriority
	{
		get
		{
			return AtlasPriority_;
		}
		set
		{
			AtlasPriority_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsCollection
	{
		get
		{
			return IsCollection_;
		}
		set
		{
			IsCollection_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Locations => Locations_;

	[DebuggerNonUserCode]
	public string SearchKeyStrKey
	{
		get
		{
			return SearchKeyStrKey_;
		}
		set
		{
			SearchKeyStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SearchKey => ConfigDataUtils._0024Shb(SearchKeyStrKey);

	public ConfigDataCharacterEquipEnhanceInfo GetEquipEnhanceInfo(CharacterEquipType p1, int p2)
	{
		return EquipType2Infos.get_Item(p1).GetEquipEnhanceInfo(p2);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterBaseInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterBaseInfo(ConfigDataCharacterBaseInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		InitStar_ = p1.InitStar_;
		EquipIds_ = p1.EquipIds_.Clone();
		EquipSuitIds_ = p1.EquipSuitIds_.Clone();
		WeaponId_ = p1.WeaponId_;
		DropGroup_ = p1.DropGroup_.Clone();
		DualDrop_ = p1.DualDrop_;
		Src_ = p1.Src_.Clone();
		FragmentItem_ID_ = p1.FragmentItem_ID_;
		BattlePowerRatio_ = p1.BattlePowerRatio_;
		Skins_ = p1.Skins_.Clone();
		DefaultShowId_ = p1.DefaultShowId_;
		RecommendSoul_ = p1.RecommendSoul_.Clone();
		CharacterPropertyQua_ = p1.CharacterPropertyQua_.Clone();
		AtlasPriority_ = p1.AtlasPriority_;
		IsCollection_ = p1.IsCollection_;
		Locations_ = p1.Locations_.Clone();
		SearchKeyStrKey_ = p1.SearchKeyStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterBaseInfo Clone()
	{
		return new ConfigDataCharacterBaseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterBaseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterBaseInfo p1)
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
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (InitStar != p1.InitStar)
		{
			return false;
		}
		if (!EquipIds_.Equals(p1.EquipIds_))
		{
			return false;
		}
		if (!EquipSuitIds_.Equals(p1.EquipSuitIds_))
		{
			return false;
		}
		if (WeaponId != p1.WeaponId)
		{
			return false;
		}
		if (!DropGroup_.Equals(p1.DropGroup_))
		{
			return false;
		}
		if (DualDrop != p1.DualDrop)
		{
			return false;
		}
		if (!Src_.Equals(p1.Src_))
		{
			return false;
		}
		if (FragmentItem_ID != p1.FragmentItem_ID)
		{
			return false;
		}
		if (BattlePowerRatio != p1.BattlePowerRatio)
		{
			return false;
		}
		if (!Skins_.Equals(p1.Skins_))
		{
			return false;
		}
		if (DefaultShowId != p1.DefaultShowId)
		{
			return false;
		}
		if (!RecommendSoul_.Equals(p1.RecommendSoul_))
		{
			return false;
		}
		if (!CharacterPropertyQua_.Equals(p1.CharacterPropertyQua_))
		{
			return false;
		}
		if (AtlasPriority != p1.AtlasPriority)
		{
			return false;
		}
		if (IsCollection != p1.IsCollection)
		{
			return false;
		}
		if (!Locations_.Equals(p1.Locations_))
		{
			return false;
		}
		if (SearchKeyStrKey != p1.SearchKeyStrKey)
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (InitStar != 0)
		{
			num ^= InitStar.GetHashCode();
		}
		num ^= EquipIds_.GetHashCode();
		num ^= EquipSuitIds_.GetHashCode();
		if (WeaponId != 0)
		{
			num ^= WeaponId.GetHashCode();
		}
		num ^= DropGroup_.GetHashCode();
		if (DualDrop != 0)
		{
			num ^= DualDrop.GetHashCode();
		}
		num ^= Src_.GetHashCode();
		if (FragmentItem_ID != 0)
		{
			num ^= FragmentItem_ID.GetHashCode();
		}
		if (BattlePowerRatio != 0)
		{
			num ^= BattlePowerRatio.GetHashCode();
		}
		num ^= Skins_.GetHashCode();
		if (DefaultShowId != 0)
		{
			num ^= DefaultShowId.GetHashCode();
		}
		num ^= RecommendSoul_.GetHashCode();
		num ^= CharacterPropertyQua_.GetHashCode();
		if (AtlasPriority != 0)
		{
			num ^= AtlasPriority.GetHashCode();
		}
		if (IsCollection)
		{
			num ^= IsCollection.GetHashCode();
		}
		num ^= Locations_.GetHashCode();
		if (SearchKeyStrKey.Length != 0)
		{
			num ^= SearchKeyStrKey.GetHashCode();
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
		if (VersionTag != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VersionTag);
		}
		if (InitStar != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(InitStar);
		}
		EquipIds_.WriteTo(p1, _repeated_EquipIds_codec);
		EquipSuitIds_.WriteTo(p1, _repeated_EquipSuitIds_codec);
		if (WeaponId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(WeaponId);
		}
		DropGroup_.WriteTo(p1, _repeated_DropGroup_codec);
		if (DualDrop != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(DualDrop);
		}
		Src_.WriteTo(p1, _repeated_Src_codec);
		if (FragmentItem_ID != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(FragmentItem_ID);
		}
		if (BattlePowerRatio != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(BattlePowerRatio);
		}
		Skins_.WriteTo(p1, _repeated_Skins_codec);
		if (DefaultShowId != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(DefaultShowId);
		}
		RecommendSoul_.WriteTo(p1, _repeated_RecommendSoul_codec);
		CharacterPropertyQua_.WriteTo(p1, _repeated_CharacterPropertyQua_codec);
		if (AtlasPriority != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(AtlasPriority);
		}
		if (IsCollection)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteBool(IsCollection);
		}
		Locations_.WriteTo(p1, _repeated_Locations_codec);
		if (SearchKeyStrKey.Length != 0)
		{
			p1.WriteRawTag(162, 1);
			p1.WriteString(SearchKeyStrKey);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (InitStar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitStar);
		}
		num += EquipIds_.CalculateSize(_repeated_EquipIds_codec);
		num += EquipSuitIds_.CalculateSize(_repeated_EquipSuitIds_codec);
		if (WeaponId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponId);
		}
		num += DropGroup_.CalculateSize(_repeated_DropGroup_codec);
		if (DualDrop != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DualDrop);
		}
		num += Src_.CalculateSize(_repeated_Src_codec);
		if (FragmentItem_ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FragmentItem_ID);
		}
		if (BattlePowerRatio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattlePowerRatio);
		}
		num += Skins_.CalculateSize(_repeated_Skins_codec);
		if (DefaultShowId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefaultShowId);
		}
		num += RecommendSoul_.CalculateSize(_repeated_RecommendSoul_codec);
		num += CharacterPropertyQua_.CalculateSize(_repeated_CharacterPropertyQua_codec);
		if (AtlasPriority != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AtlasPriority);
		}
		if (IsCollection)
		{
			num += 3;
		}
		num += Locations_.CalculateSize(_repeated_Locations_codec);
		if (SearchKeyStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SearchKeyStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterBaseInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.VersionTag != 0)
		{
			VersionTag = p1.VersionTag;
		}
		if (p1.InitStar != 0)
		{
			InitStar = p1.InitStar;
		}
		if (EquipIds_ == CommonFields.DefaultInts)
		{
			EquipIds_ = CommonFields.TempInts;
			EquipIds_.Add(p1.EquipIds_);
			if (EquipIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EquipIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EquipIds_.Add(p1.EquipIds_);
		}
		if (EquipSuitIds_ == CommonFields.DefaultInts)
		{
			EquipSuitIds_ = CommonFields.TempInts;
			EquipSuitIds_.Add(p1.EquipSuitIds_);
			if (EquipSuitIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EquipSuitIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EquipSuitIds_.Add(p1.EquipSuitIds_);
		}
		if (p1.WeaponId != 0)
		{
			WeaponId = p1.WeaponId;
		}
		if (DropGroup_ == CommonFields.DefaultInts)
		{
			DropGroup_ = CommonFields.TempInts;
			DropGroup_.Add(p1.DropGroup_);
			if (DropGroup_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DropGroup_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DropGroup_.Add(p1.DropGroup_);
		}
		if (p1.DualDrop != 0)
		{
			DualDrop = p1.DualDrop;
		}
		if (Src_ == CommonFields.DefaultInts)
		{
			Src_ = CommonFields.TempInts;
			Src_.Add(p1.Src_);
			if (Src_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Src_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Src_.Add(p1.Src_);
		}
		if (p1.FragmentItem_ID != 0)
		{
			FragmentItem_ID = p1.FragmentItem_ID;
		}
		if (p1.BattlePowerRatio != 0)
		{
			BattlePowerRatio = p1.BattlePowerRatio;
		}
		if (Skins_ == CommonFields.DefaultInts)
		{
			Skins_ = CommonFields.TempInts;
			Skins_.Add(p1.Skins_);
			if (Skins_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Skins_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Skins_.Add(p1.Skins_);
		}
		if (p1.DefaultShowId != 0)
		{
			DefaultShowId = p1.DefaultShowId;
		}
		if (RecommendSoul_ == CommonFields.DefaultInts)
		{
			RecommendSoul_ = CommonFields.TempInts;
			RecommendSoul_.Add(p1.RecommendSoul_);
			if (RecommendSoul_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RecommendSoul_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RecommendSoul_.Add(p1.RecommendSoul_);
		}
		if (CharacterPropertyQua_ == CommonFields.DefaultCharacterPropertyInfos)
		{
			CharacterPropertyQua_ = CommonFields.TempCharacterPropertyInfos;
			CharacterPropertyQua_.Add(p1.CharacterPropertyQua_);
			if (CharacterPropertyQua_.Count != 0)
			{
				CommonFields.TempCharacterPropertyInfos = new RepeatedField<CharacterPropertyInfo>();
			}
			else
			{
				CharacterPropertyQua_ = CommonFields.DefaultCharacterPropertyInfos;
			}
		}
		else
		{
			CharacterPropertyQua_.Add(p1.CharacterPropertyQua_);
		}
		if (p1.AtlasPriority != 0)
		{
			AtlasPriority = p1.AtlasPriority;
		}
		if (p1.IsCollection)
		{
			IsCollection = p1.IsCollection;
		}
		if (Locations_ == CommonFields.DefaultInts)
		{
			Locations_ = CommonFields.TempInts;
			Locations_.Add(p1.Locations_);
			if (Locations_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Locations_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Locations_.Add(p1.Locations_);
		}
		if (p1.SearchKeyStrKey.Length != 0)
		{
			SearchKeyStrKey = p1.SearchKeyStrKey;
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
				VersionTag = p1.ReadInt32();
				break;
			case 32u:
				InitStar = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (EquipIds_ == CommonFields.DefaultInts)
				{
					EquipIds_ = CommonFields.TempInts;
					EquipIds_.AddEntriesFrom(p1, _repeated_EquipIds_codec);
					if (EquipIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EquipIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EquipIds_.AddEntriesFrom(p1, _repeated_EquipIds_codec);
				}
				break;
			case 48u:
			case 50u:
				if (EquipSuitIds_ == CommonFields.DefaultInts)
				{
					EquipSuitIds_ = CommonFields.TempInts;
					EquipSuitIds_.AddEntriesFrom(p1, _repeated_EquipSuitIds_codec);
					if (EquipSuitIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EquipSuitIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EquipSuitIds_.AddEntriesFrom(p1, _repeated_EquipSuitIds_codec);
				}
				break;
			case 56u:
				WeaponId = p1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (DropGroup_ == CommonFields.DefaultInts)
				{
					DropGroup_ = CommonFields.TempInts;
					DropGroup_.AddEntriesFrom(p1, _repeated_DropGroup_codec);
					if (DropGroup_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DropGroup_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DropGroup_.AddEntriesFrom(p1, _repeated_DropGroup_codec);
				}
				break;
			case 72u:
				DualDrop = p1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (Src_ == CommonFields.DefaultInts)
				{
					Src_ = CommonFields.TempInts;
					Src_.AddEntriesFrom(p1, _repeated_Src_codec);
					if (Src_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Src_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Src_.AddEntriesFrom(p1, _repeated_Src_codec);
				}
				break;
			case 88u:
				FragmentItem_ID = p1.ReadInt32();
				break;
			case 96u:
				BattlePowerRatio = p1.ReadInt32();
				break;
			case 104u:
			case 106u:
				if (Skins_ == CommonFields.DefaultInts)
				{
					Skins_ = CommonFields.TempInts;
					Skins_.AddEntriesFrom(p1, _repeated_Skins_codec);
					if (Skins_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Skins_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Skins_.AddEntriesFrom(p1, _repeated_Skins_codec);
				}
				break;
			case 112u:
				DefaultShowId = p1.ReadInt32();
				break;
			case 120u:
			case 122u:
				if (RecommendSoul_ == CommonFields.DefaultInts)
				{
					RecommendSoul_ = CommonFields.TempInts;
					RecommendSoul_.AddEntriesFrom(p1, _repeated_RecommendSoul_codec);
					if (RecommendSoul_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RecommendSoul_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RecommendSoul_.AddEntriesFrom(p1, _repeated_RecommendSoul_codec);
				}
				break;
			case 130u:
				if (CharacterPropertyQua_ == CommonFields.DefaultCharacterPropertyInfos)
				{
					CharacterPropertyQua_ = CommonFields.TempCharacterPropertyInfos;
					CharacterPropertyQua_.AddEntriesFrom(p1, _repeated_CharacterPropertyQua_codec);
					if (CharacterPropertyQua_.Count != 0)
					{
						CommonFields.TempCharacterPropertyInfos = new RepeatedField<CharacterPropertyInfo>();
					}
					else
					{
						CharacterPropertyQua_ = CommonFields.DefaultCharacterPropertyInfos;
					}
				}
				else
				{
					CharacterPropertyQua_.AddEntriesFrom(p1, _repeated_CharacterPropertyQua_codec);
				}
				break;
			case 136u:
				AtlasPriority = p1.ReadInt32();
				break;
			case 144u:
				IsCollection = p1.ReadBool();
				break;
			case 152u:
			case 154u:
				if (Locations_ == CommonFields.DefaultInts)
				{
					Locations_ = CommonFields.TempInts;
					Locations_.AddEntriesFrom(p1, _repeated_Locations_codec);
					if (Locations_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Locations_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Locations_.AddEntriesFrom(p1, _repeated_Locations_codec);
				}
				break;
			case 162u:
				SearchKeyStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
