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

	public static void AddRule(ConfigDataSelfBuildSectBattleSettlementRule p1)
	{
		if (m_sortedRule == null)
		{
			m_sortedRule = new List<ConfigDataSelfBuildSectBattleSettlementRule>();
		}
		m_sortedRule.Add(p1);
	}

	public static void SortAll()
	{
		if (m_sortedRule != null)
		{
			m_sortedRule.Sort((ConfigDataSelfBuildSectBattleSettlementRule p1, ConfigDataSelfBuildSectBattleSettlementRule p2) => (p1.MinForce != p2.MinForce) ? (p1.MinForce - p2.MinForce) : (p1.MinMorale - p2.MinMorale));
		}
	}

	public static ConfigDataSelfBuildSectBattleSettlementRule FindRule(int p1, int p2)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectBattleSettlementRule();
		if (m_sortedRule == null)
		{
			return null;
		}
		return m_sortedRule.FindLast((ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule) => configDataSelfBuildSectBattleSettlementRule.MinForce <= p1 && configDataSelfBuildSectBattleSettlementRule.MinMorale <= p2);
	}

	public static List<ConfigDataSelfBuildSectBattleSettlementRule> FindRules(int p1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectBattleSettlementRule();
		if (m_sortedRule == null)
		{
			return null;
		}
		ConfigDataSelfBuildSectBattleSettlementRule anchorRule = m_sortedRule.FindLast((ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule) => configDataSelfBuildSectBattleSettlementRule.MinForce <= p1);
		return m_sortedRule.FindAll((ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule) => configDataSelfBuildSectBattleSettlementRule.MinForce == anchorRule.MinForce);
	}

	public static int[] FindMoraleRange(int p1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectBattleSettlementRule();
		if (m_sortedRule == null)
		{
			return null;
		}
		ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule = m_sortedRule.Find((ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule3) => configDataSelfBuildSectBattleSettlementRule3.MinForce <= p1);
		ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule2 = m_sortedRule.FindLast((ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule3) => configDataSelfBuildSectBattleSettlementRule3.MinForce <= p1);
		return new int[2]
		{
			configDataSelfBuildSectBattleSettlementRule?.MinMorale ?? 0,
			configDataSelfBuildSectBattleSettlementRule2?.MinMorale ?? 0
		};
	}

	public static int[] FindForceSignChangeRange(int p1)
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

	public static int GetLowestWinBattleMoraleByForce(int p1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectBattleSettlementRule();
		if (m_sortedRule == null)
		{
			return 0;
		}
		for (int num = m_sortedRule.Count - 1; num >= 0; num--)
		{
			ConfigDataSelfBuildSectBattleSettlementRule configDataSelfBuildSectBattleSettlementRule = m_sortedRule.get_Item(num);
			if (configDataSelfBuildSectBattleSettlementRule.MinForce <= p1 && !configDataSelfBuildSectBattleSettlementRule.IsWin && num + 1 < m_sortedRule.Count && m_sortedRule.get_Item(num + 1).IsWin)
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
	public ConfigDataSelfBuildSectBattleSettlementRule(ConfigDataSelfBuildSectBattleSettlementRule p1)
		: this()
	{
		ID_ = p1.ID_;
		MinForce_ = p1.MinForce_;
		MinMorale_ = p1.MinMorale_;
		BaseForce_ = p1.BaseForce_;
		IsWin_ = p1.IsWin_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectBattleSettlementRule Clone()
	{
		return new ConfigDataSelfBuildSectBattleSettlementRule(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSelfBuildSectBattleSettlementRule);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectBattleSettlementRule p1)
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
		if (MinForce != p1.MinForce)
		{
			return false;
		}
		if (MinMorale != p1.MinMorale)
		{
			return false;
		}
		if (BaseForce != p1.BaseForce)
		{
			return false;
		}
		if (IsWin != p1.IsWin)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (MinForce != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MinForce);
		}
		if (MinMorale != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MinMorale);
		}
		if (BaseForce != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BaseForce);
		}
		if (IsWin)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsWin);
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
	public void MergeFrom(ConfigDataSelfBuildSectBattleSettlementRule p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.MinForce != 0)
			{
				MinForce = p1.MinForce;
			}
			if (p1.MinMorale != 0)
			{
				MinMorale = p1.MinMorale;
			}
			if (p1.BaseForce != 0)
			{
				BaseForce = p1.BaseForce;
			}
			if (p1.IsWin)
			{
				IsWin = p1.IsWin;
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
				MinForce = p1.ReadInt32();
				break;
			case 32u:
				MinMorale = p1.ReadInt32();
				break;
			case 40u:
				BaseForce = p1.ReadInt32();
				break;
			case 48u:
				IsWin = p1.ReadBool();
				break;
			}
		}
	}
}
