using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXianJianGameLevelInfo : IMessage<ConfigDataXianJianGameLevelInfo>, IMessage, IEquatable<ConfigDataXianJianGameLevelInfo>, IDeepCloneable<ConfigDataXianJianGameLevelInfo>
{
	public static Dictionary<long, ConfigDataXianJianGameLevelInfo> GroupLevel2ConfigDic = new Dictionary<long, ConfigDataXianJianGameLevelInfo>();

	public static bool AllHasInit;

	private static readonly MessageParser<ConfigDataXianJianGameLevelInfo> _parser = new MessageParser<ConfigDataXianJianGameLevelInfo>(() => new ConfigDataXianJianGameLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupFieldNumber = 3;

	private int Group_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int ExpFieldNumber = 5;

	private int Exp_;

	public const int AttackDamageFieldNumber = 6;

	private int AttackDamage_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXianJianGameLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXianJianGameLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Group
	{
		get
		{
			return Group_;
		}
		set
		{
			Group_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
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
	public int AttackDamage
	{
		get
		{
			return AttackDamage_;
		}
		set
		{
			AttackDamage_ = value;
		}
	}

	public static void CalShilipoGameLevel(int p1, int p2, int p3, int p4, out int p5, out int p6)
	{
		p5 = p2;
		p6 = p3;
		if (p4 <= 0)
		{
			return;
		}
		GroupLevel2ConfigDic.TryGetValue(GetKeyOfGroupLevel2ConfigDic(p1, p5), out var value);
		int num = value?.Exp ?? 0;
		if (num <= 0)
		{
			return;
		}
		p6 = p4 + p3;
		while (p6 >= num)
		{
			p6 -= num;
			p5++;
			GroupLevel2ConfigDic.TryGetValue(GetKeyOfGroupLevel2ConfigDic(p1, p5), out value);
			num = value?.Exp ?? 0;
			if (num <= 0)
			{
				p6 = 0;
				break;
			}
		}
	}

	public static long GetKeyOfGroupLevel2ConfigDic(int p1, int p2)
	{
		return ((long)p1 << 32) + p2;
	}

	[DebuggerNonUserCode]
	public ConfigDataXianJianGameLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXianJianGameLevelInfo(ConfigDataXianJianGameLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Group_ = p1.Group_;
		Level_ = p1.Level_;
		Exp_ = p1.Exp_;
		AttackDamage_ = p1.AttackDamage_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXianJianGameLevelInfo Clone()
	{
		return new ConfigDataXianJianGameLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataXianJianGameLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXianJianGameLevelInfo p1)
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
		if (Group != p1.Group)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (Exp != p1.Exp)
		{
			return false;
		}
		if (AttackDamage != p1.AttackDamage)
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
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		if (AttackDamage != 0)
		{
			num ^= AttackDamage.GetHashCode();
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
		if (Group != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Group);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Exp);
		}
		if (AttackDamage != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(AttackDamage);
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
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (AttackDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttackDamage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXianJianGameLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Group != 0)
			{
				Group = p1.Group;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.Exp != 0)
			{
				Exp = p1.Exp;
			}
			if (p1.AttackDamage != 0)
			{
				AttackDamage = p1.AttackDamage;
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
				Group = p1.ReadInt32();
				break;
			case 32u:
				Level = p1.ReadInt32();
				break;
			case 40u:
				Exp = p1.ReadInt32();
				break;
			case 48u:
				AttackDamage = p1.ReadInt32();
				break;
			}
		}
	}
}
