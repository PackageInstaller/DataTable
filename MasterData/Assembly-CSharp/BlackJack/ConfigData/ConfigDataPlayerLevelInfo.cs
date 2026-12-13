using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPlayerLevelInfo : IMessage<ConfigDataPlayerLevelInfo>, IMessage, IEquatable<ConfigDataPlayerLevelInfo>, IDeepCloneable<ConfigDataPlayerLevelInfo>
{
	private static int PlayerLevelMax;

	private static readonly MessageParser<ConfigDataPlayerLevelInfo> _parser = new MessageParser<ConfigDataPlayerLevelInfo>(() => new ConfigDataPlayerLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ExpFieldNumber = 3;

	private int Exp_;

	public const int EnergyFieldNumber = 4;

	private int Energy_;

	public const int EnergyLimitedFieldNumber = 5;

	private int EnergyLimited_;

	public const int EnergyBoxLimitedFieldNumber = 6;

	private int EnergyBoxLimited_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPlayerLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPlayerLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Energy
	{
		get
		{
			return Energy_;
		}
		set
		{
			Energy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnergyLimited
	{
		get
		{
			return EnergyLimited_;
		}
		set
		{
			EnergyLimited_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnergyBoxLimited
	{
		get
		{
			return EnergyBoxLimited_;
		}
		set
		{
			EnergyBoxLimited_ = value;
		}
	}

	public static void InitPlayerLevelMax(int _1)
	{
		PlayerLevelMax = _1;
	}

	public static int GetPlayerLevelMax()
	{
		return PlayerLevelMax;
	}

	[DebuggerNonUserCode]
	public ConfigDataPlayerLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPlayerLevelInfo(ConfigDataPlayerLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Exp_ = _1.Exp_;
		Energy_ = _1.Energy_;
		EnergyLimited_ = _1.EnergyLimited_;
		EnergyBoxLimited_ = _1.EnergyBoxLimited_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPlayerLevelInfo Clone()
	{
		return new ConfigDataPlayerLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPlayerLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPlayerLevelInfo _1)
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
		if (Energy != _1.Energy)
		{
			return false;
		}
		if (EnergyLimited != _1.EnergyLimited)
		{
			return false;
		}
		if (EnergyBoxLimited != _1.EnergyBoxLimited)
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
		if (Energy != 0)
		{
			num ^= Energy.GetHashCode();
		}
		if (EnergyLimited != 0)
		{
			num ^= EnergyLimited.GetHashCode();
		}
		if (EnergyBoxLimited != 0)
		{
			num ^= EnergyBoxLimited.GetHashCode();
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
		if (Energy != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Energy);
		}
		if (EnergyLimited != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(EnergyLimited);
		}
		if (EnergyBoxLimited != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(EnergyBoxLimited);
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
		if (Energy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Energy);
		}
		if (EnergyLimited != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyLimited);
		}
		if (EnergyBoxLimited != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyBoxLimited);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPlayerLevelInfo _1)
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
			if (_1.Energy != 0)
			{
				Energy = _1.Energy;
			}
			if (_1.EnergyLimited != 0)
			{
				EnergyLimited = _1.EnergyLimited;
			}
			if (_1.EnergyBoxLimited != 0)
			{
				EnergyBoxLimited = _1.EnergyBoxLimited;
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
				Energy = _1.ReadInt32();
				break;
			case 40u:
				EnergyLimited = _1.ReadInt32();
				break;
			case 48u:
				EnergyBoxLimited = _1.ReadInt32();
				break;
			}
		}
	}
}
