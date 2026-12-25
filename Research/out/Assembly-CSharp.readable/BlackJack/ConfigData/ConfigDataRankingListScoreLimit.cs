using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRankingListScoreLimit : IMessage<ConfigDataRankingListScoreLimit>, IMessage, IEquatable<ConfigDataRankingListScoreLimit>, IDeepCloneable<ConfigDataRankingListScoreLimit>
{
	private static readonly MessageParser<ConfigDataRankingListScoreLimit> _parser = new MessageParser<ConfigDataRankingListScoreLimit>(() => new ConfigDataRankingListScoreLimit());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RankingListTypeFieldNumber = 3;

	private RankingListType RankingListType_;

	public const int LowestScoreFieldNumber = 4;

	private int LowestScore_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRankingListScoreLimit> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRankingListScoreLimitReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RankingListType RankingListType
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
	public int LowestScore
	{
		get
		{
			return LowestScore_;
		}
		set
		{
			LowestScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataRankingListScoreLimit()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRankingListScoreLimit(ConfigDataRankingListScoreLimit p1)
		: this()
	{
		ID_ = p1.ID_;
		RankingListType_ = p1.RankingListType_;
		LowestScore_ = p1.LowestScore_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRankingListScoreLimit Clone()
	{
		return new ConfigDataRankingListScoreLimit(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRankingListScoreLimit);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRankingListScoreLimit p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (RankingListType != p1.RankingListType)
		{
			return false;
		}
		if (LowestScore != p1.LowestScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (RankingListType != RankingListType.RankingListType_None)
		{
			num ^= RankingListType.GetHashCode();
		}
		if (LowestScore != 0)
		{
			num ^= LowestScore.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (RankingListType != RankingListType.RankingListType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)RankingListType);
		}
		if (LowestScore != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(LowestScore);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (RankingListType != RankingListType.RankingListType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RankingListType);
		}
		if (LowestScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LowestScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRankingListScoreLimit p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.RankingListType != RankingListType.RankingListType_None)
			{
				RankingListType = p1.RankingListType;
			}
			if (p1.LowestScore != 0)
			{
				LowestScore = p1.LowestScore;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				RankingListType_ = (RankingListType)p1.ReadEnum();
				break;
			case 32u:
				LowestScore = p1.ReadInt32();
				break;
			}
		}
	}
}
