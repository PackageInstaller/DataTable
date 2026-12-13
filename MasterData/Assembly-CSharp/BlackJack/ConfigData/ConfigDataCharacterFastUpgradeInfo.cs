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

	public static int GetMaxCharTargetLevel(int _1, int _1)
	{
		List<ConfigDataCharacterFastUpgradeInfo> levelByLevelGroup = GetLevelByLevelGroup(_1);
		if (levelByLevelGroup == null || levelByLevelGroup.Count == 0)
		{
			return 0;
		}
		int num = levelByLevelGroup.get_Item(levelByLevelGroup.Count - 1).ID;
		if (_1 + 1 < num)
		{
			num = _1 + 1;
		}
		return num;
	}

	public static int GetMaxLevelGroup()
	{
		return s_maxLevelGroup;
	}

	public static void RegistConf(ConfigDataCharacterFastUpgradeInfo _1)
	{
		if (!s_levelGroupInfo.TryGetValue(_1.LevelGroup, out var value))
		{
			value = new List<ConfigDataCharacterFastUpgradeInfo>();
			s_levelGroupInfo.set_Item(_1.LevelGroup, value);
			if (s_maxLevelGroup < _1.LevelGroup)
			{
				s_maxLevelGroup = _1.LevelGroup;
			}
		}
		value.Add(_1);
		value.Sort((ConfigDataCharacterFastUpgradeInfo configDataCharacterFastUpgradeInfo, ConfigDataCharacterFastUpgradeInfo configDataCharacterFastUpgradeInfo2) => configDataCharacterFastUpgradeInfo.ID - configDataCharacterFastUpgradeInfo2.ID);
	}

	public static List<ConfigDataCharacterFastUpgradeInfo> GetLevelByLevelGroup(int _1)
	{
		if (!s_levelGroupInfo.TryGetValue(_1, out var value))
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
	public ConfigDataCharacterFastUpgradeInfo(ConfigDataCharacterFastUpgradeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LevelGroup_ = _1.LevelGroup_;
		MainInnerLevel_ = _1.MainInnerLevel_;
		InnerForceRefined_ = _1.InnerForceRefined_;
		WeaponLevel_ = _1.WeaponLevel_;
		WeaponGradeLevel_ = _1.WeaponGradeLevel_;
		EquipSectionLevel_ = _1.EquipSectionLevel_;
		SStargazingLevel_ = _1.SStargazingLevel_.Clone();
		BStargazingLevel_ = _1.BStargazingLevel_.Clone();
		CurBigStar_ = _1.CurBigStar_;
		DivineWeaponLevel_ = _1.DivineWeaponLevel_;
		DivineWeapon_ = _1.DivineWeapon_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterFastUpgradeInfo Clone()
	{
		return new ConfigDataCharacterFastUpgradeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterFastUpgradeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterFastUpgradeInfo _1)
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
		if (LevelGroup != _1.LevelGroup)
		{
			return false;
		}
		if (MainInnerLevel != _1.MainInnerLevel)
		{
			return false;
		}
		if (InnerForceRefined != _1.InnerForceRefined)
		{
			return false;
		}
		if (WeaponLevel != _1.WeaponLevel)
		{
			return false;
		}
		if (WeaponGradeLevel != _1.WeaponGradeLevel)
		{
			return false;
		}
		if (EquipSectionLevel != _1.EquipSectionLevel)
		{
			return false;
		}
		if (!SStargazingLevel_.Equals(_1.SStargazingLevel_))
		{
			return false;
		}
		if (!BStargazingLevel_.Equals(_1.BStargazingLevel_))
		{
			return false;
		}
		if (CurBigStar != _1.CurBigStar)
		{
			return false;
		}
		if (DivineWeaponLevel != _1.DivineWeaponLevel)
		{
			return false;
		}
		if (!DivineWeapon_.Equals(_1.DivineWeapon_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (LevelGroup != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LevelGroup);
		}
		if (MainInnerLevel != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MainInnerLevel);
		}
		if (InnerForceRefined != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(InnerForceRefined);
		}
		if (WeaponLevel != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(WeaponLevel);
		}
		if (WeaponGradeLevel != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(WeaponGradeLevel);
		}
		if (EquipSectionLevel != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(EquipSectionLevel);
		}
		SStargazingLevel_.WriteTo(_1, _repeated_SStargazingLevel_codec);
		BStargazingLevel_.WriteTo(_1, _repeated_BStargazingLevel_codec);
		if (CurBigStar != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(CurBigStar);
		}
		if (DivineWeaponLevel != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(DivineWeaponLevel);
		}
		DivineWeapon_.WriteTo(_1, _repeated_DivineWeapon_codec);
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
	public void MergeFrom(ConfigDataCharacterFastUpgradeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.LevelGroup != 0)
		{
			LevelGroup = _1.LevelGroup;
		}
		if (_1.MainInnerLevel != 0)
		{
			MainInnerLevel = _1.MainInnerLevel;
		}
		if (_1.InnerForceRefined != 0)
		{
			InnerForceRefined = _1.InnerForceRefined;
		}
		if (_1.WeaponLevel != 0)
		{
			WeaponLevel = _1.WeaponLevel;
		}
		if (_1.WeaponGradeLevel != 0)
		{
			WeaponGradeLevel = _1.WeaponGradeLevel;
		}
		if (_1.EquipSectionLevel != 0)
		{
			EquipSectionLevel = _1.EquipSectionLevel;
		}
		if (SStargazingLevel_ == CommonFields.DefaultInts)
		{
			SStargazingLevel_ = CommonFields.TempInts;
			SStargazingLevel_.Add(_1.SStargazingLevel_);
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
			SStargazingLevel_.Add(_1.SStargazingLevel_);
		}
		if (BStargazingLevel_ == CommonFields.DefaultInts)
		{
			BStargazingLevel_ = CommonFields.TempInts;
			BStargazingLevel_.Add(_1.BStargazingLevel_);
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
			BStargazingLevel_.Add(_1.BStargazingLevel_);
		}
		if (_1.CurBigStar != 0)
		{
			CurBigStar = _1.CurBigStar;
		}
		if (_1.DivineWeaponLevel != 0)
		{
			DivineWeaponLevel = _1.DivineWeaponLevel;
		}
		if (DivineWeapon_ == CommonFields.DefaultDivineWeaponProcessInfos)
		{
			DivineWeapon_ = CommonFields.TempDivineWeaponProcessInfos;
			DivineWeapon_.Add(_1.DivineWeapon_);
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
			DivineWeapon_.Add(_1.DivineWeapon_);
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
				LevelGroup = _1.ReadInt32();
				break;
			case 32u:
				MainInnerLevel = _1.ReadInt32();
				break;
			case 40u:
				InnerForceRefined = _1.ReadInt32();
				break;
			case 48u:
				WeaponLevel = _1.ReadInt32();
				break;
			case 56u:
				WeaponGradeLevel = _1.ReadInt32();
				break;
			case 64u:
				EquipSectionLevel = _1.ReadInt32();
				break;
			case 72u:
			case 74u:
				if (SStargazingLevel_ == CommonFields.DefaultInts)
				{
					SStargazingLevel_ = CommonFields.TempInts;
					SStargazingLevel_.AddEntriesFrom(_1, _repeated_SStargazingLevel_codec);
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
					SStargazingLevel_.AddEntriesFrom(_1, _repeated_SStargazingLevel_codec);
				}
				break;
			case 80u:
			case 82u:
				if (BStargazingLevel_ == CommonFields.DefaultInts)
				{
					BStargazingLevel_ = CommonFields.TempInts;
					BStargazingLevel_.AddEntriesFrom(_1, _repeated_BStargazingLevel_codec);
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
					BStargazingLevel_.AddEntriesFrom(_1, _repeated_BStargazingLevel_codec);
				}
				break;
			case 88u:
				CurBigStar = _1.ReadInt32();
				break;
			case 96u:
				DivineWeaponLevel = _1.ReadInt32();
				break;
			case 106u:
				if (DivineWeapon_ == CommonFields.DefaultDivineWeaponProcessInfos)
				{
					DivineWeapon_ = CommonFields.TempDivineWeaponProcessInfos;
					DivineWeapon_.AddEntriesFrom(_1, _repeated_DivineWeapon_codec);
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
					DivineWeapon_.AddEntriesFrom(_1, _repeated_DivineWeapon_codec);
				}
				break;
			}
		}
	}
}
