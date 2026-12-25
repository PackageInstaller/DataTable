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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataPrestigeLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPrestigeLevelInfo(ConfigDataPrestigeLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PrestigeLevel_ = p1.PrestigeLevel_;
		MinValue_ = p1.MinValue_;
		MaxValue_ = p1.MaxValue_;
		ColorR_ = p1.ColorR_;
		ColorG_ = p1.ColorG_;
		ColorB_ = p1.ColorB_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPrestigeLevelInfo Clone()
	{
		return new ConfigDataPrestigeLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPrestigeLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPrestigeLevelInfo p1)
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
		if (PrestigeLevel != p1.PrestigeLevel)
		{
			return false;
		}
		if (MinValue != p1.MinValue)
		{
			return false;
		}
		if (MaxValue != p1.MaxValue)
		{
			return false;
		}
		if (ColorR != p1.ColorR)
		{
			return false;
		}
		if (ColorG != p1.ColorG)
		{
			return false;
		}
		if (ColorB != p1.ColorB)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (PrestigeLevel != PrestigeLevel.PrestigeLevel_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)PrestigeLevel);
		}
		if (MinValue != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MinValue);
		}
		if (MaxValue != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(MaxValue);
		}
		if (ColorR != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ColorR);
		}
		if (ColorG != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(ColorG);
		}
		if (ColorB != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(ColorB);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataPrestigeLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.PrestigeLevel != PrestigeLevel.PrestigeLevel_None)
			{
				PrestigeLevel = p1.PrestigeLevel;
			}
			if (p1.MinValue != 0)
			{
				MinValue = p1.MinValue;
			}
			if (p1.MaxValue != 0)
			{
				MaxValue = p1.MaxValue;
			}
			if (p1.ColorR != 0)
			{
				ColorR = p1.ColorR;
			}
			if (p1.ColorG != 0)
			{
				ColorG = p1.ColorG;
			}
			if (p1.ColorB != 0)
			{
				ColorB = p1.ColorB;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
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
				PrestigeLevel_ = (PrestigeLevel)p1.ReadEnum();
				break;
			case 32u:
				MinValue = p1.ReadInt32();
				break;
			case 40u:
				MaxValue = p1.ReadInt32();
				break;
			case 48u:
				ColorR = p1.ReadInt32();
				break;
			case 56u:
				ColorG = p1.ReadInt32();
				break;
			case 64u:
				ColorB = p1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
