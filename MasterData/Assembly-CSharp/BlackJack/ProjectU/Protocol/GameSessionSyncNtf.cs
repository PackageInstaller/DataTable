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
	public GameSessionSyncNtf(GameSessionSyncNtf _1)
		: this()
	{
		GameSessionId_ = _1.GameSessionId_;
		BattleCommand_ = _1.BattleCommand_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GameSessionSyncNtf Clone()
	{
		return new GameSessionSyncNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GameSessionSyncNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GameSessionSyncNtf _1)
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
		if (!BattleCommand_.Equals(_1.BattleCommand_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		BattleCommand_.WriteTo(_1, _repeated_BattleCommand_codec);
		if (GameSessionId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(GameSessionId);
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
		num += BattleCommand_.CalculateSize(_repeated_BattleCommand_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GameSessionSyncNtf _1)
	{
		if (_1 != null)
		{
			if (_1.GameSessionId != 0L)
			{
				GameSessionId = _1.GameSessionId;
			}
			BattleCommand_.Add(_1.BattleCommand_);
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
			case 10u:
				BattleCommand_.AddEntriesFrom(_1, _repeated_BattleCommand_codec);
				break;
			case 16u:
				GameSessionId = _1.ReadUInt64();
				break;
			}
		}
	}
}
