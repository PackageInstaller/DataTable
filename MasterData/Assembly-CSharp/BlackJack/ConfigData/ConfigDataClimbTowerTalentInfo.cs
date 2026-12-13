using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataClimbTowerTalentInfo : IMessage<ConfigDataClimbTowerTalentInfo>, IMessage, IEquatable<ConfigDataClimbTowerTalentInfo>, IDeepCloneable<ConfigDataClimbTowerTalentInfo>
{
	public static bool AllHasInit = false;

	private static Dictionary<ClimbTowerTalentType, List<ConfigDataClimbTowerTalentInfo>> m_talentType2Config = new Dictionary<ClimbTowerTalentType, List<ConfigDataClimbTowerTalentInfo>>();

	public Dictionary<int, List<int>> m_battleLevel2Triggers = new Dictionary<int, List<int>>();

	private static readonly MessageParser<ConfigDataClimbTowerTalentInfo> _parser = new MessageParser<ConfigDataClimbTowerTalentInfo>(() => new ConfigDataClimbTowerTalentInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NextIDFieldNumber = 3;

	private int NextID_;

	public const int UsedTalentPointsFieldNumber = 4;

	private int UsedTalentPoints_;

	public const int NeedTalentPointsFieldNumber = 5;

	private int NeedTalentPoints_;

	public const int EffectTypeFieldNumber = 6;

	private ClimbTowerTalentType EffectType_;

	public const int EffectParamFieldNumber = 7;

	private static readonly FieldCodec<ClimbTowerTalentEffectParam> _repeated_EffectParam_codec = FieldCodec.ForMessage(58u, ClimbTowerTalentEffectParam.Parser);

	private RepeatedField<ClimbTowerTalentEffectParam> EffectParam_ = CommonFields.DefaultClimbTowerTalentEffectParams;

	public const int EffectDescStrKeyFieldNumber = 8;

	private string EffectDescStrKey_ = "";

	public bool HasInit { get; set; }

	public int PreID { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataClimbTowerTalentInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataClimbTowerTalentInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NextID
	{
		get
		{
			return NextID_;
		}
		set
		{
			NextID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UsedTalentPoints
	{
		get
		{
			return UsedTalentPoints_;
		}
		set
		{
			UsedTalentPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NeedTalentPoints
	{
		get
		{
			return NeedTalentPoints_;
		}
		set
		{
			NeedTalentPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ClimbTowerTalentType EffectType
	{
		get
		{
			return EffectType_;
		}
		set
		{
			EffectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ClimbTowerTalentEffectParam> EffectParam => EffectParam_;

	[DebuggerNonUserCode]
	public string EffectDescStrKey
	{
		get
		{
			return EffectDescStrKey_;
		}
		set
		{
			EffectDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string EffectDesc => ConfigDataUtils._0024MGb(EffectDescStrKey);

	public static void AddId2Type(ClimbTowerTalentType _1, ConfigDataClimbTowerTalentInfo _1)
	{
		if (!m_talentType2Config.TryGetValue(_1, out var value))
		{
			value = new List<ConfigDataClimbTowerTalentInfo>();
			m_talentType2Config.Add(_1, value);
		}
		value.Add(_1);
	}

	public static List<ConfigDataClimbTowerTalentInfo> GetTalentByType(ClimbTowerTalentType _1)
	{
		m_talentType2Config.TryGetValue(_1, out var value);
		return value;
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTalentInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTalentInfo(ConfigDataClimbTowerTalentInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NextID_ = _1.NextID_;
		UsedTalentPoints_ = _1.UsedTalentPoints_;
		NeedTalentPoints_ = _1.NeedTalentPoints_;
		EffectType_ = _1.EffectType_;
		EffectParam_ = _1.EffectParam_.Clone();
		EffectDescStrKey_ = _1.EffectDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTalentInfo Clone()
	{
		return new ConfigDataClimbTowerTalentInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataClimbTowerTalentInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerTalentInfo _1)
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
		if (NextID != _1.NextID)
		{
			return false;
		}
		if (UsedTalentPoints != _1.UsedTalentPoints)
		{
			return false;
		}
		if (NeedTalentPoints != _1.NeedTalentPoints)
		{
			return false;
		}
		if (EffectType != _1.EffectType)
		{
			return false;
		}
		if (!EffectParam_.Equals(_1.EffectParam_))
		{
			return false;
		}
		if (EffectDescStrKey != _1.EffectDescStrKey)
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
		if (NextID != 0)
		{
			num ^= NextID.GetHashCode();
		}
		if (UsedTalentPoints != 0)
		{
			num ^= UsedTalentPoints.GetHashCode();
		}
		if (NeedTalentPoints != 0)
		{
			num ^= NeedTalentPoints.GetHashCode();
		}
		if (EffectType != ClimbTowerTalentType.ClimbTowerTalentType_Unknow)
		{
			num ^= EffectType.GetHashCode();
		}
		num ^= EffectParam_.GetHashCode();
		if (EffectDescStrKey.Length != 0)
		{
			num ^= EffectDescStrKey.GetHashCode();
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
		if (NextID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(NextID);
		}
		if (UsedTalentPoints != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(UsedTalentPoints);
		}
		if (NeedTalentPoints != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(NeedTalentPoints);
		}
		if (EffectType != ClimbTowerTalentType.ClimbTowerTalentType_Unknow)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)EffectType);
		}
		EffectParam_.WriteTo(_1, _repeated_EffectParam_codec);
		if (EffectDescStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(EffectDescStrKey);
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
		if (NextID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextID);
		}
		if (UsedTalentPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UsedTalentPoints);
		}
		if (NeedTalentPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedTalentPoints);
		}
		if (EffectType != ClimbTowerTalentType.ClimbTowerTalentType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EffectType);
		}
		num += EffectParam_.CalculateSize(_repeated_EffectParam_codec);
		if (EffectDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EffectDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataClimbTowerTalentInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.NextID != 0)
		{
			NextID = _1.NextID;
		}
		if (_1.UsedTalentPoints != 0)
		{
			UsedTalentPoints = _1.UsedTalentPoints;
		}
		if (_1.NeedTalentPoints != 0)
		{
			NeedTalentPoints = _1.NeedTalentPoints;
		}
		if (_1.EffectType != ClimbTowerTalentType.ClimbTowerTalentType_Unknow)
		{
			EffectType = _1.EffectType;
		}
		if (EffectParam_ == CommonFields.DefaultClimbTowerTalentEffectParams)
		{
			EffectParam_ = CommonFields.TempClimbTowerTalentEffectParams;
			EffectParam_.Add(_1.EffectParam_);
			if (EffectParam_.Count != 0)
			{
				CommonFields.TempClimbTowerTalentEffectParams = new RepeatedField<ClimbTowerTalentEffectParam>();
			}
			else
			{
				EffectParam_ = CommonFields.DefaultClimbTowerTalentEffectParams;
			}
		}
		else
		{
			EffectParam_.Add(_1.EffectParam_);
		}
		if (_1.EffectDescStrKey.Length != 0)
		{
			EffectDescStrKey = _1.EffectDescStrKey;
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
				NextID = _1.ReadInt32();
				break;
			case 32u:
				UsedTalentPoints = _1.ReadInt32();
				break;
			case 40u:
				NeedTalentPoints = _1.ReadInt32();
				break;
			case 48u:
				EffectType_ = (ClimbTowerTalentType)_1.ReadEnum();
				break;
			case 58u:
				if (EffectParam_ == CommonFields.DefaultClimbTowerTalentEffectParams)
				{
					EffectParam_ = CommonFields.TempClimbTowerTalentEffectParams;
					EffectParam_.AddEntriesFrom(_1, _repeated_EffectParam_codec);
					if (EffectParam_.Count != 0)
					{
						CommonFields.TempClimbTowerTalentEffectParams = new RepeatedField<ClimbTowerTalentEffectParam>();
					}
					else
					{
						EffectParam_ = CommonFields.DefaultClimbTowerTalentEffectParams;
					}
				}
				else
				{
					EffectParam_.AddEntriesFrom(_1, _repeated_EffectParam_codec);
				}
				break;
			case 66u:
				EffectDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
