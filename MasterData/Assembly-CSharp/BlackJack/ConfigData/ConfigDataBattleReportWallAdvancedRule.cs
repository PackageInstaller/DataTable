using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleReportWallAdvancedRule : IMessage<ConfigDataBattleReportWallAdvancedRule>, IMessage, IEquatable<ConfigDataBattleReportWallAdvancedRule>, IDeepCloneable<ConfigDataBattleReportWallAdvancedRule>
{
	public static Dictionary<int, List<ConfigDataBattleReportWallAdvancedRule>> Groups = new Dictionary<int, List<ConfigDataBattleReportWallAdvancedRule>>();

	private static readonly MessageParser<ConfigDataBattleReportWallAdvancedRule> _parser = new MessageParser<ConfigDataBattleReportWallAdvancedRule>(() => new ConfigDataBattleReportWallAdvancedRule());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SortWeightFieldNumber = 3;

	private int SortWeight_;

	public const int NameStrKeyFieldNumber = 4;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleReportWallAdvancedRule> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleReportWallAdvancedRuleReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SortWeight
	{
		get
		{
			return SortWeight_;
		}
		set
		{
			SortWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBattleReportWallAdvancedRule()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleReportWallAdvancedRule(ConfigDataBattleReportWallAdvancedRule p1)
		: this()
	{
		ID_ = p1.ID_;
		SortWeight_ = p1.SortWeight_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleReportWallAdvancedRule Clone()
	{
		return new ConfigDataBattleReportWallAdvancedRule(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleReportWallAdvancedRule);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleReportWallAdvancedRule p1)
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
		if (SortWeight != p1.SortWeight)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (SortWeight != 0)
		{
			num ^= SortWeight.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (SortWeight != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SortWeight);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(NameStrKey);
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
		if (SortWeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SortWeight);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleReportWallAdvancedRule p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SortWeight != 0)
			{
				SortWeight = p1.SortWeight;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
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
				SortWeight = p1.ReadInt32();
				break;
			case 34u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
