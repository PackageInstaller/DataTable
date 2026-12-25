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
	public ConfigDataCookingIngredientGenerateRule(ConfigDataCookingIngredientGenerateRule p1)
		: this()
	{
		ID_ = p1.ID_;
		StageOneTotalIngredientCount_ = p1.StageOneTotalIngredientCount_;
		StageTwoTotalIngredientCount_ = p1.StageTwoTotalIngredientCount_;
		StageThreeTotalIngredientCount_ = p1.StageThreeTotalIngredientCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCookingIngredientGenerateRule Clone()
	{
		return new ConfigDataCookingIngredientGenerateRule(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCookingIngredientGenerateRule);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCookingIngredientGenerateRule p1)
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
		if (StageOneTotalIngredientCount != p1.StageOneTotalIngredientCount)
		{
			return false;
		}
		if (StageTwoTotalIngredientCount != p1.StageTwoTotalIngredientCount)
		{
			return false;
		}
		if (StageThreeTotalIngredientCount != p1.StageThreeTotalIngredientCount)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (StageOneTotalIngredientCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(StageOneTotalIngredientCount);
		}
		if (StageTwoTotalIngredientCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(StageTwoTotalIngredientCount);
		}
		if (StageThreeTotalIngredientCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(StageThreeTotalIngredientCount);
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
	public void MergeFrom(ConfigDataCookingIngredientGenerateRule p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.StageOneTotalIngredientCount != 0)
			{
				StageOneTotalIngredientCount = p1.StageOneTotalIngredientCount;
			}
			if (p1.StageTwoTotalIngredientCount != 0)
			{
				StageTwoTotalIngredientCount = p1.StageTwoTotalIngredientCount;
			}
			if (p1.StageThreeTotalIngredientCount != 0)
			{
				StageThreeTotalIngredientCount = p1.StageThreeTotalIngredientCount;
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
				StageOneTotalIngredientCount = p1.ReadInt32();
				break;
			case 32u:
				StageTwoTotalIngredientCount = p1.ReadInt32();
				break;
			case 40u:
				StageThreeTotalIngredientCount = p1.ReadInt32();
				break;
			}
		}
	}
}
