using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPrestigeLevelInfo : IMessage<ConfigDataPrestigeLevelInfo>, IMessage, IEquatable<ConfigDataPrestigeLevelInfo>, IDeepCloneable<ConfigDataPrestigeLevelInfo>
{
	private static readonly MessageParser<ConfigDataPrestigeLevelInfo> _parser = new MessageParser<ConfigDataPrestigeLevelInfo>(() => new ConfigDataPrestigeLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PrestigeLevelFieldNumber = 3;

	private PrestigeLevel PrestigeLevel_;

	public const int MinValueFieldNumber = 4;

	private int MinValue_;

	public const int MaxValueFieldNumber = 5;

	private int MaxValue_;

	public const int ColorRFieldNumber = 6;

	private int ColorR_;

	public const int ColorGFieldNumber = 7;

	private int ColorG_;

	public const int ColorBFieldNumber = 8;

	private int ColorB_;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPrestigeLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPrestigeLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public PrestigeLevel PrestigeLevel
	{
		get
		{
			return PrestigeLevel_;
		}
		set
		{
			PrestigeLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MinValue
	{
		get
		{
			return MinValue_;
		}
		set
		{
			MinValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxValue
	{
		get
		{
			return MaxValue_;
		}
		set
		{
			MaxValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ColorR
	{
		get
		{
			return ColorR_;
		}
		set
		{
			ColorR_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ColorG
	{
		get
		{
			return ColorG_;
		}
		set
		{
			ColorG_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ColorB
	{
		get
		{
			return ColorB_;
		}
		set
		{
			ColorB_ = value;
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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataPrestigeLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPrestigeLevelInfo(ConfigDataPrestigeLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PrestigeLevel_ = _1.PrestigeLevel_;
		MinValue_ = _1.MinValue_;
		MaxValue_ = _1.MaxValue_;
		ColorR_ = _1.ColorR_;
		ColorG_ = _1.ColorG_;
		ColorB_ = _1.ColorB_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPrestigeLevelInfo Clone()
	{
		return new ConfigDataPrestigeLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPrestigeLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPrestigeLevelInfo _1)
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
		if (PrestigeLevel != _1.PrestigeLevel)
		{
			return false;
		}
		if (MinValue != _1.MinValue)
		{
			return false;
		}
		if (MaxValue != _1.MaxValue)
		{
			return false;
		}
		if (ColorR != _1.ColorR)
		{
			return false;
		}
		if (ColorG != _1.ColorG)
		{
			return false;
		}
		if (ColorB != _1.ColorB)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (PrestigeLevel != PrestigeLevel.PrestigeLevel_None)
		{
			num ^= PrestigeLevel.GetHashCode();
		}
		if (MinValue != 0)
		{
			num ^= MinValue.GetHashCode();
		}
		if (MaxValue != 0)
		{
			num ^= MaxValue.GetHashCode();
		}
		if (ColorR != 0)
		{
			num ^= ColorR.GetHashCode();
		}
		if (ColorG != 0)
		{
			num ^= ColorG.GetHashCode();
		}
		if (ColorB != 0)
		{
			num ^= ColorB.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (PrestigeLevel != PrestigeLevel.PrestigeLevel_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)PrestigeLevel);
		}
		if (MinValue != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MinValue);
		}
		if (MaxValue != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(MaxValue);
		}
		if (ColorR != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ColorR);
		}
		if (ColorG != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(ColorG);
		}
		if (ColorB != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(ColorB);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(NameStrKey);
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
		if (PrestigeLevel != PrestigeLevel.PrestigeLevel_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PrestigeLevel);
		}
		if (MinValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinValue);
		}
		if (MaxValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxValue);
		}
		if (ColorR != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ColorR);
		}
		if (ColorG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ColorG);
		}
		if (ColorB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ColorB);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPrestigeLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.PrestigeLevel != PrestigeLevel.PrestigeLevel_None)
			{
				PrestigeLevel = _1.PrestigeLevel;
			}
			if (_1.MinValue != 0)
			{
				MinValue = _1.MinValue;
			}
			if (_1.MaxValue != 0)
			{
				MaxValue = _1.MaxValue;
			}
			if (_1.ColorR != 0)
			{
				ColorR = _1.ColorR;
			}
			if (_1.ColorG != 0)
			{
				ColorG = _1.ColorG;
			}
			if (_1.ColorB != 0)
			{
				ColorB = _1.ColorB;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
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
				PrestigeLevel_ = (PrestigeLevel)_1.ReadEnum();
				break;
			case 32u:
				MinValue = _1.ReadInt32();
				break;
			case 40u:
				MaxValue = _1.ReadInt32();
				break;
			case 48u:
				ColorR = _1.ReadInt32();
				break;
			case 56u:
				ColorG = _1.ReadInt32();
				break;
			case 64u:
				ColorB = _1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
