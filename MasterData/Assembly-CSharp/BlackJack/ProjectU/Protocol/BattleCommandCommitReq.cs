using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BattleCommandCommitReq : IMessage<BattleCommandCommitReq>, IMessage, IEquatable<BattleCommandCommitReq>, IDeepCloneable<BattleCommandCommitReq>
{
	private static readonly MessageParser<BattleCommandCommitReq> _parser = new MessageParser<BattleCommandCommitReq>(() => new BattleCommandCommitReq());

	private UnknownFieldSet _unknownFields;

	public const int GameSessionIdFieldNumber = 1;

	private ulong GameSessionId_;

	public const int ProRawBattleCommandFieldNumber = 2;

	private ByteString ProRawBattleCommand_ = ByteString.Empty;

	[DebuggerNonUserCode]
	public static MessageParser<BattleCommandCommitReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(5);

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
	public BattleCommandCommitReq()
	{
	}

	[DebuggerNonUserCode]
	public BattleCommandCommitReq(BattleCommandCommitReq _1)
		: this()
	{
		GameSessionId_ = _1.GameSessionId_;
		ProRawBattleCommand_ = _1.ProRawBattleCommand_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleCommandCommitReq Clone()
	{
		return new BattleCommandCommitReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BattleCommandCommitReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleCommandCommitReq _1)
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
		if (GameSessionId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(GameSessionId);
		}
		if (ProRawBattleCommand.Length != 0)
		{
			_1.WriteRawTag(18);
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
	public void MergeFrom(BattleCommandCommitReq _1)
	{
		if (_1 != null)
		{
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
				GameSessionId = _1.ReadUInt64();
				break;
			case 18u:
				ProRawBattleCommand = _1.ReadBytes();
				break;
			}
		}
	}
}
