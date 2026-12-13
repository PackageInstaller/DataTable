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
	public ConfigDataCTriditionalStyleWaveInfo(ConfigDataCTriditionalStyleWaveInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ExtraExpPercent_ = _1.ExtraExpPercent_;
		ExtraKillScorePercent_ = _1.ExtraKillScorePercent_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleWaveInfo Clone()
	{
		return new ConfigDataCTriditionalStyleWaveInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCTriditionalStyleWaveInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCTriditionalStyleWaveInfo _1)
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
		if (ExtraExpPercent != _1.ExtraExpPercent)
		{
			return false;
		}
		if (ExtraKillScorePercent != _1.ExtraKillScorePercent)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ExtraExpPercent != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ExtraExpPercent);
		}
		if (ExtraKillScorePercent != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ExtraKillScorePercent);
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
	public void MergeFrom(ConfigDataCTriditionalStyleWaveInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ExtraExpPercent != 0)
			{
				ExtraExpPercent = _1.ExtraExpPercent;
			}
			if (_1.ExtraKillScorePercent != 0)
			{
				ExtraKillScorePercent = _1.ExtraKillScorePercent;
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
				ExtraExpPercent = _1.ReadInt32();
				break;
			case 32u:
				ExtraKillScorePercent = _1.ReadInt32();
				break;
			}
		}
	}
}
