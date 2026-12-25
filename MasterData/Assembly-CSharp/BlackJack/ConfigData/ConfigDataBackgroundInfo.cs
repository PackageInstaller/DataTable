using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBackgroundInfo : IMessage<ConfigDataBackgroundInfo>, IMessage, IEquatable<ConfigDataBackgroundInfo>, IDeepCloneable<ConfigDataBackgroundInfo>
{
	private static readonly MessageParser<ConfigDataBackgroundInfo> _parser = new MessageParser<ConfigDataBackgroundInfo>(() => new ConfigDataBackgroundInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ResPathFieldNumber = 3;

	private string ResPath_ = "";

	public const int MatResPathFieldNumber = 4;

	private string MatResPath_ = "";

	public const int PlaceNameStrKeyFieldNumber = 5;

	private string PlaceNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBackgroundInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBackgroundInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string ResPath
	{
		get
		{
			return ResPath_;
		}
		set
		{
			ResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MatResPath
	{
		get
		{
			return MatResPath_;
		}
		set
		{
			MatResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PlaceNameStrKey
	{
		get
		{
			return PlaceNameStrKey_;
		}
		set
		{
			PlaceNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string PlaceName => ConfigDataUtils._0024Shb(PlaceNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBackgroundInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBackgroundInfo(ConfigDataBackgroundInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ResPath_ = p1.ResPath_;
		MatResPath_ = p1.MatResPath_;
		PlaceNameStrKey_ = p1.PlaceNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBackgroundInfo Clone()
	{
		return new ConfigDataBackgroundInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBackgroundInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBackgroundInfo p1)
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
		if (ResPath != p1.ResPath)
		{
			return false;
		}
		if (MatResPath != p1.MatResPath)
		{
			return false;
		}
		if (PlaceNameStrKey != p1.PlaceNameStrKey)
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
		if (ResPath.Length != 0)
		{
			num ^= ResPath.GetHashCode();
		}
		if (MatResPath.Length != 0)
		{
			num ^= MatResPath.GetHashCode();
		}
		if (PlaceNameStrKey.Length != 0)
		{
			num ^= PlaceNameStrKey.GetHashCode();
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
		if (ResPath.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(ResPath);
		}
		if (MatResPath.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(MatResPath);
		}
		if (PlaceNameStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(PlaceNameStrKey);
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
		if (ResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ResPath);
		}
		if (MatResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MatResPath);
		}
		if (PlaceNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PlaceNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBackgroundInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ResPath.Length != 0)
			{
				ResPath = p1.ResPath;
			}
			if (p1.MatResPath.Length != 0)
			{
				MatResPath = p1.MatResPath;
			}
			if (p1.PlaceNameStrKey.Length != 0)
			{
				PlaceNameStrKey = p1.PlaceNameStrKey;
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
				ResPath = string.Intern(p1.ReadString());
				break;
			case 34u:
				MatResPath = string.Intern(p1.ReadString());
				break;
			case 42u:
				PlaceNameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
