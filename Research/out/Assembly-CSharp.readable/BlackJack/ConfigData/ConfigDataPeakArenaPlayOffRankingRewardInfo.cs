using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaPlayOffRankingRewardInfo : IMessage<ConfigDataPeakArenaPlayOffRankingRewardInfo>, IMessage, IEquatable<ConfigDataPeakArenaPlayOffRankingRewardInfo>, IDeepCloneable<ConfigDataPeakArenaPlayOffRankingRewardInfo>
{
	public static Dictionary<int, ConfigDataPeakArenaPlayOffRankingRewardInfo> RankRewardInfos = new Dictionary<int, ConfigDataPeakArenaPlayOffRankingRewardInfo>();

	private static readonly MessageParser<ConfigDataPeakArenaPlayOffRankingRewardInfo> _parser = new MessageParser<ConfigDataPeakArenaPlayOffRankingRewardInfo>(() => new ConfigDataPeakArenaPlayOffRankingRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int RankFieldNumber = 4;

	private int Rank_;

	public const int PeakArenaRankingRewardMailTemplateIdFieldNumber = 5;

	private int PeakArenaRankingRewardMailTemplateId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaPlayOffRankingRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaPlayOffRankingRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PeakArenaRankingRewardMailTemplateId
	{
		get
		{
			return PeakArenaRankingRewardMailTemplateId_;
		}
		set
		{
			PeakArenaRankingRewardMailTemplateId_ = value;
		}
	}

	public static ConfigDataPeakArenaPlayOffRankingRewardInfo GetConfigByRank(int p1)
	{
		if (RankRewardInfos.TryGetValue(p1, out var value))
		{
			return value;
		}
		return null;
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPlayOffRankingRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPlayOffRankingRewardInfo(ConfigDataPeakArenaPlayOffRankingRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Name_ = p1.Name_;
		Rank_ = p1.Rank_;
		PeakArenaRankingRewardMailTemplateId_ = p1.PeakArenaRankingRewardMailTemplateId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPlayOffRankingRewardInfo Clone()
	{
		return new ConfigDataPeakArenaPlayOffRankingRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPeakArenaPlayOffRankingRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaPlayOffRankingRewardInfo p1)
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
		if (Name != p1.Name)
		{
			return false;
		}
		if (Rank != p1.Rank)
		{
			return false;
		}
		if (PeakArenaRankingRewardMailTemplateId != p1.PeakArenaRankingRewardMailTemplateId)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Rank != 0)
		{
			num ^= Rank.GetHashCode();
		}
		if (PeakArenaRankingRewardMailTemplateId != 0)
		{
			num ^= PeakArenaRankingRewardMailTemplateId.GetHashCode();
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
		if (Name.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Name);
		}
		if (Rank != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Rank);
		}
		if (PeakArenaRankingRewardMailTemplateId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(PeakArenaRankingRewardMailTemplateId);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Rank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rank);
		}
		if (PeakArenaRankingRewardMailTemplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PeakArenaRankingRewardMailTemplateId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaPlayOffRankingRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			if (p1.Rank != 0)
			{
				Rank = p1.Rank;
			}
			if (p1.PeakArenaRankingRewardMailTemplateId != 0)
			{
				PeakArenaRankingRewardMailTemplateId = p1.PeakArenaRankingRewardMailTemplateId;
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
			case 26u:
				Name = string.Intern(p1.ReadString());
				break;
			case 32u:
				Rank = p1.ReadInt32();
				break;
			case 40u:
				PeakArenaRankingRewardMailTemplateId = p1.ReadInt32();
				break;
			}
		}
	}
}
