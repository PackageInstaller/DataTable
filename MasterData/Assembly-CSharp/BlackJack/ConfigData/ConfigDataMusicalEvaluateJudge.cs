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
	public ConfigDataMusicalEvaluateJudge(ConfigDataMusicalEvaluateJudge _1)
		: this()
	{
		ID_ = _1.ID_;
		EvaluateType_ = _1.EvaluateType_;
		Percent_ = _1.Percent_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMusicalEvaluateJudge Clone()
	{
		return new ConfigDataMusicalEvaluateJudge(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMusicalEvaluateJudge);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMusicalEvaluateJudge _1)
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
		if (EvaluateType != _1.EvaluateType)
		{
			return false;
		}
		if (Percent != _1.Percent)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (EvaluateType != MusicalEvaluateType.MusicalEvaluateType_Miss)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)EvaluateType);
		}
		if (Percent != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Percent);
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
	public void MergeFrom(ConfigDataMusicalEvaluateJudge _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.EvaluateType != MusicalEvaluateType.MusicalEvaluateType_Miss)
			{
				EvaluateType = _1.EvaluateType;
			}
			if (_1.Percent != 0)
			{
				Percent = _1.Percent;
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
				EvaluateType_ = (MusicalEvaluateType)_1.ReadEnum();
				break;
			case 32u:
				Percent = _1.ReadInt32();
				break;
			}
		}
	}
}
