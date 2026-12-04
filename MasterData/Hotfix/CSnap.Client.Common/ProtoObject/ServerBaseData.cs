using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ServerBaseData : IMessage<ServerBaseData>, IMessage, IEquatable<ServerBaseData>, IDeepCloneable<ServerBaseData>
{
	private static readonly MessageParser<ServerBaseData> _parser = new MessageParser<ServerBaseData>(() => new ServerBaseData());

	private UnknownFieldSet _unknownFields;

	public const int ServerIdFieldNumber = 1;

	private int serverId_;

	public const int ServerNameFieldNumber = 2;

	private string serverName_ = "";

	public const int OpenTimeFieldNumber = 3;

	private long openTime_;

	public const int ServerZoneFieldNumber = 4;

	private string serverZone_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ServerBaseData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ServerInfoReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ServerId
	{
		get
		{
			return serverId_;
		}
		set
		{
			serverId_ = value;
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
	public long OpenTime
	{
		get
		{
			return openTime_;
		}
		set
		{
			openTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ServerZone
	{
		get
		{
			return serverZone_;
		}
		set
		{
			serverZone_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ServerBaseData()
	{
	}

	[DebuggerNonUserCode]
	public ServerBaseData(ServerBaseData other)
		: this()
	{
		serverId_ = other.serverId_;
		serverName_ = other.serverName_;
		openTime_ = other.openTime_;
		serverZone_ = other.serverZone_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ServerBaseData Clone()
	{
		return new ServerBaseData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ServerBaseData);
	}

	[DebuggerNonUserCode]
	public bool Equals(ServerBaseData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ServerId != other.ServerId)
		{
			return false;
		}
		if (ServerName != other.ServerName)
		{
			return false;
		}
		if (OpenTime != other.OpenTime)
		{
			return false;
		}
		if (ServerZone != other.ServerZone)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ServerId != 0)
		{
			num ^= ServerId.GetHashCode();
		}
		if (ServerName.Length != 0)
		{
			num ^= ServerName.GetHashCode();
		}
		if (OpenTime != 0L)
		{
			num ^= OpenTime.GetHashCode();
		}
		if (ServerZone.Length != 0)
		{
			num ^= ServerZone.GetHashCode();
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
		if (ServerId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ServerId);
		}
		if (ServerName.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(ServerName);
		}
		if (OpenTime != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(OpenTime);
		}
		if (ServerZone.Length != 0)
		{
			output.WriteRawTag(34);
			output.WriteString(ServerZone);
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
		if (ServerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ServerId);
		}
		if (ServerName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ServerName);
		}
		if (OpenTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OpenTime);
		}
		if (ServerZone.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ServerZone);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ServerBaseData other)
	{
		if (other != null)
		{
			if (other.ServerId != 0)
			{
				ServerId = other.ServerId;
			}
			if (other.ServerName.Length != 0)
			{
				ServerName = other.ServerName;
			}
			if (other.OpenTime != 0L)
			{
				OpenTime = other.OpenTime;
			}
			if (other.ServerZone.Length != 0)
			{
				ServerZone = other.ServerZone;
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
			case 8u:
				ServerId = input.ReadInt32();
				break;
			case 18u:
				ServerName = input.ReadString();
				break;
			case 24u:
				OpenTime = input.ReadInt64();
				break;
			case 34u:
				ServerZone = input.ReadString();
				break;
			}
		}
	}
}
