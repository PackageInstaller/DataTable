using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameRankQueryAck : IMessage<BotGameRankQueryAck>, IMessage, IEquatable<BotGameRankQueryAck>, IDeepCloneable<BotGameRankQueryAck>
{
	private static readonly MessageParser<BotGameRankQueryAck> _parser = new MessageParser<BotGameRankQueryAck>(() => new BotGameRankQueryAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RankTypeFieldNumber = 2;

	private int RankType_;

	public const int P0FieldNumber = 3;

	private int P0_;

	public const int UserRanksFieldNumber = 4;

	private static readonly MapField<string, int>.Codec _map_UserRanks_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10u), FieldCodec.ForInt32(16u), 34u);

	private readonly MapField<string, int> UserRanks_ = new MapField<string, int>();

	public const int UserScoresFieldNumber = 5;

	private static readonly MapField<string, int>.Codec _map_UserScores_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10u), FieldCodec.ForInt32(16u), 42u);

	private readonly MapField<string, int> UserScores_ = new MapField<string, int>();

	[DebuggerNonUserCode]
	public static MessageParser<BotGameRankQueryAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(29);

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
	public int RankType
	{
		get
		{
			return RankType_;
		}
		set
		{
			RankType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P0
	{
		get
		{
			return P0_;
		}
		set
		{
			P0_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<string, int> UserRanks => UserRanks_;

	[DebuggerNonUserCode]
	public MapField<string, int> UserScores => UserScores_;

	[DebuggerNonUserCode]
	public BotGameRankQueryAck()
	{
	}

	[DebuggerNonUserCode]
	public BotGameRankQueryAck(BotGameRankQueryAck p1)
		: this()
	{
		Result_ = p1.Result_;
		RankType_ = p1.RankType_;
		P0_ = p1.P0_;
		UserRanks_ = p1.UserRanks_.Clone();
		UserScores_ = p1.UserScores_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameRankQueryAck Clone()
	{
		return new BotGameRankQueryAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameRankQueryAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameRankQueryAck p1)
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
		if (RankType != p1.RankType)
		{
			return false;
		}
		if (P0 != p1.P0)
		{
			return false;
		}
		if (!UserRanks.Equals(p1.UserRanks))
		{
			return false;
		}
		if (!UserScores.Equals(p1.UserScores))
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
		if (RankType != 0)
		{
			num ^= RankType.GetHashCode();
		}
		if (P0 != 0)
		{
			num ^= P0.GetHashCode();
		}
		num ^= UserRanks.GetHashCode();
		num ^= UserScores.GetHashCode();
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
		if (RankType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RankType);
		}
		if (P0 != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(P0);
		}
		UserRanks_.WriteTo(p1, _map_UserRanks_codec);
		UserScores_.WriteTo(p1, _map_UserScores_codec);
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
		if (RankType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankType);
		}
		if (P0 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P0);
		}
		num += UserRanks_.CalculateSize(_map_UserRanks_codec);
		num += UserScores_.CalculateSize(_map_UserScores_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameRankQueryAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.RankType != 0)
			{
				RankType = p1.RankType;
			}
			if (p1.P0 != 0)
			{
				P0 = p1.P0;
			}
			UserRanks_.Add(p1.UserRanks_);
			UserScores_.Add(p1.UserScores_);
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
				RankType = p1.ReadInt32();
				break;
			case 24u:
				P0 = p1.ReadInt32();
				break;
			case 34u:
				UserRanks_.AddEntriesFrom(p1, _map_UserRanks_codec);
				break;
			case 42u:
				UserScores_.AddEntriesFrom(p1, _map_UserScores_codec);
				break;
			}
		}
	}
}
