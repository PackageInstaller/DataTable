using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaBattleLiveRoomBattleCommandNtf : IMessage<PeakArenaBattleLiveRoomBattleCommandNtf>, IMessage, IEquatable<PeakArenaBattleLiveRoomBattleCommandNtf>, IDeepCloneable<PeakArenaBattleLiveRoomBattleCommandNtf>
{
	private static readonly MessageParser<PeakArenaBattleLiveRoomBattleCommandNtf> _parser = new MessageParser<PeakArenaBattleLiveRoomBattleCommandNtf>(() => new PeakArenaBattleLiveRoomBattleCommandNtf());

	private UnknownFieldSet _unknownFields;

	public const int GameSessionIdFieldNumber = 1;

	private ulong GameSessionId_;

	public const int ProBattleCommandsFieldNumber = 2;

	private static readonly FieldCodec<ProBattleCommand> _repeated_ProBattleCommands_codec = FieldCodec.ForMessage(18u, ProBattleCommand.Parser);

	private readonly RepeatedField<ProBattleCommand> ProBattleCommands_ = new RepeatedField<ProBattleCommand>();

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaBattleLiveRoomBattleCommandNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(58);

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
	public RepeatedField<ProBattleCommand> ProBattleCommands => ProBattleCommands_;

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomBattleCommandNtf()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomBattleCommandNtf(PeakArenaBattleLiveRoomBattleCommandNtf _1)
		: this()
	{
		GameSessionId_ = _1.GameSessionId_;
		ProBattleCommands_ = _1.ProBattleCommands_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomBattleCommandNtf Clone()
	{
		return new PeakArenaBattleLiveRoomBattleCommandNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaBattleLiveRoomBattleCommandNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaBattleLiveRoomBattleCommandNtf _1)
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
		if (GameSessionId != 0L)
		{
			num ^= GameSessionId.GetHashCode();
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
		if (GameSessionId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(GameSessionId);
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
		if (GameSessionId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GameSessionId);
		}
		num += ProBattleCommands_.CalculateSize(_repeated_ProBattleCommands_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaBattleLiveRoomBattleCommandNtf _1)
	{
		if (_1 != null)
		{
			if (_1.GameSessionId != 0L)
			{
				GameSessionId = _1.GameSessionId;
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
				GameSessionId = _1.ReadUInt64();
				break;
			case 18u:
				ProBattleCommands_.AddEntriesFrom(_1, _repeated_ProBattleCommands_codec);
				break;
			}
		}
	}
}
