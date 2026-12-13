using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataJiuruTowerLevelInfo : IMessage<ConfigDataJiuruTowerLevelInfo>, IMessage, IEquatable<ConfigDataJiuruTowerLevelInfo>, IDeepCloneable<ConfigDataJiuruTowerLevelInfo>
{
	private static readonly MessageParser<ConfigDataJiuruTowerLevelInfo> _parser = new MessageParser<ConfigDataJiuruTowerLevelInfo>(() => new ConfigDataJiuruTowerLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int TowerTypeFieldNumber = 4;

	private JiuruTowerType TowerType_;

	public const int UnlockTypeFieldNumber = 5;

	private JiuruTowerUnlockType UnlockType_;

	public const int UnlockParamFieldNumber = 6;

	private int UnlockParam_;

	public const int SubLevelListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_SubLevelList_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> SubLevelList_ = CommonFields.DefaultInts;

	public const int IsNodeFieldNumber = 8;

	private bool IsNode_;

	public const int EnergyCostFieldNumber = 9;

	private int EnergyCost_;

	public const int PlayerExpFieldNumber = 10;

	private int PlayerExp_;

	public const int CharExpFieldNumber = 11;

	private int CharExp_;

	public const int DropIdFieldNumber = 12;

	private int DropId_;

	public const int SweepDropListFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_SweepDropList_codec = FieldCodec.ForInt32(106u);

	private RepeatedField<int> SweepDropList_ = CommonFields.DefaultInts;

	public const int SweepExtraDropIdFieldNumber = 14;

	private int SweepExtraDropId_;

	public const int AffixIdListFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_AffixIdList_codec = FieldCodec.ForInt32(122u);

	private RepeatedField<int> AffixIdList_ = CommonFields.DefaultInts;

	public const int BattleSceneIdFieldNumber = 16;

	private int BattleSceneId_;

	public const int CondBufFilterFieldNumber = 17;

	private CondBufFilterType CondBufFilter_;

	public const int CondBufListFieldNumber = 18;

	private static readonly FieldCodec<int> _repeated_CondBufList_codec = FieldCodec.ForInt32(146u);

	private RepeatedField<int> CondBufList_ = CommonFields.DefaultInts;

	public const int IsShowWeakenBuffFieldNumber = 19;

	private bool IsShowWeakenBuff_;

	public const int WeakenAffixIdFieldNumber = 20;

	private int WeakenAffixId_;

	public const int NameStrKeyFieldNumber = 21;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 22;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataJiuruTowerLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataJiuruTowerLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public JiuruTowerType TowerType
	{
		get
		{
			return TowerType_;
		}
		set
		{
			TowerType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public JiuruTowerUnlockType UnlockType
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
	public int UnlockParam
	{
		get
		{
			return UnlockParam_;
		}
		set
		{
			UnlockParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SubLevelList => SubLevelList_;

	[DebuggerNonUserCode]
	public bool IsNode
	{
		get
		{
			return IsNode_;
		}
		set
		{
			IsNode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnergyCost
	{
		get
		{
			return EnergyCost_;
		}
		set
		{
			EnergyCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerExp
	{
		get
		{
			return PlayerExp_;
		}
		set
		{
			PlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharExp
	{
		get
		{
			return CharExp_;
		}
		set
		{
			CharExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SweepDropList => SweepDropList_;

	[DebuggerNonUserCode]
	public int SweepExtraDropId
	{
		get
		{
			return SweepExtraDropId_;
		}
		set
		{
			SweepExtraDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AffixIdList => AffixIdList_;

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CondBufFilterType CondBufFilter
	{
		get
		{
			return CondBufFilter_;
		}
		set
		{
			CondBufFilter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CondBufList => CondBufList_;

	[DebuggerNonUserCode]
	public bool IsShowWeakenBuff
	{
		get
		{
			return IsShowWeakenBuff_;
		}
		set
		{
			IsShowWeakenBuff_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeakenAffixId
	{
		get
		{
			return WeakenAffixId_;
		}
		set
		{
			WeakenAffixId_ = value;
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

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataJiuruTowerLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuruTowerLevelInfo(ConfigDataJiuruTowerLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Level_ = _1.Level_;
		TowerType_ = _1.TowerType_;
		UnlockType_ = _1.UnlockType_;
		UnlockParam_ = _1.UnlockParam_;
		SubLevelList_ = _1.SubLevelList_.Clone();
		IsNode_ = _1.IsNode_;
		EnergyCost_ = _1.EnergyCost_;
		PlayerExp_ = _1.PlayerExp_;
		CharExp_ = _1.CharExp_;
		DropId_ = _1.DropId_;
		SweepDropList_ = _1.SweepDropList_.Clone();
		SweepExtraDropId_ = _1.SweepExtraDropId_;
		AffixIdList_ = _1.AffixIdList_.Clone();
		BattleSceneId_ = _1.BattleSceneId_;
		CondBufFilter_ = _1.CondBufFilter_;
		CondBufList_ = _1.CondBufList_.Clone();
		IsShowWeakenBuff_ = _1.IsShowWeakenBuff_;
		WeakenAffixId_ = _1.WeakenAffixId_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuruTowerLevelInfo Clone()
	{
		return new ConfigDataJiuruTowerLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataJiuruTowerLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuruTowerLevelInfo _1)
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
		if (Level != _1.Level)
		{
			return false;
		}
		if (TowerType != _1.TowerType)
		{
			return false;
		}
		if (UnlockType != _1.UnlockType)
		{
			return false;
		}
		if (UnlockParam != _1.UnlockParam)
		{
			return false;
		}
		if (!SubLevelList_.Equals(_1.SubLevelList_))
		{
			return false;
		}
		if (IsNode != _1.IsNode)
		{
			return false;
		}
		if (EnergyCost != _1.EnergyCost)
		{
			return false;
		}
		if (PlayerExp != _1.PlayerExp)
		{
			return false;
		}
		if (CharExp != _1.CharExp)
		{
			return false;
		}
		if (DropId != _1.DropId)
		{
			return false;
		}
		if (!SweepDropList_.Equals(_1.SweepDropList_))
		{
			return false;
		}
		if (SweepExtraDropId != _1.SweepExtraDropId)
		{
			return false;
		}
		if (!AffixIdList_.Equals(_1.AffixIdList_))
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (CondBufFilter != _1.CondBufFilter)
		{
			return false;
		}
		if (!CondBufList_.Equals(_1.CondBufList_))
		{
			return false;
		}
		if (IsShowWeakenBuff != _1.IsShowWeakenBuff)
		{
			return false;
		}
		if (WeakenAffixId != _1.WeakenAffixId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (TowerType != JiuruTowerType.JiuruTowerType_Unknow)
		{
			num ^= TowerType.GetHashCode();
		}
		if (UnlockType != JiuruTowerUnlockType.JiuruTowerUnlockType_None)
		{
			num ^= UnlockType.GetHashCode();
		}
		if (UnlockParam != 0)
		{
			num ^= UnlockParam.GetHashCode();
		}
		num ^= SubLevelList_.GetHashCode();
		if (IsNode)
		{
			num ^= IsNode.GetHashCode();
		}
		if (EnergyCost != 0)
		{
			num ^= EnergyCost.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		if (CharExp != 0)
		{
			num ^= CharExp.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		num ^= SweepDropList_.GetHashCode();
		if (SweepExtraDropId != 0)
		{
			num ^= SweepExtraDropId.GetHashCode();
		}
		num ^= AffixIdList_.GetHashCode();
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (CondBufFilter != CondBufFilterType.CondBufFilterType_None)
		{
			num ^= CondBufFilter.GetHashCode();
		}
		num ^= CondBufList_.GetHashCode();
		if (IsShowWeakenBuff)
		{
			num ^= IsShowWeakenBuff.GetHashCode();
		}
		if (WeakenAffixId != 0)
		{
			num ^= WeakenAffixId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (Level != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Level);
		}
		if (TowerType != JiuruTowerType.JiuruTowerType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)TowerType);
		}
		if (UnlockType != JiuruTowerUnlockType.JiuruTowerUnlockType_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)UnlockType);
		}
		if (UnlockParam != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(UnlockParam);
		}
		SubLevelList_.WriteTo(_1, _repeated_SubLevelList_codec);
		if (IsNode)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(IsNode);
		}
		if (EnergyCost != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(EnergyCost);
		}
		if (PlayerExp != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(PlayerExp);
		}
		if (CharExp != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(CharExp);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(DropId);
		}
		SweepDropList_.WriteTo(_1, _repeated_SweepDropList_codec);
		if (SweepExtraDropId != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(SweepExtraDropId);
		}
		AffixIdList_.WriteTo(_1, _repeated_AffixIdList_codec);
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(BattleSceneId);
		}
		if (CondBufFilter != CondBufFilterType.CondBufFilterType_None)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteEnum((int)CondBufFilter);
		}
		CondBufList_.WriteTo(_1, _repeated_CondBufList_codec);
		if (IsShowWeakenBuff)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteBool(IsShowWeakenBuff);
		}
		if (WeakenAffixId != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(WeakenAffixId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(170, 1);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(178, 1);
			_1.WriteString(DescStrKey);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (TowerType != JiuruTowerType.JiuruTowerType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TowerType);
		}
		if (UnlockType != JiuruTowerUnlockType.JiuruTowerUnlockType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)UnlockType);
		}
		if (UnlockParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockParam);
		}
		num += SubLevelList_.CalculateSize(_repeated_SubLevelList_codec);
		if (IsNode)
		{
			num += 2;
		}
		if (EnergyCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyCost);
		}
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		if (CharExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharExp);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		num += SweepDropList_.CalculateSize(_repeated_SweepDropList_codec);
		if (SweepExtraDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepExtraDropId);
		}
		num += AffixIdList_.CalculateSize(_repeated_AffixIdList_codec);
		if (BattleSceneId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (CondBufFilter != CondBufFilterType.CondBufFilterType_None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)CondBufFilter);
		}
		num += CondBufList_.CalculateSize(_repeated_CondBufList_codec);
		if (IsShowWeakenBuff)
		{
			num += 3;
		}
		if (WeakenAffixId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(WeakenAffixId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataJiuruTowerLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.TowerType != JiuruTowerType.JiuruTowerType_Unknow)
		{
			TowerType = _1.TowerType;
		}
		if (_1.UnlockType != JiuruTowerUnlockType.JiuruTowerUnlockType_None)
		{
			UnlockType = _1.UnlockType;
		}
		if (_1.UnlockParam != 0)
		{
			UnlockParam = _1.UnlockParam;
		}
		if (SubLevelList_ == CommonFields.DefaultInts)
		{
			SubLevelList_ = CommonFields.TempInts;
			SubLevelList_.Add(_1.SubLevelList_);
			if (SubLevelList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SubLevelList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SubLevelList_.Add(_1.SubLevelList_);
		}
		if (_1.IsNode)
		{
			IsNode = _1.IsNode;
		}
		if (_1.EnergyCost != 0)
		{
			EnergyCost = _1.EnergyCost;
		}
		if (_1.PlayerExp != 0)
		{
			PlayerExp = _1.PlayerExp;
		}
		if (_1.CharExp != 0)
		{
			CharExp = _1.CharExp;
		}
		if (_1.DropId != 0)
		{
			DropId = _1.DropId;
		}
		if (SweepDropList_ == CommonFields.DefaultInts)
		{
			SweepDropList_ = CommonFields.TempInts;
			SweepDropList_.Add(_1.SweepDropList_);
			if (SweepDropList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SweepDropList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SweepDropList_.Add(_1.SweepDropList_);
		}
		if (_1.SweepExtraDropId != 0)
		{
			SweepExtraDropId = _1.SweepExtraDropId;
		}
		if (AffixIdList_ == CommonFields.DefaultInts)
		{
			AffixIdList_ = CommonFields.TempInts;
			AffixIdList_.Add(_1.AffixIdList_);
			if (AffixIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AffixIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AffixIdList_.Add(_1.AffixIdList_);
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (_1.CondBufFilter != CondBufFilterType.CondBufFilterType_None)
		{
			CondBufFilter = _1.CondBufFilter;
		}
		if (CondBufList_ == CommonFields.DefaultInts)
		{
			CondBufList_ = CommonFields.TempInts;
			CondBufList_.Add(_1.CondBufList_);
			if (CondBufList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CondBufList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CondBufList_.Add(_1.CondBufList_);
		}
		if (_1.IsShowWeakenBuff)
		{
			IsShowWeakenBuff = _1.IsShowWeakenBuff;
		}
		if (_1.WeakenAffixId != 0)
		{
			WeakenAffixId = _1.WeakenAffixId;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				Level = _1.ReadInt32();
				break;
			case 32u:
				TowerType_ = (JiuruTowerType)_1.ReadEnum();
				break;
			case 40u:
				UnlockType_ = (JiuruTowerUnlockType)_1.ReadEnum();
				break;
			case 48u:
				UnlockParam = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (SubLevelList_ == CommonFields.DefaultInts)
				{
					SubLevelList_ = CommonFields.TempInts;
					SubLevelList_.AddEntriesFrom(_1, _repeated_SubLevelList_codec);
					if (SubLevelList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SubLevelList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SubLevelList_.AddEntriesFrom(_1, _repeated_SubLevelList_codec);
				}
				break;
			case 64u:
				IsNode = _1.ReadBool();
				break;
			case 72u:
				EnergyCost = _1.ReadInt32();
				break;
			case 80u:
				PlayerExp = _1.ReadInt32();
				break;
			case 88u:
				CharExp = _1.ReadInt32();
				break;
			case 96u:
				DropId = _1.ReadInt32();
				break;
			case 104u:
			case 106u:
				if (SweepDropList_ == CommonFields.DefaultInts)
				{
					SweepDropList_ = CommonFields.TempInts;
					SweepDropList_.AddEntriesFrom(_1, _repeated_SweepDropList_codec);
					if (SweepDropList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SweepDropList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SweepDropList_.AddEntriesFrom(_1, _repeated_SweepDropList_codec);
				}
				break;
			case 112u:
				SweepExtraDropId = _1.ReadInt32();
				break;
			case 120u:
			case 122u:
				if (AffixIdList_ == CommonFields.DefaultInts)
				{
					AffixIdList_ = CommonFields.TempInts;
					AffixIdList_.AddEntriesFrom(_1, _repeated_AffixIdList_codec);
					if (AffixIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AffixIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AffixIdList_.AddEntriesFrom(_1, _repeated_AffixIdList_codec);
				}
				break;
			case 128u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 136u:
				CondBufFilter_ = (CondBufFilterType)_1.ReadEnum();
				break;
			case 144u:
			case 146u:
				if (CondBufList_ == CommonFields.DefaultInts)
				{
					CondBufList_ = CommonFields.TempInts;
					CondBufList_.AddEntriesFrom(_1, _repeated_CondBufList_codec);
					if (CondBufList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CondBufList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CondBufList_.AddEntriesFrom(_1, _repeated_CondBufList_codec);
				}
				break;
			case 152u:
				IsShowWeakenBuff = _1.ReadBool();
				break;
			case 160u:
				WeakenAffixId = _1.ReadInt32();
				break;
			case 170u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 178u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
