using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuXiShuaiBattleSkillInfo : IMessage<ConfigDataTaiWuXiShuaiBattleSkillInfo>, IMessage, IEquatable<ConfigDataTaiWuXiShuaiBattleSkillInfo>, IDeepCloneable<ConfigDataTaiWuXiShuaiBattleSkillInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuXiShuaiBattleSkillInfo> _parser = new MessageParser<ConfigDataTaiWuXiShuaiBattleSkillInfo>(() => new ConfigDataTaiWuXiShuaiBattleSkillInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SkillNameFieldNumber = 3;

	private string SkillName_ = "";

	public const int EnabledFieldNumber = 4;

	private bool Enabled_;

	public const int Param1FieldNumber = 5;

	private int Param1_;

	public const int Param2FieldNumber = 6;

	private int Param2_;

	public const int Param3FieldNumber = 7;

	private int Param3_;

	public const int Param4FieldNumber = 8;

	private int Param4_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuXiShuaiBattleSkillInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuXiShuaiBattleSkillInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string SkillName
	{
		get
		{
			return SkillName_;
		}
		set
		{
			SkillName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool Enabled
	{
		get
		{
			return Enabled_;
		}
		set
		{
			Enabled_ = value;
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
	public int Param2
	{
		get
		{
			return Param2_;
		}
		set
		{
			Param2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param3
	{
		get
		{
			return Param3_;
		}
		set
		{
			Param3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param4
	{
		get
		{
			return Param4_;
		}
		set
		{
			Param4_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiBattleSkillInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiBattleSkillInfo(ConfigDataTaiWuXiShuaiBattleSkillInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SkillName_ = p1.SkillName_;
		Enabled_ = p1.Enabled_;
		Param1_ = p1.Param1_;
		Param2_ = p1.Param2_;
		Param3_ = p1.Param3_;
		Param4_ = p1.Param4_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiBattleSkillInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiBattleSkillInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTaiWuXiShuaiBattleSkillInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiBattleSkillInfo p1)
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
		if (SkillName != p1.SkillName)
		{
			return false;
		}
		if (Enabled != p1.Enabled)
		{
			return false;
		}
		if (Param1 != p1.Param1)
		{
			return false;
		}
		if (Param2 != p1.Param2)
		{
			return false;
		}
		if (Param3 != p1.Param3)
		{
			return false;
		}
		if (Param4 != p1.Param4)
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
		if (SkillName.Length != 0)
		{
			num ^= SkillName.GetHashCode();
		}
		if (Enabled)
		{
			num ^= Enabled.GetHashCode();
		}
		if (Param1 != 0)
		{
			num ^= Param1.GetHashCode();
		}
		if (Param2 != 0)
		{
			num ^= Param2.GetHashCode();
		}
		if (Param3 != 0)
		{
			num ^= Param3.GetHashCode();
		}
		if (Param4 != 0)
		{
			num ^= Param4.GetHashCode();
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
		if (SkillName.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(SkillName);
		}
		if (Enabled)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(Enabled);
		}
		if (Param1 != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Param1);
		}
		if (Param2 != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Param2);
		}
		if (Param3 != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Param3);
		}
		if (Param4 != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(Param4);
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
		if (SkillName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SkillName);
		}
		if (Enabled)
		{
			num += 2;
		}
		if (Param1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param1);
		}
		if (Param2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param2);
		}
		if (Param3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param3);
		}
		if (Param4 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param4);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTaiWuXiShuaiBattleSkillInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SkillName.Length != 0)
			{
				SkillName = p1.SkillName;
			}
			if (p1.Enabled)
			{
				Enabled = p1.Enabled;
			}
			if (p1.Param1 != 0)
			{
				Param1 = p1.Param1;
			}
			if (p1.Param2 != 0)
			{
				Param2 = p1.Param2;
			}
			if (p1.Param3 != 0)
			{
				Param3 = p1.Param3;
			}
			if (p1.Param4 != 0)
			{
				Param4 = p1.Param4;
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
			case 26u:
				SkillName = string.Intern(p1.ReadString());
				break;
			case 32u:
				Enabled = p1.ReadBool();
				break;
			case 40u:
				Param1 = p1.ReadInt32();
				break;
			case 48u:
				Param2 = p1.ReadInt32();
				break;
			case 56u:
				Param3 = p1.ReadInt32();
				break;
			case 64u:
				Param4 = p1.ReadInt32();
				break;
			}
		}
	}
}
