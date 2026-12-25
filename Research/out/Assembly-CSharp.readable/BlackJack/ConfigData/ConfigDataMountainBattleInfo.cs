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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	public static List<ConfigDataMountainBattleInfo> GetInfos(int p1, MountainBattleNodeType p2)
	{
		if (!MountainId2BattleInfos.ContainsKey(p1))
		{
			return null;
		}
		if (!MountainId2BattleInfos.get_Item(p1).ContainsKey(p2))
		{
			return null;
		}
		return MountainId2BattleInfos.get_Item(p1).get_Item(p2);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainBattleInfo(ConfigDataMountainBattleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Group_ = p1.Group_;
		Type_ = p1.Type_;
		Battle_ = p1.Battle_.Clone();
		BattleAssists_ = p1.BattleAssists_.Clone();
		BattlelPower_ = p1.BattlelPower_.Clone();
		TriggerRatio_ = p1.TriggerRatio_;
		AngryAssistId_ = p1.AngryAssistId_;
		DialogEvent_ = p1.DialogEvent_;
		DialogBeforeId_ = p1.DialogBeforeId_;
		DialogAfterId_ = p1.DialogAfterId_;
		PlayerExpReward_ = p1.PlayerExpReward_;
		CharExpReward_ = p1.CharExpReward_;
		EnergySuccess_ = p1.EnergySuccess_;
		EnergyFail_ = p1.EnergyFail_;
		CharacterID_ = p1.CharacterID_;
		ModelId_ = p1.ModelId_;
		GateType_ = p1.GateType_;
		DialogExtortSuccess_ = p1.DialogExtortSuccess_;
		DialogExtortFail_ = p1.DialogExtortFail_;
		DialogRunAway_ = p1.DialogRunAway_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainBattleInfo Clone()
	{
		return new ConfigDataMountainBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMountainBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMountainBattleInfo p1)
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
		if (Group != p1.Group)
		{
			return false;
		}
		if (Type != p1.Type)
		{
			return false;
		}
		if (!Battle_.Equals(p1.Battle_))
		{
			return false;
		}
		if (!BattleAssists_.Equals(p1.BattleAssists_))
		{
			return false;
		}
		if (!BattlelPower_.Equals(p1.BattlelPower_))
		{
			return false;
		}
		if (TriggerRatio != p1.TriggerRatio)
		{
			return false;
		}
		if (AngryAssistId != p1.AngryAssistId)
		{
			return false;
		}
		if (DialogEvent != p1.DialogEvent)
		{
			return false;
		}
		if (DialogBeforeId != p1.DialogBeforeId)
		{
			return false;
		}
		if (DialogAfterId != p1.DialogAfterId)
		{
			return false;
		}
		if (PlayerExpReward != p1.PlayerExpReward)
		{
			return false;
		}
		if (CharExpReward != p1.CharExpReward)
		{
			return false;
		}
		if (EnergySuccess != p1.EnergySuccess)
		{
			return false;
		}
		if (EnergyFail != p1.EnergyFail)
		{
			return false;
		}
		if (CharacterID != p1.CharacterID)
		{
			return false;
		}
		if (ModelId != p1.ModelId)
		{
			return false;
		}
		if (GateType != p1.GateType)
		{
			return false;
		}
		if (DialogExtortSuccess != p1.DialogExtortSuccess)
		{
			return false;
		}
		if (DialogExtortFail != p1.DialogExtortFail)
		{
			return false;
		}
		if (DialogRunAway != p1.DialogRunAway)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Group != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Group);
		}
		if (Type != MountainBattleNodeType.MountainBattleNodeType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)Type);
		}
		Battle_.WriteTo(p1, _repeated_Battle_codec);
		BattleAssists_.WriteTo(p1, _repeated_BattleAssists_codec);
		BattlelPower_.WriteTo(p1, _repeated_BattlelPower_codec);
		if (TriggerRatio != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(TriggerRatio);
		}
		if (AngryAssistId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(AngryAssistId);
		}
		if (DialogEvent != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(DialogEvent);
		}
		if (DialogBeforeId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(DialogAfterId);
		}
		if (PlayerExpReward != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(PlayerExpReward);
		}
		if (CharExpReward != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(CharExpReward);
		}
		if (EnergySuccess != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(EnergySuccess);
		}
		if (EnergyFail != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(EnergyFail);
		}
		if (CharacterID != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(CharacterID);
		}
		if (ModelId != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(ModelId);
		}
		if (GateType != MountainBattleGateType.MountainBattleGateType_Unknow)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteEnum((int)GateType);
		}
		if (DialogExtortSuccess != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(DialogExtortSuccess);
		}
		if (DialogExtortFail != 0)
		{
			p1.WriteRawTag(168, 1);
			p1.WriteInt32(DialogExtortFail);
		}
		if (DialogRunAway != 0)
		{
			p1.WriteRawTag(176, 1);
			p1.WriteInt32(DialogRunAway);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(186, 1);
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
	public void MergeFrom(ConfigDataMountainBattleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Group != 0)
		{
			Group = p1.Group;
		}
		if (p1.Type != MountainBattleNodeType.MountainBattleNodeType_Unknow)
		{
			Type = p1.Type;
		}
		if (Battle_ == CommonFields.DefaultIntPairs)
		{
			Battle_ = CommonFields.TempIntPairs;
			Battle_.Add(p1.Battle_);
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
			Battle_.Add(p1.Battle_);
		}
		if (BattleAssists_ == CommonFields.DefaultIntPairs)
		{
			BattleAssists_ = CommonFields.TempIntPairs;
			BattleAssists_.Add(p1.BattleAssists_);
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
			BattleAssists_.Add(p1.BattleAssists_);
		}
		if (BattlelPower_ == CommonFields.DefaultIntPairs)
		{
			BattlelPower_ = CommonFields.TempIntPairs;
			BattlelPower_.Add(p1.BattlelPower_);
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
			BattlelPower_.Add(p1.BattlelPower_);
		}
		if (p1.TriggerRatio != 0)
		{
			TriggerRatio = p1.TriggerRatio;
		}
		if (p1.AngryAssistId != 0)
		{
			AngryAssistId = p1.AngryAssistId;
		}
		if (p1.DialogEvent != 0)
		{
			DialogEvent = p1.DialogEvent;
		}
		if (p1.DialogBeforeId != 0)
		{
			DialogBeforeId = p1.DialogBeforeId;
		}
		if (p1.DialogAfterId != 0)
		{
			DialogAfterId = p1.DialogAfterId;
		}
		if (p1.PlayerExpReward != 0)
		{
			PlayerExpReward = p1.PlayerExpReward;
		}
		if (p1.CharExpReward != 0)
		{
			CharExpReward = p1.CharExpReward;
		}
		if (p1.EnergySuccess != 0)
		{
			EnergySuccess = p1.EnergySuccess;
		}
		if (p1.EnergyFail != 0)
		{
			EnergyFail = p1.EnergyFail;
		}
		if (p1.CharacterID != 0)
		{
			CharacterID = p1.CharacterID;
		}
		if (p1.ModelId != 0)
		{
			ModelId = p1.ModelId;
		}
		if (p1.GateType != MountainBattleGateType.MountainBattleGateType_Unknow)
		{
			GateType = p1.GateType;
		}
		if (p1.DialogExtortSuccess != 0)
		{
			DialogExtortSuccess = p1.DialogExtortSuccess;
		}
		if (p1.DialogExtortFail != 0)
		{
			DialogExtortFail = p1.DialogExtortFail;
		}
		if (p1.DialogRunAway != 0)
		{
			DialogRunAway = p1.DialogRunAway;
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
				Group = p1.ReadInt32();
				break;
			case 32u:
				Type_ = (MountainBattleNodeType)p1.ReadEnum();
				break;
			case 42u:
				if (Battle_ == CommonFields.DefaultIntPairs)
				{
					Battle_ = CommonFields.TempIntPairs;
					Battle_.AddEntriesFrom(p1, _repeated_Battle_codec);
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
					Battle_.AddEntriesFrom(p1, _repeated_Battle_codec);
				}
				break;
			case 50u:
				if (BattleAssists_ == CommonFields.DefaultIntPairs)
				{
					BattleAssists_ = CommonFields.TempIntPairs;
					BattleAssists_.AddEntriesFrom(p1, _repeated_BattleAssists_codec);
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
					BattleAssists_.AddEntriesFrom(p1, _repeated_BattleAssists_codec);
				}
				break;
			case 58u:
				if (BattlelPower_ == CommonFields.DefaultIntPairs)
				{
					BattlelPower_ = CommonFields.TempIntPairs;
					BattlelPower_.AddEntriesFrom(p1, _repeated_BattlelPower_codec);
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
					BattlelPower_.AddEntriesFrom(p1, _repeated_BattlelPower_codec);
				}
				break;
			case 64u:
				TriggerRatio = p1.ReadInt32();
				break;
			case 72u:
				AngryAssistId = p1.ReadInt32();
				break;
			case 80u:
				DialogEvent = p1.ReadInt32();
				break;
			case 88u:
				DialogBeforeId = p1.ReadInt32();
				break;
			case 96u:
				DialogAfterId = p1.ReadInt32();
				break;
			case 104u:
				PlayerExpReward = p1.ReadInt32();
				break;
			case 112u:
				CharExpReward = p1.ReadInt32();
				break;
			case 120u:
				EnergySuccess = p1.ReadInt32();
				break;
			case 128u:
				EnergyFail = p1.ReadInt32();
				break;
			case 136u:
				CharacterID = p1.ReadInt32();
				break;
			case 144u:
				ModelId = p1.ReadInt32();
				break;
			case 152u:
				GateType_ = (MountainBattleGateType)p1.ReadEnum();
				break;
			case 160u:
				DialogExtortSuccess = p1.ReadInt32();
				break;
			case 168u:
				DialogExtortFail = p1.ReadInt32();
				break;
			case 176u:
				DialogRunAway = p1.ReadInt32();
				break;
			case 186u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
