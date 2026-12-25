using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenGuildHallMonsterRefinerInfo : IMessage<ConfigDataSouShenGuildHallMonsterRefinerInfo>, IMessage, IEquatable<ConfigDataSouShenGuildHallMonsterRefinerInfo>, IDeepCloneable<ConfigDataSouShenGuildHallMonsterRefinerInfo>
{
	private static Dictionary<int, ConfigDataSouShenMonsterRefinerInfo> s_guildHallMonsterRefiners = new Dictionary<int, ConfigDataSouShenMonsterRefinerInfo>();

	private static readonly MessageParser<ConfigDataSouShenGuildHallMonsterRefinerInfo> _parser = new MessageParser<ConfigDataSouShenGuildHallMonsterRefinerInfo>(() => new ConfigDataSouShenGuildHallMonsterRefinerInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockCondsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_UnlockConds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> UnlockConds_ = CommonFields.DefaultInts;

	public const int GuildHallBaseRateFieldNumber = 4;

	private int GuildHallBaseRate_;

	public const int RewardCardNumFieldNumber = 5;

	private int RewardCardNum_;

	public const int RewardCardsInfoFieldNumber = 6;

	private static readonly FieldCodec<RewardCardInfo> _repeated_RewardCardsInfo_codec = FieldCodec.ForMessage(50u, RewardCardInfo.Parser);

	private RepeatedField<RewardCardInfo> RewardCardsInfo_ = CommonFields.DefaultRewardCardInfos;

	public const int RewardYaoChenFieldNumber = 7;

	private int RewardYaoChen_;

	public const int BattleSceneIdFieldNumber = 8;

	private int BattleSceneId_;

	public const int DayPeriodsFieldNumber = 9;

	private int DayPeriods_;

	public const int NameStrKeyFieldNumber = 10;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenGuildHallMonsterRefinerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenGuildHallMonsterRefinerInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> UnlockConds => UnlockConds_;

	[DebuggerNonUserCode]
	public int GuildHallBaseRate
	{
		get
		{
			return GuildHallBaseRate_;
		}
		set
		{
			GuildHallBaseRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardCardNum
	{
		get
		{
			return RewardCardNum_;
		}
		set
		{
			RewardCardNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<RewardCardInfo> RewardCardsInfo => RewardCardsInfo_;

	[DebuggerNonUserCode]
	public int RewardYaoChen
	{
		get
		{
			return RewardYaoChen_;
		}
		set
		{
			RewardYaoChen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DayPeriods
	{
		get
		{
			return DayPeriods_;
		}
		set
		{
			DayPeriods_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	public static void RegistGuildHallRefiner(ConfigDataSouShenMonsterRefinerInfo p1)
	{
		s_guildHallMonsterRefiners.set_Item(p1.ID, p1);
	}

	public static ConfigDataSouShenMonsterRefinerInfo GetGuildHallRefinerById(int p1)
	{
		ConfigDataSouShenMonsterRefinerInfo value = null;
		if (!s_guildHallMonsterRefiners.TryGetValue(p1, out value))
		{
			return null;
		}
		return value;
	}

	public static void ClearConfigDataCacheForGM()
	{
		s_guildHallMonsterRefiners.Clear();
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenGuildHallMonsterRefinerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenGuildHallMonsterRefinerInfo(ConfigDataSouShenGuildHallMonsterRefinerInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockConds_ = p1.UnlockConds_.Clone();
		GuildHallBaseRate_ = p1.GuildHallBaseRate_;
		RewardCardNum_ = p1.RewardCardNum_;
		RewardCardsInfo_ = p1.RewardCardsInfo_.Clone();
		RewardYaoChen_ = p1.RewardYaoChen_;
		BattleSceneId_ = p1.BattleSceneId_;
		DayPeriods_ = p1.DayPeriods_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenGuildHallMonsterRefinerInfo Clone()
	{
		return new ConfigDataSouShenGuildHallMonsterRefinerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenGuildHallMonsterRefinerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenGuildHallMonsterRefinerInfo p1)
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
		if (!UnlockConds_.Equals(p1.UnlockConds_))
		{
			return false;
		}
		if (GuildHallBaseRate != p1.GuildHallBaseRate)
		{
			return false;
		}
		if (RewardCardNum != p1.RewardCardNum)
		{
			return false;
		}
		if (!RewardCardsInfo_.Equals(p1.RewardCardsInfo_))
		{
			return false;
		}
		if (RewardYaoChen != p1.RewardYaoChen)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (DayPeriods != p1.DayPeriods)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		num ^= UnlockConds_.GetHashCode();
		if (GuildHallBaseRate != 0)
		{
			num ^= GuildHallBaseRate.GetHashCode();
		}
		if (RewardCardNum != 0)
		{
			num ^= RewardCardNum.GetHashCode();
		}
		num ^= RewardCardsInfo_.GetHashCode();
		if (RewardYaoChen != 0)
		{
			num ^= RewardYaoChen.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (DayPeriods != 0)
		{
			num ^= DayPeriods.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		UnlockConds_.WriteTo(p1, _repeated_UnlockConds_codec);
		if (GuildHallBaseRate != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(GuildHallBaseRate);
		}
		if (RewardCardNum != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(RewardCardNum);
		}
		RewardCardsInfo_.WriteTo(p1, _repeated_RewardCardsInfo_codec);
		if (RewardYaoChen != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(RewardYaoChen);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BattleSceneId);
		}
		if (DayPeriods != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(DayPeriods);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(NameStrKey);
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
		num += UnlockConds_.CalculateSize(_repeated_UnlockConds_codec);
		if (GuildHallBaseRate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GuildHallBaseRate);
		}
		if (RewardCardNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardCardNum);
		}
		num += RewardCardsInfo_.CalculateSize(_repeated_RewardCardsInfo_codec);
		if (RewardYaoChen != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardYaoChen);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (DayPeriods != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DayPeriods);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenGuildHallMonsterRefinerInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (UnlockConds_ == CommonFields.DefaultInts)
		{
			UnlockConds_ = CommonFields.TempInts;
			UnlockConds_.Add(p1.UnlockConds_);
			if (UnlockConds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnlockConds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnlockConds_.Add(p1.UnlockConds_);
		}
		if (p1.GuildHallBaseRate != 0)
		{
			GuildHallBaseRate = p1.GuildHallBaseRate;
		}
		if (p1.RewardCardNum != 0)
		{
			RewardCardNum = p1.RewardCardNum;
		}
		if (RewardCardsInfo_ == CommonFields.DefaultRewardCardInfos)
		{
			RewardCardsInfo_ = CommonFields.TempRewardCardInfos;
			RewardCardsInfo_.Add(p1.RewardCardsInfo_);
			if (RewardCardsInfo_.Count != 0)
			{
				CommonFields.TempRewardCardInfos = new RepeatedField<RewardCardInfo>();
			}
			else
			{
				RewardCardsInfo_ = CommonFields.DefaultRewardCardInfos;
			}
		}
		else
		{
			RewardCardsInfo_.Add(p1.RewardCardsInfo_);
		}
		if (p1.RewardYaoChen != 0)
		{
			RewardYaoChen = p1.RewardYaoChen;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (p1.DayPeriods != 0)
		{
			DayPeriods = p1.DayPeriods;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 26u:
				if (UnlockConds_ == CommonFields.DefaultInts)
				{
					UnlockConds_ = CommonFields.TempInts;
					UnlockConds_.AddEntriesFrom(p1, _repeated_UnlockConds_codec);
					if (UnlockConds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnlockConds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnlockConds_.AddEntriesFrom(p1, _repeated_UnlockConds_codec);
				}
				break;
			case 32u:
				GuildHallBaseRate = p1.ReadInt32();
				break;
			case 40u:
				RewardCardNum = p1.ReadInt32();
				break;
			case 50u:
				if (RewardCardsInfo_ == CommonFields.DefaultRewardCardInfos)
				{
					RewardCardsInfo_ = CommonFields.TempRewardCardInfos;
					RewardCardsInfo_.AddEntriesFrom(p1, _repeated_RewardCardsInfo_codec);
					if (RewardCardsInfo_.Count != 0)
					{
						CommonFields.TempRewardCardInfos = new RepeatedField<RewardCardInfo>();
					}
					else
					{
						RewardCardsInfo_ = CommonFields.DefaultRewardCardInfos;
					}
				}
				else
				{
					RewardCardsInfo_.AddEntriesFrom(p1, _repeated_RewardCardsInfo_codec);
				}
				break;
			case 56u:
				RewardYaoChen = p1.ReadInt32();
				break;
			case 64u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 72u:
				DayPeriods = p1.ReadInt32();
				break;
			case 82u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
