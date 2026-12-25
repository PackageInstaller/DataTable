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

	public static void InitPlayerLevelMax(int p1)
	{
		PlayerLevelMax = p1;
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
	public ConfigDataPlayerLevelInfo(ConfigDataPlayerLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Exp_ = p1.Exp_;
		Energy_ = p1.Energy_;
		EnergyLimited_ = p1.EnergyLimited_;
		EnergyBoxLimited_ = p1.EnergyBoxLimited_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPlayerLevelInfo Clone()
	{
		return new ConfigDataPlayerLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPlayerLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPlayerLevelInfo p1)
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
		if (Energy != p1.Energy)
		{
			return false;
		}
		if (EnergyLimited != p1.EnergyLimited)
		{
			return false;
		}
		if (EnergyBoxLimited != p1.EnergyBoxLimited)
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
		if (Energy != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Energy);
		}
		if (EnergyLimited != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(EnergyLimited);
		}
		if (EnergyBoxLimited != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(EnergyBoxLimited);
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
	public void MergeFrom(ConfigDataPlayerLevelInfo p1)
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
			if (p1.Energy != 0)
			{
				Energy = p1.Energy;
			}
			if (p1.EnergyLimited != 0)
			{
				EnergyLimited = p1.EnergyLimited;
			}
			if (p1.EnergyBoxLimited != 0)
			{
				EnergyBoxLimited = p1.EnergyBoxLimited;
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
				Energy = p1.ReadInt32();
				break;
			case 40u:
				EnergyLimited = p1.ReadInt32();
				break;
			case 48u:
				EnergyBoxLimited = p1.ReadInt32();
				break;
			}
		}
	}
}
