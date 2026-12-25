using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCTriditionalStyleWaveInfo : IMessage<ConfigDataCTriditionalStyleWaveInfo>, IMessage, IEquatable<ConfigDataCTriditionalStyleWaveInfo>, IDeepCloneable<ConfigDataCTriditionalStyleWaveInfo>
{
	private static readonly MessageParser<ConfigDataCTriditionalStyleWaveInfo> _parser = new MessageParser<ConfigDataCTriditionalStyleWaveInfo>(() => new ConfigDataCTriditionalStyleWaveInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ExtraExpPercentFieldNumber = 3;

	private int ExtraExpPercent_;

	public const int ExtraKillScorePercentFieldNumber = 4;

	private int ExtraKillScorePercent_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCTriditionalStyleWaveInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCTriditionalStyleWaveInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ExtraExpPercent
	{
		get
		{
			return ExtraExpPercent_;
		}
		set
		{
			ExtraExpPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExtraKillScorePercent
	{
		get
		{
			return ExtraKillScorePercent_;
		}
		set
		{
			ExtraKillScorePercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleWaveInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleWaveInfo(ConfigDataCTriditionalStyleWaveInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ExtraExpPercent_ = p1.ExtraExpPercent_;
		ExtraKillScorePercent_ = p1.ExtraKillScorePercent_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleWaveInfo Clone()
	{
		return new ConfigDataCTriditionalStyleWaveInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCTriditionalStyleWaveInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCTriditionalStyleWaveInfo p1)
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
		if (ExtraExpPercent != p1.ExtraExpPercent)
		{
			return false;
		}
		if (ExtraKillScorePercent != p1.ExtraKillScorePercent)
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
		if (ExtraExpPercent != 0)
		{
			num ^= ExtraExpPercent.GetHashCode();
		}
		if (ExtraKillScorePercent != 0)
		{
			num ^= ExtraKillScorePercent.GetHashCode();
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
		if (ExtraExpPercent != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ExtraExpPercent);
		}
		if (ExtraKillScorePercent != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ExtraKillScorePercent);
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
		if (ExtraExpPercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraExpPercent);
		}
		if (ExtraKillScorePercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraKillScorePercent);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCTriditionalStyleWaveInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ExtraExpPercent != 0)
			{
				ExtraExpPercent = p1.ExtraExpPercent;
			}
			if (p1.ExtraKillScorePercent != 0)
			{
				ExtraKillScorePercent = p1.ExtraKillScorePercent;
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
				ExtraExpPercent = p1.ReadInt32();
				break;
			case 32u:
				ExtraKillScorePercent = p1.ReadInt32();
				break;
			}
		}
	}
}
