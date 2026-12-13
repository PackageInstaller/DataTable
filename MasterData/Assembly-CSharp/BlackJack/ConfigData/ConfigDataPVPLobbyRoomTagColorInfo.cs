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
	public ConfigDataPVPLobbyRoomTagColorInfo(ConfigDataPVPLobbyRoomTagColorInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ColorPath_ = _1.ColorPath_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPVPLobbyRoomTagColorInfo Clone()
	{
		return new ConfigDataPVPLobbyRoomTagColorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPVPLobbyRoomTagColorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPVPLobbyRoomTagColorInfo _1)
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
		if (ColorPath != _1.ColorPath)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ColorPath.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(ColorPath);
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
	public void MergeFrom(ConfigDataPVPLobbyRoomTagColorInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ColorPath.Length != 0)
			{
				ColorPath = _1.ColorPath;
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
				ColorPath = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
