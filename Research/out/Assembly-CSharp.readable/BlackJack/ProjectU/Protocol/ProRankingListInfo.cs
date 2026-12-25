using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRankingListInfo : IMessage<ProRankingListInfo>, IMessage, IEquatable<ProRankingListInfo>, IDeepCloneable<ProRankingListInfo>
{
	private static readonly MessageParser<ProRankingListInfo> _parser = new MessageParser<ProRankingListInfo>(() => new ProRankingListInfo());

	private UnknownFieldSet _unknownFields;

	public const int RankingListTypeFieldNumber = 1;

	private int RankingListType_;

	public const int P1FieldNumber = 2;

	private int P1_;

	public const int ScoreFieldNumber = 3;

	private int Score_;

	public const int CurrRankFieldNumber = 4;

	private int CurrRank_;

	public const int LastRankFieldNumber = 5;

	private int LastRank_;

	public const int PlayerListFieldNumber = 6;

	private static readonly FieldCodec<ProRankingListPlayerInfo> _repeated_PlayerList_codec = FieldCodec.ForMessage(50u, ProRankingListPlayerInfo.Parser);

	private readonly RepeatedField<ProRankingListPlayerInfo> PlayerList_ = new RepeatedField<ProRankingListPlayerInfo>();

	public const int GuildListFieldNumber = 7;

	private static readonly FieldCodec<ProGuildSimpleInfo> _repeated_GuildList_codec = FieldCodec.ForMessage(58u, ProGuildSimpleInfo.Parser);

	private readonly RepeatedField<ProGuildSimpleInfo> GuildList_ = new RepeatedField<ProGuildSimpleInfo>();

	public const int RankCountFieldNumber = 8;

	private int RankCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRankingListInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(137);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RankingListType
	{
		get
		{
			return RankingListType_;
		}
		set
		{
			RankingListType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurrRank
	{
		get
		{
			return CurrRank_;
		}
		set
		{
			CurrRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastRank
	{
		get
		{
			return LastRank_;
		}
		set
		{
			LastRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProRankingListPlayerInfo> PlayerList => PlayerList_;

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildSimpleInfo> GuildList => GuildList_;

	[DebuggerNonUserCode]
	public int RankCount
	{
		get
		{
			return RankCount_;
		}
		set
		{
			RankCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRankingListInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProRankingListInfo(ProRankingListInfo p1)
		: this()
	{
		RankingListType_ = p1.RankingListType_;
		P1_ = p1.P1_;
		Score_ = p1.Score_;
		CurrRank_ = p1.CurrRank_;
		LastRank_ = p1.LastRank_;
		PlayerList_ = p1.PlayerList_.Clone();
		GuildList_ = p1.GuildList_.Clone();
		RankCount_ = p1.RankCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRankingListInfo Clone()
	{
		return new ProRankingListInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRankingListInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRankingListInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RankingListType != p1.RankingListType)
		{
			return false;
		}
		if (P1 != p1.P1)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (CurrRank != p1.CurrRank)
		{
			return false;
		}
		if (LastRank != p1.LastRank)
		{
			return false;
		}
		if (!PlayerList_.Equals(p1.PlayerList_))
		{
			return false;
		}
		if (!GuildList_.Equals(p1.GuildList_))
		{
			return false;
		}
		if (RankCount != p1.RankCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RankingListType != 0)
		{
			num ^= RankingListType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (CurrRank != 0)
		{
			num ^= CurrRank.GetHashCode();
		}
		if (LastRank != 0)
		{
			num ^= LastRank.GetHashCode();
		}
		num ^= PlayerList_.GetHashCode();
		num ^= GuildList_.GetHashCode();
		if (RankCount != 0)
		{
			num ^= RankCount.GetHashCode();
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
		if (RankingListType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(RankingListType);
		}
		if (P1 != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(P1);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Score);
		}
		if (CurrRank != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CurrRank);
		}
		if (LastRank != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(LastRank);
		}
		PlayerList_.WriteTo(p1, _repeated_PlayerList_codec);
		GuildList_.WriteTo(p1, _repeated_GuildList_codec);
		if (RankCount != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(RankCount);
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
		if (RankingListType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankingListType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (CurrRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrRank);
		}
		if (LastRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastRank);
		}
		num += PlayerList_.CalculateSize(_repeated_PlayerList_codec);
		num += GuildList_.CalculateSize(_repeated_GuildList_codec);
		if (RankCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRankingListInfo p1)
	{
		if (p1 != null)
		{
			if (p1.RankingListType != 0)
			{
				RankingListType = p1.RankingListType;
			}
			if (p1.P1 != 0)
			{
				P1 = p1.P1;
			}
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			if (p1.CurrRank != 0)
			{
				CurrRank = p1.CurrRank;
			}
			if (p1.LastRank != 0)
			{
				LastRank = p1.LastRank;
			}
			PlayerList_.Add(p1.PlayerList_);
			GuildList_.Add(p1.GuildList_);
			if (p1.RankCount != 0)
			{
				RankCount = p1.RankCount;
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
				RankingListType = p1.ReadInt32();
				break;
			case 16u:
				P1 = p1.ReadInt32();
				break;
			case 24u:
				Score = p1.ReadInt32();
				break;
			case 32u:
				CurrRank = p1.ReadInt32();
				break;
			case 40u:
				LastRank = p1.ReadInt32();
				break;
			case 50u:
				PlayerList_.AddEntriesFrom(p1, _repeated_PlayerList_codec);
				break;
			case 58u:
				GuildList_.AddEntriesFrom(p1, _repeated_GuildList_codec);
				break;
			case 64u:
				RankCount = p1.ReadInt32();
				break;
			}
		}
	}
}
