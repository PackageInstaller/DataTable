using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_DownloadLobbyRes : IMessage<SC_DownloadLobbyRes>, IMessage, IEquatable<SC_DownloadLobbyRes>, IDeepCloneable<SC_DownloadLobbyRes>
{
	private static readonly MessageParser<SC_DownloadLobbyRes> _parser = new MessageParser<SC_DownloadLobbyRes>(() => new SC_DownloadLobbyRes());

	private UnknownFieldSet _unknownFields;

	public const int LobbyModeIdFieldNumber = 1;

	private int lobbyModeId_;

	public const int NotifyMapIdFieldNumber = 2;

	private int notifyMapId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_DownloadLobbyRes> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(52);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LobbyModeId
	{
		get
		{
			return lobbyModeId_;
		}
		set
		{
			lobbyModeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NotifyMapId
	{
		get
		{
			return notifyMapId_;
		}
		set
		{
			notifyMapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_DownloadLobbyRes()
	{
	}

	[DebuggerNonUserCode]
	public SC_DownloadLobbyRes(SC_DownloadLobbyRes other)
		: this()
	{
		lobbyModeId_ = other.lobbyModeId_;
		notifyMapId_ = other.notifyMapId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_DownloadLobbyRes Clone()
	{
		return new SC_DownloadLobbyRes(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_DownloadLobbyRes);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_DownloadLobbyRes other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LobbyModeId != other.LobbyModeId)
		{
			return false;
		}
		if (NotifyMapId != other.NotifyMapId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LobbyModeId != 0)
		{
			num ^= LobbyModeId.GetHashCode();
		}
		if (NotifyMapId != 0)
		{
			num ^= NotifyMapId.GetHashCode();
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
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(LobbyModeId);
		}
		if (NotifyMapId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(NotifyMapId);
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
		if (LobbyModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LobbyModeId);
		}
		if (NotifyMapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NotifyMapId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_DownloadLobbyRes other)
	{
		if (other != null)
		{
			if (other.LobbyModeId != 0)
			{
				LobbyModeId = other.LobbyModeId;
			}
			if (other.NotifyMapId != 0)
			{
				NotifyMapId = other.NotifyMapId;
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
				LobbyModeId = input.ReadInt32();
				break;
			case 16u:
				NotifyMapId = input.ReadInt32();
				break;
			}
		}
	}
}
