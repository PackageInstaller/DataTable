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
	public ConfigDataComboScoreInfo(ConfigDataComboScoreInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BaseValue_ = p1.BaseValue_;
		ExcellentScore_ = p1.ExcellentScore_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataComboScoreInfo Clone()
	{
		return new ConfigDataComboScoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataComboScoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataComboScoreInfo p1)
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
		if (BaseValue != p1.BaseValue)
		{
			return false;
		}
		if (ExcellentScore != p1.ExcellentScore)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (BaseValue != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BaseValue);
		}
		if (ExcellentScore != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ExcellentScore);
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
	public void MergeFrom(ConfigDataComboScoreInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BaseValue != 0)
			{
				BaseValue = p1.BaseValue;
			}
			if (p1.ExcellentScore != 0)
			{
				ExcellentScore = p1.ExcellentScore;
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
				BaseValue = p1.ReadInt32();
				break;
			case 32u:
				ExcellentScore = p1.ReadInt32();
				break;
			}
		}
	}
}
