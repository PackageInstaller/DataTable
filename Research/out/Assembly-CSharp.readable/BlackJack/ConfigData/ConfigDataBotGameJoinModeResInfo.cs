using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBotGameJoinModeResInfo : IMessage<ConfigDataBotGameJoinModeResInfo>, IMessage, IEquatable<ConfigDataBotGameJoinModeResInfo>, IDeepCloneable<ConfigDataBotGameJoinModeResInfo>
{
	private static readonly MessageParser<ConfigDataBotGameJoinModeResInfo> _parser = new MessageParser<ConfigDataBotGameJoinModeResInfo>(() => new ConfigDataBotGameJoinModeResInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FrameResPathFieldNumber = 3;

	private string FrameResPath_ = "";

	public const int ImageResPathFieldNumber = 4;

	private string ImageResPath_ = "";

	public const int TypeFieldNumber = 5;

	private int Type_;

	public const int NameStrKeyFieldNumber = 6;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBotGameJoinModeResInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBotGameJoinModeResInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string FrameResPath
	{
		get
		{
			return FrameResPath_;
		}
		set
		{
			FrameResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ImageResPath
	{
		get
		{
			return ImageResPath_;
		}
		set
		{
			ImageResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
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
	public ConfigDataBotGameJoinModeResInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameJoinModeResInfo(ConfigDataBotGameJoinModeResInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FrameResPath_ = p1.FrameResPath_;
		ImageResPath_ = p1.ImageResPath_;
		Type_ = p1.Type_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameJoinModeResInfo Clone()
	{
		return new ConfigDataBotGameJoinModeResInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBotGameJoinModeResInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBotGameJoinModeResInfo p1)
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
		if (FrameResPath != p1.FrameResPath)
		{
			return false;
		}
		if (ImageResPath != p1.ImageResPath)
		{
			return false;
		}
		if (Type != p1.Type)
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
		if (FrameResPath.Length != 0)
		{
			num ^= FrameResPath.GetHashCode();
		}
		if (ImageResPath.Length != 0)
		{
			num ^= ImageResPath.GetHashCode();
		}
		if (Type != 0)
		{
			num ^= Type.GetHashCode();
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
		if (FrameResPath.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(FrameResPath);
		}
		if (ImageResPath.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(ImageResPath);
		}
		if (Type != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Type);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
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
		if (FrameResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FrameResPath);
		}
		if (ImageResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ImageResPath);
		}
		if (Type != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Type);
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
	public void MergeFrom(ConfigDataBotGameJoinModeResInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.FrameResPath.Length != 0)
			{
				FrameResPath = p1.FrameResPath;
			}
			if (p1.ImageResPath.Length != 0)
			{
				ImageResPath = p1.ImageResPath;
			}
			if (p1.Type != 0)
			{
				Type = p1.Type;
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
			case 26u:
				FrameResPath = string.Intern(p1.ReadString());
				break;
			case 34u:
				ImageResPath = string.Intern(p1.ReadString());
				break;
			case 40u:
				Type = p1.ReadInt32();
				break;
			case 50u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
