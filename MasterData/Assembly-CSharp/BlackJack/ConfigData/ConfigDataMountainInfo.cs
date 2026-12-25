using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMountainInfo : IMessage<ConfigDataMountainInfo>, IMessage, IEquatable<ConfigDataMountainInfo>, IDeepCloneable<ConfigDataMountainInfo>
{
	public List<ConfigDataMountainChapterInfo> Chapters = new List<ConfigDataMountainChapterInfo>();

	private static readonly MessageParser<ConfigDataMountainInfo> _parser = new MessageParser<ConfigDataMountainInfo>(() => new ConfigDataMountainInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int DescFieldNumber = 4;

	private string Desc_ = "";

	public const int LevelFieldNumber = 5;

	private int Level_;

	public const int MaxLevelFieldNumber = 6;

	private int MaxLevel_;

	public const int DangerLevelFieldNumber = 7;

	private int DangerLevel_;

	public const int StartChapterIdFieldNumber = 8;

	private int StartChapterId_;

	public const int ExchangeFieldNumber = 9;

	private int Exchange_;

	public const int PreviewFieldNumber = 10;

	private int Preview_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMountainInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMountainInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Desc
	{
		get
		{
			return Desc_;
		}
		set
		{
			Desc_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public int MaxLevel
	{
		get
		{
			return MaxLevel_;
		}
		set
		{
			MaxLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DangerLevel
	{
		get
		{
			return DangerLevel_;
		}
		set
		{
			DangerLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartChapterId
	{
		get
		{
			return StartChapterId_;
		}
		set
		{
			StartChapterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Exchange
	{
		get
		{
			return Exchange_;
		}
		set
		{
			Exchange_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Preview
	{
		get
		{
			return Preview_;
		}
		set
		{
			Preview_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainInfo(ConfigDataMountainInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Name_ = p1.Name_;
		Desc_ = p1.Desc_;
		Level_ = p1.Level_;
		MaxLevel_ = p1.MaxLevel_;
		DangerLevel_ = p1.DangerLevel_;
		StartChapterId_ = p1.StartChapterId_;
		Exchange_ = p1.Exchange_;
		Preview_ = p1.Preview_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainInfo Clone()
	{
		return new ConfigDataMountainInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMountainInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMountainInfo p1)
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
		if (Name != p1.Name)
		{
			return false;
		}
		if (Desc != p1.Desc)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (MaxLevel != p1.MaxLevel)
		{
			return false;
		}
		if (DangerLevel != p1.DangerLevel)
		{
			return false;
		}
		if (StartChapterId != p1.StartChapterId)
		{
			return false;
		}
		if (Exchange != p1.Exchange)
		{
			return false;
		}
		if (Preview != p1.Preview)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Desc.Length != 0)
		{
			num ^= Desc.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (MaxLevel != 0)
		{
			num ^= MaxLevel.GetHashCode();
		}
		if (DangerLevel != 0)
		{
			num ^= DangerLevel.GetHashCode();
		}
		if (StartChapterId != 0)
		{
			num ^= StartChapterId.GetHashCode();
		}
		if (Exchange != 0)
		{
			num ^= Exchange.GetHashCode();
		}
		if (Preview != 0)
		{
			num ^= Preview.GetHashCode();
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
		if (Name.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Name);
		}
		if (Desc.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Desc);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Level);
		}
		if (MaxLevel != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(MaxLevel);
		}
		if (DangerLevel != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(DangerLevel);
		}
		if (StartChapterId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(StartChapterId);
		}
		if (Exchange != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(Exchange);
		}
		if (Preview != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(Preview);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Desc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (MaxLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxLevel);
		}
		if (DangerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DangerLevel);
		}
		if (StartChapterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartChapterId);
		}
		if (Exchange != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exchange);
		}
		if (Preview != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Preview);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMountainInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			if (p1.Desc.Length != 0)
			{
				Desc = p1.Desc;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.MaxLevel != 0)
			{
				MaxLevel = p1.MaxLevel;
			}
			if (p1.DangerLevel != 0)
			{
				DangerLevel = p1.DangerLevel;
			}
			if (p1.StartChapterId != 0)
			{
				StartChapterId = p1.StartChapterId;
			}
			if (p1.Exchange != 0)
			{
				Exchange = p1.Exchange;
			}
			if (p1.Preview != 0)
			{
				Preview = p1.Preview;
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
				Name = string.Intern(p1.ReadString());
				break;
			case 34u:
				Desc = string.Intern(p1.ReadString());
				break;
			case 40u:
				Level = p1.ReadInt32();
				break;
			case 48u:
				MaxLevel = p1.ReadInt32();
				break;
			case 56u:
				DangerLevel = p1.ReadInt32();
				break;
			case 64u:
				StartChapterId = p1.ReadInt32();
				break;
			case 72u:
				Exchange = p1.ReadInt32();
				break;
			case 80u:
				Preview = p1.ReadInt32();
				break;
			}
		}
	}
}
