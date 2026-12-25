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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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
	public ConfigDataDialogBaomuInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogBaomuInfo(ConfigDataDialogBaomuInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		IconPath_ = p1.IconPath_;
		NameStrKey_ = p1.NameStrKey_;
		PlaceNameStrKey_ = p1.PlaceNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogBaomuInfo Clone()
	{
		return new ConfigDataDialogBaomuInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDialogBaomuInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDialogBaomuInfo p1)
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
		if (IconPath != p1.IconPath)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (IconPath.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(IconPath);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataDialogBaomuInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.IconPath.Length != 0)
			{
				IconPath = p1.IconPath;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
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
				IconPath = string.Intern(p1.ReadString());
				break;
			case 34u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 42u:
				PlaceNameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
