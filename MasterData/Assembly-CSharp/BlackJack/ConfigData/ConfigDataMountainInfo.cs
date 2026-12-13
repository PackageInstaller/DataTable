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
	public ConfigDataMountainInfo(ConfigDataMountainInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		Desc_ = _1.Desc_;
		Level_ = _1.Level_;
		MaxLevel_ = _1.MaxLevel_;
		DangerLevel_ = _1.DangerLevel_;
		StartChapterId_ = _1.StartChapterId_;
		Exchange_ = _1.Exchange_;
		Preview_ = _1.Preview_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainInfo Clone()
	{
		return new ConfigDataMountainInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMountainInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMountainInfo _1)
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
		if (Name != _1.Name)
		{
			return false;
		}
		if (Desc != _1.Desc)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (MaxLevel != _1.MaxLevel)
		{
			return false;
		}
		if (DangerLevel != _1.DangerLevel)
		{
			return false;
		}
		if (StartChapterId != _1.StartChapterId)
		{
			return false;
		}
		if (Exchange != _1.Exchange)
		{
			return false;
		}
		if (Preview != _1.Preview)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		if (Desc.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Desc);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Level);
		}
		if (MaxLevel != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(MaxLevel);
		}
		if (DangerLevel != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(DangerLevel);
		}
		if (StartChapterId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(StartChapterId);
		}
		if (Exchange != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(Exchange);
		}
		if (Preview != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(Preview);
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
	public void MergeFrom(ConfigDataMountainInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			if (_1.Desc.Length != 0)
			{
				Desc = _1.Desc;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.MaxLevel != 0)
			{
				MaxLevel = _1.MaxLevel;
			}
			if (_1.DangerLevel != 0)
			{
				DangerLevel = _1.DangerLevel;
			}
			if (_1.StartChapterId != 0)
			{
				StartChapterId = _1.StartChapterId;
			}
			if (_1.Exchange != 0)
			{
				Exchange = _1.Exchange;
			}
			if (_1.Preview != 0)
			{
				Preview = _1.Preview;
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
				Name = string.Intern(_1.ReadString());
				break;
			case 34u:
				Desc = string.Intern(_1.ReadString());
				break;
			case 40u:
				Level = _1.ReadInt32();
				break;
			case 48u:
				MaxLevel = _1.ReadInt32();
				break;
			case 56u:
				DangerLevel = _1.ReadInt32();
				break;
			case 64u:
				StartChapterId = _1.ReadInt32();
				break;
			case 72u:
				Exchange = _1.ReadInt32();
				break;
			case 80u:
				Preview = _1.ReadInt32();
				break;
			}
		}
	}
}
