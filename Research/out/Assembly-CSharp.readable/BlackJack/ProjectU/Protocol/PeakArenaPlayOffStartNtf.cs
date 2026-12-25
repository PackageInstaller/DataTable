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
	public PeakArenaPlayOffStartNtf(PeakArenaPlayOffStartNtf p1)
		: this()
	{
		GameSessionId_ = p1.GameSessionId_;
		MatchupId_ = p1.MatchupId_;
		BattleIndex_ = p1.BattleIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaPlayOffStartNtf Clone()
	{
		return new PeakArenaPlayOffStartNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaPlayOffStartNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaPlayOffStartNtf p1)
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
		if (MatchupId != p1.MatchupId)
		{
			return false;
		}
		if (BattleIndex != p1.BattleIndex)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (GameSessionId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(GameSessionId);
		}
		if (MatchupId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MatchupId);
		}
		if (BattleIndex != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleIndex);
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
	public void MergeFrom(PeakArenaPlayOffStartNtf p1)
	{
		if (p1 != null)
		{
			if (p1.GameSessionId != 0L)
			{
				GameSessionId = p1.GameSessionId;
			}
			if (p1.MatchupId != 0)
			{
				MatchupId = p1.MatchupId;
			}
			if (p1.BattleIndex != 0)
			{
				BattleIndex = p1.BattleIndex;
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
			case 16u:
				MatchupId = p1.ReadInt32();
				break;
			case 24u:
				BattleIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
