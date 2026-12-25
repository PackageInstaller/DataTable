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
	public ConfigDataCTriditionalStyleExploerLevelUpInfo(ConfigDataCTriditionalStyleExploerLevelUpInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Exp_ = p1.Exp_;
		ExtraKillScorePercent_ = p1.ExtraKillScorePercent_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleExploerLevelUpInfo Clone()
	{
		return new ConfigDataCTriditionalStyleExploerLevelUpInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCTriditionalStyleExploerLevelUpInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCTriditionalStyleExploerLevelUpInfo p1)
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
		if (Exp != p1.Exp)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Exp != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Exp);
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
	public void MergeFrom(ConfigDataCTriditionalStyleExploerLevelUpInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Exp != 0)
			{
				Exp = p1.Exp;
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
				Exp = p1.ReadInt32();
				break;
			case 32u:
				ExtraKillScorePercent = p1.ReadInt32();
				break;
			}
		}
	}
}
