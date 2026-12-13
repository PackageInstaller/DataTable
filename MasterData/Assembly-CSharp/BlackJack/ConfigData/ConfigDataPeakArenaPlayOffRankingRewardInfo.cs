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

	public static ConfigDataPeakArenaPlayOffRankingRewardInfo GetConfigByRank(int _1)
	{
		if (RankRewardInfos.TryGetValue(_1, out var value))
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
	public ConfigDataPeakArenaPlayOffRankingRewardInfo(ConfigDataPeakArenaPlayOffRankingRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		Rank_ = _1.Rank_;
		PeakArenaRankingRewardMailTemplateId_ = _1.PeakArenaRankingRewardMailTemplateId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaPlayOffRankingRewardInfo Clone()
	{
		return new ConfigDataPeakArenaPlayOffRankingRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPeakArenaPlayOffRankingRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaPlayOffRankingRewardInfo _1)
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
		if (PeakArenaRankingRewardMailTemplateId != _1.PeakArenaRankingRewardMailTemplateId)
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
		if (PeakArenaRankingRewardMailTemplateId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PeakArenaRankingRewardMailTemplateId);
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
	public void MergeFrom(ConfigDataPeakArenaPlayOffRankingRewardInfo _1)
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
			if (_1.PeakArenaRankingRewardMailTemplateId != 0)
			{
				PeakArenaRankingRewardMailTemplateId = _1.PeakArenaRankingRewardMailTemplateId;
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
				PeakArenaRankingRewardMailTemplateId = _1.ReadInt32();
				break;
			}
		}
	}
}
