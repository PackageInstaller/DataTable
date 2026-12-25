using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSkillAngerRaiseCondInfo : IMessage<ConfigDataSkillAngerRaiseCondInfo>, IMessage, IEquatable<ConfigDataSkillAngerRaiseCondInfo>, IDeepCloneable<ConfigDataSkillAngerRaiseCondInfo>
{
	private static readonly MessageParser<ConfigDataSkillAngerRaiseCondInfo> _parser = new MessageParser<ConfigDataSkillAngerRaiseCondInfo>(() => new ConfigDataSkillAngerRaiseCondInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CondTypeFieldNumber = 3;

	private SkillAngerRaiseCondType CondType_;

	public const int Param1FieldNumber = 4;

	private int Param1_;

	public const int AngerPointFieldNumber = 5;

	private int AngerPoint_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSkillAngerRaiseCondInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSkillAngerRaiseCondInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SkillAngerRaiseCondType CondType
	{
		get
		{
			return CondType_;
		}
		set
		{
			CondType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param1
	{
		get
		{
			return Param1_;
		}
		set
		{
			Param1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AngerPoint
	{
		get
		{
			return AngerPoint_;
		}
		set
		{
			AngerPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillAngerRaiseCondInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillAngerRaiseCondInfo(ConfigDataSkillAngerRaiseCondInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CondType_ = p1.CondType_;
		Param1_ = p1.Param1_;
		AngerPoint_ = p1.AngerPoint_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillAngerRaiseCondInfo Clone()
	{
		return new ConfigDataSkillAngerRaiseCondInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSkillAngerRaiseCondInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSkillAngerRaiseCondInfo p1)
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
		if (CondType != p1.CondType)
		{
			return false;
		}
		if (Param1 != p1.Param1)
		{
			return false;
		}
		if (AngerPoint != p1.AngerPoint)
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
		if (CondType != SkillAngerRaiseCondType.SkillAngerRaiseCondType_Unknow)
		{
			num ^= CondType.GetHashCode();
		}
		if (Param1 != 0)
		{
			num ^= Param1.GetHashCode();
		}
		if (AngerPoint != 0)
		{
			num ^= AngerPoint.GetHashCode();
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
		if (CondType != SkillAngerRaiseCondType.SkillAngerRaiseCondType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)CondType);
		}
		if (Param1 != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Param1);
		}
		if (AngerPoint != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(AngerPoint);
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
		if (CondType != SkillAngerRaiseCondType.SkillAngerRaiseCondType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CondType);
		}
		if (Param1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param1);
		}
		if (AngerPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AngerPoint);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSkillAngerRaiseCondInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.CondType != SkillAngerRaiseCondType.SkillAngerRaiseCondType_Unknow)
			{
				CondType = p1.CondType;
			}
			if (p1.Param1 != 0)
			{
				Param1 = p1.Param1;
			}
			if (p1.AngerPoint != 0)
			{
				AngerPoint = p1.AngerPoint;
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
				CondType_ = (SkillAngerRaiseCondType)p1.ReadEnum();
				break;
			case 32u:
				Param1 = p1.ReadInt32();
				break;
			case 40u:
				AngerPoint = p1.ReadInt32();
				break;
			}
		}
	}
}
