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
	public ConfigDataAbysslChallengeRankInfo(ConfigDataAbysslChallengeRankInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NewRankType_ = _1.NewRankType_;
		OldRankType_ = _1.OldRankType_;
		RankResetTime_ = _1.RankResetTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeRankInfo Clone()
	{
		return new ConfigDataAbysslChallengeRankInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAbysslChallengeRankInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbysslChallengeRankInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (NewRankType != _1.NewRankType)
		{
			return false;
		}
		if (OldRankType != _1.OldRankType)
		{
			return false;
		}
		if (RankResetTime != _1.RankResetTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (NewRankType != RankingListType.RankingListType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)NewRankType);
		}
		if (OldRankType != RankingListType.RankingListType_None)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)OldRankType);
		}
		if (RankResetTime.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(RankResetTime);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ConfigDataAbysslChallengeRankInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.NewRankType != RankingListType.RankingListType_None)
			{
				NewRankType = _1.NewRankType;
			}
			if (_1.OldRankType != RankingListType.RankingListType_None)
			{
				OldRankType = _1.OldRankType;
			}
			if (_1.RankResetTime.Length != 0)
			{
				RankResetTime = _1.RankResetTime;
			}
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				NewRankType_ = (RankingListType)_1.ReadEnum();
				break;
			case 32u:
				OldRankType_ = (RankingListType)_1.ReadEnum();
				break;
			case 42u:
				RankResetTime = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
