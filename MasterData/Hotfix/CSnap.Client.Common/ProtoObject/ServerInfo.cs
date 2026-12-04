using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class ServerInfo : IMessage<ServerInfo>, IMessage, IEquatable<ServerInfo>, IDeepCloneable<ServerInfo>
{
	private static readonly MessageParser<ServerInfo> _parser = new MessageParser<ServerInfo>(() => new ServerInfo());

	private UnknownFieldSet _unknownFields;

	public const int OpenStampFieldNumber = 1;

	private long openStamp_;

	public const int TimezoneOffsetFieldNumber = 2;

	private int timezoneOffset_;

	public const int TimestampFieldNumber = 3;

	private long timestamp_;

	public const int ServerIdFieldNumber = 4;

	private int serverId_;

	public const int ServerNameFieldNumber = 5;

	private string serverName_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ServerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ServerInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long OpenStamp
	{
		get
		{
			return openStamp_;
		}
		set
		{
			openStamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TimezoneOffset
	{
		get
		{
			return timezoneOffset_;
		}
		set
		{
			timezoneOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long Timestamp
	{
		get
		{
			return timestamp_;
		}
		set
		{
			timestamp_ = value;
		}
	}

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
	public ServerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ServerInfo(ServerInfo other)
		: this()
	{
		openStamp_ = other.openStamp_;
		timezoneOffset_ = other.timezoneOffset_;
		timestamp_ = other.timestamp_;
		serverId_ = other.serverId_;
		serverName_ = other.serverName_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ServerInfo Clone()
	{
		return new ServerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ServerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ServerInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OpenStamp != other.OpenStamp)
		{
			return false;
		}
		if (TimezoneOffset != other.TimezoneOffset)
		{
			return false;
		}
		if (Timestamp != other.Timestamp)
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
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OpenStamp != 0L)
		{
			num ^= OpenStamp.GetHashCode();
		}
		if (TimezoneOffset != 0)
		{
			num ^= TimezoneOffset.GetHashCode();
		}
		if (Timestamp != 0L)
		{
			num ^= Timestamp.GetHashCode();
		}
		if (ServerId != 0)
		{
			num ^= ServerId.GetHashCode();
		}
		if (ServerName.Length != 0)
		{
			num ^= ServerName.GetHashCode();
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
		if (OpenStamp != 0L)
		{
			output.WriteRawTag(8);
			output.WriteInt64(OpenStamp);
		}
		if (TimezoneOffset != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(TimezoneOffset);
		}
		if (Timestamp != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(Timestamp);
		}
		if (ServerId != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(ServerId);
		}
		if (ServerName.Length != 0)
		{
			output.WriteRawTag(42);
			output.WriteString(ServerName);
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
		if (OpenStamp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OpenStamp);
		}
		if (TimezoneOffset != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimezoneOffset);
		}
		if (Timestamp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Timestamp);
		}
		if (ServerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ServerId);
		}
		if (ServerName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ServerName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ServerInfo other)
	{
		if (other != null)
		{
			if (other.OpenStamp != 0L)
			{
				OpenStamp = other.OpenStamp;
			}
			if (other.TimezoneOffset != 0)
			{
				TimezoneOffset = other.TimezoneOffset;
			}
			if (other.Timestamp != 0L)
			{
				Timestamp = other.Timestamp;
			}
			if (other.ServerId != 0)
			{
				ServerId = other.ServerId;
			}
			if (other.ServerName.Length != 0)
			{
				ServerName = other.ServerName;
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
				OpenStamp = input.ReadInt64();
				break;
			case 16u:
				TimezoneOffset = input.ReadInt32();
				break;
			case 24u:
				Timestamp = input.ReadInt64();
				break;
			case 32u:
				ServerId = input.ReadInt32();
				break;
			case 42u:
				ServerName = input.ReadString();
				break;
			}
		}
	}
}
