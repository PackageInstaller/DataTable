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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerBattleEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerBattleEventInfo(ConfigDataClimbTowerBattleEventInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BattleSceneId_ = p1.BattleSceneId_;
		PlayerExpReward_ = p1.PlayerExpReward_;
		CharExpReward_ = p1.CharExpReward_;
		EnergySuccess_ = p1.EnergySuccess_;
		FirstReward_ = p1.FirstReward_;
		NormalReward_ = p1.NormalReward_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerBattleEventInfo Clone()
	{
		return new ConfigDataClimbTowerBattleEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataClimbTowerBattleEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerBattleEventInfo p1)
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
		if (BattleSceneId != p1.BattleSceneId)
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
		if (FirstReward != p1.FirstReward)
		{
			return false;
		}
		if (NormalReward != p1.NormalReward)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleSceneId);
		}
		if (PlayerExpReward != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(PlayerExpReward);
		}
		if (CharExpReward != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CharExpReward);
		}
		if (EnergySuccess != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(EnergySuccess);
		}
		if (FirstReward != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(FirstReward);
		}
		if (NormalReward != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(NormalReward);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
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
	public void MergeFrom(ConfigDataClimbTowerBattleEventInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BattleSceneId != 0)
			{
				BattleSceneId = p1.BattleSceneId;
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
			if (p1.FirstReward != 0)
			{
				FirstReward = p1.FirstReward;
			}
			if (p1.NormalReward != 0)
			{
				NormalReward = p1.NormalReward;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				BattleSceneId = p1.ReadInt32();
				break;
			case 32u:
				PlayerExpReward = p1.ReadInt32();
				break;
			case 40u:
				CharExpReward = p1.ReadInt32();
				break;
			case 48u:
				EnergySuccess = p1.ReadInt32();
				break;
			case 56u:
				FirstReward = p1.ReadInt32();
				break;
			case 64u:
				NormalReward = p1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
