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
	public BattleCommandCommitReq(BattleCommandCommitReq p1)
		: this()
	{
		GameSessionId_ = p1.GameSessionId_;
		ProRawBattleCommand_ = p1.ProRawBattleCommand_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleCommandCommitReq Clone()
	{
		return new BattleCommandCommitReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BattleCommandCommitReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleCommandCommitReq p1)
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
		if (ProRawBattleCommand != p1.ProRawBattleCommand)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (GameSessionId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(GameSessionId);
		}
		if (ProRawBattleCommand.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteBytes(ProRawBattleCommand);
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
	public void MergeFrom(BattleCommandCommitReq p1)
	{
		if (p1 != null)
		{
			if (p1.GameSessionId != 0L)
			{
				GameSessionId = p1.GameSessionId;
			}
			if (p1.ProRawBattleCommand.Length != 0)
			{
				ProRawBattleCommand = p1.ProRawBattleCommand;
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
			case 18u:
				ProRawBattleCommand = p1.ReadBytes();
				break;
			}
		}
	}
}
