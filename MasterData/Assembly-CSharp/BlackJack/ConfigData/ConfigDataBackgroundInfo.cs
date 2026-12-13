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

	public string PlaceName => ConfigDataUtils._0024MGb(PlaceNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBackgroundInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBackgroundInfo(ConfigDataBackgroundInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ResPath_ = _1.ResPath_;
		MatResPath_ = _1.MatResPath_;
		PlaceNameStrKey_ = _1.PlaceNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBackgroundInfo Clone()
	{
		return new ConfigDataBackgroundInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBackgroundInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBackgroundInfo _1)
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
		if (ResPath != _1.ResPath)
		{
			return false;
		}
		if (MatResPath != _1.MatResPath)
		{
			return false;
		}
		if (PlaceNameStrKey != _1.PlaceNameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ResPath.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(ResPath);
		}
		if (MatResPath.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(MatResPath);
		}
		if (PlaceNameStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(PlaceNameStrKey);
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
	public void MergeFrom(ConfigDataBackgroundInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ResPath.Length != 0)
			{
				ResPath = _1.ResPath;
			}
			if (_1.MatResPath.Length != 0)
			{
				MatResPath = _1.MatResPath;
			}
			if (_1.PlaceNameStrKey.Length != 0)
			{
				PlaceNameStrKey = _1.PlaceNameStrKey;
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
				ResPath = string.Intern(_1.ReadString());
				break;
			case 34u:
				MatResPath = string.Intern(_1.ReadString());
				break;
			case 42u:
				PlaceNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
