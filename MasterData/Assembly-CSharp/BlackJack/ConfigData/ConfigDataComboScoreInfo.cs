using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataComboScoreInfo : IMessage<ConfigDataComboScoreInfo>, IMessage, IEquatable<ConfigDataComboScoreInfo>, IDeepCloneable<ConfigDataComboScoreInfo>
{
	private static readonly MessageParser<ConfigDataComboScoreInfo> _parser = new MessageParser<ConfigDataComboScoreInfo>(() => new ConfigDataComboScoreInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BaseValueFieldNumber = 3;

	private int BaseValue_;

	public const int ExcellentScoreFieldNumber = 4;

	private int ExcellentScore_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataComboScoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataComboScoreInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BaseValue
	{
		get
		{
			return BaseValue_;
		}
		set
		{
			BaseValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExcellentScore
	{
		get
		{
			return ExcellentScore_;
		}
		set
		{
			ExcellentScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataComboScoreInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataComboScoreInfo(ConfigDataComboScoreInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BaseValue_ = _1.BaseValue_;
		ExcellentScore_ = _1.ExcellentScore_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataComboScoreInfo Clone()
	{
		return new ConfigDataComboScoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataComboScoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataComboScoreInfo _1)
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
		if (BaseValue != _1.BaseValue)
		{
			return false;
		}
		if (ExcellentScore != _1.ExcellentScore)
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
		if (BaseValue != 0)
		{
			num ^= BaseValue.GetHashCode();
		}
		if (ExcellentScore != 0)
		{
			num ^= ExcellentScore.GetHashCode();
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
		if (BaseValue != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BaseValue);
		}
		if (ExcellentScore != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ExcellentScore);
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
		if (BaseValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BaseValue);
		}
		if (ExcellentScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExcellentScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataComboScoreInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.BaseValue != 0)
			{
				BaseValue = _1.BaseValue;
			}
			if (_1.ExcellentScore != 0)
			{
				ExcellentScore = _1.ExcellentScore;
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
				BaseValue = _1.ReadInt32();
				break;
			case 32u:
				ExcellentScore = _1.ReadInt32();
				break;
			}
		}
	}
}
