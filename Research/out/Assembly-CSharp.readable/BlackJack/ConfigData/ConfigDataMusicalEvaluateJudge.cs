using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMusicalEvaluateJudge : IMessage<ConfigDataMusicalEvaluateJudge>, IMessage, IEquatable<ConfigDataMusicalEvaluateJudge>, IDeepCloneable<ConfigDataMusicalEvaluateJudge>
{
	private static readonly MessageParser<ConfigDataMusicalEvaluateJudge> _parser = new MessageParser<ConfigDataMusicalEvaluateJudge>(() => new ConfigDataMusicalEvaluateJudge());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EvaluateTypeFieldNumber = 3;

	private MusicalEvaluateType EvaluateType_;

	public const int PercentFieldNumber = 4;

	private int Percent_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMusicalEvaluateJudge> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMusicalEvaluateJudgeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MusicalEvaluateType EvaluateType
	{
		get
		{
			return EvaluateType_;
		}
		set
		{
			EvaluateType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Percent
	{
		get
		{
			return Percent_;
		}
		set
		{
			Percent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataMusicalEvaluateJudge()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMusicalEvaluateJudge(ConfigDataMusicalEvaluateJudge p1)
		: this()
	{
		ID_ = p1.ID_;
		EvaluateType_ = p1.EvaluateType_;
		Percent_ = p1.Percent_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMusicalEvaluateJudge Clone()
	{
		return new ConfigDataMusicalEvaluateJudge(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMusicalEvaluateJudge);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMusicalEvaluateJudge p1)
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
		if (EvaluateType != p1.EvaluateType)
		{
			return false;
		}
		if (Percent != p1.Percent)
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
		if (EvaluateType != MusicalEvaluateType.MusicalEvaluateType_Miss)
		{
			num ^= EvaluateType.GetHashCode();
		}
		if (Percent != 0)
		{
			num ^= Percent.GetHashCode();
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
		if (EvaluateType != MusicalEvaluateType.MusicalEvaluateType_Miss)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)EvaluateType);
		}
		if (Percent != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Percent);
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
		if (EvaluateType != MusicalEvaluateType.MusicalEvaluateType_Miss)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EvaluateType);
		}
		if (Percent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Percent);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMusicalEvaluateJudge p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.EvaluateType != MusicalEvaluateType.MusicalEvaluateType_Miss)
			{
				EvaluateType = p1.EvaluateType;
			}
			if (p1.Percent != 0)
			{
				Percent = p1.Percent;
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
				EvaluateType_ = (MusicalEvaluateType)p1.ReadEnum();
				break;
			case 32u:
				Percent = p1.ReadInt32();
				break;
			}
		}
	}
}
