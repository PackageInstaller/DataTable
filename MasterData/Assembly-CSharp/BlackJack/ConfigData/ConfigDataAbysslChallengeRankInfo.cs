using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAbysslChallengeRankInfo : IMessage<ConfigDataAbysslChallengeRankInfo>, IMessage, IEquatable<ConfigDataAbysslChallengeRankInfo>, IDeepCloneable<ConfigDataAbysslChallengeRankInfo>
{
	private static readonly MessageParser<ConfigDataAbysslChallengeRankInfo> _parser = new MessageParser<ConfigDataAbysslChallengeRankInfo>(() => new ConfigDataAbysslChallengeRankInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NewRankTypeFieldNumber = 3;

	private RankingListType NewRankType_;

	public const int OldRankTypeFieldNumber = 4;

	private RankingListType OldRankType_;

	public const int RankResetTimeFieldNumber = 5;

	private string RankResetTime_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAbysslChallengeRankInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAbysslChallengeRankInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RankingListType NewRankType
	{
		get
		{
			return NewRankType_;
		}
		set
		{
			NewRankType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RankingListType OldRankType
	{
		get
		{
			return OldRankType_;
		}
		set
		{
			OldRankType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string RankResetTime
	{
		get
		{
			return RankResetTime_;
		}
		set
		{
			RankResetTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeRankInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeRankInfo(ConfigDataAbysslChallengeRankInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NewRankType_ = p1.NewRankType_;
		OldRankType_ = p1.OldRankType_;
		RankResetTime_ = p1.RankResetTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeRankInfo Clone()
	{
		return new ConfigDataAbysslChallengeRankInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataAbysslChallengeRankInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbysslChallengeRankInfo p1)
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
		if (NewRankType != p1.NewRankType)
		{
			return false;
		}
		if (OldRankType != p1.OldRankType)
		{
			return false;
		}
		if (RankResetTime != p1.RankResetTime)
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
		if (NewRankType != RankingListType.RankingListType_None)
		{
			num ^= NewRankType.GetHashCode();
		}
		if (OldRankType != RankingListType.RankingListType_None)
		{
			num ^= OldRankType.GetHashCode();
		}
		if (RankResetTime.Length != 0)
		{
			num ^= RankResetTime.GetHashCode();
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
		if (NewRankType != RankingListType.RankingListType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)NewRankType);
		}
		if (OldRankType != RankingListType.RankingListType_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)OldRankType);
		}
		if (RankResetTime.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(RankResetTime);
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
		if (NewRankType != RankingListType.RankingListType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NewRankType);
		}
		if (OldRankType != RankingListType.RankingListType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OldRankType);
		}
		if (RankResetTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RankResetTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAbysslChallengeRankInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.NewRankType != RankingListType.RankingListType_None)
			{
				NewRankType = p1.NewRankType;
			}
			if (p1.OldRankType != RankingListType.RankingListType_None)
			{
				OldRankType = p1.OldRankType;
			}
			if (p1.RankResetTime.Length != 0)
			{
				RankResetTime = p1.RankResetTime;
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
				NewRankType_ = (RankingListType)p1.ReadEnum();
				break;
			case 32u:
				OldRankType_ = (RankingListType)p1.ReadEnum();
				break;
			case 42u:
				RankResetTime = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
