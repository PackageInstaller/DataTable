using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterLevelInfo : IMessage<ConfigDataCharacterLevelInfo>, IMessage, IEquatable<ConfigDataCharacterLevelInfo>, IDeepCloneable<ConfigDataCharacterLevelInfo>
{
	private static readonly MessageParser<ConfigDataCharacterLevelInfo> _parser = new MessageParser<ConfigDataCharacterLevelInfo>(() => new ConfigDataCharacterLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ExpFieldNumber = 3;

	private int Exp_;

	public const int InnerPowerPointFieldNumber = 4;

	private int InnerPowerPoint_;

	public static int CharLevelMax { get; private set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int InnerPowerPoint
	{
		get
		{
			return InnerPowerPoint_;
		}
		set
		{
			InnerPowerPoint_ = value;
		}
	}

	public static void InitCharacterLevelMax(int p1)
	{
		CharLevelMax = p1;
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterLevelInfo(ConfigDataCharacterLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Exp_ = p1.Exp_;
		InnerPowerPoint_ = p1.InnerPowerPoint_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterLevelInfo Clone()
	{
		return new ConfigDataCharacterLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterLevelInfo p1)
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
		if (InnerPowerPoint != p1.InnerPowerPoint)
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
		if (InnerPowerPoint != 0)
		{
			num ^= InnerPowerPoint.GetHashCode();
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
		if (InnerPowerPoint != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(InnerPowerPoint);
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
		if (InnerPowerPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InnerPowerPoint);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterLevelInfo p1)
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
			if (p1.InnerPowerPoint != 0)
			{
				InnerPowerPoint = p1.InnerPowerPoint;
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
				InnerPowerPoint = p1.ReadInt32();
				break;
			}
		}
	}
}
