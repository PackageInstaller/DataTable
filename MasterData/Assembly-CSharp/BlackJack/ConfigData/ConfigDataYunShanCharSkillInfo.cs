using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataYunShanCharSkillInfo : IMessage<ConfigDataYunShanCharSkillInfo>, IMessage, IEquatable<ConfigDataYunShanCharSkillInfo>, IDeepCloneable<ConfigDataYunShanCharSkillInfo>
{
	private static Dictionary<int, List<ConfigDataYunShanCharSkillInfo>> m_charSkillInfo;

	private static readonly MessageParser<ConfigDataYunShanCharSkillInfo> _parser = new MessageParser<ConfigDataYunShanCharSkillInfo>(() => new ConfigDataYunShanCharSkillInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int SkillsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_Skills_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> Skills_ = CommonFields.DefaultInts;

	public const int PassiveSkillsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_PassiveSkills_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> PassiveSkills_ = CommonFields.DefaultInts;

	public const int NewSkillFieldNumber = 7;

	private int NewSkill_;

	public const int NewPassiveSkillFieldNumber = 8;

	private int NewPassiveSkill_;

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataYunShanCharSkillInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataYunShanCharSkillInfoReflection.Descriptor.MessageTypes.get_Item(0);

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

	[DebuggerNonUserCode]
	public int NewSkill
	{
		get
		{
			return NewSkill_;
		}
		set
		{
			NewSkill_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NewPassiveSkill
	{
		get
		{
			return NewPassiveSkill_;
		}
		set
		{
			NewPassiveSkill_ = value;
		}
	}

	public static void SetCharSkill(ConfigDataYunShanCharSkillInfo p1)
	{
		if (m_charSkillInfo == null)
		{
			m_charSkillInfo = new Dictionary<int, List<ConfigDataYunShanCharSkillInfo>>();
		}
		if (!m_charSkillInfo.TryGetValue(p1.CharId, out var value))
		{
			value = new List<ConfigDataYunShanCharSkillInfo>();
			m_charSkillInfo.Add(p1.CharId, value);
		}
		value.Add(p1);
		value.Sort((ConfigDataYunShanCharSkillInfo configDataYunShanCharSkillInfo2, ConfigDataYunShanCharSkillInfo configDataYunShanCharSkillInfo) => configDataYunShanCharSkillInfo.Level - configDataYunShanCharSkillInfo2.Level);
	}

	public static ConfigDataYunShanCharSkillInfo GetCharSkillInfo(int p1, int p2)
	{
		ConfigDataLoader.Instance.GetAllConfigDataYunShanCharSkillInfo();
		if (m_charSkillInfo == null)
		{
			return null;
		}
		if (!m_charSkillInfo.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value.Find((ConfigDataYunShanCharSkillInfo configDataYunShanCharSkillInfo) => configDataYunShanCharSkillInfo.Level <= p2);
	}

	public static void GetCharSkills(int p1, int p2, ref List<int> p3, ref List<int> p4)
	{
		ConfigDataLoader.Instance.GetAllConfigDataYunShanCharSkillInfo();
		if (m_charSkillInfo == null || !m_charSkillInfo.TryGetValue(p1, out var value))
		{
			return;
		}
		ConfigDataYunShanCharSkillInfo configDataYunShanCharSkillInfo = value.Find((ConfigDataYunShanCharSkillInfo configDataYunShanCharSkillInfo2) => configDataYunShanCharSkillInfo2.Level <= p2);
		if (configDataYunShanCharSkillInfo != null)
		{
			if (p3 != null)
			{
				p3.AddRange(configDataYunShanCharSkillInfo.Skills);
			}
			if (p4 != null)
			{
				p4.AddRange(configDataYunShanCharSkillInfo.PassiveSkills);
			}
		}
	}

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
		m_charSkillInfo = null;
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanCharSkillInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanCharSkillInfo(ConfigDataYunShanCharSkillInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharId_ = p1.CharId_;
		Level_ = p1.Level_;
		Skills_ = p1.Skills_.Clone();
		PassiveSkills_ = p1.PassiveSkills_.Clone();
		NewSkill_ = p1.NewSkill_;
		NewPassiveSkill_ = p1.NewPassiveSkill_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanCharSkillInfo Clone()
	{
		return new ConfigDataYunShanCharSkillInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataYunShanCharSkillInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataYunShanCharSkillInfo p1)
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
		if (NewSkill != p1.NewSkill)
		{
			return false;
		}
		if (NewPassiveSkill != p1.NewPassiveSkill)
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
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= Skills_.GetHashCode();
		num ^= PassiveSkills_.GetHashCode();
		if (NewSkill != 0)
		{
			num ^= NewSkill.GetHashCode();
		}
		if (NewPassiveSkill != 0)
		{
			num ^= NewPassiveSkill.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Level);
		}
		Skills_.WriteTo(p1, _repeated_Skills_codec);
		PassiveSkills_.WriteTo(p1, _repeated_PassiveSkills_codec);
		if (NewSkill != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(NewSkill);
		}
		if (NewPassiveSkill != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(NewPassiveSkill);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += Skills_.CalculateSize(_repeated_Skills_codec);
		num += PassiveSkills_.CalculateSize(_repeated_PassiveSkills_codec);
		if (NewSkill != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewSkill);
		}
		if (NewPassiveSkill != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewPassiveSkill);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataYunShanCharSkillInfo p1)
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
		if (p1.NewSkill != 0)
		{
			NewSkill = p1.NewSkill;
		}
		if (p1.NewPassiveSkill != 0)
		{
			NewPassiveSkill = p1.NewPassiveSkill;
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
				Level = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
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
			case 48u:
			case 50u:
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
			case 56u:
				NewSkill = p1.ReadInt32();
				break;
			case 64u:
				NewPassiveSkill = p1.ReadInt32();
				break;
			}
		}
	}
}
