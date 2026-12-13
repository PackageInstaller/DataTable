using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameGetBotListAck : IMessage<BotGameGetBotListAck>, IMessage, IEquatable<BotGameGetBotListAck>, IDeepCloneable<BotGameGetBotListAck>
{
	private static readonly MessageParser<BotGameGetBotListAck> _parser = new MessageParser<BotGameGetBotListAck>(() => new BotGameGetBotListAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int BotTopUsersFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_BotTopUsers_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> BotTopUsers_ = new RepeatedField<string>();

	public const int MyBotUserRanksFieldNumber = 3;

	private static readonly MapField<string, int>.Codec _map_MyBotUserRanks_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<string, int> MyBotUserRanks_ = new MapField<string, int>();

	public const int UserBotInfosFieldNumber = 4;

	private static readonly MapField<string, ProBotGameDisplayInfo>.Codec _map_UserBotInfos_codec = new MapField<string, ProBotGameDisplayInfo>.Codec(FieldCodec.ForString(10u), FieldCodec.ForMessage(18u, ProBotGameDisplayInfo.Parser), 34u);

	private readonly MapField<string, ProBotGameDisplayInfo> UserBotInfos_ = new MapField<string, ProBotGameDisplayInfo>();

	public const int UsersSummaryFieldNumber = 5;

	private static readonly MapField<string, ProUserSummary>.Codec _map_UsersSummary_codec = new MapField<string, ProUserSummary>.Codec(FieldCodec.ForString(10u), FieldCodec.ForMessage(18u, ProUserSummary.Parser), 42u);

	private readonly MapField<string, ProUserSummary> UsersSummary_ = new MapField<string, ProUserSummary>();

	[DebuggerNonUserCode]
	public static MessageParser<BotGameGetBotListAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(9);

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
	public RepeatedField<string> BotTopUsers => BotTopUsers_;

	[DebuggerNonUserCode]
	public MapField<string, int> MyBotUserRanks => MyBotUserRanks_;

	[DebuggerNonUserCode]
	public MapField<string, ProBotGameDisplayInfo> UserBotInfos => UserBotInfos_;

	[DebuggerNonUserCode]
	public MapField<string, ProUserSummary> UsersSummary => UsersSummary_;

	[DebuggerNonUserCode]
	public BotGameGetBotListAck()
	{
	}

	[DebuggerNonUserCode]
	public BotGameGetBotListAck(BotGameGetBotListAck _1)
		: this()
	{
		Result_ = _1.Result_;
		BotTopUsers_ = _1.BotTopUsers_.Clone();
		MyBotUserRanks_ = _1.MyBotUserRanks_.Clone();
		UserBotInfos_ = _1.UserBotInfos_.Clone();
		UsersSummary_ = _1.UsersSummary_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameGetBotListAck Clone()
	{
		return new BotGameGetBotListAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameGetBotListAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameGetBotListAck _1)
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
		if (!BotTopUsers_.Equals(_1.BotTopUsers_))
		{
			return false;
		}
		if (!MyBotUserRanks.Equals(_1.MyBotUserRanks))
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
		num ^= BotTopUsers_.GetHashCode();
		num ^= MyBotUserRanks.GetHashCode();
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
		BotTopUsers_.WriteTo(_1, _repeated_BotTopUsers_codec);
		MyBotUserRanks_.WriteTo(_1, _map_MyBotUserRanks_codec);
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
		num += BotTopUsers_.CalculateSize(_repeated_BotTopUsers_codec);
		num += MyBotUserRanks_.CalculateSize(_map_MyBotUserRanks_codec);
		num += UserBotInfos_.CalculateSize(_map_UserBotInfos_codec);
		num += UsersSummary_.CalculateSize(_map_UsersSummary_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameGetBotListAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			BotTopUsers_.Add(_1.BotTopUsers_);
			MyBotUserRanks_.Add(_1.MyBotUserRanks_);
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
			case 18u:
				BotTopUsers_.AddEntriesFrom(_1, _repeated_BotTopUsers_codec);
				break;
			case 26u:
				MyBotUserRanks_.AddEntriesFrom(_1, _map_MyBotUserRanks_codec);
				break;
			case 34u:
				UserBotInfos_.AddEntriesFrom(_1, _map_UserBotInfos_codec);
				break;
			case 42u:
				UsersSummary_.AddEntriesFrom(_1, _map_UsersSummary_codec);
				break;
			}
		}
	}
}
