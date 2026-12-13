using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectBattleSettlementRule : IMessage<ConfigDataSelfBuildSectBattleSettlementRule>, IMessage, IEquatable<ConfigDataSelfBuildSectBattleSettlementRule>, IDeepCloneable<ConfigDataSelfBuildSectBattleSettlementRule>
{
	private static List<ConfigDataSelfBuildSectBattleSettlementRule> m_sortedRule;

	private static readonly MessageParser<ConfigDataSelfBuildSectBattleSettlementRule> _parser = new MessageParser<ConfigDataSelfBuildSectBattleSettlementRule>(() => new ConfigDataSelfBuildSectBattleSettlementRule());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MinForceFieldNumber = 3;

	private int MinForce_;

	public const int MinMoraleFieldNumber = 4;

	private int MinMorale_;

	public const int BaseForceFieldNumber = 5;

	private int BaseForce_;

	public const int IsWinFieldNumber = 6;

	private bool IsWin_;

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectBattleSettlementRule> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectBattleSettlementRuleReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MinForce
	{
		get
		{
			return MinForce_;
		}
		set
		{
			MinForce_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MinMorale
	{
		get
		{
			return MinMorale_;
		}
		set
		{
			MinMorale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BaseForce
	{
		get
		{
			return BaseForce_;
		}
		set
		{
			BaseForce_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsWin
	{
		get
		{
			return IsWin_;
		}
		set
		{
			IsWin_ = value;
		}
	}

	public static void AddRule(ConfigDataSelfBuildSectBattleSettlementRule _1)
	{
		if (m_sortedRule == null)
		{
			m_sortedRule = new List<ConfigDataSelfBuildSectBattleSettlementRule>();
		}
		m_sortedRule.Add(_1);
	}

	public static void SortAll()
	{
		if (m_sortedRule != null)
		{
			m_sortedRule.Sort((ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule, ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule2) => (configDataSelfBuildSectBattleSettlementRule.MinForce != configDataSelfBuildSectBattleSettlementRule2.MinForce) ? (configDataSelfBuildSectBattleSettlementRule.MinForce - configDataSelfBuildSectBattleSettlementRule2.MinForce) : (configDataSelfBuildSectBattleSettlementRule.MinMorale - configDataSelfBuildSectBattleSettlementRule2.MinMorale));
		}
	}

	public static ConfigDataSelfBuildSectBattleSettlementRule FindRule(int _1, int _1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectBattleSettlementRule();
		if (m_sortedRule == null)
		{
			return null;
		}
		return m_sortedRule.FindLast((ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule) => configDataSelfBuildSectBattleSettlementRule.MinForce <= _1 && configDataSelfBuildSectBattleSettlementRule.MinMorale <= _1);
	}

	public static List<ConfigDataSelfBuildSectBattleSettlementRule> FindRules(int _1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectBattleSettlementRule();
		if (m_sortedRule == null)
		{
			return null;
		}
		ConfigDataSelfBuildSectBattleSettlementRule anchorRule = m_sortedRule.FindLast((ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule) => configDataSelfBuildSectBattleSettlementRule.MinForce <= _1);
		return m_sortedRule.FindAll((ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule) => configDataSelfBuildSectBattleSettlementRule.MinForce == anchorRule.MinForce);
	}

	public static int[] FindMoraleRange(int _1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectBattleSettlementRule();
		if (m_sortedRule == null)
		{
			return null;
		}
		ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule = m_sortedRule.Find((ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule3) => configDataSelfBuildSectBattleSettlementRule3.MinForce <= _1);
		ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule2 = m_sortedRule.FindLast((ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule3) => configDataSelfBuildSectBattleSettlementRule3.MinForce <= _1);
		return new int[2]
		{
			configDataSelfBuildSectBattleSettlementRule?.MinMorale ?? 0,
			configDataSelfBuildSectBattleSettlementRule2?.MinMorale ?? 0
		};
	}

	public static int[] FindForceSignChangeRange(int _1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectBattleSettlementRule();
		if (m_sortedRule == null)
		{
			return null;
		}
		ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule = m_sortedRule.FindLast((ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule3) => !configDataSelfBuildSectBattleSettlementRule3.IsWin);
		ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule2 = m_sortedRule.Find((ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule3) => configDataSelfBuildSectBattleSettlementRule3.IsWin);
		return new int[2]
		{
			configDataSelfBuildSectBattleSettlementRule?.MinMorale ?? 0,
			configDataSelfBuildSectBattleSettlementRule2?.MinMorale ?? 0
		};
	}

	public static int GetLowestWinBattleMoraleByForce(int _1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectBattleSettlementRule();
		if (m_sortedRule == null)
		{
			return 0;
		}
		for (int num = m_sortedRule.Count - 1; num >= 0; num--)
		{
			ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule = m_sortedRule.get_Item(num);
			if (configDataSelfBuildSectBattleSettlementRule.MinForce <= _1 && !configDataSelfBuildSectBattleSettlementRule.IsWin && num + 1 < m_sortedRule.Count && m_sortedRule.get_Item(num + 1).IsWin)
			{
				return m_sortedRule.get_Item(num + 1).MinMorale;
			}
		}
		return -1;
	}

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
		m_sortedRule = null;
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectBattleSettlementRule()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectBattleSettlementRule(ConfigDataSelfBuildSectBattleSettlementRule _1)
		: this()
	{
		ID_ = _1.ID_;
		MinForce_ = _1.MinForce_;
		MinMorale_ = _1.MinMorale_;
		BaseForce_ = _1.BaseForce_;
		IsWin_ = _1.IsWin_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectBattleSettlementRule Clone()
	{
		return new ConfigDataSelfBuildSectBattleSettlementRule(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSelfBuildSectBattleSettlementRule);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectBattleSettlementRule _1)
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
		if (MinForce != _1.MinForce)
		{
			return false;
		}
		if (MinMorale != _1.MinMorale)
		{
			return false;
		}
		if (BaseForce != _1.BaseForce)
		{
			return false;
		}
		if (IsWin != _1.IsWin)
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
		if (MinForce != 0)
		{
			num ^= MinForce.GetHashCode();
		}
		if (MinMorale != 0)
		{
			num ^= MinMorale.GetHashCode();
		}
		if (BaseForce != 0)
		{
			num ^= BaseForce.GetHashCode();
		}
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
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
		if (MinForce != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MinForce);
		}
		if (MinMorale != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MinMorale);
		}
		if (BaseForce != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BaseForce);
		}
		if (IsWin)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsWin);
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
		if (MinForce != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinForce);
		}
		if (MinMorale != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinMorale);
		}
		if (BaseForce != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BaseForce);
		}
		if (IsWin)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSelfBuildSectBattleSettlementRule _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.MinForce != 0)
			{
				MinForce = _1.MinForce;
			}
			if (_1.MinMorale != 0)
			{
				MinMorale = _1.MinMorale;
			}
			if (_1.BaseForce != 0)
			{
				BaseForce = _1.BaseForce;
			}
			if (_1.IsWin)
			{
				IsWin = _1.IsWin;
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
				MinForce = _1.ReadInt32();
				break;
			case 32u:
				MinMorale = _1.ReadInt32();
				break;
			case 40u:
				BaseForce = _1.ReadInt32();
				break;
			case 48u:
				IsWin = _1.ReadBool();
				break;
			}
		}
	}
}
