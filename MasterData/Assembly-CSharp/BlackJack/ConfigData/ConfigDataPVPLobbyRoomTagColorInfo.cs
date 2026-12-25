using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPVPLobbyRoomTagColorInfo : IMessage<ConfigDataPVPLobbyRoomTagColorInfo>, IMessage, IEquatable<ConfigDataPVPLobbyRoomTagColorInfo>, IDeepCloneable<ConfigDataPVPLobbyRoomTagColorInfo>
{
	private static readonly MessageParser<ConfigDataPVPLobbyRoomTagColorInfo> _parser = new MessageParser<ConfigDataPVPLobbyRoomTagColorInfo>(() => new ConfigDataPVPLobbyRoomTagColorInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ColorPathFieldNumber = 3;

	private string ColorPath_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPVPLobbyRoomTagColorInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPVPLobbyRoomTagColorInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string ColorPath
	{
		get
		{
			return ColorPath_;
		}
		set
		{
			ColorPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataPVPLobbyRoomTagColorInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPVPLobbyRoomTagColorInfo(ConfigDataPVPLobbyRoomTagColorInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ColorPath_ = p1.ColorPath_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPVPLobbyRoomTagColorInfo Clone()
	{
		return new ConfigDataPVPLobbyRoomTagColorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPVPLobbyRoomTagColorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPVPLobbyRoomTagColorInfo p1)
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
		if (ColorPath != p1.ColorPath)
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
		if (ColorPath.Length != 0)
		{
			num ^= ColorPath.GetHashCode();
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
		if (ColorPath.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(ColorPath);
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
		if (ColorPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ColorPath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPVPLobbyRoomTagColorInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ColorPath.Length != 0)
			{
				ColorPath = p1.ColorPath;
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
				ColorPath = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
