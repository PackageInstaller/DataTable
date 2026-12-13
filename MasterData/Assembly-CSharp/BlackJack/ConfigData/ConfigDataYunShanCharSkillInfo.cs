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

	public static void SetCharSkill(ConfigDataYunShanCharSkillInfo _1)
	{
		if (m_charSkillInfo == null)
		{
			m_charSkillInfo = new Dictionary<int, List<ConfigDataYunShanCharSkillInfo>>();
		}
		if (!m_charSkillInfo.TryGetValue(_1.CharId, out var value))
		{
			value = new List<ConfigDataYunShanCharSkillInfo>();
			m_charSkillInfo.Add(_1.CharId, value);
		}
		value.Add(_1);
		value.Sort((ConfigDataYunShanCharSkillInfo configDataYunShanCharSkillInfo2, ConfigDataYunShanCharSkillInfo configDataYunShanCharSkillInfo) => configDataYunShanCharSkillInfo.Level - configDataYunShanCharSkillInfo2.Level);
	}

	public static ConfigDataYunShanCharSkillInfo GetCharSkillInfo(int _1, int _1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataYunShanCharSkillInfo();
		if (m_charSkillInfo == null)
		{
			return null;
		}
		if (!m_charSkillInfo.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value.Find((ConfigDataYunShanCharSkillInfo configDataYunShanCharSkillInfo) => configDataYunShanCharSkillInfo.Level <= _1);
	}

	public static void GetCharSkills(int _1, int _1, ref List<int> _1, ref List<int> _1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataYunShanCharSkillInfo();
		if (m_charSkillInfo == null || !m_charSkillInfo.TryGetValue(_1, out var value))
		{
			return;
		}
		ConfigDataYunShanCharSkillInfo configDataYunShanCharSkillInfo = value.Find((ConfigDataYunShanCharSkillInfo configDataYunShanCharSkillInfo2) => configDataYunShanCharSkillInfo2.Level <= _1);
		if (configDataYunShanCharSkillInfo != null)
		{
			if (_1 != null)
			{
				_1.AddRange(configDataYunShanCharSkillInfo.Skills);
			}
			if (_1 != null)
			{
				_1.AddRange(configDataYunShanCharSkillInfo.PassiveSkills);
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
	public ConfigDataYunShanCharSkillInfo(ConfigDataYunShanCharSkillInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CharId_ = _1.CharId_;
		Level_ = _1.Level_;
		Skills_ = _1.Skills_.Clone();
		PassiveSkills_ = _1.PassiveSkills_.Clone();
		NewSkill_ = _1.NewSkill_;
		NewPassiveSkill_ = _1.NewPassiveSkill_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanCharSkillInfo Clone()
	{
		return new ConfigDataYunShanCharSkillInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataYunShanCharSkillInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataYunShanCharSkillInfo _1)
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
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (!Skills_.Equals(_1.Skills_))
		{
			return false;
		}
		if (!PassiveSkills_.Equals(_1.PassiveSkills_))
		{
			return false;
		}
		if (NewSkill != _1.NewSkill)
		{
			return false;
		}
		if (NewPassiveSkill != _1.NewPassiveSkill)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CharId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Level);
		}
		Skills_.WriteTo(_1, _repeated_Skills_codec);
		PassiveSkills_.WriteTo(_1, _repeated_PassiveSkills_codec);
		if (NewSkill != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(NewSkill);
		}
		if (NewPassiveSkill != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(NewPassiveSkill);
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
	public void MergeFrom(ConfigDataYunShanCharSkillInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CharId != 0)
		{
			CharId = _1.CharId;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (Skills_ == CommonFields.DefaultInts)
		{
			Skills_ = CommonFields.TempInts;
			Skills_.Add(_1.Skills_);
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
			Skills_.Add(_1.Skills_);
		}
		if (PassiveSkills_ == CommonFields.DefaultInts)
		{
			PassiveSkills_ = CommonFields.TempInts;
			PassiveSkills_.Add(_1.PassiveSkills_);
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
			PassiveSkills_.Add(_1.PassiveSkills_);
		}
		if (_1.NewSkill != 0)
		{
			NewSkill = _1.NewSkill;
		}
		if (_1.NewPassiveSkill != 0)
		{
			NewPassiveSkill = _1.NewPassiveSkill;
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
				CharId = _1.ReadInt32();
				break;
			case 32u:
				Level = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (Skills_ == CommonFields.DefaultInts)
				{
					Skills_ = CommonFields.TempInts;
					Skills_.AddEntriesFrom(_1, _repeated_Skills_codec);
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
					Skills_.AddEntriesFrom(_1, _repeated_Skills_codec);
				}
				break;
			case 48u:
			case 50u:
				if (PassiveSkills_ == CommonFields.DefaultInts)
				{
					PassiveSkills_ = CommonFields.TempInts;
					PassiveSkills_.AddEntriesFrom(_1, _repeated_PassiveSkills_codec);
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
					PassiveSkills_.AddEntriesFrom(_1, _repeated_PassiveSkills_codec);
				}
				break;
			case 56u:
				NewSkill = _1.ReadInt32();
				break;
			case 64u:
				NewPassiveSkill = _1.ReadInt32();
				break;
			}
		}
	}
}
