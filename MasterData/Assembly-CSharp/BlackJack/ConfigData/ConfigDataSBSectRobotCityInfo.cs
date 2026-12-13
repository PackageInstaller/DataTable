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
	public ConfigDataSBSectRobotCityInfo(ConfigDataSBSectRobotCityInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CityID_ = _1.CityID_;
		Level_ = _1.Level_;
		Strategy_ = _1.Strategy_;
		BattleAssistId_ = _1.BattleAssistId_;
		RobotBattlePower_ = _1.RobotBattlePower_.Clone();
		CharInfos_ = _1.CharInfos_.Clone();
		OrganInfos_ = _1.OrganInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectRobotCityInfo Clone()
	{
		return new ConfigDataSBSectRobotCityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSectRobotCityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectRobotCityInfo _1)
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
		if (CityID != _1.CityID)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Strategy != _1.Strategy)
		{
			return false;
		}
		if (BattleAssistId != _1.BattleAssistId)
		{
			return false;
		}
		if (!RobotBattlePower_.Equals(_1.RobotBattlePower_))
		{
			return false;
		}
		if (!CharInfos_.Equals(_1.CharInfos_))
		{
			return false;
		}
		if (!OrganInfos_.Equals(_1.OrganInfos_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CityID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CityID);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Level);
		}
		if (Strategy != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Strategy);
		}
		if (BattleAssistId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BattleAssistId);
		}
		RobotBattlePower_.WriteTo(_1, _repeated_RobotBattlePower_codec);
		CharInfos_.WriteTo(_1, _repeated_CharInfos_codec);
		OrganInfos_.WriteTo(_1, _repeated_OrganInfos_codec);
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
	public void MergeFrom(ConfigDataSBSectRobotCityInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CityID != 0)
		{
			CityID = _1.CityID;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.Strategy != 0)
		{
			Strategy = _1.Strategy;
		}
		if (_1.BattleAssistId != 0)
		{
			BattleAssistId = _1.BattleAssistId;
		}
		if (RobotBattlePower_ == CommonFields.DefaultLevelPowers)
		{
			RobotBattlePower_ = CommonFields.TempLevelPowers;
			RobotBattlePower_.Add(_1.RobotBattlePower_);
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
			RobotBattlePower_.Add(_1.RobotBattlePower_);
		}
		if (CharInfos_ == CommonFields.DefaultDefenceActorInfos)
		{
			CharInfos_ = CommonFields.TempDefenceActorInfos;
			CharInfos_.Add(_1.CharInfos_);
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
			CharInfos_.Add(_1.CharInfos_);
		}
		if (OrganInfos_ == CommonFields.DefaultDefenceOrganInfos)
		{
			OrganInfos_ = CommonFields.TempDefenceOrganInfos;
			OrganInfos_.Add(_1.OrganInfos_);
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
			OrganInfos_.Add(_1.OrganInfos_);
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
				CityID = _1.ReadInt32();
				break;
			case 32u:
				Level = _1.ReadInt32();
				break;
			case 40u:
				Strategy = _1.ReadInt32();
				break;
			case 48u:
				BattleAssistId = _1.ReadInt32();
				break;
			case 58u:
				if (RobotBattlePower_ == CommonFields.DefaultLevelPowers)
				{
					RobotBattlePower_ = CommonFields.TempLevelPowers;
					RobotBattlePower_.AddEntriesFrom(_1, _repeated_RobotBattlePower_codec);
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
					RobotBattlePower_.AddEntriesFrom(_1, _repeated_RobotBattlePower_codec);
				}
				break;
			case 66u:
				if (CharInfos_ == CommonFields.DefaultDefenceActorInfos)
				{
					CharInfos_ = CommonFields.TempDefenceActorInfos;
					CharInfos_.AddEntriesFrom(_1, _repeated_CharInfos_codec);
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
					CharInfos_.AddEntriesFrom(_1, _repeated_CharInfos_codec);
				}
				break;
			case 74u:
				if (OrganInfos_ == CommonFields.DefaultDefenceOrganInfos)
				{
					OrganInfos_ = CommonFields.TempDefenceOrganInfos;
					OrganInfos_.AddEntriesFrom(_1, _repeated_OrganInfos_codec);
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
					OrganInfos_.AddEntriesFrom(_1, _repeated_OrganInfos_codec);
				}
				break;
			}
		}
	}
}
