using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BattleCommandCommitAck : IMessage<BattleCommandCommitAck>, IMessage, IEquatable<BattleCommandCommitAck>, IDeepCloneable<BattleCommandCommitAck>
{
	private static readonly MessageParser<BattleCommandCommitAck> _parser = new MessageParser<BattleCommandCommitAck>(() => new BattleCommandCommitAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GameSessionIdFieldNumber = 2;

	private ulong GameSessionId_;

	public const int ProRawBattleCommandFieldNumber = 3;

	private ByteString ProRawBattleCommand_ = ByteString.Empty;

	[DebuggerNonUserCode]
	public static MessageParser<BattleCommandCommitAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(6);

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
	public ByteString ProRawBattleCommand
	{
		get
		{
			return ProRawBattleCommand_;
		}
		set
		{
			ProRawBattleCommand_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public BattleCommandCommitAck()
	{
	}

	[DebuggerNonUserCode]
	public BattleCommandCommitAck(BattleCommandCommitAck _1)
		: this()
	{
		Result_ = _1.Result_;
		GameSessionId_ = _1.GameSessionId_;
		ProRawBattleCommand_ = _1.ProRawBattleCommand_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleCommandCommitAck Clone()
	{
		return new BattleCommandCommitAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BattleCommandCommitAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleCommandCommitAck _1)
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
		if (ProRawBattleCommand != _1.ProRawBattleCommand)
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
		if (ProRawBattleCommand.Length != 0)
		{
			num ^= ProRawBattleCommand.GetHashCode();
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
		if (ProRawBattleCommand.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteBytes(ProRawBattleCommand);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (GameSessionId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GameSessionId);
		}
		if (ProRawBattleCommand.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(ProRawBattleCommand);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattleCommandCommitAck _1)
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
			if (_1.ProRawBattleCommand.Length != 0)
			{
				ProRawBattleCommand = _1.ProRawBattleCommand;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				GameSessionId = _1.ReadUInt64();
				break;
			case 26u:
				ProRawBattleCommand = _1.ReadBytes();
				break;
			}
		}
	}
}
