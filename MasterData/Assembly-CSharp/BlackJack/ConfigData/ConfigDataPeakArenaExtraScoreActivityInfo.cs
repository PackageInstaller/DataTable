using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaExtraScoreActivityInfo : IMessage<ConfigDataPeakArenaExtraScoreActivityInfo>, IMessage, IEquatable<ConfigDataPeakArenaExtraScoreActivityInfo>, IDeepCloneable<ConfigDataPeakArenaExtraScoreActivityInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaExtraScoreActivityInfo> _parser = new MessageParser<ConfigDataPeakArenaExtraScoreActivityInfo>(() => new ConfigDataPeakArenaExtraScoreActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MinGradeFieldNumber = 3;

	private int MinGrade_;

	public const int MaxGradeFieldNumber = 4;

	private int MaxGrade_;

	public const int ExtraScorePercentFieldNumber = 5;

	private int ExtraScorePercent_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaExtraScoreActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaExtraScoreActivityInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MinGrade
	{
		get
		{
			return MinGrade_;
		}
		set
		{
			MinGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxGrade
	{
		get
		{
			return MaxGrade_;
		}
		set
		{
			MaxGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExtraScorePercent
	{
		get
		{
			return ExtraScorePercent_;
		}
		set
		{
			ExtraScorePercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaExtraScoreActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaExtraScoreActivityInfo(ConfigDataPeakArenaExtraScoreActivityInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MinGrade_ = _1.MinGrade_;
		MaxGrade_ = _1.MaxGrade_;
		ExtraScorePercent_ = _1.ExtraScorePercent_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaExtraScoreActivityInfo Clone()
	{
		return new ConfigDataPeakArenaExtraScoreActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPeakArenaExtraScoreActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaExtraScoreActivityInfo _1)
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
		if (MinGrade != _1.MinGrade)
		{
			return false;
		}
		if (MaxGrade != _1.MaxGrade)
		{
			return false;
		}
		if (ExtraScorePercent != _1.ExtraScorePercent)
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
		if (MinGrade != 0)
		{
			num ^= MinGrade.GetHashCode();
		}
		if (MaxGrade != 0)
		{
			num ^= MaxGrade.GetHashCode();
		}
		if (ExtraScorePercent != 0)
		{
			num ^= ExtraScorePercent.GetHashCode();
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
		if (MinGrade != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MinGrade);
		}
		if (MaxGrade != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MaxGrade);
		}
		if (ExtraScorePercent != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ExtraScorePercent);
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
		if (MinGrade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinGrade);
		}
		if (MaxGrade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxGrade);
		}
		if (ExtraScorePercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraScorePercent);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaExtraScoreActivityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.MinGrade != 0)
			{
				MinGrade = _1.MinGrade;
			}
			if (_1.MaxGrade != 0)
			{
				MaxGrade = _1.MaxGrade;
			}
			if (_1.ExtraScorePercent != 0)
			{
				ExtraScorePercent = _1.ExtraScorePercent;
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
				MinGrade = _1.ReadInt32();
				break;
			case 32u:
				MaxGrade = _1.ReadInt32();
				break;
			case 40u:
				ExtraScorePercent = _1.ReadInt32();
				break;
			}
		}
	}
}
