using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFengShenSkillInfo : IMessage<ConfigDataFengShenSkillInfo>, IMessage, IEquatable<ConfigDataFengShenSkillInfo>, IDeepCloneable<ConfigDataFengShenSkillInfo>
{
	private static Dictionary<int, Dictionary<int, List<ConfigDataFengShenSkillInfo>>> m_skillInfos;

	private static readonly MessageParser<ConfigDataFengShenSkillInfo> _parser = new MessageParser<ConfigDataFengShenSkillInfo>(() => new ConfigDataFengShenSkillInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int RoundIdFieldNumber = 4;

	private int RoundId_;

	public const int LevelFieldNumber = 5;

	private int Level_;

	public const int SkillsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_Skills_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> Skills_ = CommonFields.DefaultInts;

	public const int PassiveSkillsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_PassiveSkills_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> PassiveSkills_ = CommonFields.DefaultInts;

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFengShenSkillInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFengShenSkillInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoundId
	{
		get
		{
			return RoundId_;
		}
		set
		{
			RoundId_ = value;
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
	public RepeatedField<int> Skills => Skills_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PassiveSkills => PassiveSkills_;

	public static void SetSkill(ConfigDataFengShenSkillInfo p1)
	{
		if (m_skillInfos == null)
		{
			m_skillInfos = new Dictionary<int, Dictionary<int, List<ConfigDataFengShenSkillInfo>>>();
		}
		if (!m_skillInfos.TryGetValue(p1.RoundId, out var value))
		{
			value = new Dictionary<int, List<ConfigDataFengShenSkillInfo>>();
			m_skillInfos.Add(p1.RoundId, value);
		}
		if (!value.TryGetValue(p1.CharId, out var value2))
		{
			value2 = new List<ConfigDataFengShenSkillInfo>();
			value.Add(p1.CharId, value2);
		}
		value2.Add(p1);
		value2.Sort((ConfigDataFengShenSkillInfo configDataFengShenSkillInfo2, ConfigDataFengShenSkillInfo configDataFengShenSkillInfo) => configDataFengShenSkillInfo.Level - configDataFengShenSkillInfo2.Level);
	}

	public static ConfigDataFengShenSkillInfo GetSkillInfo(int p1, int p2, int p3)
	{
		ConfigDataLoader.Instance.GetAllConfigDataFengShenSkillInfo();
		if (m_skillInfos == null)
		{
			return null;
		}
		if (!m_skillInfos.TryGetValue(p1, out var value))
		{
			return null;
		}
		if (!value.TryGetValue(p2, out var value2))
		{
			return null;
		}
		return value2.Find((ConfigDataFengShenSkillInfo configDataFengShenSkillInfo) => configDataFengShenSkillInfo.Level <= p3);
	}

	public static List<ConfigDataFengShenSkillInfo> GetSkillInfoList(int p1, int p2)
	{
		ConfigDataLoader.Instance.GetAllConfigDataFengShenSkillInfo();
		if (m_skillInfos == null)
		{
			return null;
		}
		if (!m_skillInfos.TryGetValue(p1, out var value))
		{
			return null;
		}
		if (!value.TryGetValue(p2, out var value2))
		{
			return null;
		}
		return value2;
	}

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
		m_skillInfos = null;
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenSkillInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenSkillInfo(ConfigDataFengShenSkillInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharId_ = p1.CharId_;
		RoundId_ = p1.RoundId_;
		Level_ = p1.Level_;
		Skills_ = p1.Skills_.Clone();
		PassiveSkills_ = p1.PassiveSkills_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenSkillInfo Clone()
	{
		return new ConfigDataFengShenSkillInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFengShenSkillInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenSkillInfo p1)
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
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (RoundId != p1.RoundId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (!Skills_.Equals(p1.Skills_))
		{
			return false;
		}
		if (!PassiveSkills_.Equals(p1.PassiveSkills_))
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (RoundId != 0)
		{
			num ^= RoundId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= Skills_.GetHashCode();
		num ^= PassiveSkills_.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharId);
		}
		if (RoundId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RoundId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Level);
		}
		Skills_.WriteTo(p1, _repeated_Skills_codec);
		PassiveSkills_.WriteTo(p1, _repeated_PassiveSkills_codec);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (RoundId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += Skills_.CalculateSize(_repeated_Skills_codec);
		num += PassiveSkills_.CalculateSize(_repeated_PassiveSkills_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFengShenSkillInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		if (p1.RoundId != 0)
		{
			RoundId = p1.RoundId;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (Skills_ == CommonFields.DefaultInts)
		{
			Skills_ = CommonFields.TempInts;
			Skills_.Add(p1.Skills_);
			if (Skills_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Skills_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Skills_.Add(p1.Skills_);
		}
		if (PassiveSkills_ == CommonFields.DefaultInts)
		{
			PassiveSkills_ = CommonFields.TempInts;
			PassiveSkills_.Add(p1.PassiveSkills_);
			if (PassiveSkills_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PassiveSkills_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PassiveSkills_.Add(p1.PassiveSkills_);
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
				CharId = p1.ReadInt32();
				break;
			case 32u:
				RoundId = p1.ReadInt32();
				break;
			case 40u:
				Level = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (Skills_ == CommonFields.DefaultInts)
				{
					Skills_ = CommonFields.TempInts;
					Skills_.AddEntriesFrom(p1, _repeated_Skills_codec);
					if (Skills_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Skills_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Skills_.AddEntriesFrom(p1, _repeated_Skills_codec);
				}
				break;
			case 56u:
			case 58u:
				if (PassiveSkills_ == CommonFields.DefaultInts)
				{
					PassiveSkills_ = CommonFields.TempInts;
					PassiveSkills_.AddEntriesFrom(p1, _repeated_PassiveSkills_codec);
					if (PassiveSkills_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PassiveSkills_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PassiveSkills_.AddEntriesFrom(p1, _repeated_PassiveSkills_codec);
				}
				break;
			}
		}
	}
}
