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
	public GameSessionSyncAck(GameSessionSyncAck _1)
		: this()
	{
		Result_ = _1.Result_;
		GameSessionId_ = _1.GameSessionId_;
		ServerStepNum_ = _1.ServerStepNum_;
		ProBattleCommands_ = _1.ProBattleCommands_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GameSessionSyncAck Clone()
	{
		return new GameSessionSyncAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GameSessionSyncAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GameSessionSyncAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (GameSessionId != _1.GameSessionId)
		{
			return false;
		}
		if (ServerStepNum != _1.ServerStepNum)
		{
			return false;
		}
		if (!ProBattleCommands_.Equals(_1.ProBattleCommands_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (GameSessionId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(GameSessionId);
		}
		if (ServerStepNum != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ServerStepNum);
		}
		ProBattleCommands_.WriteTo(_1, _repeated_ProBattleCommands_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(GameSessionSyncAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.GameSessionId != 0L)
			{
				GameSessionId = _1.GameSessionId;
			}
			if (_1.ServerStepNum != 0)
			{
				ServerStepNum = _1.ServerStepNum;
			}
			ProBattleCommands_.Add(_1.ProBattleCommands_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				GameSessionId = _1.ReadUInt64();
				break;
			case 24u:
				ServerStepNum = _1.ReadInt32();
				break;
			case 34u:
				ProBattleCommands_.AddEntriesFrom(_1, _repeated_ProBattleCommands_codec);
				break;
			}
		}
	}
}
