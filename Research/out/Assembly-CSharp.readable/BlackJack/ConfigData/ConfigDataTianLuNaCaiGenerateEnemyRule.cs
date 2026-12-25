using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTianLuNaCaiGenerateEnemyRule : IMessage<ConfigDataTianLuNaCaiGenerateEnemyRule>, IMessage, IEquatable<ConfigDataTianLuNaCaiGenerateEnemyRule>, IDeepCloneable<ConfigDataTianLuNaCaiGenerateEnemyRule>
{
	private static readonly MessageParser<ConfigDataTianLuNaCaiGenerateEnemyRule> _parser = new MessageParser<ConfigDataTianLuNaCaiGenerateEnemyRule>(() => new ConfigDataTianLuNaCaiGenerateEnemyRule());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StageOneTotalHPFieldNumber = 3;

	private int StageOneTotalHP_;

	public const int StageTwoTotalHpFieldNumber = 4;

	private int StageTwoTotalHp_;

	public const int StageThreeTotalHpFieldNumber = 5;

	private int StageThreeTotalHp_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTianLuNaCaiGenerateEnemyRule> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTianLuNaCaiGenerateEnemyRuleReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int StageOneTotalHP
	{
		get
		{
			return StageOneTotalHP_;
		}
		set
		{
			StageOneTotalHP_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StageTwoTotalHp
	{
		get
		{
			return StageTwoTotalHp_;
		}
		set
		{
			StageTwoTotalHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StageThreeTotalHp
	{
		get
		{
			return StageThreeTotalHp_;
		}
		set
		{
			StageThreeTotalHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTianLuNaCaiGenerateEnemyRule()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianLuNaCaiGenerateEnemyRule(ConfigDataTianLuNaCaiGenerateEnemyRule p1)
		: this()
	{
		ID_ = p1.ID_;
		StageOneTotalHP_ = p1.StageOneTotalHP_;
		StageTwoTotalHp_ = p1.StageTwoTotalHp_;
		StageThreeTotalHp_ = p1.StageThreeTotalHp_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianLuNaCaiGenerateEnemyRule Clone()
	{
		return new ConfigDataTianLuNaCaiGenerateEnemyRule(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTianLuNaCaiGenerateEnemyRule);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianLuNaCaiGenerateEnemyRule p1)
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
		if (StageOneTotalHP != p1.StageOneTotalHP)
		{
			return false;
		}
		if (StageTwoTotalHp != p1.StageTwoTotalHp)
		{
			return false;
		}
		if (StageThreeTotalHp != p1.StageThreeTotalHp)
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
		if (StageOneTotalHP != 0)
		{
			num ^= StageOneTotalHP.GetHashCode();
		}
		if (StageTwoTotalHp != 0)
		{
			num ^= StageTwoTotalHp.GetHashCode();
		}
		if (StageThreeTotalHp != 0)
		{
			num ^= StageThreeTotalHp.GetHashCode();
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
		if (StageOneTotalHP != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(StageOneTotalHP);
		}
		if (StageTwoTotalHp != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(StageTwoTotalHp);
		}
		if (StageThreeTotalHp != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(StageThreeTotalHp);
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
		if (StageOneTotalHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageOneTotalHP);
		}
		if (StageTwoTotalHp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageTwoTotalHp);
		}
		if (StageThreeTotalHp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageThreeTotalHp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTianLuNaCaiGenerateEnemyRule p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.StageOneTotalHP != 0)
			{
				StageOneTotalHP = p1.StageOneTotalHP;
			}
			if (p1.StageTwoTotalHp != 0)
			{
				StageTwoTotalHp = p1.StageTwoTotalHp;
			}
			if (p1.StageThreeTotalHp != 0)
			{
				StageThreeTotalHp = p1.StageThreeTotalHp;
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
				StageOneTotalHP = p1.ReadInt32();
				break;
			case 32u:
				StageTwoTotalHp = p1.ReadInt32();
				break;
			case 40u:
				StageThreeTotalHp = p1.ReadInt32();
				break;
			}
		}
	}
}
