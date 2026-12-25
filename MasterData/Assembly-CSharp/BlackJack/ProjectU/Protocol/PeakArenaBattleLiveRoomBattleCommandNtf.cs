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
	public PeakArenaBattleLiveRoomBattleCommandNtf(PeakArenaBattleLiveRoomBattleCommandNtf p1)
		: this()
	{
		GameSessionId_ = p1.GameSessionId_;
		ProBattleCommands_ = p1.ProBattleCommands_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaBattleLiveRoomBattleCommandNtf Clone()
	{
		return new PeakArenaBattleLiveRoomBattleCommandNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaBattleLiveRoomBattleCommandNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaBattleLiveRoomBattleCommandNtf p1)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (GameSessionId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(GameSessionId);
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
	public void MergeFrom(PeakArenaBattleLiveRoomBattleCommandNtf p1)
	{
		if (p1 != null)
		{
			if (p1.GameSessionId != 0L)
			{
				GameSessionId = p1.GameSessionId;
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
				GameSessionId = p1.ReadUInt64();
				break;
			case 18u:
				ProBattleCommands_.AddEntriesFrom(p1, _repeated_ProBattleCommands_codec);
				break;
			}
		}
	}
}
