using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCTriditionalStyleExploerLevelUpInfo : IMessage<ConfigDataCTriditionalStyleExploerLevelUpInfo>, IMessage, IEquatable<ConfigDataCTriditionalStyleExploerLevelUpInfo>, IDeepCloneable<ConfigDataCTriditionalStyleExploerLevelUpInfo>
{
	private static readonly MessageParser<ConfigDataCTriditionalStyleExploerLevelUpInfo> _parser = new MessageParser<ConfigDataCTriditionalStyleExploerLevelUpInfo>(() => new ConfigDataCTriditionalStyleExploerLevelUpInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ExpFieldNumber = 3;

	private int Exp_;

	public const int ExtraKillScorePercentFieldNumber = 4;

	private int ExtraKillScorePercent_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCTriditionalStyleExploerLevelUpInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCTriditionalStyleExploerLevelUpInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Exp
	{
		get
		{
			return Exp_;
		}
		set
		{
			Exp_ = value;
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
	public ConfigDataCTriditionalStyleExploerLevelUpInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleExploerLevelUpInfo(ConfigDataCTriditionalStyleExploerLevelUpInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Exp_ = _1.Exp_;
		ExtraKillScorePercent_ = _1.ExtraKillScorePercent_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleExploerLevelUpInfo Clone()
	{
		return new ConfigDataCTriditionalStyleExploerLevelUpInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCTriditionalStyleExploerLevelUpInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCTriditionalStyleExploerLevelUpInfo _1)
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
		if (Exp != _1.Exp)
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
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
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
		if (Exp != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Exp);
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
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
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
	public void MergeFrom(ConfigDataCTriditionalStyleExploerLevelUpInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Exp != 0)
			{
				Exp = _1.Exp;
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
				Exp = _1.ReadInt32();
				break;
			case 32u:
				ExtraKillScorePercent = _1.ReadInt32();
				break;
			}
		}
	}
}
