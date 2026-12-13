using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaRankingRewardInfo : IMessage<ConfigDataPeakArenaRankingRewardInfo>, IMessage, IEquatable<ConfigDataPeakArenaRankingRewardInfo>, IDeepCloneable<ConfigDataPeakArenaRankingRewardInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaRankingRewardInfo> _parser = new MessageParser<ConfigDataPeakArenaRankingRewardInfo>(() => new ConfigDataPeakArenaRankingRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int RankFieldNumber = 4;

	private int Rank_;

	public const int RankingRewardMailTemplateIdFieldNumber = 5;

	private int RankingRewardMailTemplateId_;

	public const int SeasonIdFieldNumber = 6;

	private int SeasonId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaRankingRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaRankingRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Rank
	{
		get
		{
			return Rank_;
		}
		set
		{
			Rank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RankingRewardMailTemplateId
	{
		get
		{
			return RankingRewardMailTemplateId_;
		}
		set
		{
			RankingRewardMailTemplateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaRankingRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaRankingRewardInfo(ConfigDataPeakArenaRankingRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		Rank_ = _1.Rank_;
		RankingRewardMailTemplateId_ = _1.RankingRewardMailTemplateId_;
		SeasonId_ = _1.SeasonId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaRankingRewardInfo Clone()
	{
		return new ConfigDataPeakArenaRankingRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPeakArenaRankingRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaRankingRewardInfo _1)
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
		if (Name != _1.Name)
		{
			return false;
		}
		if (Rank != _1.Rank)
		{
			return false;
		}
		if (RankingRewardMailTemplateId != _1.RankingRewardMailTemplateId)
		{
			return false;
		}
		if (SeasonId != _1.SeasonId)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Rank != 0)
		{
			num ^= Rank.GetHashCode();
		}
		if (RankingRewardMailTemplateId != 0)
		{
			num ^= RankingRewardMailTemplateId.GetHashCode();
		}
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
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
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		if (Rank != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Rank);
		}
		if (RankingRewardMailTemplateId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(RankingRewardMailTemplateId);
		}
		if (SeasonId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SeasonId);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Rank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rank);
		}
		if (RankingRewardMailTemplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankingRewardMailTemplateId);
		}
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaRankingRewardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			if (_1.Rank != 0)
			{
				Rank = _1.Rank;
			}
			if (_1.RankingRewardMailTemplateId != 0)
			{
				RankingRewardMailTemplateId = _1.RankingRewardMailTemplateId;
			}
			if (_1.SeasonId != 0)
			{
				SeasonId = _1.SeasonId;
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
			case 26u:
				Name = string.Intern(_1.ReadString());
				break;
			case 32u:
				Rank = _1.ReadInt32();
				break;
			case 40u:
				RankingRewardMailTemplateId = _1.ReadInt32();
				break;
			case 48u:
				SeasonId = _1.ReadInt32();
				break;
			}
		}
	}
}
