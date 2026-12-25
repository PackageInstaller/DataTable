using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GameSessionSyncNtf : IMessage<GameSessionSyncNtf>, IMessage, IEquatable<GameSessionSyncNtf>, IDeepCloneable<GameSessionSyncNtf>
{
	private static readonly MessageParser<GameSessionSyncNtf> _parser = new MessageParser<GameSessionSyncNtf>(() => new GameSessionSyncNtf());

	private UnknownFieldSet _unknownFields;

	public const int GameSessionIdFieldNumber = 2;

	private ulong GameSessionId_;

	public const int BattleCommandFieldNumber = 1;

	private static readonly FieldCodec<ProBattleCommand> _repeated_BattleCommand_codec = FieldCodec.ForMessage(10u, ProBattleCommand.Parser);

	private readonly RepeatedField<ProBattleCommand> BattleCommand_ = new RepeatedField<ProBattleCommand>();

	[DebuggerNonUserCode]
	public static MessageParser<GameSessionSyncNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(4);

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
	public RepeatedField<ProBattleCommand> BattleCommand => BattleCommand_;

	[DebuggerNonUserCode]
	public GameSessionSyncNtf()
	{
	}

	[DebuggerNonUserCode]
	public GameSessionSyncNtf(GameSessionSyncNtf p1)
		: this()
	{
		GameSessionId_ = p1.GameSessionId_;
		BattleCommand_ = p1.BattleCommand_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GameSessionSyncNtf Clone()
	{
		return new GameSessionSyncNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GameSessionSyncNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GameSessionSyncNtf p1)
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
		if (!BattleCommand_.Equals(p1.BattleCommand_))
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
		num ^= BattleCommand_.GetHashCode();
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
		BattleCommand_.WriteTo(p1, _repeated_BattleCommand_codec);
		if (GameSessionId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(GameSessionId);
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
		num += BattleCommand_.CalculateSize(_repeated_BattleCommand_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GameSessionSyncNtf p1)
	{
		if (p1 != null)
		{
			if (p1.GameSessionId != 0L)
			{
				GameSessionId = p1.GameSessionId;
			}
			BattleCommand_.Add(p1.BattleCommand_);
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
			case 10u:
				BattleCommand_.AddEntriesFrom(p1, _repeated_BattleCommand_codec);
				break;
			case 16u:
				GameSessionId = p1.ReadUInt64();
				break;
			}
		}
	}
}
