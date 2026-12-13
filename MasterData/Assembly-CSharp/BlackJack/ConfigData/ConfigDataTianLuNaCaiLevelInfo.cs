using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTianLuNaCaiLevelInfo : IMessage<ConfigDataTianLuNaCaiLevelInfo>, IMessage, IEquatable<ConfigDataTianLuNaCaiLevelInfo>, IDeepCloneable<ConfigDataTianLuNaCaiLevelInfo>
{
	private static readonly MessageParser<ConfigDataTianLuNaCaiLevelInfo> _parser = new MessageParser<ConfigDataTianLuNaCaiLevelInfo>(() => new ConfigDataTianLuNaCaiLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ExpFieldNumber = 3;

	private int Exp_;

	public const int AttackFieldNumber = 4;

	private int Attack_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTianLuNaCaiLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTianLuNaCaiLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Attack
	{
		get
		{
			return Attack_;
		}
		set
		{
			Attack_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTianLuNaCaiLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTianLuNaCaiLevelInfo(ConfigDataTianLuNaCaiLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Exp_ = _1.Exp_;
		Attack_ = _1.Attack_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTianLuNaCaiLevelInfo Clone()
	{
		return new ConfigDataTianLuNaCaiLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTianLuNaCaiLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTianLuNaCaiLevelInfo _1)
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
		if (Attack != _1.Attack)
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
		if (Attack != 0)
		{
			num ^= Attack.GetHashCode();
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
		if (Attack != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Attack);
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
		if (Attack != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Attack);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTianLuNaCaiLevelInfo _1)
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
			if (_1.Attack != 0)
			{
				Attack = _1.Attack;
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
				Attack = _1.ReadInt32();
				break;
			}
		}
	}
}
