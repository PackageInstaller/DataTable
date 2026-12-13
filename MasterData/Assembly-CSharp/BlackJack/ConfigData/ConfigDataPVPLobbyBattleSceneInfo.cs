using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPVPLobbyBattleSceneInfo : IMessage<ConfigDataPVPLobbyBattleSceneInfo>, IMessage, IEquatable<ConfigDataPVPLobbyBattleSceneInfo>, IDeepCloneable<ConfigDataPVPLobbyBattleSceneInfo>
{
	private static readonly MessageParser<ConfigDataPVPLobbyBattleSceneInfo> _parser = new MessageParser<ConfigDataPVPLobbyBattleSceneInfo>(() => new ConfigDataPVPLobbyBattleSceneInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MapImageFieldNumber = 3;

	private string MapImage_ = "";

	public const int MapNameStrKeyFieldNumber = 4;

	private string MapNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPVPLobbyBattleSceneInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPVPLobbyBattleSceneInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MapImage
	{
		get
		{
			return MapImage_;
		}
		set
		{
			MapImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MapNameStrKey
	{
		get
		{
			return MapNameStrKey_;
		}
		set
		{
			MapNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string MapName => ConfigDataUtils._0024MGb(MapNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataPVPLobbyBattleSceneInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPVPLobbyBattleSceneInfo(ConfigDataPVPLobbyBattleSceneInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MapImage_ = _1.MapImage_;
		MapNameStrKey_ = _1.MapNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPVPLobbyBattleSceneInfo Clone()
	{
		return new ConfigDataPVPLobbyBattleSceneInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPVPLobbyBattleSceneInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPVPLobbyBattleSceneInfo _1)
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
		if (MapImage != _1.MapImage)
		{
			return false;
		}
		if (MapNameStrKey != _1.MapNameStrKey)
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
		if (MapImage.Length != 0)
		{
			num ^= MapImage.GetHashCode();
		}
		if (MapNameStrKey.Length != 0)
		{
			num ^= MapNameStrKey.GetHashCode();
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
		if (MapImage.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(MapImage);
		}
		if (MapNameStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(MapNameStrKey);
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
		if (MapImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MapImage);
		}
		if (MapNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MapNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPVPLobbyBattleSceneInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.MapImage.Length != 0)
			{
				MapImage = _1.MapImage;
			}
			if (_1.MapNameStrKey.Length != 0)
			{
				MapNameStrKey = _1.MapNameStrKey;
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
				MapImage = string.Intern(_1.ReadString());
				break;
			case 34u:
				MapNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
