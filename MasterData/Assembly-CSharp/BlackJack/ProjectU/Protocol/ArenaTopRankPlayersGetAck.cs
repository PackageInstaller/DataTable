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
	public ArenaTopRankPlayersGetAck(ArenaTopRankPlayersGetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		MineRank_ = _1.MineRank_;
		TopRankPlayers_ = _1.TopRankPlayers_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaTopRankPlayersGetAck Clone()
	{
		return new ArenaTopRankPlayersGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaTopRankPlayersGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaTopRankPlayersGetAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (MineRank != _1.MineRank)
		{
			return false;
		}
		if (!TopRankPlayers_.Equals(_1.TopRankPlayers_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (MineRank != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MineRank);
		}
		TopRankPlayers_.WriteTo(_1, _repeated_TopRankPlayers_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ArenaTopRankPlayersGetAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.MineRank != 0)
			{
				MineRank = _1.MineRank;
			}
			TopRankPlayers_.Add(_1.TopRankPlayers_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				MineRank = _1.ReadInt32();
				break;
			case 26u:
				TopRankPlayers_.AddEntriesFrom(_1, _repeated_TopRankPlayers_codec);
				break;
			}
		}
	}
}
