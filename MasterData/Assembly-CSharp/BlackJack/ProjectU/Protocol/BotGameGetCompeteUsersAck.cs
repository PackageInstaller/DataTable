using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameGetCompeteUsersAck : IMessage<BotGameGetCompeteUsersAck>, IMessage, IEquatable<BotGameGetCompeteUsersAck>, IDeepCloneable<BotGameGetCompeteUsersAck>
{
	private static readonly MessageParser<BotGameGetCompeteUsersAck> _parser = new MessageParser<BotGameGetCompeteUsersAck>(() => new BotGameGetCompeteUsersAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UserNumFieldNumber = 2;

	private int UserNum_;

	public const int RankInfosFieldNumber = 3;

	private static readonly MapField<string, int>.Codec _map_RankInfos_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<string, int> RankInfos_ = new MapField<string, int>();

	public const int ScoreInfosFieldNumber = 4;

	private static readonly MapField<string, int>.Codec _map_ScoreInfos_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10u), FieldCodec.ForInt32(16u), 34u);

	private readonly MapField<string, int> ScoreInfos_ = new MapField<string, int>();

	public const int UserBotInfosFieldNumber = 5;

	private static readonly MapField<string, ProBotGameDisplayInfo>.Codec _map_UserBotInfos_codec = new MapField<string, ProBotGameDisplayInfo>.Codec(FieldCodec.ForString(10u), FieldCodec.ForMessage(18u, ProBotGameDisplayInfo.Parser), 42u);

	private readonly MapField<string, ProBotGameDisplayInfo> UserBotInfos_ = new MapField<string, ProBotGameDisplayInfo>();

	public const int UsersSummaryFieldNumber = 6;

	private static readonly MapField<string, ProUserSummary>.Codec _map_UsersSummary_codec = new MapField<string, ProUserSummary>.Codec(FieldCodec.ForString(10u), FieldCodec.ForMessage(18u, ProUserSummary.Parser), 50u);

	private readonly MapField<string, ProUserSummary> UsersSummary_ = new MapField<string, ProUserSummary>();

	[DebuggerNonUserCode]
	public static MessageParser<BotGameGetCompeteUsersAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(25);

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
	public int UserNum
	{
		get
		{
			return UserNum_;
		}
		set
		{
			UserNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<string, int> RankInfos => RankInfos_;

	[DebuggerNonUserCode]
	public MapField<string, int> ScoreInfos => ScoreInfos_;

	[DebuggerNonUserCode]
	public MapField<string, ProBotGameDisplayInfo> UserBotInfos => UserBotInfos_;

	[DebuggerNonUserCode]
	public MapField<string, ProUserSummary> UsersSummary => UsersSummary_;

	[DebuggerNonUserCode]
	public BotGameGetCompeteUsersAck()
	{
	}

	[DebuggerNonUserCode]
	public BotGameGetCompeteUsersAck(BotGameGetCompeteUsersAck _1)
		: this()
	{
		Result_ = _1.Result_;
		UserNum_ = _1.UserNum_;
		RankInfos_ = _1.RankInfos_.Clone();
		ScoreInfos_ = _1.ScoreInfos_.Clone();
		UserBotInfos_ = _1.UserBotInfos_.Clone();
		UsersSummary_ = _1.UsersSummary_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameGetCompeteUsersAck Clone()
	{
		return new BotGameGetCompeteUsersAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameGetCompeteUsersAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameGetCompeteUsersAck _1)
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
		if (UserNum != _1.UserNum)
		{
			return false;
		}
		if (!RankInfos.Equals(_1.RankInfos))
		{
			return false;
		}
		if (!ScoreInfos.Equals(_1.ScoreInfos))
		{
			return false;
		}
		if (!UserBotInfos.Equals(_1.UserBotInfos))
		{
			return false;
		}
		if (!UsersSummary.Equals(_1.UsersSummary))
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
		if (UserNum != 0)
		{
			num ^= UserNum.GetHashCode();
		}
		num ^= RankInfos.GetHashCode();
		num ^= ScoreInfos.GetHashCode();
		num ^= UserBotInfos.GetHashCode();
		num ^= UsersSummary.GetHashCode();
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
		if (UserNum != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(UserNum);
		}
		RankInfos_.WriteTo(_1, _map_RankInfos_codec);
		ScoreInfos_.WriteTo(_1, _map_ScoreInfos_codec);
		UserBotInfos_.WriteTo(_1, _map_UserBotInfos_codec);
		UsersSummary_.WriteTo(_1, _map_UsersSummary_codec);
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
		if (UserNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UserNum);
		}
		num += RankInfos_.CalculateSize(_map_RankInfos_codec);
		num += ScoreInfos_.CalculateSize(_map_ScoreInfos_codec);
		num += UserBotInfos_.CalculateSize(_map_UserBotInfos_codec);
		num += UsersSummary_.CalculateSize(_map_UsersSummary_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameGetCompeteUsersAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.UserNum != 0)
			{
				UserNum = _1.UserNum;
			}
			RankInfos_.Add(_1.RankInfos_);
			ScoreInfos_.Add(_1.ScoreInfos_);
			UserBotInfos_.Add(_1.UserBotInfos_);
			UsersSummary_.Add(_1.UsersSummary_);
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
				UserNum = _1.ReadInt32();
				break;
			case 26u:
				RankInfos_.AddEntriesFrom(_1, _map_RankInfos_codec);
				break;
			case 34u:
				ScoreInfos_.AddEntriesFrom(_1, _map_ScoreInfos_codec);
				break;
			case 42u:
				UserBotInfos_.AddEntriesFrom(_1, _map_UserBotInfos_codec);
				break;
			case 50u:
				UsersSummary_.AddEntriesFrom(_1, _map_UsersSummary_codec);
				break;
			}
		}
	}
}
