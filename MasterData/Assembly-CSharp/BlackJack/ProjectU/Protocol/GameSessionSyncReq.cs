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
	public GameSessionSyncReq(GameSessionSyncReq p1)
		: this()
	{
		GameSessionId_ = p1.GameSessionId_;
		ControllerId_ = p1.ControllerId_;
		ClientStepNum_ = p1.ClientStepNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GameSessionSyncReq Clone()
	{
		return new GameSessionSyncReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GameSessionSyncReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GameSessionSyncReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GameSessionId != p1.GameSessionId)
		{
			return false;
		}
		if (ControllerId != p1.ControllerId)
		{
			return false;
		}
		if (ClientStepNum != p1.ClientStepNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (GameSessionId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(GameSessionId);
		}
		if (ControllerId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ControllerId);
		}
		if (ClientStepNum != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ClientStepNum);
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
	public void MergeFrom(GameSessionSyncReq p1)
	{
		if (p1 != null)
		{
			if (p1.GameSessionId != 0L)
			{
				GameSessionId = p1.GameSessionId;
			}
			if (p1.ControllerId != 0)
			{
				ControllerId = p1.ControllerId;
			}
			if (p1.ClientStepNum != 0)
			{
				ClientStepNum = p1.ClientStepNum;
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
			case 8u:
				GameSessionId = p1.ReadUInt64();
				break;
			case 16u:
				ControllerId = p1.ReadInt32();
				break;
			case 24u:
				ClientStepNum = p1.ReadInt32();
				break;
			}
		}
	}
}
