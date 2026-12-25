using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GameSessionSyncAck : IMessage<GameSessionSyncAck>, IMessage, IEquatable<GameSessionSyncAck>, IDeepCloneable<GameSessionSyncAck>
{
	private static readonly MessageParser<GameSessionSyncAck> _parser = new MessageParser<GameSessionSyncAck>(() => new GameSessionSyncAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GameSessionIdFieldNumber = 2;

	private ulong GameSessionId_;

	public const int ServerStepNumFieldNumber = 3;

	private int ServerStepNum_;

	public const int ProBattleCommandsFieldNumber = 4;

	private static readonly FieldCodec<ProBattleCommand> _repeated_ProBattleCommands_codec = FieldCodec.ForMessage(34u, ProBattleCommand.Parser);

	private readonly RepeatedField<ProBattleCommand> ProBattleCommands_ = new RepeatedField<ProBattleCommand>();

	[DebuggerNonUserCode]
	public static MessageParser<GameSessionSyncAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public int ServerStepNum
	{
		get
		{
			return ServerStepNum_;
		}
		set
		{
			ServerStepNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBattleCommand> ProBattleCommands => ProBattleCommands_;

	[DebuggerNonUserCode]
	public GameSessionSyncAck()
	{
	}

	[DebuggerNonUserCode]
	public GameSessionSyncAck(GameSessionSyncAck p1)
		: this()
	{
		Result_ = p1.Result_;
		GameSessionId_ = p1.GameSessionId_;
		ServerStepNum_ = p1.ServerStepNum_;
		ProBattleCommands_ = p1.ProBattleCommands_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GameSessionSyncAck Clone()
	{
		return new GameSessionSyncAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GameSessionSyncAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GameSessionSyncAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (GameSessionId != p1.GameSessionId)
		{
			return false;
		}
		if (ServerStepNum != p1.ServerStepNum)
		{
			return false;
		}
		if (!ProBattleCommands_.Equals(p1.ProBattleCommands_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (GameSessionId != 0L)
		{
			num ^= GameSessionId.GetHashCode();
		}
		if (ServerStepNum != 0)
		{
			num ^= ServerStepNum.GetHashCode();
		}
		num ^= ProBattleCommands_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (GameSessionId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(GameSessionId);
		}
		if (ServerStepNum != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ServerStepNum);
		}
		ProBattleCommands_.WriteTo(p1, _repeated_ProBattleCommands_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (GameSessionId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GameSessionId);
		}
		if (ServerStepNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ServerStepNum);
		}
		num += ProBattleCommands_.CalculateSize(_repeated_ProBattleCommands_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GameSessionSyncAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.GameSessionId != 0L)
			{
				GameSessionId = p1.GameSessionId;
			}
			if (p1.ServerStepNum != 0)
			{
				ServerStepNum = p1.ServerStepNum;
			}
			ProBattleCommands_.Add(p1.ProBattleCommands_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				GameSessionId = p1.ReadUInt64();
				break;
			case 24u:
				ServerStepNum = p1.ReadInt32();
				break;
			case 34u:
				ProBattleCommands_.AddEntriesFrom(p1, _repeated_ProBattleCommands_codec);
				break;
			}
		}
	}
}
