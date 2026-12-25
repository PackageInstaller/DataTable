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
	public BotGameGetBotListAck(BotGameGetBotListAck p1)
		: this()
	{
		Result_ = p1.Result_;
		BotTopUsers_ = p1.BotTopUsers_.Clone();
		MyBotUserRanks_ = p1.MyBotUserRanks_.Clone();
		UserBotInfos_ = p1.UserBotInfos_.Clone();
		UsersSummary_ = p1.UsersSummary_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameGetBotListAck Clone()
	{
		return new BotGameGetBotListAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameGetBotListAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameGetBotListAck p1)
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
		if (!BotTopUsers_.Equals(p1.BotTopUsers_))
		{
			return false;
		}
		if (!MyBotUserRanks.Equals(p1.MyBotUserRanks))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		BotTopUsers_.WriteTo(p1, _repeated_BotTopUsers_codec);
		MyBotUserRanks_.WriteTo(p1, _map_MyBotUserRanks_codec);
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
	public void MergeFrom(BotGameGetBotListAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			BotTopUsers_.Add(p1.BotTopUsers_);
			MyBotUserRanks_.Add(p1.MyBotUserRanks_);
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
			case 18u:
				BotTopUsers_.AddEntriesFrom(p1, _repeated_BotTopUsers_codec);
				break;
			case 26u:
				MyBotUserRanks_.AddEntriesFrom(p1, _map_MyBotUserRanks_codec);
				break;
			case 34u:
				UserBotInfos_.AddEntriesFrom(p1, _map_UserBotInfos_codec);
				break;
			case 42u:
				UsersSummary_.AddEntriesFrom(p1, _map_UsersSummary_codec);
				break;
			}
		}
	}
}
