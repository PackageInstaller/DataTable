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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	public static void RegistGuildHallRefiner(ConfigDataSouShenMonsterRefinerInfo _1)
	{
		s_guildHallMonsterRefiners.set_Item(_1.ID, _1);
	}

	public static ConfigDataSouShenMonsterRefinerInfo GetGuildHallRefinerById(int _1)
	{
		ConfigDataSouShenMonsterRefinerInfo value = null;
		if (!s_guildHallMonsterRefiners.TryGetValue(_1, out value))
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
	public ConfigDataSouShenGuildHallMonsterRefinerInfo(ConfigDataSouShenGuildHallMonsterRefinerInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockConds_ = _1.UnlockConds_.Clone();
		GuildHallBaseRate_ = _1.GuildHallBaseRate_;
		RewardCardNum_ = _1.RewardCardNum_;
		RewardCardsInfo_ = _1.RewardCardsInfo_.Clone();
		RewardYaoChen_ = _1.RewardYaoChen_;
		BattleSceneId_ = _1.BattleSceneId_;
		DayPeriods_ = _1.DayPeriods_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenGuildHallMonsterRefinerInfo Clone()
	{
		return new ConfigDataSouShenGuildHallMonsterRefinerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenGuildHallMonsterRefinerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenGuildHallMonsterRefinerInfo _1)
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
		if (!UnlockConds_.Equals(_1.UnlockConds_))
		{
			return false;
		}
		if (GuildHallBaseRate != _1.GuildHallBaseRate)
		{
			return false;
		}
		if (RewardCardNum != _1.RewardCardNum)
		{
			return false;
		}
		if (!RewardCardsInfo_.Equals(_1.RewardCardsInfo_))
		{
			return false;
		}
		if (RewardYaoChen != _1.RewardYaoChen)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (DayPeriods != _1.DayPeriods)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		UnlockConds_.WriteTo(_1, _repeated_UnlockConds_codec);
		if (GuildHallBaseRate != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(GuildHallBaseRate);
		}
		if (RewardCardNum != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(RewardCardNum);
		}
		RewardCardsInfo_.WriteTo(_1, _repeated_RewardCardsInfo_codec);
		if (RewardYaoChen != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(RewardYaoChen);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BattleSceneId);
		}
		if (DayPeriods != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(DayPeriods);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataSouShenGuildHallMonsterRefinerInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (UnlockConds_ == CommonFields.DefaultInts)
		{
			UnlockConds_ = CommonFields.TempInts;
			UnlockConds_.Add(_1.UnlockConds_);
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
			UnlockConds_.Add(_1.UnlockConds_);
		}
		if (_1.GuildHallBaseRate != 0)
		{
			GuildHallBaseRate = _1.GuildHallBaseRate;
		}
		if (_1.RewardCardNum != 0)
		{
			RewardCardNum = _1.RewardCardNum;
		}
		if (RewardCardsInfo_ == CommonFields.DefaultRewardCardInfos)
		{
			RewardCardsInfo_ = CommonFields.TempRewardCardInfos;
			RewardCardsInfo_.Add(_1.RewardCardsInfo_);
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
			RewardCardsInfo_.Add(_1.RewardCardsInfo_);
		}
		if (_1.RewardYaoChen != 0)
		{
			RewardYaoChen = _1.RewardYaoChen;
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (_1.DayPeriods != 0)
		{
			DayPeriods = _1.DayPeriods;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 26u:
				if (UnlockConds_ == CommonFields.DefaultInts)
				{
					UnlockConds_ = CommonFields.TempInts;
					UnlockConds_.AddEntriesFrom(_1, _repeated_UnlockConds_codec);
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
					UnlockConds_.AddEntriesFrom(_1, _repeated_UnlockConds_codec);
				}
				break;
			case 32u:
				GuildHallBaseRate = _1.ReadInt32();
				break;
			case 40u:
				RewardCardNum = _1.ReadInt32();
				break;
			case 50u:
				if (RewardCardsInfo_ == CommonFields.DefaultRewardCardInfos)
				{
					RewardCardsInfo_ = CommonFields.TempRewardCardInfos;
					RewardCardsInfo_.AddEntriesFrom(_1, _repeated_RewardCardsInfo_codec);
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
					RewardCardsInfo_.AddEntriesFrom(_1, _repeated_RewardCardsInfo_codec);
				}
				break;
			case 56u:
				RewardYaoChen = _1.ReadInt32();
				break;
			case 64u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 72u:
				DayPeriods = _1.ReadInt32();
				break;
			case 82u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
