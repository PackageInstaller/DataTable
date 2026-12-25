using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaTopRankPlayersGetAck : IMessage<ArenaTopRankPlayersGetAck>, IMessage, IEquatable<ArenaTopRankPlayersGetAck>, IDeepCloneable<ArenaTopRankPlayersGetAck>
{
	private static readonly MessageParser<ArenaTopRankPlayersGetAck> _parser = new MessageParser<ArenaTopRankPlayersGetAck>(() => new ArenaTopRankPlayersGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int MineRankFieldNumber = 2;

	private int MineRank_;

	public const int TopRankPlayersFieldNumber = 3;

	private static readonly FieldCodec<ProArenaTopRankUserSummary> _repeated_TopRankPlayers_codec = FieldCodec.ForMessage(26u, ProArenaTopRankUserSummary.Parser);

	private readonly RepeatedField<ProArenaTopRankUserSummary> TopRankPlayers_ = new RepeatedField<ProArenaTopRankUserSummary>();

	[DebuggerNonUserCode]
	public static MessageParser<ArenaTopRankPlayersGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(11);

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
	public int MineRank
	{
		get
		{
			return MineRank_;
		}
		set
		{
			MineRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProArenaTopRankUserSummary> TopRankPlayers => TopRankPlayers_;

	[DebuggerNonUserCode]
	public ArenaTopRankPlayersGetAck()
	{
	}

	[DebuggerNonUserCode]
	public ArenaTopRankPlayersGetAck(ArenaTopRankPlayersGetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		MineRank_ = p1.MineRank_;
		TopRankPlayers_ = p1.TopRankPlayers_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaTopRankPlayersGetAck Clone()
	{
		return new ArenaTopRankPlayersGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaTopRankPlayersGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaTopRankPlayersGetAck p1)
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
		if (MineRank != p1.MineRank)
		{
			return false;
		}
		if (!TopRankPlayers_.Equals(p1.TopRankPlayers_))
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
		if (MineRank != 0)
		{
			num ^= MineRank.GetHashCode();
		}
		num ^= TopRankPlayers_.GetHashCode();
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
		if (MineRank != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MineRank);
		}
		TopRankPlayers_.WriteTo(p1, _repeated_TopRankPlayers_codec);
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
		if (MineRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MineRank);
		}
		num += TopRankPlayers_.CalculateSize(_repeated_TopRankPlayers_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaTopRankPlayersGetAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.MineRank != 0)
			{
				MineRank = p1.MineRank;
			}
			TopRankPlayers_.Add(p1.TopRankPlayers_);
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
				MineRank = p1.ReadInt32();
				break;
			case 26u:
				TopRankPlayers_.AddEntriesFrom(p1, _repeated_TopRankPlayers_codec);
				break;
			}
		}
	}
}
