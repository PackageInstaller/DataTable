using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFengShenAssistInfo : IMessage<ConfigDataFengShenAssistInfo>, IMessage, IEquatable<ConfigDataFengShenAssistInfo>, IDeepCloneable<ConfigDataFengShenAssistInfo>
{
	private static readonly MessageParser<ConfigDataFengShenAssistInfo> _parser = new MessageParser<ConfigDataFengShenAssistInfo>(() => new ConfigDataFengShenAssistInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TrainingSkillFieldNumber = 3;

	private int TrainingSkill_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFengShenAssistInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFengShenAssistInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int TrainingSkill
	{
		get
		{
			return TrainingSkill_;
		}
		set
		{
			TrainingSkill_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenAssistInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenAssistInfo(ConfigDataFengShenAssistInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		TrainingSkill_ = p1.TrainingSkill_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenAssistInfo Clone()
	{
		return new ConfigDataFengShenAssistInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFengShenAssistInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenAssistInfo p1)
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
		if (TrainingSkill != p1.TrainingSkill)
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
		if (TrainingSkill != 0)
		{
			num ^= TrainingSkill.GetHashCode();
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
		if (TrainingSkill != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(TrainingSkill);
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
		if (TrainingSkill != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrainingSkill);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFengShenAssistInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.TrainingSkill != 0)
			{
				TrainingSkill = p1.TrainingSkill;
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
				TrainingSkill = p1.ReadInt32();
				break;
			}
		}
	}
}
