using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDivineWeaponBattleInfo : IMessage<ConfigDataDivineWeaponBattleInfo>, IMessage, IEquatable<ConfigDataDivineWeaponBattleInfo>, IDeepCloneable<ConfigDataDivineWeaponBattleInfo>
{
	private static readonly MessageParser<ConfigDataDivineWeaponBattleInfo> _parser = new MessageParser<ConfigDataDivineWeaponBattleInfo>(() => new ConfigDataDivineWeaponBattleInfo());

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

	public const int MinMapFieldNumber = 7;

	private string MinMap_ = "";

	public const int NameStrKeyFieldNumber = 8;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 9;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDivineWeaponBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDivineWeaponBattleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MinMap
	{
		get
		{
			return MinMap_;
		}
		set
		{
			MinMap_ = ProtoPreconditions.CheckNotNull(value, "value");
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

	[DebuggerNonUserCode]
	public ConfigDataDivineWeaponBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDivineWeaponBattleInfo(ConfigDataDivineWeaponBattleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BattleSceneId_ = _1.BattleSceneId_;
		PlayerExpReward_ = _1.PlayerExpReward_;
		CharExpReward_ = _1.CharExpReward_;
		EnergySuccess_ = _1.EnergySuccess_;
		MinMap_ = _1.MinMap_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDivineWeaponBattleInfo Clone()
	{
		return new ConfigDataDivineWeaponBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDivineWeaponBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDivineWeaponBattleInfo _1)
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
		if (MinMap != _1.MinMap)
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
		if (MinMap.Length != 0)
		{
			num ^= MinMap.GetHashCode();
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
		if (MinMap.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(MinMap);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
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
		if (MinMap.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MinMap);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDivineWeaponBattleInfo _1)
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
			if (_1.MinMap.Length != 0)
			{
				MinMap = _1.MinMap;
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
			case 58u:
				MinMap = string.Intern(_1.ReadString());
				break;
			case 66u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 74u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
