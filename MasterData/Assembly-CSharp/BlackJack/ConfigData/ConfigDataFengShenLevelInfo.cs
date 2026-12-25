using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFengShenLevelInfo : IMessage<ConfigDataFengShenLevelInfo>, IMessage, IEquatable<ConfigDataFengShenLevelInfo>, IDeepCloneable<ConfigDataFengShenLevelInfo>
{
	private static int m_maxLevel = 1;

	private static readonly MessageParser<ConfigDataFengShenLevelInfo> _parser = new MessageParser<ConfigDataFengShenLevelInfo>(() => new ConfigDataFengShenLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ExpFieldNumber = 3;

	private int Exp_;

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFengShenLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFengShenLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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

	public static void SetMaxLevel(int p1)
	{
		if (m_maxLevel < p1)
		{
			m_maxLevel = p1;
		}
	}

	public static int GetMaxLevel()
	{
		ConfigDataLoader.Instance.GetAllConfigDataFengShenLevelInfo();
		return m_maxLevel;
	}

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
		m_maxLevel = 1;
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenLevelInfo(ConfigDataFengShenLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Exp_ = p1.Exp_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenLevelInfo Clone()
	{
		return new ConfigDataFengShenLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFengShenLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenLevelInfo p1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFengShenLevelInfo p1)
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
			}
		}
	}
}
