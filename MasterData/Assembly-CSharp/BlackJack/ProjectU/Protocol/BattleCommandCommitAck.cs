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
	public BattleCommandCommitAck(BattleCommandCommitAck p1)
		: this()
	{
		Result_ = p1.Result_;
		GameSessionId_ = p1.GameSessionId_;
		ProRawBattleCommand_ = p1.ProRawBattleCommand_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleCommandCommitAck Clone()
	{
		return new BattleCommandCommitAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BattleCommandCommitAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleCommandCommitAck p1)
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
		if (ProRawBattleCommand.Length != 0)
		{
			p1.WriteRawTag(26);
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
	public void MergeFrom(BattleCommandCommitAck p1)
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				GameSessionId = p1.ReadUInt64();
				break;
			case 26u:
				ProRawBattleCommand = p1.ReadBytes();
				break;
			}
		}
	}
}
