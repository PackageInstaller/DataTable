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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBotGameJoinModeResInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameJoinModeResInfo(ConfigDataBotGameJoinModeResInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FrameResPath_ = _1.FrameResPath_;
		ImageResPath_ = _1.ImageResPath_;
		Type_ = _1.Type_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameJoinModeResInfo Clone()
	{
		return new ConfigDataBotGameJoinModeResInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBotGameJoinModeResInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBotGameJoinModeResInfo _1)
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
		if (FrameResPath != _1.FrameResPath)
		{
			return false;
		}
		if (ImageResPath != _1.ImageResPath)
		{
			return false;
		}
		if (Type != _1.Type)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (FrameResPath.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(FrameResPath);
		}
		if (ImageResPath.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(ImageResPath);
		}
		if (Type != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Type);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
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
	public void MergeFrom(ConfigDataBotGameJoinModeResInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.FrameResPath.Length != 0)
			{
				FrameResPath = _1.FrameResPath;
			}
			if (_1.ImageResPath.Length != 0)
			{
				ImageResPath = _1.ImageResPath;
			}
			if (_1.Type != 0)
			{
				Type = _1.Type;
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
			case 26u:
				FrameResPath = string.Intern(_1.ReadString());
				break;
			case 34u:
				ImageResPath = string.Intern(_1.ReadString());
				break;
			case 40u:
				Type = _1.ReadInt32();
				break;
			case 50u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
