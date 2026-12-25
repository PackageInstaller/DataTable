using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectRobotCityInfo : IMessage<ConfigDataSBSectRobotCityInfo>, IMessage, IEquatable<ConfigDataSBSectRobotCityInfo>, IDeepCloneable<ConfigDataSBSectRobotCityInfo>
{
	private static readonly MessageParser<ConfigDataSBSectRobotCityInfo> _parser = new MessageParser<ConfigDataSBSectRobotCityInfo>(() => new ConfigDataSBSectRobotCityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CityIDFieldNumber = 3;

	private int CityID_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int StrategyFieldNumber = 5;

	private int Strategy_;

	public const int BattleAssistIdFieldNumber = 6;

	private int BattleAssistId_;

	public const int RobotBattlePowerFieldNumber = 7;

	private static readonly FieldCodec<LevelPower> _repeated_RobotBattlePower_codec = FieldCodec.ForMessage(58u, LevelPower.Parser);

	private RepeatedField<LevelPower> RobotBattlePower_ = CommonFields.DefaultLevelPowers;

	public const int CharInfosFieldNumber = 8;

	private static readonly FieldCodec<DefenceActorInfo> _repeated_CharInfos_codec = FieldCodec.ForMessage(66u, DefenceActorInfo.Parser);

	private RepeatedField<DefenceActorInfo> CharInfos_ = CommonFields.DefaultDefenceActorInfos;

	public const int OrganInfosFieldNumber = 9;

	private static readonly FieldCodec<DefenceOrganInfo> _repeated_OrganInfos_codec = FieldCodec.ForMessage(74u, DefenceOrganInfo.Parser);

	private RepeatedField<DefenceOrganInfo> OrganInfos_ = CommonFields.DefaultDefenceOrganInfos;

	public Dictionary<int, int> LevelBattlePowers { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectRobotCityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectRobotCityInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CityID
	{
		get
		{
			return CityID_;
		}
		set
		{
			CityID_ = value;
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
	public int Strategy
	{
		get
		{
			return Strategy_;
		}
		set
		{
			Strategy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleAssistId
	{
		get
		{
			return BattleAssistId_;
		}
		set
		{
			BattleAssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<LevelPower> RobotBattlePower => RobotBattlePower_;

	[DebuggerNonUserCode]
	public RepeatedField<DefenceActorInfo> CharInfos => CharInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<DefenceOrganInfo> OrganInfos => OrganInfos_;

	[DebuggerNonUserCode]
	public ConfigDataSBSectRobotCityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectRobotCityInfo(ConfigDataSBSectRobotCityInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CityID_ = p1.CityID_;
		Level_ = p1.Level_;
		Strategy_ = p1.Strategy_;
		BattleAssistId_ = p1.BattleAssistId_;
		RobotBattlePower_ = p1.RobotBattlePower_.Clone();
		CharInfos_ = p1.CharInfos_.Clone();
		OrganInfos_ = p1.OrganInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectRobotCityInfo Clone()
	{
		return new ConfigDataSBSectRobotCityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSBSectRobotCityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectRobotCityInfo p1)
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
		if (CityID != p1.CityID)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (Strategy != p1.Strategy)
		{
			return false;
		}
		if (BattleAssistId != p1.BattleAssistId)
		{
			return false;
		}
		if (!RobotBattlePower_.Equals(p1.RobotBattlePower_))
		{
			return false;
		}
		if (!CharInfos_.Equals(p1.CharInfos_))
		{
			return false;
		}
		if (!OrganInfos_.Equals(p1.OrganInfos_))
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
		if (CityID != 0)
		{
			num ^= CityID.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Strategy != 0)
		{
			num ^= Strategy.GetHashCode();
		}
		if (BattleAssistId != 0)
		{
			num ^= BattleAssistId.GetHashCode();
		}
		num ^= RobotBattlePower_.GetHashCode();
		num ^= CharInfos_.GetHashCode();
		num ^= OrganInfos_.GetHashCode();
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
		if (CityID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CityID);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Level);
		}
		if (Strategy != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Strategy);
		}
		if (BattleAssistId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BattleAssistId);
		}
		RobotBattlePower_.WriteTo(p1, _repeated_RobotBattlePower_codec);
		CharInfos_.WriteTo(p1, _repeated_CharInfos_codec);
		OrganInfos_.WriteTo(p1, _repeated_OrganInfos_codec);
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
		if (CityID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityID);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Strategy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Strategy);
		}
		if (BattleAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleAssistId);
		}
		num += RobotBattlePower_.CalculateSize(_repeated_RobotBattlePower_codec);
		num += CharInfos_.CalculateSize(_repeated_CharInfos_codec);
		num += OrganInfos_.CalculateSize(_repeated_OrganInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectRobotCityInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CityID != 0)
		{
			CityID = p1.CityID;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.Strategy != 0)
		{
			Strategy = p1.Strategy;
		}
		if (p1.BattleAssistId != 0)
		{
			BattleAssistId = p1.BattleAssistId;
		}
		if (RobotBattlePower_ == CommonFields.DefaultLevelPowers)
		{
			RobotBattlePower_ = CommonFields.TempLevelPowers;
			RobotBattlePower_.Add(p1.RobotBattlePower_);
			if (RobotBattlePower_.Count != 0)
			{
				CommonFields.TempLevelPowers = new RepeatedField<LevelPower>();
			}
			else
			{
				RobotBattlePower_ = CommonFields.DefaultLevelPowers;
			}
		}
		else
		{
			RobotBattlePower_.Add(p1.RobotBattlePower_);
		}
		if (CharInfos_ == CommonFields.DefaultDefenceActorInfos)
		{
			CharInfos_ = CommonFields.TempDefenceActorInfos;
			CharInfos_.Add(p1.CharInfos_);
			if (CharInfos_.Count != 0)
			{
				CommonFields.TempDefenceActorInfos = new RepeatedField<DefenceActorInfo>();
			}
			else
			{
				CharInfos_ = CommonFields.DefaultDefenceActorInfos;
			}
		}
		else
		{
			CharInfos_.Add(p1.CharInfos_);
		}
		if (OrganInfos_ == CommonFields.DefaultDefenceOrganInfos)
		{
			OrganInfos_ = CommonFields.TempDefenceOrganInfos;
			OrganInfos_.Add(p1.OrganInfos_);
			if (OrganInfos_.Count != 0)
			{
				CommonFields.TempDefenceOrganInfos = new RepeatedField<DefenceOrganInfo>();
			}
			else
			{
				OrganInfos_ = CommonFields.DefaultDefenceOrganInfos;
			}
		}
		else
		{
			OrganInfos_.Add(p1.OrganInfos_);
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
				CityID = p1.ReadInt32();
				break;
			case 32u:
				Level = p1.ReadInt32();
				break;
			case 40u:
				Strategy = p1.ReadInt32();
				break;
			case 48u:
				BattleAssistId = p1.ReadInt32();
				break;
			case 58u:
				if (RobotBattlePower_ == CommonFields.DefaultLevelPowers)
				{
					RobotBattlePower_ = CommonFields.TempLevelPowers;
					RobotBattlePower_.AddEntriesFrom(p1, _repeated_RobotBattlePower_codec);
					if (RobotBattlePower_.Count != 0)
					{
						CommonFields.TempLevelPowers = new RepeatedField<LevelPower>();
					}
					else
					{
						RobotBattlePower_ = CommonFields.DefaultLevelPowers;
					}
				}
				else
				{
					RobotBattlePower_.AddEntriesFrom(p1, _repeated_RobotBattlePower_codec);
				}
				break;
			case 66u:
				if (CharInfos_ == CommonFields.DefaultDefenceActorInfos)
				{
					CharInfos_ = CommonFields.TempDefenceActorInfos;
					CharInfos_.AddEntriesFrom(p1, _repeated_CharInfos_codec);
					if (CharInfos_.Count != 0)
					{
						CommonFields.TempDefenceActorInfos = new RepeatedField<DefenceActorInfo>();
					}
					else
					{
						CharInfos_ = CommonFields.DefaultDefenceActorInfos;
					}
				}
				else
				{
					CharInfos_.AddEntriesFrom(p1, _repeated_CharInfos_codec);
				}
				break;
			case 74u:
				if (OrganInfos_ == CommonFields.DefaultDefenceOrganInfos)
				{
					OrganInfos_ = CommonFields.TempDefenceOrganInfos;
					OrganInfos_.AddEntriesFrom(p1, _repeated_OrganInfos_codec);
					if (OrganInfos_.Count != 0)
					{
						CommonFields.TempDefenceOrganInfos = new RepeatedField<DefenceOrganInfo>();
					}
					else
					{
						OrganInfos_ = CommonFields.DefaultDefenceOrganInfos;
					}
				}
				else
				{
					OrganInfos_.AddEntriesFrom(p1, _repeated_OrganInfos_codec);
				}
				break;
			}
		}
	}
}
