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
	public BotGameGetCompeteUsersAck(BotGameGetCompeteUsersAck p1)
		: this()
	{
		Result_ = p1.Result_;
		UserNum_ = p1.UserNum_;
		RankInfos_ = p1.RankInfos_.Clone();
		ScoreInfos_ = p1.ScoreInfos_.Clone();
		UserBotInfos_ = p1.UserBotInfos_.Clone();
		UsersSummary_ = p1.UsersSummary_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameGetCompeteUsersAck Clone()
	{
		return new BotGameGetCompeteUsersAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameGetCompeteUsersAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameGetCompeteUsersAck p1)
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
		if (UserNum != p1.UserNum)
		{
			return false;
		}
		if (!RankInfos.Equals(p1.RankInfos))
		{
			return false;
		}
		if (!ScoreInfos.Equals(p1.ScoreInfos))
		{
			return false;
		}
		if (!UserBotInfos.Equals(p1.UserBotInfos))
		{
			return false;
		}
		if (!UsersSummary.Equals(p1.UsersSummary))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (UserNum != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(UserNum);
		}
		RankInfos_.WriteTo(p1, _map_RankInfos_codec);
		ScoreInfos_.WriteTo(p1, _map_ScoreInfos_codec);
		UserBotInfos_.WriteTo(p1, _map_UserBotInfos_codec);
		UsersSummary_.WriteTo(p1, _map_UsersSummary_codec);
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
	public void MergeFrom(BotGameGetCompeteUsersAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.UserNum != 0)
			{
				UserNum = p1.UserNum;
			}
			RankInfos_.Add(p1.RankInfos_);
			ScoreInfos_.Add(p1.ScoreInfos_);
			UserBotInfos_.Add(p1.UserBotInfos_);
			UsersSummary_.Add(p1.UsersSummary_);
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
				UserNum = p1.ReadInt32();
				break;
			case 26u:
				RankInfos_.AddEntriesFrom(p1, _map_RankInfos_codec);
				break;
			case 34u:
				ScoreInfos_.AddEntriesFrom(p1, _map_ScoreInfos_codec);
				break;
			case 42u:
				UserBotInfos_.AddEntriesFrom(p1, _map_UserBotInfos_codec);
				break;
			case 50u:
				UsersSummary_.AddEntriesFrom(p1, _map_UsersSummary_codec);
				break;
			}
		}
	}
}
