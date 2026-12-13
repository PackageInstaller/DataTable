using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDialogBaomuInfo : IMessage<ConfigDataDialogBaomuInfo>, IMessage, IEquatable<ConfigDataDialogBaomuInfo>, IDeepCloneable<ConfigDataDialogBaomuInfo>
{
	private static readonly MessageParser<ConfigDataDialogBaomuInfo> _parser = new MessageParser<ConfigDataDialogBaomuInfo>(() => new ConfigDataDialogBaomuInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IconPathFieldNumber = 3;

	private string IconPath_ = "";

	public const int NameStrKeyFieldNumber = 4;

	private string NameStrKey_ = "";

	public const int PlaceNameStrKeyFieldNumber = 5;

	private string PlaceNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDialogBaomuInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDialogBaomuInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string IconPath
	{
		get
		{
			return IconPath_;
		}
		set
		{
			IconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public ConfigDataDialogBaomuInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogBaomuInfo(ConfigDataDialogBaomuInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		IconPath_ = _1.IconPath_;
		NameStrKey_ = _1.NameStrKey_;
		PlaceNameStrKey_ = _1.PlaceNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogBaomuInfo Clone()
	{
		return new ConfigDataDialogBaomuInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDialogBaomuInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDialogBaomuInfo _1)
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
		if (IconPath != _1.IconPath)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (IconPath.Length != 0)
		{
			num ^= IconPath.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (IconPath.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(IconPath);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(NameStrKey);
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
		if (IconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IconPath);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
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
	public void MergeFrom(ConfigDataDialogBaomuInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.IconPath.Length != 0)
			{
				IconPath = _1.IconPath;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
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
				IconPath = string.Intern(_1.ReadString());
				break;
			case 34u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 42u:
				PlaceNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
