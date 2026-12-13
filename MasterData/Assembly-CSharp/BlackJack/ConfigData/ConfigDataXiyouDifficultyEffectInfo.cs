using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouDifficultyEffectInfo : IMessage<ConfigDataXiyouDifficultyEffectInfo>, IMessage, IEquatable<ConfigDataXiyouDifficultyEffectInfo>, IDeepCloneable<ConfigDataXiyouDifficultyEffectInfo>
{
	private static readonly MessageParser<ConfigDataXiyouDifficultyEffectInfo> _parser = new MessageParser<ConfigDataXiyouDifficultyEffectInfo>(() => new ConfigDataXiyouDifficultyEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PreDifficultyFieldNumber = 3;

	private int PreDifficulty_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int DifficultyEffectTypeFieldNumber = 5;

	private XiyouDifficultyEffectType DifficultyEffectType_;

	public const int P1FieldNumber = 6;

	private int P1_;

	public const int P2FieldNumber = 7;

	private int P2_;

	public const int BossDamageRateFieldNumber = 8;

	private int BossDamageRate_;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 10;

	private string DescStrKey_ = "";

	public const int UnlcokDescStrKeyFieldNumber = 11;

	private string UnlcokDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouDifficultyEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouDifficultyEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PreDifficulty
	{
		get
		{
			return PreDifficulty_;
		}
		set
		{
			PreDifficulty_ = value;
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
	public XiyouDifficultyEffectType DifficultyEffectType
	{
		get
		{
			return DifficultyEffectType_;
		}
		set
		{
			DifficultyEffectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P2
	{
		get
		{
			return P2_;
		}
		set
		{
			P2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BossDamageRate
	{
		get
		{
			return BossDamageRate_;
		}
		set
		{
			BossDamageRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public string UnlcokDescStrKey
	{
		get
		{
			return UnlcokDescStrKey_;
		}
		set
		{
			UnlcokDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlcokDesc => ConfigDataUtils._0024MGb(UnlcokDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouDifficultyEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouDifficultyEffectInfo(ConfigDataXiyouDifficultyEffectInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PreDifficulty_ = _1.PreDifficulty_;
		Level_ = _1.Level_;
		DifficultyEffectType_ = _1.DifficultyEffectType_;
		P1_ = _1.P1_;
		P2_ = _1.P2_;
		BossDamageRate_ = _1.BossDamageRate_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		UnlcokDescStrKey_ = _1.UnlcokDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouDifficultyEffectInfo Clone()
	{
		return new ConfigDataXiyouDifficultyEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXiyouDifficultyEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouDifficultyEffectInfo _1)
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
		if (PreDifficulty != _1.PreDifficulty)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (DifficultyEffectType != _1.DifficultyEffectType)
		{
			return false;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		if (P2 != _1.P2)
		{
			return false;
		}
		if (BossDamageRate != _1.BossDamageRate)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		if (UnlcokDescStrKey != _1.UnlcokDescStrKey)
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
		if (PreDifficulty != 0)
		{
			num ^= PreDifficulty.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (DifficultyEffectType != XiyouDifficultyEffectType.XiyouDifficultyEffectType_None)
		{
			num ^= DifficultyEffectType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
		}
		if (BossDamageRate != 0)
		{
			num ^= BossDamageRate.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (UnlcokDescStrKey.Length != 0)
		{
			num ^= UnlcokDescStrKey.GetHashCode();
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
		if (PreDifficulty != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PreDifficulty);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Level);
		}
		if (DifficultyEffectType != XiyouDifficultyEffectType.XiyouDifficultyEffectType_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)DifficultyEffectType);
		}
		if (P1 != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(P2);
		}
		if (BossDamageRate != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BossDamageRate);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(DescStrKey);
		}
		if (UnlcokDescStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(UnlcokDescStrKey);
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
		if (PreDifficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreDifficulty);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (DifficultyEffectType != XiyouDifficultyEffectType.XiyouDifficultyEffectType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DifficultyEffectType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		if (BossDamageRate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossDamageRate);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (UnlcokDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlcokDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXiyouDifficultyEffectInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.PreDifficulty != 0)
			{
				PreDifficulty = _1.PreDifficulty;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.DifficultyEffectType != XiyouDifficultyEffectType.XiyouDifficultyEffectType_None)
			{
				DifficultyEffectType = _1.DifficultyEffectType;
			}
			if (_1.P1 != 0)
			{
				P1 = _1.P1;
			}
			if (_1.P2 != 0)
			{
				P2 = _1.P2;
			}
			if (_1.BossDamageRate != 0)
			{
				BossDamageRate = _1.BossDamageRate;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
			}
			if (_1.DescStrKey.Length != 0)
			{
				DescStrKey = _1.DescStrKey;
			}
			if (_1.UnlcokDescStrKey.Length != 0)
			{
				UnlcokDescStrKey = _1.UnlcokDescStrKey;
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
				PreDifficulty = _1.ReadInt32();
				break;
			case 32u:
				Level = _1.ReadInt32();
				break;
			case 40u:
				DifficultyEffectType_ = (XiyouDifficultyEffectType)_1.ReadEnum();
				break;
			case 48u:
				P1 = _1.ReadInt32();
				break;
			case 56u:
				P2 = _1.ReadInt32();
				break;
			case 64u:
				BossDamageRate = _1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 90u:
				UnlcokDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
