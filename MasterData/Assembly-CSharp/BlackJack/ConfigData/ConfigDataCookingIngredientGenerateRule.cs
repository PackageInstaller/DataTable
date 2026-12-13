using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCookingIngredientGenerateRule : IMessage<ConfigDataCookingIngredientGenerateRule>, IMessage, IEquatable<ConfigDataCookingIngredientGenerateRule>, IDeepCloneable<ConfigDataCookingIngredientGenerateRule>
{
	private static readonly MessageParser<ConfigDataCookingIngredientGenerateRule> _parser = new MessageParser<ConfigDataCookingIngredientGenerateRule>(() => new ConfigDataCookingIngredientGenerateRule());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StageOneTotalIngredientCountFieldNumber = 3;

	private int StageOneTotalIngredientCount_;

	public const int StageTwoTotalIngredientCountFieldNumber = 4;

	private int StageTwoTotalIngredientCount_;

	public const int StageThreeTotalIngredientCountFieldNumber = 5;

	private int StageThreeTotalIngredientCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCookingIngredientGenerateRule> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCookingIngredientGenerateRuleReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int StageOneTotalIngredientCount
	{
		get
		{
			return StageOneTotalIngredientCount_;
		}
		set
		{
			StageOneTotalIngredientCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StageTwoTotalIngredientCount
	{
		get
		{
			return StageTwoTotalIngredientCount_;
		}
		set
		{
			StageTwoTotalIngredientCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StageThreeTotalIngredientCount
	{
		get
		{
			return StageThreeTotalIngredientCount_;
		}
		set
		{
			StageThreeTotalIngredientCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCookingIngredientGenerateRule()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCookingIngredientGenerateRule(ConfigDataCookingIngredientGenerateRule _1)
		: this()
	{
		ID_ = _1.ID_;
		StageOneTotalIngredientCount_ = _1.StageOneTotalIngredientCount_;
		StageTwoTotalIngredientCount_ = _1.StageTwoTotalIngredientCount_;
		StageThreeTotalIngredientCount_ = _1.StageThreeTotalIngredientCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCookingIngredientGenerateRule Clone()
	{
		return new ConfigDataCookingIngredientGenerateRule(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCookingIngredientGenerateRule);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCookingIngredientGenerateRule _1)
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
		if (StageOneTotalIngredientCount != _1.StageOneTotalIngredientCount)
		{
			return false;
		}
		if (StageTwoTotalIngredientCount != _1.StageTwoTotalIngredientCount)
		{
			return false;
		}
		if (StageThreeTotalIngredientCount != _1.StageThreeTotalIngredientCount)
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
		if (StageOneTotalIngredientCount != 0)
		{
			num ^= StageOneTotalIngredientCount.GetHashCode();
		}
		if (StageTwoTotalIngredientCount != 0)
		{
			num ^= StageTwoTotalIngredientCount.GetHashCode();
		}
		if (StageThreeTotalIngredientCount != 0)
		{
			num ^= StageThreeTotalIngredientCount.GetHashCode();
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
		if (StageOneTotalIngredientCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(StageOneTotalIngredientCount);
		}
		if (StageTwoTotalIngredientCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(StageTwoTotalIngredientCount);
		}
		if (StageThreeTotalIngredientCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(StageThreeTotalIngredientCount);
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
		if (StageOneTotalIngredientCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageOneTotalIngredientCount);
		}
		if (StageTwoTotalIngredientCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageTwoTotalIngredientCount);
		}
		if (StageThreeTotalIngredientCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageThreeTotalIngredientCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCookingIngredientGenerateRule _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.StageOneTotalIngredientCount != 0)
			{
				StageOneTotalIngredientCount = _1.StageOneTotalIngredientCount;
			}
			if (_1.StageTwoTotalIngredientCount != 0)
			{
				StageTwoTotalIngredientCount = _1.StageTwoTotalIngredientCount;
			}
			if (_1.StageThreeTotalIngredientCount != 0)
			{
				StageThreeTotalIngredientCount = _1.StageThreeTotalIngredientCount;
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
				StageOneTotalIngredientCount = _1.ReadInt32();
				break;
			case 32u:
				StageTwoTotalIngredientCount = _1.ReadInt32();
				break;
			case 40u:
				StageThreeTotalIngredientCount = _1.ReadInt32();
				break;
			}
		}
	}
}
