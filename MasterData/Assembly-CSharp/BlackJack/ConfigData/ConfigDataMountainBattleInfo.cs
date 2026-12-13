using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMountainBattleInfo : IMessage<ConfigDataMountainBattleInfo>, IMessage, IEquatable<ConfigDataMountainBattleInfo>, IDeepCloneable<ConfigDataMountainBattleInfo>
{
	public static Dictionary<int, Dictionary<MountainBattleNodeType, List<ConfigDataMountainBattleInfo>>> MountainId2BattleInfos = new Dictionary<int, Dictionary<MountainBattleNodeType, List<ConfigDataMountainBattleInfo>>>();

	private static readonly MessageParser<ConfigDataMountainBattleInfo> _parser = new MessageParser<ConfigDataMountainBattleInfo>(() => new ConfigDataMountainBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupFieldNumber = 3;

	private int Group_;

	public const int TypeFieldNumber = 4;

	private MountainBattleNodeType Type_;

	public const int BattleFieldNumber = 5;

	private static readonly FieldCodec<IntPair> _repeated_Battle_codec = FieldCodec.ForMessage(42u, IntPair.Parser);

	private RepeatedField<IntPair> Battle_ = CommonFields.DefaultIntPairs;

	public const int BattleAssistsFieldNumber = 6;

	private static readonly FieldCodec<IntPair> _repeated_BattleAssists_codec = FieldCodec.ForMessage(50u, IntPair.Parser);

	private RepeatedField<IntPair> BattleAssists_ = CommonFields.DefaultIntPairs;

	public const int BattlelPowerFieldNumber = 7;

	private static readonly FieldCodec<IntPair> _repeated_BattlelPower_codec = FieldCodec.ForMessage(58u, IntPair.Parser);

	private RepeatedField<IntPair> BattlelPower_ = CommonFields.DefaultIntPairs;

	public const int TriggerRatioFieldNumber = 8;

	private int TriggerRatio_;

	public const int AngryAssistIdFieldNumber = 9;

	private int AngryAssistId_;

	public const int DialogEventFieldNumber = 10;

	private int DialogEvent_;

	public const int DialogBeforeIdFieldNumber = 11;

	private int DialogBeforeId_;

	public const int DialogAfterIdFieldNumber = 12;

	private int DialogAfterId_;

	public const int PlayerExpRewardFieldNumber = 13;

	private int PlayerExpReward_;

	public const int CharExpRewardFieldNumber = 14;

	private int CharExpReward_;

	public const int EnergySuccessFieldNumber = 15;

	private int EnergySuccess_;

	public const int EnergyFailFieldNumber = 16;

	private int EnergyFail_;

	public const int CharacterIDFieldNumber = 17;

	private int CharacterID_;

	public const int ModelIdFieldNumber = 18;

	private int ModelId_;

	public const int GateTypeFieldNumber = 19;

	private MountainBattleGateType GateType_;

	public const int DialogExtortSuccessFieldNumber = 20;

	private int DialogExtortSuccess_;

	public const int DialogExtortFailFieldNumber = 21;

	private int DialogExtortFail_;

	public const int DialogRunAwayFieldNumber = 22;

	private int DialogRunAway_;

	public const int NameStrKeyFieldNumber = 23;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMountainBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMountainBattleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Group
	{
		get
		{
			return Group_;
		}
		set
		{
			Group_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MountainBattleNodeType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<IntPair> Battle => Battle_;

	[DebuggerNonUserCode]
	public RepeatedField<IntPair> BattleAssists => BattleAssists_;

	[DebuggerNonUserCode]
	public RepeatedField<IntPair> BattlelPower => BattlelPower_;

	[DebuggerNonUserCode]
	public int TriggerRatio
	{
		get
		{
			return TriggerRatio_;
		}
		set
		{
			TriggerRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AngryAssistId
	{
		get
		{
			return AngryAssistId_;
		}
		set
		{
			AngryAssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogEvent
	{
		get
		{
			return DialogEvent_;
		}
		set
		{
			DialogEvent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogBeforeId
	{
		get
		{
			return DialogBeforeId_;
		}
		set
		{
			DialogBeforeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogAfterId
	{
		get
		{
			return DialogAfterId_;
		}
		set
		{
			DialogAfterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerExpReward
	{
		get
		{
			return PlayerExpReward_;
		}
		set
		{
			PlayerExpReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharExpReward
	{
		get
		{
			return CharExpReward_;
		}
		set
		{
			CharExpReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnergySuccess
	{
		get
		{
			return EnergySuccess_;
		}
		set
		{
			EnergySuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnergyFail
	{
		get
		{
			return EnergyFail_;
		}
		set
		{
			EnergyFail_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterID
	{
		get
		{
			return CharacterID_;
		}
		set
		{
			CharacterID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ModelId
	{
		get
		{
			return ModelId_;
		}
		set
		{
			ModelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MountainBattleGateType GateType
	{
		get
		{
			return GateType_;
		}
		set
		{
			GateType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogExtortSuccess
	{
		get
		{
			return DialogExtortSuccess_;
		}
		set
		{
			DialogExtortSuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogExtortFail
	{
		get
		{
			return DialogExtortFail_;
		}
		set
		{
			DialogExtortFail_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogRunAway
	{
		get
		{
			return DialogRunAway_;
		}
		set
		{
			DialogRunAway_ = value;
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

	public static List<ConfigDataMountainBattleInfo> GetInfos(int _1, MountainBattleNodeType _1)
	{
		if (!MountainId2BattleInfos.ContainsKey(_1))
		{
			return null;
		}
		if (!MountainId2BattleInfos.get_Item(_1).ContainsKey(_1))
		{
			return null;
		}
		return MountainId2BattleInfos.get_Item(_1).get_Item(_1);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainBattleInfo(ConfigDataMountainBattleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Group_ = _1.Group_;
		Type_ = _1.Type_;
		Battle_ = _1.Battle_.Clone();
		BattleAssists_ = _1.BattleAssists_.Clone();
		BattlelPower_ = _1.BattlelPower_.Clone();
		TriggerRatio_ = _1.TriggerRatio_;
		AngryAssistId_ = _1.AngryAssistId_;
		DialogEvent_ = _1.DialogEvent_;
		DialogBeforeId_ = _1.DialogBeforeId_;
		DialogAfterId_ = _1.DialogAfterId_;
		PlayerExpReward_ = _1.PlayerExpReward_;
		CharExpReward_ = _1.CharExpReward_;
		EnergySuccess_ = _1.EnergySuccess_;
		EnergyFail_ = _1.EnergyFail_;
		CharacterID_ = _1.CharacterID_;
		ModelId_ = _1.ModelId_;
		GateType_ = _1.GateType_;
		DialogExtortSuccess_ = _1.DialogExtortSuccess_;
		DialogExtortFail_ = _1.DialogExtortFail_;
		DialogRunAway_ = _1.DialogRunAway_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainBattleInfo Clone()
	{
		return new ConfigDataMountainBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMountainBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMountainBattleInfo _1)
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
		if (Group != _1.Group)
		{
			return false;
		}
		if (Type != _1.Type)
		{
			return false;
		}
		if (!Battle_.Equals(_1.Battle_))
		{
			return false;
		}
		if (!BattleAssists_.Equals(_1.BattleAssists_))
		{
			return false;
		}
		if (!BattlelPower_.Equals(_1.BattlelPower_))
		{
			return false;
		}
		if (TriggerRatio != _1.TriggerRatio)
		{
			return false;
		}
		if (AngryAssistId != _1.AngryAssistId)
		{
			return false;
		}
		if (DialogEvent != _1.DialogEvent)
		{
			return false;
		}
		if (DialogBeforeId != _1.DialogBeforeId)
		{
			return false;
		}
		if (DialogAfterId != _1.DialogAfterId)
		{
			return false;
		}
		if (PlayerExpReward != _1.PlayerExpReward)
		{
			return false;
		}
		if (CharExpReward != _1.CharExpReward)
		{
			return false;
		}
		if (EnergySuccess != _1.EnergySuccess)
		{
			return false;
		}
		if (EnergyFail != _1.EnergyFail)
		{
			return false;
		}
		if (CharacterID != _1.CharacterID)
		{
			return false;
		}
		if (ModelId != _1.ModelId)
		{
			return false;
		}
		if (GateType != _1.GateType)
		{
			return false;
		}
		if (DialogExtortSuccess != _1.DialogExtortSuccess)
		{
			return false;
		}
		if (DialogExtortFail != _1.DialogExtortFail)
		{
			return false;
		}
		if (DialogRunAway != _1.DialogRunAway)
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
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
		}
		if (Type != MountainBattleNodeType.MountainBattleNodeType_Unknow)
		{
			num ^= Type.GetHashCode();
		}
		num ^= Battle_.GetHashCode();
		num ^= BattleAssists_.GetHashCode();
		num ^= BattlelPower_.GetHashCode();
		if (TriggerRatio != 0)
		{
			num ^= TriggerRatio.GetHashCode();
		}
		if (AngryAssistId != 0)
		{
			num ^= AngryAssistId.GetHashCode();
		}
		if (DialogEvent != 0)
		{
			num ^= DialogEvent.GetHashCode();
		}
		if (DialogBeforeId != 0)
		{
			num ^= DialogBeforeId.GetHashCode();
		}
		if (DialogAfterId != 0)
		{
			num ^= DialogAfterId.GetHashCode();
		}
		if (PlayerExpReward != 0)
		{
			num ^= PlayerExpReward.GetHashCode();
		}
		if (CharExpReward != 0)
		{
			num ^= CharExpReward.GetHashCode();
		}
		if (EnergySuccess != 0)
		{
			num ^= EnergySuccess.GetHashCode();
		}
		if (EnergyFail != 0)
		{
			num ^= EnergyFail.GetHashCode();
		}
		if (CharacterID != 0)
		{
			num ^= CharacterID.GetHashCode();
		}
		if (ModelId != 0)
		{
			num ^= ModelId.GetHashCode();
		}
		if (GateType != MountainBattleGateType.MountainBattleGateType_Unknow)
		{
			num ^= GateType.GetHashCode();
		}
		if (DialogExtortSuccess != 0)
		{
			num ^= DialogExtortSuccess.GetHashCode();
		}
		if (DialogExtortFail != 0)
		{
			num ^= DialogExtortFail.GetHashCode();
		}
		if (DialogRunAway != 0)
		{
			num ^= DialogRunAway.GetHashCode();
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
		if (Group != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Group);
		}
		if (Type != MountainBattleNodeType.MountainBattleNodeType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)Type);
		}
		Battle_.WriteTo(_1, _repeated_Battle_codec);
		BattleAssists_.WriteTo(_1, _repeated_BattleAssists_codec);
		BattlelPower_.WriteTo(_1, _repeated_BattlelPower_codec);
		if (TriggerRatio != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(TriggerRatio);
		}
		if (AngryAssistId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(AngryAssistId);
		}
		if (DialogEvent != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(DialogEvent);
		}
		if (DialogBeforeId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(DialogAfterId);
		}
		if (PlayerExpReward != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(PlayerExpReward);
		}
		if (CharExpReward != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(CharExpReward);
		}
		if (EnergySuccess != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(EnergySuccess);
		}
		if (EnergyFail != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(EnergyFail);
		}
		if (CharacterID != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(CharacterID);
		}
		if (ModelId != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(ModelId);
		}
		if (GateType != MountainBattleGateType.MountainBattleGateType_Unknow)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteEnum((int)GateType);
		}
		if (DialogExtortSuccess != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(DialogExtortSuccess);
		}
		if (DialogExtortFail != 0)
		{
			_1.WriteRawTag(168, 1);
			_1.WriteInt32(DialogExtortFail);
		}
		if (DialogRunAway != 0)
		{
			_1.WriteRawTag(176, 1);
			_1.WriteInt32(DialogRunAway);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(186, 1);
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
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		if (Type != MountainBattleNodeType.MountainBattleNodeType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		num += Battle_.CalculateSize(_repeated_Battle_codec);
		num += BattleAssists_.CalculateSize(_repeated_BattleAssists_codec);
		num += BattlelPower_.CalculateSize(_repeated_BattlelPower_codec);
		if (TriggerRatio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TriggerRatio);
		}
		if (AngryAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AngryAssistId);
		}
		if (DialogEvent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogEvent);
		}
		if (DialogBeforeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogAfterId);
		}
		if (PlayerExpReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExpReward);
		}
		if (CharExpReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharExpReward);
		}
		if (EnergySuccess != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergySuccess);
		}
		if (EnergyFail != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EnergyFail);
		}
		if (CharacterID != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CharacterID);
		}
		if (ModelId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ModelId);
		}
		if (GateType != MountainBattleGateType.MountainBattleGateType_Unknow)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)GateType);
		}
		if (DialogExtortSuccess != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DialogExtortSuccess);
		}
		if (DialogExtortFail != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DialogExtortFail);
		}
		if (DialogRunAway != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DialogRunAway);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMountainBattleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Group != 0)
		{
			Group = _1.Group;
		}
		if (_1.Type != MountainBattleNodeType.MountainBattleNodeType_Unknow)
		{
			Type = _1.Type;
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
		if (BattleAssists_ == CommonFields.DefaultIntPairs)
		{
			BattleAssists_ = CommonFields.TempIntPairs;
			BattleAssists_.Add(_1.BattleAssists_);
			if (BattleAssists_.Count != 0)
			{
				CommonFields.TempIntPairs = new RepeatedField<IntPair>();
			}
			else
			{
				BattleAssists_ = CommonFields.DefaultIntPairs;
			}
		}
		else
		{
			BattleAssists_.Add(_1.BattleAssists_);
		}
		if (BattlelPower_ == CommonFields.DefaultIntPairs)
		{
			BattlelPower_ = CommonFields.TempIntPairs;
			BattlelPower_.Add(_1.BattlelPower_);
			if (BattlelPower_.Count != 0)
			{
				CommonFields.TempIntPairs = new RepeatedField<IntPair>();
			}
			else
			{
				BattlelPower_ = CommonFields.DefaultIntPairs;
			}
		}
		else
		{
			BattlelPower_.Add(_1.BattlelPower_);
		}
		if (_1.TriggerRatio != 0)
		{
			TriggerRatio = _1.TriggerRatio;
		}
		if (_1.AngryAssistId != 0)
		{
			AngryAssistId = _1.AngryAssistId;
		}
		if (_1.DialogEvent != 0)
		{
			DialogEvent = _1.DialogEvent;
		}
		if (_1.DialogBeforeId != 0)
		{
			DialogBeforeId = _1.DialogBeforeId;
		}
		if (_1.DialogAfterId != 0)
		{
			DialogAfterId = _1.DialogAfterId;
		}
		if (_1.PlayerExpReward != 0)
		{
			PlayerExpReward = _1.PlayerExpReward;
		}
		if (_1.CharExpReward != 0)
		{
			CharExpReward = _1.CharExpReward;
		}
		if (_1.EnergySuccess != 0)
		{
			EnergySuccess = _1.EnergySuccess;
		}
		if (_1.EnergyFail != 0)
		{
			EnergyFail = _1.EnergyFail;
		}
		if (_1.CharacterID != 0)
		{
			CharacterID = _1.CharacterID;
		}
		if (_1.ModelId != 0)
		{
			ModelId = _1.ModelId;
		}
		if (_1.GateType != MountainBattleGateType.MountainBattleGateType_Unknow)
		{
			GateType = _1.GateType;
		}
		if (_1.DialogExtortSuccess != 0)
		{
			DialogExtortSuccess = _1.DialogExtortSuccess;
		}
		if (_1.DialogExtortFail != 0)
		{
			DialogExtortFail = _1.DialogExtortFail;
		}
		if (_1.DialogRunAway != 0)
		{
			DialogRunAway = _1.DialogRunAway;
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
				Group = _1.ReadInt32();
				break;
			case 32u:
				Type_ = (MountainBattleNodeType)_1.ReadEnum();
				break;
			case 42u:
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
			case 50u:
				if (BattleAssists_ == CommonFields.DefaultIntPairs)
				{
					BattleAssists_ = CommonFields.TempIntPairs;
					BattleAssists_.AddEntriesFrom(_1, _repeated_BattleAssists_codec);
					if (BattleAssists_.Count != 0)
					{
						CommonFields.TempIntPairs = new RepeatedField<IntPair>();
					}
					else
					{
						BattleAssists_ = CommonFields.DefaultIntPairs;
					}
				}
				else
				{
					BattleAssists_.AddEntriesFrom(_1, _repeated_BattleAssists_codec);
				}
				break;
			case 58u:
				if (BattlelPower_ == CommonFields.DefaultIntPairs)
				{
					BattlelPower_ = CommonFields.TempIntPairs;
					BattlelPower_.AddEntriesFrom(_1, _repeated_BattlelPower_codec);
					if (BattlelPower_.Count != 0)
					{
						CommonFields.TempIntPairs = new RepeatedField<IntPair>();
					}
					else
					{
						BattlelPower_ = CommonFields.DefaultIntPairs;
					}
				}
				else
				{
					BattlelPower_.AddEntriesFrom(_1, _repeated_BattlelPower_codec);
				}
				break;
			case 64u:
				TriggerRatio = _1.ReadInt32();
				break;
			case 72u:
				AngryAssistId = _1.ReadInt32();
				break;
			case 80u:
				DialogEvent = _1.ReadInt32();
				break;
			case 88u:
				DialogBeforeId = _1.ReadInt32();
				break;
			case 96u:
				DialogAfterId = _1.ReadInt32();
				break;
			case 104u:
				PlayerExpReward = _1.ReadInt32();
				break;
			case 112u:
				CharExpReward = _1.ReadInt32();
				break;
			case 120u:
				EnergySuccess = _1.ReadInt32();
				break;
			case 128u:
				EnergyFail = _1.ReadInt32();
				break;
			case 136u:
				CharacterID = _1.ReadInt32();
				break;
			case 144u:
				ModelId = _1.ReadInt32();
				break;
			case 152u:
				GateType_ = (MountainBattleGateType)_1.ReadEnum();
				break;
			case 160u:
				DialogExtortSuccess = _1.ReadInt32();
				break;
			case 168u:
				DialogExtortFail = _1.ReadInt32();
				break;
			case 176u:
				DialogRunAway = _1.ReadInt32();
				break;
			case 186u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
