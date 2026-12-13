using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataClimbTowerBattleEventInfo : IMessage<ConfigDataClimbTowerBattleEventInfo>, IMessage, IEquatable<ConfigDataClimbTowerBattleEventInfo>, IDeepCloneable<ConfigDataClimbTowerBattleEventInfo>
{
	private static readonly MessageParser<ConfigDataClimbTowerBattleEventInfo> _parser = new MessageParser<ConfigDataClimbTowerBattleEventInfo>(() => new ConfigDataClimbTowerBattleEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleSceneIdFieldNumber = 3;

	private int BattleSceneId_;

	public const int PlayerExpRewardFieldNumber = 4;

	private int PlayerExpReward_;

	public const int CharExpRewardFieldNumber = 5;

	private int CharExpReward_;

	public const int EnergySuccessFieldNumber = 6;

	private int EnergySuccess_;

	public const int FirstRewardFieldNumber = 7;

	private int FirstReward_;

	public const int NormalRewardFieldNumber = 8;

	private int NormalReward_;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataClimbTowerBattleEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataClimbTowerBattleEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FirstReward
	{
		get
		{
			return FirstReward_;
		}
		set
		{
			FirstReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NormalReward
	{
		get
		{
			return NormalReward_;
		}
		set
		{
			NormalReward_ = value;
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
	public ConfigDataClimbTowerBattleEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerBattleEventInfo(ConfigDataClimbTowerBattleEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BattleSceneId_ = _1.BattleSceneId_;
		PlayerExpReward_ = _1.PlayerExpReward_;
		CharExpReward_ = _1.CharExpReward_;
		EnergySuccess_ = _1.EnergySuccess_;
		FirstReward_ = _1.FirstReward_;
		NormalReward_ = _1.NormalReward_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerBattleEventInfo Clone()
	{
		return new ConfigDataClimbTowerBattleEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataClimbTowerBattleEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerBattleEventInfo _1)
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
		if (BattleSceneId != _1.BattleSceneId)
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
		if (FirstReward != _1.FirstReward)
		{
			return false;
		}
		if (NormalReward != _1.NormalReward)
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
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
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
		if (FirstReward != 0)
		{
			num ^= FirstReward.GetHashCode();
		}
		if (NormalReward != 0)
		{
			num ^= NormalReward.GetHashCode();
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
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleSceneId);
		}
		if (PlayerExpReward != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(PlayerExpReward);
		}
		if (CharExpReward != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CharExpReward);
		}
		if (EnergySuccess != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(EnergySuccess);
		}
		if (FirstReward != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(FirstReward);
		}
		if (NormalReward != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(NormalReward);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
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
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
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
		if (FirstReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstReward);
		}
		if (NormalReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalReward);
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
	public void MergeFrom(ConfigDataClimbTowerBattleEventInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.BattleSceneId != 0)
			{
				BattleSceneId = _1.BattleSceneId;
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
			if (_1.FirstReward != 0)
			{
				FirstReward = _1.FirstReward;
			}
			if (_1.NormalReward != 0)
			{
				NormalReward = _1.NormalReward;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				BattleSceneId = _1.ReadInt32();
				break;
			case 32u:
				PlayerExpReward = _1.ReadInt32();
				break;
			case 40u:
				CharExpReward = _1.ReadInt32();
				break;
			case 48u:
				EnergySuccess = _1.ReadInt32();
				break;
			case 56u:
				FirstReward = _1.ReadInt32();
				break;
			case 64u:
				NormalReward = _1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
