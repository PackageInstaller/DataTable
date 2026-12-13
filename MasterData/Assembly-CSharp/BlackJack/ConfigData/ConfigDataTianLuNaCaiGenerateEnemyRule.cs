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
	public ConfigDataTianLuNaCaiGenerateEnemyRule(ConfigDataTianLuNaCaiGenerateEnemyRule _1)
		: this()
	{
		ID_ = _1.ID_;
		StageOneTotalHP_ = _1.StageOneTotalHP_;
		StageTwoTotalHp_ = _1.StageTwoTotalHp_;
		StageThreeTotalHp_ = _1.StageThreeTotalHp_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianLuNaCaiGenerateEnemyRule Clone()
	{
		return new ConfigDataTianLuNaCaiGenerateEnemyRule(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTianLuNaCaiGenerateEnemyRule);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianLuNaCaiGenerateEnemyRule _1)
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
		if (StageOneTotalHP != _1.StageOneTotalHP)
		{
			return false;
		}
		if (StageTwoTotalHp != _1.StageTwoTotalHp)
		{
			return false;
		}
		if (StageThreeTotalHp != _1.StageThreeTotalHp)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (StageOneTotalHP != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(StageOneTotalHP);
		}
		if (StageTwoTotalHp != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(StageTwoTotalHp);
		}
		if (StageThreeTotalHp != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(StageThreeTotalHp);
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
	public void MergeFrom(ConfigDataTianLuNaCaiGenerateEnemyRule _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.StageOneTotalHP != 0)
			{
				StageOneTotalHP = _1.StageOneTotalHP;
			}
			if (_1.StageTwoTotalHp != 0)
			{
				StageTwoTotalHp = _1.StageTwoTotalHp;
			}
			if (_1.StageThreeTotalHp != 0)
			{
				StageThreeTotalHp = _1.StageThreeTotalHp;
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
				StageOneTotalHP = _1.ReadInt32();
				break;
			case 32u:
				StageTwoTotalHp = _1.ReadInt32();
				break;
			case 40u:
				StageThreeTotalHp = _1.ReadInt32();
				break;
			}
		}
	}
}
