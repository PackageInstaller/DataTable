using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterFastUpgradeInfo : IMessage<ConfigDataCharacterFastUpgradeInfo>, IMessage, IEquatable<ConfigDataCharacterFastUpgradeInfo>, IDeepCloneable<ConfigDataCharacterFastUpgradeInfo>
{
	private static Dictionary<int, List<ConfigDataCharacterFastUpgradeInfo>> s_levelGroupInfo = new Dictionary<int, List<ConfigDataCharacterFastUpgradeInfo>>();

	private static int s_maxLevelGroup = 1;

	private static readonly MessageParser<ConfigDataCharacterFastUpgradeInfo> _parser = new MessageParser<ConfigDataCharacterFastUpgradeInfo>(() => new ConfigDataCharacterFastUpgradeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelGroupFieldNumber = 3;

	private int LevelGroup_;

	public const int MainInnerLevelFieldNumber = 4;

	private int MainInnerLevel_;

	public const int InnerForceRefinedFieldNumber = 5;

	private int InnerForceRefined_;

	public const int WeaponLevelFieldNumber = 6;

	private int WeaponLevel_;

	public const int WeaponGradeLevelFieldNumber = 7;

	private int WeaponGradeLevel_;

	public const int EquipSectionLevelFieldNumber = 8;

	private int EquipSectionLevel_;

	public const int SStargazingLevelFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_SStargazingLevel_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> SStargazingLevel_ = CommonFields.DefaultInts;

	public const int BStargazingLevelFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_BStargazingLevel_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> BStargazingLevel_ = CommonFields.DefaultInts;

	public const int CurBigStarFieldNumber = 11;

	private int CurBigStar_;

	public const int DivineWeaponLevelFieldNumber = 12;

	private int DivineWeaponLevel_;

	public const int DivineWeaponFieldNumber = 13;

	private static readonly FieldCodec<DivineWeaponProcessInfo> _repeated_DivineWeapon_codec = FieldCodec.ForMessage(106u, DivineWeaponProcessInfo.Parser);

	private RepeatedField<DivineWeaponProcessInfo> DivineWeapon_ = CommonFields.DefaultDivineWeaponProcessInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterFastUpgradeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterFastUpgradeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int LevelGroup
	{
		get
		{
			return LevelGroup_;
		}
		set
		{
			LevelGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MainInnerLevel
	{
		get
		{
			return MainInnerLevel_;
		}
		set
		{
			MainInnerLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InnerForceRefined
	{
		get
		{
			return InnerForceRefined_;
		}
		set
		{
			InnerForceRefined_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeaponLevel
	{
		get
		{
			return WeaponLevel_;
		}
		set
		{
			WeaponLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeaponGradeLevel
	{
		get
		{
			return WeaponGradeLevel_;
		}
		set
		{
			WeaponGradeLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EquipSectionLevel
	{
		get
		{
			return EquipSectionLevel_;
		}
		set
		{
			EquipSectionLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SStargazingLevel => SStargazingLevel_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BStargazingLevel => BStargazingLevel_;

	[DebuggerNonUserCode]
	public int CurBigStar
	{
		get
		{
			return CurBigStar_;
		}
		set
		{
			CurBigStar_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DivineWeaponLevel
	{
		get
		{
			return DivineWeaponLevel_;
		}
		set
		{
			DivineWeaponLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<DivineWeaponProcessInfo> DivineWeapon => DivineWeapon_;

	public static int GetMaxCharTargetLevel(int p1, int p2)
	{
		List<ConfigDataCharacterFastUpgradeInfo> levelByLevelGroup = GetLevelByLevelGroup(p2);
		if (levelByLevelGroup == null || levelByLevelGroup.Count == 0)
		{
			return 0;
		}
		int num = levelByLevelGroup.get_Item(levelByLevelGroup.Count - 1).ID;
		if (p1 + 1 < num)
		{
			num = p1 + 1;
		}
		return num;
	}

	public static int GetMaxLevelGroup()
	{
		return s_maxLevelGroup;
	}

	public static void RegistConf(ConfigDataCharacterFastUpgradeInfo p1)
	{
		if (!s_levelGroupInfo.TryGetValue(p1.LevelGroup, out var value))
		{
			value = new List<ConfigDataCharacterFastUpgradeInfo>();
			s_levelGroupInfo.set_Item(p1.LevelGroup, value);
			if (s_maxLevelGroup < p1.LevelGroup)
			{
				s_maxLevelGroup = p1.LevelGroup;
			}
		}
		value.Add(p1);
		value.Sort((ConfigDataCharacterFastUpgradeInfo configDataCharacterFastUpgradeInfo, ConfigDataCharacterFastUpgradeInfo configDataCharacterFastUpgradeInfo2) => configDataCharacterFastUpgradeInfo.ID - configDataCharacterFastUpgradeInfo2.ID);
	}

	public static List<ConfigDataCharacterFastUpgradeInfo> GetLevelByLevelGroup(int p1)
	{
		if (!s_levelGroupInfo.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterFastUpgradeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterFastUpgradeInfo(ConfigDataCharacterFastUpgradeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LevelGroup_ = p1.LevelGroup_;
		MainInnerLevel_ = p1.MainInnerLevel_;
		InnerForceRefined_ = p1.InnerForceRefined_;
		WeaponLevel_ = p1.WeaponLevel_;
		WeaponGradeLevel_ = p1.WeaponGradeLevel_;
		EquipSectionLevel_ = p1.EquipSectionLevel_;
		SStargazingLevel_ = p1.SStargazingLevel_.Clone();
		BStargazingLevel_ = p1.BStargazingLevel_.Clone();
		CurBigStar_ = p1.CurBigStar_;
		DivineWeaponLevel_ = p1.DivineWeaponLevel_;
		DivineWeapon_ = p1.DivineWeapon_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterFastUpgradeInfo Clone()
	{
		return new ConfigDataCharacterFastUpgradeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterFastUpgradeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterFastUpgradeInfo p1)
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
		if (LevelGroup != p1.LevelGroup)
		{
			return false;
		}
		if (MainInnerLevel != p1.MainInnerLevel)
		{
			return false;
		}
		if (InnerForceRefined != p1.InnerForceRefined)
		{
			return false;
		}
		if (WeaponLevel != p1.WeaponLevel)
		{
			return false;
		}
		if (WeaponGradeLevel != p1.WeaponGradeLevel)
		{
			return false;
		}
		if (EquipSectionLevel != p1.EquipSectionLevel)
		{
			return false;
		}
		if (!SStargazingLevel_.Equals(p1.SStargazingLevel_))
		{
			return false;
		}
		if (!BStargazingLevel_.Equals(p1.BStargazingLevel_))
		{
			return false;
		}
		if (CurBigStar != p1.CurBigStar)
		{
			return false;
		}
		if (DivineWeaponLevel != p1.DivineWeaponLevel)
		{
			return false;
		}
		if (!DivineWeapon_.Equals(p1.DivineWeapon_))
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
		if (LevelGroup != 0)
		{
			num ^= LevelGroup.GetHashCode();
		}
		if (MainInnerLevel != 0)
		{
			num ^= MainInnerLevel.GetHashCode();
		}
		if (InnerForceRefined != 0)
		{
			num ^= InnerForceRefined.GetHashCode();
		}
		if (WeaponLevel != 0)
		{
			num ^= WeaponLevel.GetHashCode();
		}
		if (WeaponGradeLevel != 0)
		{
			num ^= WeaponGradeLevel.GetHashCode();
		}
		if (EquipSectionLevel != 0)
		{
			num ^= EquipSectionLevel.GetHashCode();
		}
		num ^= SStargazingLevel_.GetHashCode();
		num ^= BStargazingLevel_.GetHashCode();
		if (CurBigStar != 0)
		{
			num ^= CurBigStar.GetHashCode();
		}
		if (DivineWeaponLevel != 0)
		{
			num ^= DivineWeaponLevel.GetHashCode();
		}
		num ^= DivineWeapon_.GetHashCode();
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
		if (LevelGroup != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LevelGroup);
		}
		if (MainInnerLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MainInnerLevel);
		}
		if (InnerForceRefined != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(InnerForceRefined);
		}
		if (WeaponLevel != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(WeaponLevel);
		}
		if (WeaponGradeLevel != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(WeaponGradeLevel);
		}
		if (EquipSectionLevel != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(EquipSectionLevel);
		}
		SStargazingLevel_.WriteTo(p1, _repeated_SStargazingLevel_codec);
		BStargazingLevel_.WriteTo(p1, _repeated_BStargazingLevel_codec);
		if (CurBigStar != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(CurBigStar);
		}
		if (DivineWeaponLevel != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(DivineWeaponLevel);
		}
		DivineWeapon_.WriteTo(p1, _repeated_DivineWeapon_codec);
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
		if (LevelGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelGroup);
		}
		if (MainInnerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MainInnerLevel);
		}
		if (InnerForceRefined != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InnerForceRefined);
		}
		if (WeaponLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponLevel);
		}
		if (WeaponGradeLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponGradeLevel);
		}
		if (EquipSectionLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquipSectionLevel);
		}
		num += SStargazingLevel_.CalculateSize(_repeated_SStargazingLevel_codec);
		num += BStargazingLevel_.CalculateSize(_repeated_BStargazingLevel_codec);
		if (CurBigStar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurBigStar);
		}
		if (DivineWeaponLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DivineWeaponLevel);
		}
		num += DivineWeapon_.CalculateSize(_repeated_DivineWeapon_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterFastUpgradeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.LevelGroup != 0)
		{
			LevelGroup = p1.LevelGroup;
		}
		if (p1.MainInnerLevel != 0)
		{
			MainInnerLevel = p1.MainInnerLevel;
		}
		if (p1.InnerForceRefined != 0)
		{
			InnerForceRefined = p1.InnerForceRefined;
		}
		if (p1.WeaponLevel != 0)
		{
			WeaponLevel = p1.WeaponLevel;
		}
		if (p1.WeaponGradeLevel != 0)
		{
			WeaponGradeLevel = p1.WeaponGradeLevel;
		}
		if (p1.EquipSectionLevel != 0)
		{
			EquipSectionLevel = p1.EquipSectionLevel;
		}
		if (SStargazingLevel_ == CommonFields.DefaultInts)
		{
			SStargazingLevel_ = CommonFields.TempInts;
			SStargazingLevel_.Add(p1.SStargazingLevel_);
			if (SStargazingLevel_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SStargazingLevel_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SStargazingLevel_.Add(p1.SStargazingLevel_);
		}
		if (BStargazingLevel_ == CommonFields.DefaultInts)
		{
			BStargazingLevel_ = CommonFields.TempInts;
			BStargazingLevel_.Add(p1.BStargazingLevel_);
			if (BStargazingLevel_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BStargazingLevel_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BStargazingLevel_.Add(p1.BStargazingLevel_);
		}
		if (p1.CurBigStar != 0)
		{
			CurBigStar = p1.CurBigStar;
		}
		if (p1.DivineWeaponLevel != 0)
		{
			DivineWeaponLevel = p1.DivineWeaponLevel;
		}
		if (DivineWeapon_ == CommonFields.DefaultDivineWeaponProcessInfos)
		{
			DivineWeapon_ = CommonFields.TempDivineWeaponProcessInfos;
			DivineWeapon_.Add(p1.DivineWeapon_);
			if (DivineWeapon_.Count != 0)
			{
				CommonFields.TempDivineWeaponProcessInfos = new RepeatedField<DivineWeaponProcessInfo>();
			}
			else
			{
				DivineWeapon_ = CommonFields.DefaultDivineWeaponProcessInfos;
			}
		}
		else
		{
			DivineWeapon_.Add(p1.DivineWeapon_);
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
				LevelGroup = p1.ReadInt32();
				break;
			case 32u:
				MainInnerLevel = p1.ReadInt32();
				break;
			case 40u:
				InnerForceRefined = p1.ReadInt32();
				break;
			case 48u:
				WeaponLevel = p1.ReadInt32();
				break;
			case 56u:
				WeaponGradeLevel = p1.ReadInt32();
				break;
			case 64u:
				EquipSectionLevel = p1.ReadInt32();
				break;
			case 72u:
			case 74u:
				if (SStargazingLevel_ == CommonFields.DefaultInts)
				{
					SStargazingLevel_ = CommonFields.TempInts;
					SStargazingLevel_.AddEntriesFrom(p1, _repeated_SStargazingLevel_codec);
					if (SStargazingLevel_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SStargazingLevel_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SStargazingLevel_.AddEntriesFrom(p1, _repeated_SStargazingLevel_codec);
				}
				break;
			case 80u:
			case 82u:
				if (BStargazingLevel_ == CommonFields.DefaultInts)
				{
					BStargazingLevel_ = CommonFields.TempInts;
					BStargazingLevel_.AddEntriesFrom(p1, _repeated_BStargazingLevel_codec);
					if (BStargazingLevel_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BStargazingLevel_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BStargazingLevel_.AddEntriesFrom(p1, _repeated_BStargazingLevel_codec);
				}
				break;
			case 88u:
				CurBigStar = p1.ReadInt32();
				break;
			case 96u:
				DivineWeaponLevel = p1.ReadInt32();
				break;
			case 106u:
				if (DivineWeapon_ == CommonFields.DefaultDivineWeaponProcessInfos)
				{
					DivineWeapon_ = CommonFields.TempDivineWeaponProcessInfos;
					DivineWeapon_.AddEntriesFrom(p1, _repeated_DivineWeapon_codec);
					if (DivineWeapon_.Count != 0)
					{
						CommonFields.TempDivineWeaponProcessInfos = new RepeatedField<DivineWeaponProcessInfo>();
					}
					else
					{
						DivineWeapon_ = CommonFields.DefaultDivineWeaponProcessInfos;
					}
				}
				else
				{
					DivineWeapon_.AddEntriesFrom(p1, _repeated_DivineWeapon_codec);
				}
				break;
			}
		}
	}
}
