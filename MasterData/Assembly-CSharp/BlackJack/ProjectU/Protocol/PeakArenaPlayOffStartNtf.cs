using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaPlayOffStartNtf : IMessage<PeakArenaPlayOffStartNtf>, IMessage, IEquatable<PeakArenaPlayOffStartNtf>, IDeepCloneable<PeakArenaPlayOffStartNtf>
{
	private static readonly MessageParser<PeakArenaPlayOffStartNtf> _parser = new MessageParser<PeakArenaPlayOffStartNtf>(() => new PeakArenaPlayOffStartNtf());

	private UnknownFieldSet _unknownFields;

	public const int GameSessionIdFieldNumber = 1;

	private ulong GameSessionId_;

	public const int MatchupIdFieldNumber = 2;

	private int MatchupId_;

	public const int BattleIndexFieldNumber = 3;

	private int BattleIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaPlayOffStartNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(48);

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
	public int MatchupId
	{
		get
		{
			return MatchupId_;
		}
		set
		{
			MatchupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleIndex
	{
		get
		{
			return BattleIndex_;
		}
		set
		{
			BattleIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffStartNtf()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffStartNtf(PeakArenaPlayOffStartNtf _1)
		: this()
	{
		GameSessionId_ = _1.GameSessionId_;
		MatchupId_ = _1.MatchupId_;
		BattleIndex_ = _1.BattleIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffStartNtf Clone()
	{
		return new PeakArenaPlayOffStartNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaPlayOffStartNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaPlayOffStartNtf _1)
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
		if (MatchupId != _1.MatchupId)
		{
			return false;
		}
		if (BattleIndex != _1.BattleIndex)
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
		if (MatchupId != 0)
		{
			num ^= MatchupId.GetHashCode();
		}
		if (BattleIndex != 0)
		{
			num ^= BattleIndex.GetHashCode();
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
		if (MatchupId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MatchupId);
		}
		if (BattleIndex != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleIndex);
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
		if (MatchupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchupId);
		}
		if (BattleIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaPlayOffStartNtf _1)
	{
		if (_1 != null)
		{
			if (_1.GameSessionId != 0L)
			{
				GameSessionId = _1.GameSessionId;
			}
			if (_1.MatchupId != 0)
			{
				MatchupId = _1.MatchupId;
			}
			if (_1.BattleIndex != 0)
			{
				BattleIndex = _1.BattleIndex;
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
			case 16u:
				MatchupId = _1.ReadInt32();
				break;
			case 24u:
				BattleIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
