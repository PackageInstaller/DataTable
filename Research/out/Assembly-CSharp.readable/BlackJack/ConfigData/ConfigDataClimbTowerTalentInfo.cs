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

	public string EffectDesc => ConfigDataUtils._0024Shb(EffectDescStrKey);

	public static void AddId2Type(ClimbTowerTalentType p1, ConfigDataClimbTowerTalentInfo p2)
	{
		if (!m_talentType2Config.TryGetValue(p1, out var value))
		{
			value = new List<ConfigDataClimbTowerTalentInfo>();
			m_talentType2Config.Add(p1, value);
		}
		value.Add(p2);
	}

	public static List<ConfigDataClimbTowerTalentInfo> GetTalentByType(ClimbTowerTalentType p1)
	{
		m_talentType2Config.TryGetValue(p1, out var value);
		return value;
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTalentInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTalentInfo(ConfigDataClimbTowerTalentInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NextID_ = p1.NextID_;
		UsedTalentPoints_ = p1.UsedTalentPoints_;
		NeedTalentPoints_ = p1.NeedTalentPoints_;
		EffectType_ = p1.EffectType_;
		EffectParam_ = p1.EffectParam_.Clone();
		EffectDescStrKey_ = p1.EffectDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTalentInfo Clone()
	{
		return new ConfigDataClimbTowerTalentInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataClimbTowerTalentInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerTalentInfo p1)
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
		if (NextID != p1.NextID)
		{
			return false;
		}
		if (UsedTalentPoints != p1.UsedTalentPoints)
		{
			return false;
		}
		if (NeedTalentPoints != p1.NeedTalentPoints)
		{
			return false;
		}
		if (EffectType != p1.EffectType)
		{
			return false;
		}
		if (!EffectParam_.Equals(p1.EffectParam_))
		{
			return false;
		}
		if (EffectDescStrKey != p1.EffectDescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (NextID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NextID);
		}
		if (UsedTalentPoints != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(UsedTalentPoints);
		}
		if (NeedTalentPoints != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(NeedTalentPoints);
		}
		if (EffectType != ClimbTowerTalentType.ClimbTowerTalentType_Unknow)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)EffectType);
		}
		EffectParam_.WriteTo(p1, _repeated_EffectParam_codec);
		if (EffectDescStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(EffectDescStrKey);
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
	public void MergeFrom(ConfigDataClimbTowerTalentInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.NextID != 0)
		{
			NextID = p1.NextID;
		}
		if (p1.UsedTalentPoints != 0)
		{
			UsedTalentPoints = p1.UsedTalentPoints;
		}
		if (p1.NeedTalentPoints != 0)
		{
			NeedTalentPoints = p1.NeedTalentPoints;
		}
		if (p1.EffectType != ClimbTowerTalentType.ClimbTowerTalentType_Unknow)
		{
			EffectType = p1.EffectType;
		}
		if (EffectParam_ == CommonFields.DefaultClimbTowerTalentEffectParams)
		{
			EffectParam_ = CommonFields.TempClimbTowerTalentEffectParams;
			EffectParam_.Add(p1.EffectParam_);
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
			EffectParam_.Add(p1.EffectParam_);
		}
		if (p1.EffectDescStrKey.Length != 0)
		{
			EffectDescStrKey = p1.EffectDescStrKey;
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
				NextID = p1.ReadInt32();
				break;
			case 32u:
				UsedTalentPoints = p1.ReadInt32();
				break;
			case 40u:
				NeedTalentPoints = p1.ReadInt32();
				break;
			case 48u:
				EffectType_ = (ClimbTowerTalentType)p1.ReadEnum();
				break;
			case 58u:
				if (EffectParam_ == CommonFields.DefaultClimbTowerTalentEffectParams)
				{
					EffectParam_ = CommonFields.TempClimbTowerTalentEffectParams;
					EffectParam_.AddEntriesFrom(p1, _repeated_EffectParam_codec);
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
					EffectParam_.AddEntriesFrom(p1, _repeated_EffectParam_codec);
				}
				break;
			case 66u:
				EffectDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
