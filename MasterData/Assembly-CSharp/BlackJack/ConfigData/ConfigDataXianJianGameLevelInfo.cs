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

	public static void CalShilipoGameLevel(int _1, int _1, int _1, int _1, out int _1, out int _1)
	{
		_1 = _1;
		_1 = _1;
		if (_1 <= 0)
		{
			return;
		}
		GroupLevel2ConfigDic.TryGetValue(GetKeyOfGroupLevel2ConfigDic(_1, _1), out var value);
		int num = value?.Exp ?? 0;
		if (num <= 0)
		{
			return;
		}
		_1 += _1;
		while (_1 >= num)
		{
			_1 -= num;
			_1++;
			GroupLevel2ConfigDic.TryGetValue(GetKeyOfGroupLevel2ConfigDic(_1, _1), out value);
			num = value?.Exp ?? 0;
			if (num <= 0)
			{
				_1 = 0;
				break;
			}
		}
	}

	public static long GetKeyOfGroupLevel2ConfigDic(int _1, int _1)
	{
		return ((long)_1 << 32) + _1;
	}

	[DebuggerNonUserCode]
	public ConfigDataXianJianGameLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXianJianGameLevelInfo(ConfigDataXianJianGameLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Group_ = _1.Group_;
		Level_ = _1.Level_;
		Exp_ = _1.Exp_;
		AttackDamage_ = _1.AttackDamage_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXianJianGameLevelInfo Clone()
	{
		return new ConfigDataXianJianGameLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXianJianGameLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXianJianGameLevelInfo _1)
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
		if (Group != _1.Group)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Exp != _1.Exp)
		{
			return false;
		}
		if (AttackDamage != _1.AttackDamage)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Group != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Group);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Exp);
		}
		if (AttackDamage != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(AttackDamage);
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
	public void MergeFrom(ConfigDataXianJianGameLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Group != 0)
			{
				Group = _1.Group;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.Exp != 0)
			{
				Exp = _1.Exp;
			}
			if (_1.AttackDamage != 0)
			{
				AttackDamage = _1.AttackDamage;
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
				Group = _1.ReadInt32();
				break;
			case 32u:
				Level = _1.ReadInt32();
				break;
			case 40u:
				Exp = _1.ReadInt32();
				break;
			case 48u:
				AttackDamage = _1.ReadInt32();
				break;
			}
		}
	}
}
