using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class AntiCheatSceneData : IMessage<AntiCheatSceneData>, IMessage, IEquatable<AntiCheatSceneData>, IDeepCloneable<AntiCheatSceneData>
{
	private static readonly MessageParser<AntiCheatSceneData> _parser = new MessageParser<AntiCheatSceneData>(() => new AntiCheatSceneData());

	private UnknownFieldSet _unknownFields;

	public const int GameVersionFieldNumber = 1;

	private string gameVersion_ = "";

	public const int AssetVersionFieldNumber = 2;

	private string assetVersion_ = "";

	public const int ServerIdFieldNumber = 3;

	private string serverId_ = "";

	public const int ServerNameFieldNumber = 4;

	private string serverName_ = "";

	public const int GameJsonFieldNumber = 5;

	private string gameJson_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<AntiCheatSceneData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SecurityReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string GameVersion
	{
		get
		{
			return gameVersion_;
		}
		set
		{
			gameVersion_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AssetVersion
	{
		get
		{
			return assetVersion_;
		}
		set
		{
			assetVersion_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ServerId
	{
		get
		{
			return serverId_;
		}
		set
		{
			serverId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ServerName
	{
		get
		{
			return serverName_;
		}
		set
		{
			serverName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GameJson
	{
		get
		{
			return gameJson_;
		}
		set
		{
			gameJson_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public AntiCheatSceneData()
	{
	}

	[DebuggerNonUserCode]
	public AntiCheatSceneData(AntiCheatSceneData other)
		: this()
	{
		gameVersion_ = other.gameVersion_;
		assetVersion_ = other.assetVersion_;
		serverId_ = other.serverId_;
		serverName_ = other.serverName_;
		gameJson_ = other.gameJson_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public AntiCheatSceneData Clone()
	{
		return new AntiCheatSceneData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as AntiCheatSceneData);
	}

	[DebuggerNonUserCode]
	public bool Equals(AntiCheatSceneData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GameVersion != other.GameVersion)
		{
			return false;
		}
		if (AssetVersion != other.AssetVersion)
		{
			return false;
		}
		if (ServerId != other.ServerId)
		{
			return false;
		}
		if (ServerName != other.ServerName)
		{
			return false;
		}
		if (GameJson != other.GameJson)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameVersion.Length != 0)
		{
			num ^= GameVersion.GetHashCode();
		}
		if (AssetVersion.Length != 0)
		{
			num ^= AssetVersion.GetHashCode();
		}
		if (ServerId.Length != 0)
		{
			num ^= ServerId.GetHashCode();
		}
		if (ServerName.Length != 0)
		{
			num ^= ServerName.GetHashCode();
		}
		if (GameJson.Length != 0)
		{
			num ^= GameJson.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (GameVersion.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(GameVersion);
		}
		if (AssetVersion.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(AssetVersion);
		}
		if (ServerId.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(ServerId);
		}
		if (ServerName.Length != 0)
		{
			output.WriteRawTag(34);
			output.WriteString(ServerName);
		}
		if (GameJson.Length != 0)
		{
			output.WriteRawTag(42);
			output.WriteString(GameJson);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GameVersion.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GameVersion);
		}
		if (AssetVersion.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AssetVersion);
		}
		if (ServerId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ServerId);
		}
		if (ServerName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ServerName);
		}
		if (GameJson.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GameJson);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AntiCheatSceneData other)
	{
		if (other != null)
		{
			if (other.GameVersion.Length != 0)
			{
				GameVersion = other.GameVersion;
			}
			if (other.AssetVersion.Length != 0)
			{
				AssetVersion = other.AssetVersion;
			}
			if (other.ServerId.Length != 0)
			{
				ServerId = other.ServerId;
			}
			if (other.ServerName.Length != 0)
			{
				ServerName = other.ServerName;
			}
			if (other.GameJson.Length != 0)
			{
				GameJson = other.GameJson;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 10u:
				GameVersion = input.ReadString();
				break;
			case 18u:
				AssetVersion = input.ReadString();
				break;
			case 26u:
				ServerId = input.ReadString();
				break;
			case 34u:
				ServerName = input.ReadString();
				break;
			case 42u:
				GameJson = input.ReadString();
				break;
			}
		}
	}
}
