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

	public static void SetSkill(ConfigDataFengShenSkillInfo _1)
	{
		if (m_skillInfos == null)
		{
			m_skillInfos = new Dictionary<int, Dictionary<int, List<ConfigDataFengShenSkillInfo>>>();
		}
		if (!m_skillInfos.TryGetValue(_1.RoundId, out var value))
		{
			value = new Dictionary<int, List<ConfigDataFengShenSkillInfo>>();
			m_skillInfos.Add(_1.RoundId, value);
		}
		if (!value.TryGetValue(_1.CharId, out var value2))
		{
			value2 = new List<ConfigDataFengShenSkillInfo>();
			value.Add(_1.CharId, value2);
		}
		value2.Add(_1);
		value2.Sort((ConfigDataFengShenSkillInfo configDataFengShenSkillInfo2, ConfigDataFengShenSkillInfo configDataFengShenSkillInfo) => configDataFengShenSkillInfo.Level - configDataFengShenSkillInfo2.Level);
	}

	public static ConfigDataFengShenSkillInfo GetSkillInfo(int _1, int _1, int _1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataFengShenSkillInfo();
		if (m_skillInfos == null)
		{
			return null;
		}
		if (!m_skillInfos.TryGetValue(_1, out var value))
		{
			return null;
		}
		if (!value.TryGetValue(_1, out var value2))
		{
			return null;
		}
		return value2.Find((ConfigDataFengShenSkillInfo configDataFengShenSkillInfo) => configDataFengShenSkillInfo.Level <= _1);
	}

	public static List<ConfigDataFengShenSkillInfo> GetSkillInfoList(int _1, int _1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataFengShenSkillInfo();
		if (m_skillInfos == null)
		{
			return null;
		}
		if (!m_skillInfos.TryGetValue(_1, out var value))
		{
			return null;
		}
		if (!value.TryGetValue(_1, out var value2))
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
	public ConfigDataFengShenSkillInfo(ConfigDataFengShenSkillInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CharId_ = _1.CharId_;
		RoundId_ = _1.RoundId_;
		Level_ = _1.Level_;
		Skills_ = _1.Skills_.Clone();
		PassiveSkills_ = _1.PassiveSkills_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenSkillInfo Clone()
	{
		return new ConfigDataFengShenSkillInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFengShenSkillInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenSkillInfo _1)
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
		if (RoundId != _1.RoundId)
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
		if (RoundId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RoundId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Level);
		}
		Skills_.WriteTo(_1, _repeated_Skills_codec);
		PassiveSkills_.WriteTo(_1, _repeated_PassiveSkills_codec);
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
	public void MergeFrom(ConfigDataFengShenSkillInfo _1)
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
		if (_1.RoundId != 0)
		{
			RoundId = _1.RoundId;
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
				RoundId = _1.ReadInt32();
				break;
			case 40u:
				Level = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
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
			case 56u:
			case 58u:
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
			}
		}
	}
}
