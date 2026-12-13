using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTianDiZhanJiChallengeLevelInfo : IMessage<ConfigDataTianDiZhanJiChallengeLevelInfo>, IMessage, IEquatable<ConfigDataTianDiZhanJiChallengeLevelInfo>, IDeepCloneable<ConfigDataTianDiZhanJiChallengeLevelInfo>
{
	public Dictionary<int, int> BattleScendLevel2BattleSceneId = new Dictionary<int, int>();

	public Dictionary<int, int> BattleSceneId2BattleScendLevel = new Dictionary<int, int>();

	private static readonly MessageParser<ConfigDataTianDiZhanJiChallengeLevelInfo> _parser = new MessageParser<ConfigDataTianDiZhanJiChallengeLevelInfo>(() => new ConfigDataTianDiZhanJiChallengeLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IconFieldNumber = 3;

	private string Icon_ = "";

	public const int ChallengeTypeFieldNumber = 4;

	private TianDiZhanJiChallengeLeveType ChallengeType_;

	public const int UnlockPreIDFieldNumber = 5;

	private int UnlockPreID_;

	public const int BattleFieldNumber = 6;

	private static readonly FieldCodec<IntPair> _repeated_Battle_codec = FieldCodec.ForMessage(50u, IntPair.Parser);

	private RepeatedField<IntPair> Battle_ = CommonFields.DefaultIntPairs;

	public const int AffixIdPoolFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_AffixIdPool_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> AffixIdPool_ = CommonFields.DefaultInts;

	public const int FirstEnergyFieldNumber = 8;

	private int FirstEnergy_;

	public const int FirstPlayerExpFieldNumber = 9;

	private int FirstPlayerExp_;

	public const int FirstCharExpFieldNumber = 10;

	private int FirstCharExp_;

	public const int FirstRewardDropIdFieldNumber = 11;

	private int FirstRewardDropId_;

	public const int EnergyFieldNumber = 12;

	private int Energy_;

	public const int PlayerExpFieldNumber = 13;

	private int PlayerExp_;

	public const int CharExpFieldNumber = 14;

	private int CharExp_;

	public const int RewardDropIdFieldNumber = 15;

	private int RewardDropId_;

	public const int SweepEnergyFieldNumber = 16;

	private int SweepEnergy_;

	public const int SweepPlayerExpFieldNumber = 17;

	private int SweepPlayerExp_;

	public const int SweepRewardDropIdFieldNumber = 18;

	private int SweepRewardDropId_;

	public const int NameStrKeyFieldNumber = 19;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 20;

	private string DescStrKey_ = "";

	public ConfigDataTianDiZhanJiEntryInfo EntryInfo { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTianDiZhanJiChallengeLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTianDiZhanJiChallengeLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public TianDiZhanJiChallengeLeveType ChallengeType
	{
		get
		{
			return ChallengeType_;
		}
		set
		{
			ChallengeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockPreID
	{
		get
		{
			return UnlockPreID_;
		}
		set
		{
			UnlockPreID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<IntPair> Battle => Battle_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AffixIdPool => AffixIdPool_;

	[DebuggerNonUserCode]
	public int FirstEnergy
	{
		get
		{
			return FirstEnergy_;
		}
		set
		{
			FirstEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstPlayerExp
	{
		get
		{
			return FirstPlayerExp_;
		}
		set
		{
			FirstPlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstCharExp
	{
		get
		{
			return FirstCharExp_;
		}
		set
		{
			FirstCharExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstRewardDropId
	{
		get
		{
			return FirstRewardDropId_;
		}
		set
		{
			FirstRewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Energy
	{
		get
		{
			return Energy_;
		}
		set
		{
			Energy_ = value;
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
	public int RewardDropId
	{
		get
		{
			return RewardDropId_;
		}
		set
		{
			RewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepEnergy
	{
		get
		{
			return SweepEnergy_;
		}
		set
		{
			SweepEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepPlayerExp
	{
		get
		{
			return SweepPlayerExp_;
		}
		set
		{
			SweepPlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SweepRewardDropId
	{
		get
		{
			return SweepRewardDropId_;
		}
		set
		{
			SweepRewardDropId_ = value;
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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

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

	public bool IsBattleStartRepeated()
	{
		if (ChallengeType == TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_Big)
		{
			return true;
		}
		return false;
	}

	public bool IsBattleSweep()
	{
		if (ChallengeType == TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_Small)
		{
			return true;
		}
		return false;
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiChallengeLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiChallengeLevelInfo(ConfigDataTianDiZhanJiChallengeLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Icon_ = _1.Icon_;
		ChallengeType_ = _1.ChallengeType_;
		UnlockPreID_ = _1.UnlockPreID_;
		Battle_ = _1.Battle_.Clone();
		AffixIdPool_ = _1.AffixIdPool_.Clone();
		FirstEnergy_ = _1.FirstEnergy_;
		FirstPlayerExp_ = _1.FirstPlayerExp_;
		FirstCharExp_ = _1.FirstCharExp_;
		FirstRewardDropId_ = _1.FirstRewardDropId_;
		Energy_ = _1.Energy_;
		PlayerExp_ = _1.PlayerExp_;
		CharExp_ = _1.CharExp_;
		RewardDropId_ = _1.RewardDropId_;
		SweepEnergy_ = _1.SweepEnergy_;
		SweepPlayerExp_ = _1.SweepPlayerExp_;
		SweepRewardDropId_ = _1.SweepRewardDropId_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianDiZhanJiChallengeLevelInfo Clone()
	{
		return new ConfigDataTianDiZhanJiChallengeLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTianDiZhanJiChallengeLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianDiZhanJiChallengeLevelInfo _1)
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
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (ChallengeType != _1.ChallengeType)
		{
			return false;
		}
		if (UnlockPreID != _1.UnlockPreID)
		{
			return false;
		}
		if (!Battle_.Equals(_1.Battle_))
		{
			return false;
		}
		if (!AffixIdPool_.Equals(_1.AffixIdPool_))
		{
			return false;
		}
		if (FirstEnergy != _1.FirstEnergy)
		{
			return false;
		}
		if (FirstPlayerExp != _1.FirstPlayerExp)
		{
			return false;
		}
		if (FirstCharExp != _1.FirstCharExp)
		{
			return false;
		}
		if (FirstRewardDropId != _1.FirstRewardDropId)
		{
			return false;
		}
		if (Energy != _1.Energy)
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
		if (RewardDropId != _1.RewardDropId)
		{
			return false;
		}
		if (SweepEnergy != _1.SweepEnergy)
		{
			return false;
		}
		if (SweepPlayerExp != _1.SweepPlayerExp)
		{
			return false;
		}
		if (SweepRewardDropId != _1.SweepRewardDropId)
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
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (ChallengeType != TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_None)
		{
			num ^= ChallengeType.GetHashCode();
		}
		if (UnlockPreID != 0)
		{
			num ^= UnlockPreID.GetHashCode();
		}
		num ^= Battle_.GetHashCode();
		num ^= AffixIdPool_.GetHashCode();
		if (FirstEnergy != 0)
		{
			num ^= FirstEnergy.GetHashCode();
		}
		if (FirstPlayerExp != 0)
		{
			num ^= FirstPlayerExp.GetHashCode();
		}
		if (FirstCharExp != 0)
		{
			num ^= FirstCharExp.GetHashCode();
		}
		if (FirstRewardDropId != 0)
		{
			num ^= FirstRewardDropId.GetHashCode();
		}
		if (Energy != 0)
		{
			num ^= Energy.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		if (CharExp != 0)
		{
			num ^= CharExp.GetHashCode();
		}
		if (RewardDropId != 0)
		{
			num ^= RewardDropId.GetHashCode();
		}
		if (SweepEnergy != 0)
		{
			num ^= SweepEnergy.GetHashCode();
		}
		if (SweepPlayerExp != 0)
		{
			num ^= SweepPlayerExp.GetHashCode();
		}
		if (SweepRewardDropId != 0)
		{
			num ^= SweepRewardDropId.GetHashCode();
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
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Icon);
		}
		if (ChallengeType != TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_None)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)ChallengeType);
		}
		if (UnlockPreID != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(UnlockPreID);
		}
		Battle_.WriteTo(_1, _repeated_Battle_codec);
		AffixIdPool_.WriteTo(_1, _repeated_AffixIdPool_codec);
		if (FirstEnergy != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(FirstEnergy);
		}
		if (FirstPlayerExp != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(FirstPlayerExp);
		}
		if (FirstCharExp != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(FirstCharExp);
		}
		if (FirstRewardDropId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(FirstRewardDropId);
		}
		if (Energy != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(Energy);
		}
		if (PlayerExp != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(PlayerExp);
		}
		if (CharExp != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(CharExp);
		}
		if (RewardDropId != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(RewardDropId);
		}
		if (SweepEnergy != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(SweepEnergy);
		}
		if (SweepPlayerExp != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(SweepPlayerExp);
		}
		if (SweepRewardDropId != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(SweepRewardDropId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(154, 1);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(162, 1);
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
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (ChallengeType != TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ChallengeType);
		}
		if (UnlockPreID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockPreID);
		}
		num += Battle_.CalculateSize(_repeated_Battle_codec);
		num += AffixIdPool_.CalculateSize(_repeated_AffixIdPool_codec);
		if (FirstEnergy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstEnergy);
		}
		if (FirstPlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstPlayerExp);
		}
		if (FirstCharExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstCharExp);
		}
		if (FirstRewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstRewardDropId);
		}
		if (Energy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Energy);
		}
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		if (CharExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharExp);
		}
		if (RewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardDropId);
		}
		if (SweepEnergy != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SweepEnergy);
		}
		if (SweepPlayerExp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SweepPlayerExp);
		}
		if (SweepRewardDropId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SweepRewardDropId);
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
	public void MergeFrom(ConfigDataTianDiZhanJiChallengeLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.ChallengeType != TianDiZhanJiChallengeLeveType.TianDiZhanJiChallengeLeveType_None)
		{
			ChallengeType = _1.ChallengeType;
		}
		if (_1.UnlockPreID != 0)
		{
			UnlockPreID = _1.UnlockPreID;
		}
		if (Battle_ == CommonFields.DefaultIntPairs)
		{
			Battle_ = CommonFields.TempIntPairs;
			Battle_.Add(_1.Battle_);
			if (Battle_.Count != 0)
			{
				CommonFields.TempIntPairs = new RepeatedField<IntPair>();
			}
			else
			{
				Battle_ = CommonFields.DefaultIntPairs;
			}
		}
		else
		{
			Battle_.Add(_1.Battle_);
		}
		if (AffixIdPool_ == CommonFields.DefaultInts)
		{
			AffixIdPool_ = CommonFields.TempInts;
			AffixIdPool_.Add(_1.AffixIdPool_);
			if (AffixIdPool_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AffixIdPool_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AffixIdPool_.Add(_1.AffixIdPool_);
		}
		if (_1.FirstEnergy != 0)
		{
			FirstEnergy = _1.FirstEnergy;
		}
		if (_1.FirstPlayerExp != 0)
		{
			FirstPlayerExp = _1.FirstPlayerExp;
		}
		if (_1.FirstCharExp != 0)
		{
			FirstCharExp = _1.FirstCharExp;
		}
		if (_1.FirstRewardDropId != 0)
		{
			FirstRewardDropId = _1.FirstRewardDropId;
		}
		if (_1.Energy != 0)
		{
			Energy = _1.Energy;
		}
		if (_1.PlayerExp != 0)
		{
			PlayerExp = _1.PlayerExp;
		}
		if (_1.CharExp != 0)
		{
			CharExp = _1.CharExp;
		}
		if (_1.RewardDropId != 0)
		{
			RewardDropId = _1.RewardDropId;
		}
		if (_1.SweepEnergy != 0)
		{
			SweepEnergy = _1.SweepEnergy;
		}
		if (_1.SweepPlayerExp != 0)
		{
			SweepPlayerExp = _1.SweepPlayerExp;
		}
		if (_1.SweepRewardDropId != 0)
		{
			SweepRewardDropId = _1.SweepRewardDropId;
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
			case 26u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 32u:
				ChallengeType_ = (TianDiZhanJiChallengeLeveType)_1.ReadEnum();
				break;
			case 40u:
				UnlockPreID = _1.ReadInt32();
				break;
			case 50u:
				if (Battle_ == CommonFields.DefaultIntPairs)
				{
					Battle_ = CommonFields.TempIntPairs;
					Battle_.AddEntriesFrom(_1, _repeated_Battle_codec);
					if (Battle_.Count != 0)
					{
						CommonFields.TempIntPairs = new RepeatedField<IntPair>();
					}
					else
					{
						Battle_ = CommonFields.DefaultIntPairs;
					}
				}
				else
				{
					Battle_.AddEntriesFrom(_1, _repeated_Battle_codec);
				}
				break;
			case 56u:
			case 58u:
				if (AffixIdPool_ == CommonFields.DefaultInts)
				{
					AffixIdPool_ = CommonFields.TempInts;
					AffixIdPool_.AddEntriesFrom(_1, _repeated_AffixIdPool_codec);
					if (AffixIdPool_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AffixIdPool_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AffixIdPool_.AddEntriesFrom(_1, _repeated_AffixIdPool_codec);
				}
				break;
			case 64u:
				FirstEnergy = _1.ReadInt32();
				break;
			case 72u:
				FirstPlayerExp = _1.ReadInt32();
				break;
			case 80u:
				FirstCharExp = _1.ReadInt32();
				break;
			case 88u:
				FirstRewardDropId = _1.ReadInt32();
				break;
			case 96u:
				Energy = _1.ReadInt32();
				break;
			case 104u:
				PlayerExp = _1.ReadInt32();
				break;
			case 112u:
				CharExp = _1.ReadInt32();
				break;
			case 120u:
				RewardDropId = _1.ReadInt32();
				break;
			case 128u:
				SweepEnergy = _1.ReadInt32();
				break;
			case 136u:
				SweepPlayerExp = _1.ReadInt32();
				break;
			case 144u:
				SweepRewardDropId = _1.ReadInt32();
				break;
			case 154u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 162u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
