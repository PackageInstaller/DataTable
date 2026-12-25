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
	public ConfigDataPeakArenaExtraScoreActivityInfo(ConfigDataPeakArenaExtraScoreActivityInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MinGrade_ = p1.MinGrade_;
		MaxGrade_ = p1.MaxGrade_;
		ExtraScorePercent_ = p1.ExtraScorePercent_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaExtraScoreActivityInfo Clone()
	{
		return new ConfigDataPeakArenaExtraScoreActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPeakArenaExtraScoreActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaExtraScoreActivityInfo p1)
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
		if (MinGrade != p1.MinGrade)
		{
			return false;
		}
		if (MaxGrade != p1.MaxGrade)
		{
			return false;
		}
		if (ExtraScorePercent != p1.ExtraScorePercent)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (MinGrade != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MinGrade);
		}
		if (MaxGrade != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MaxGrade);
		}
		if (ExtraScorePercent != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ExtraScorePercent);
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
	public void MergeFrom(ConfigDataPeakArenaExtraScoreActivityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.MinGrade != 0)
			{
				MinGrade = p1.MinGrade;
			}
			if (p1.MaxGrade != 0)
			{
				MaxGrade = p1.MaxGrade;
			}
			if (p1.ExtraScorePercent != 0)
			{
				ExtraScorePercent = p1.ExtraScorePercent;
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
				MinGrade = p1.ReadInt32();
				break;
			case 32u:
				MaxGrade = p1.ReadInt32();
				break;
			case 40u:
				ExtraScorePercent = p1.ReadInt32();
				break;
			}
		}
	}
}
