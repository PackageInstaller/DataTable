using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GameSessionSyncReq : IMessage<GameSessionSyncReq>, IMessage, IEquatable<GameSessionSyncReq>, IDeepCloneable<GameSessionSyncReq>
{
	private static readonly MessageParser<GameSessionSyncReq> _parser = new MessageParser<GameSessionSyncReq>(() => new GameSessionSyncReq());

	private UnknownFieldSet _unknownFields;

	public const int GameSessionIdFieldNumber = 1;

	private ulong GameSessionId_;

	public const int ControllerIdFieldNumber = 2;

	private int ControllerId_;

	public const int ClientStepNumFieldNumber = 3;

	private int ClientStepNum_;

	[DebuggerNonUserCode]
	public static MessageParser<GameSessionSyncReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong GameSessionId
	{
		get
		{
			return GameSessionId_;
		}
		set
		{
			GameSessionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ControllerId
	{
		get
		{
			return ControllerId_;
		}
		set
		{
			ControllerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ClientStepNum
	{
		get
		{
			return ClientStepNum_;
		}
		set
		{
			ClientStepNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GameSessionSyncReq()
	{
	}

	[DebuggerNonUserCode]
	public GameSessionSyncReq(GameSessionSyncReq _1)
		: this()
	{
		GameSessionId_ = _1.GameSessionId_;
		ControllerId_ = _1.ControllerId_;
		ClientStepNum_ = _1.ClientStepNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GameSessionSyncReq Clone()
	{
		return new GameSessionSyncReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GameSessionSyncReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GameSessionSyncReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GameSessionId != _1.GameSessionId)
		{
			return false;
		}
		if (ControllerId != _1.ControllerId)
		{
			return false;
		}
		if (ClientStepNum != _1.ClientStepNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameSessionId != 0L)
		{
			num ^= GameSessionId.GetHashCode();
		}
		if (ControllerId != 0)
		{
			num ^= ControllerId.GetHashCode();
		}
		if (ClientStepNum != 0)
		{
			num ^= ClientStepNum.GetHashCode();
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
		if (GameSessionId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(GameSessionId);
		}
		if (ControllerId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ControllerId);
		}
		if (ClientStepNum != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ClientStepNum);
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
		if (GameSessionId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GameSessionId);
		}
		if (ControllerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControllerId);
		}
		if (ClientStepNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ClientStepNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GameSessionSyncReq _1)
	{
		if (_1 != null)
		{
			if (_1.GameSessionId != 0L)
			{
				GameSessionId = _1.GameSessionId;
			}
			if (_1.ControllerId != 0)
			{
				ControllerId = _1.ControllerId;
			}
			if (_1.ClientStepNum != 0)
			{
				ClientStepNum = _1.ClientStepNum;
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
			case 8u:
				GameSessionId = _1.ReadUInt64();
				break;
			case 16u:
				ControllerId = _1.ReadInt32();
				break;
			case 24u:
				ClientStepNum = _1.ReadInt32();
				break;
			}
		}
	}
}
