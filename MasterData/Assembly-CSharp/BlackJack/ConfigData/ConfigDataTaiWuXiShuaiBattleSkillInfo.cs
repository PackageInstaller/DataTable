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
	public ConfigDataTaiWuXiShuaiBattleSkillInfo(ConfigDataTaiWuXiShuaiBattleSkillInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SkillName_ = _1.SkillName_;
		Enabled_ = _1.Enabled_;
		Param1_ = _1.Param1_;
		Param2_ = _1.Param2_;
		Param3_ = _1.Param3_;
		Param4_ = _1.Param4_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiBattleSkillInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiBattleSkillInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTaiWuXiShuaiBattleSkillInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiBattleSkillInfo _1)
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
		if (SkillName != _1.SkillName)
		{
			return false;
		}
		if (Enabled != _1.Enabled)
		{
			return false;
		}
		if (Param1 != _1.Param1)
		{
			return false;
		}
		if (Param2 != _1.Param2)
		{
			return false;
		}
		if (Param3 != _1.Param3)
		{
			return false;
		}
		if (Param4 != _1.Param4)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SkillName.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(SkillName);
		}
		if (Enabled)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(Enabled);
		}
		if (Param1 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Param1);
		}
		if (Param2 != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Param2);
		}
		if (Param3 != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Param3);
		}
		if (Param4 != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(Param4);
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
	public void MergeFrom(ConfigDataTaiWuXiShuaiBattleSkillInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.SkillName.Length != 0)
			{
				SkillName = _1.SkillName;
			}
			if (_1.Enabled)
			{
				Enabled = _1.Enabled;
			}
			if (_1.Param1 != 0)
			{
				Param1 = _1.Param1;
			}
			if (_1.Param2 != 0)
			{
				Param2 = _1.Param2;
			}
			if (_1.Param3 != 0)
			{
				Param3 = _1.Param3;
			}
			if (_1.Param4 != 0)
			{
				Param4 = _1.Param4;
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
			case 26u:
				SkillName = string.Intern(_1.ReadString());
				break;
			case 32u:
				Enabled = _1.ReadBool();
				break;
			case 40u:
				Param1 = _1.ReadInt32();
				break;
			case 48u:
				Param2 = _1.ReadInt32();
				break;
			case 56u:
				Param3 = _1.ReadInt32();
				break;
			case 64u:
				Param4 = _1.ReadInt32();
				break;
			}
		}
	}
}
