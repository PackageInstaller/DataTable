using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSouShenGuildHallInfo : IMessage<ProSouShenGuildHallInfo>, IMessage, IEquatable<ProSouShenGuildHallInfo>, IDeepCloneable<ProSouShenGuildHallInfo>
{
	private static readonly MessageParser<ProSouShenGuildHallInfo> _parser = new MessageParser<ProSouShenGuildHallInfo>(() => new ProSouShenGuildHallInfo());

	private UnknownFieldSet _unknownFields;

	public const int DLCTimeFieldNumber = 1;

	private int DLCTime_;

	public const int MonsterCardIdsFieldNumber = 2;

	private static readonly FieldCodec<ProDictionary> _repeated_MonsterCardIds_codec = FieldCodec.ForMessage(18u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> MonsterCardIds_ = new RepeatedField<ProDictionary>();

	public const int SpellCardIdsFieldNumber = 3;

	private static readonly FieldCodec<ProDictionary> _repeated_SpellCardIds_codec = FieldCodec.ForMessage(26u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> SpellCardIds_ = new RepeatedField<ProDictionary>();

	public const int CardGroupsFieldNumber = 4;

	private static readonly FieldCodec<ProSouShenCardGroupInfo> _repeated_CardGroups_codec = FieldCodec.ForMessage(34u, ProSouShenCardGroupInfo.Parser);

	private readonly RepeatedField<ProSouShenCardGroupInfo> CardGroups_ = new RepeatedField<ProSouShenCardGroupInfo>();

	public const int OnlinedMonsterRefinersFieldNumber = 5;

	private static readonly FieldCodec<ProSouShenGuildHallMonsterRefinerInfo> _repeated_OnlinedMonsterRefiners_codec = FieldCodec.ForMessage(42u, ProSouShenGuildHallMonsterRefinerInfo.Parser);

	private readonly RepeatedField<ProSouShenGuildHallMonsterRefinerInfo> OnlinedMonsterRefiners_ = new RepeatedField<ProSouShenGuildHallMonsterRefinerInfo>();

	public const int CanOnlinedMonsterRefinersFieldNumber = 6;

	private static readonly FieldCodec<ProSouShenGuildHallMonsterRefinerInfo> _repeated_CanOnlinedMonsterRefiners_codec = FieldCodec.ForMessage(50u, ProSouShenGuildHallMonsterRefinerInfo.Parser);

	private readonly RepeatedField<ProSouShenGuildHallMonsterRefinerInfo> CanOnlinedMonsterRefiners_ = new RepeatedField<ProSouShenGuildHallMonsterRefinerInfo>();

	public const int GuildHallMonsterRefinerLastFreshFieldNumber = 7;

	private long GuildHallMonsterRefinerLastFresh_;

	public const int BossChallengesFieldNumber = 8;

	private static readonly FieldCodec<ProSouShenBossChallengeInfo> _repeated_BossChallenges_codec = FieldCodec.ForMessage(66u, ProSouShenBossChallengeInfo.Parser);

	private readonly RepeatedField<ProSouShenBossChallengeInfo> BossChallenges_ = new RepeatedField<ProSouShenBossChallengeInfo>();

	public const int MissionNPCsFieldNumber = 9;

	private static readonly FieldCodec<ProSouShenMissionNPCInfo> _repeated_MissionNPCs_codec = FieldCodec.ForMessage(74u, ProSouShenMissionNPCInfo.Parser);

	private readonly RepeatedField<ProSouShenMissionNPCInfo> MissionNPCs_ = new RepeatedField<ProSouShenMissionNPCInfo>();

	public const int ResourceInitedFieldNumber = 10;

	private bool ResourceInited_;

	public const int BattleSelectCardGroupIdFieldNumber = 11;

	private int BattleSelectCardGroupId_;

	public const int PVPInfoFieldNumber = 12;

	private ProSouShenPVPInfo PVPInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSouShenGuildHallInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int DLCTime
	{
		get
		{
			return DLCTime_;
		}
		set
		{
			DLCTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> MonsterCardIds => MonsterCardIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> SpellCardIds => SpellCardIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProSouShenCardGroupInfo> CardGroups => CardGroups_;

	[DebuggerNonUserCode]
	public RepeatedField<ProSouShenGuildHallMonsterRefinerInfo> OnlinedMonsterRefiners => OnlinedMonsterRefiners_;

	[DebuggerNonUserCode]
	public RepeatedField<ProSouShenGuildHallMonsterRefinerInfo> CanOnlinedMonsterRefiners => CanOnlinedMonsterRefiners_;

	[DebuggerNonUserCode]
	public long GuildHallMonsterRefinerLastFresh
	{
		get
		{
			return GuildHallMonsterRefinerLastFresh_;
		}
		set
		{
			GuildHallMonsterRefinerLastFresh_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSouShenBossChallengeInfo> BossChallenges => BossChallenges_;

	[DebuggerNonUserCode]
	public RepeatedField<ProSouShenMissionNPCInfo> MissionNPCs => MissionNPCs_;

	[DebuggerNonUserCode]
	public bool ResourceInited
	{
		get
		{
			return ResourceInited_;
		}
		set
		{
			ResourceInited_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSelectCardGroupId
	{
		get
		{
			return BattleSelectCardGroupId_;
		}
		set
		{
			BattleSelectCardGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenPVPInfo PVPInfo
	{
		get
		{
			return PVPInfo_;
		}
		set
		{
			PVPInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenGuildHallInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSouShenGuildHallInfo(ProSouShenGuildHallInfo _1)
		: this()
	{
		DLCTime_ = _1.DLCTime_;
		MonsterCardIds_ = _1.MonsterCardIds_.Clone();
		SpellCardIds_ = _1.SpellCardIds_.Clone();
		CardGroups_ = _1.CardGroups_.Clone();
		OnlinedMonsterRefiners_ = _1.OnlinedMonsterRefiners_.Clone();
		CanOnlinedMonsterRefiners_ = _1.CanOnlinedMonsterRefiners_.Clone();
		GuildHallMonsterRefinerLastFresh_ = _1.GuildHallMonsterRefinerLastFresh_;
		BossChallenges_ = _1.BossChallenges_.Clone();
		MissionNPCs_ = _1.MissionNPCs_.Clone();
		ResourceInited_ = _1.ResourceInited_;
		BattleSelectCardGroupId_ = _1.BattleSelectCardGroupId_;
		PVPInfo_ = ((_1.PVPInfo_ != null) ? _1.PVPInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenGuildHallInfo Clone()
	{
		return new ProSouShenGuildHallInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSouShenGuildHallInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenGuildHallInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (DLCTime != _1.DLCTime)
		{
			return false;
		}
		if (!MonsterCardIds_.Equals(_1.MonsterCardIds_))
		{
			return false;
		}
		if (!SpellCardIds_.Equals(_1.SpellCardIds_))
		{
			return false;
		}
		if (!CardGroups_.Equals(_1.CardGroups_))
		{
			return false;
		}
		if (!OnlinedMonsterRefiners_.Equals(_1.OnlinedMonsterRefiners_))
		{
			return false;
		}
		if (!CanOnlinedMonsterRefiners_.Equals(_1.CanOnlinedMonsterRefiners_))
		{
			return false;
		}
		if (GuildHallMonsterRefinerLastFresh != _1.GuildHallMonsterRefinerLastFresh)
		{
			return false;
		}
		if (!BossChallenges_.Equals(_1.BossChallenges_))
		{
			return false;
		}
		if (!MissionNPCs_.Equals(_1.MissionNPCs_))
		{
			return false;
		}
		if (ResourceInited != _1.ResourceInited)
		{
			return false;
		}
		if (BattleSelectCardGroupId != _1.BattleSelectCardGroupId)
		{
			return false;
		}
		if (!object.Equals(PVPInfo, _1.PVPInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DLCTime != 0)
		{
			num ^= DLCTime.GetHashCode();
		}
		num ^= MonsterCardIds_.GetHashCode();
		num ^= SpellCardIds_.GetHashCode();
		num ^= CardGroups_.GetHashCode();
		num ^= OnlinedMonsterRefiners_.GetHashCode();
		num ^= CanOnlinedMonsterRefiners_.GetHashCode();
		if (GuildHallMonsterRefinerLastFresh != 0L)
		{
			num ^= GuildHallMonsterRefinerLastFresh.GetHashCode();
		}
		num ^= BossChallenges_.GetHashCode();
		num ^= MissionNPCs_.GetHashCode();
		if (ResourceInited)
		{
			num ^= ResourceInited.GetHashCode();
		}
		if (BattleSelectCardGroupId != 0)
		{
			num ^= BattleSelectCardGroupId.GetHashCode();
		}
		if (PVPInfo_ != null)
		{
			num ^= PVPInfo.GetHashCode();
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
		if (DLCTime != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(DLCTime);
		}
		MonsterCardIds_.WriteTo(_1, _repeated_MonsterCardIds_codec);
		SpellCardIds_.WriteTo(_1, _repeated_SpellCardIds_codec);
		CardGroups_.WriteTo(_1, _repeated_CardGroups_codec);
		OnlinedMonsterRefiners_.WriteTo(_1, _repeated_OnlinedMonsterRefiners_codec);
		CanOnlinedMonsterRefiners_.WriteTo(_1, _repeated_CanOnlinedMonsterRefiners_codec);
		if (GuildHallMonsterRefinerLastFresh != 0L)
		{
			_1.WriteRawTag(56);
			_1.WriteInt64(GuildHallMonsterRefinerLastFresh);
		}
		BossChallenges_.WriteTo(_1, _repeated_BossChallenges_codec);
		MissionNPCs_.WriteTo(_1, _repeated_MissionNPCs_codec);
		if (ResourceInited)
		{
			_1.WriteRawTag(80);
			_1.WriteBool(ResourceInited);
		}
		if (BattleSelectCardGroupId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(BattleSelectCardGroupId);
		}
		if (PVPInfo_ != null)
		{
			_1.WriteRawTag(98);
			_1.WriteMessage(PVPInfo);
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
		if (DLCTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DLCTime);
		}
		num += MonsterCardIds_.CalculateSize(_repeated_MonsterCardIds_codec);
		num += SpellCardIds_.CalculateSize(_repeated_SpellCardIds_codec);
		num += CardGroups_.CalculateSize(_repeated_CardGroups_codec);
		num += OnlinedMonsterRefiners_.CalculateSize(_repeated_OnlinedMonsterRefiners_codec);
		num += CanOnlinedMonsterRefiners_.CalculateSize(_repeated_CanOnlinedMonsterRefiners_codec);
		if (GuildHallMonsterRefinerLastFresh != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GuildHallMonsterRefinerLastFresh);
		}
		num += BossChallenges_.CalculateSize(_repeated_BossChallenges_codec);
		num += MissionNPCs_.CalculateSize(_repeated_MissionNPCs_codec);
		if (ResourceInited)
		{
			num += 2;
		}
		if (BattleSelectCardGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSelectCardGroupId);
		}
		if (PVPInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PVPInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSouShenGuildHallInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.DLCTime != 0)
		{
			DLCTime = _1.DLCTime;
		}
		MonsterCardIds_.Add(_1.MonsterCardIds_);
		SpellCardIds_.Add(_1.SpellCardIds_);
		CardGroups_.Add(_1.CardGroups_);
		OnlinedMonsterRefiners_.Add(_1.OnlinedMonsterRefiners_);
		CanOnlinedMonsterRefiners_.Add(_1.CanOnlinedMonsterRefiners_);
		if (_1.GuildHallMonsterRefinerLastFresh != 0L)
		{
			GuildHallMonsterRefinerLastFresh = _1.GuildHallMonsterRefinerLastFresh;
		}
		BossChallenges_.Add(_1.BossChallenges_);
		MissionNPCs_.Add(_1.MissionNPCs_);
		if (_1.ResourceInited)
		{
			ResourceInited = _1.ResourceInited;
		}
		if (_1.BattleSelectCardGroupId != 0)
		{
			BattleSelectCardGroupId = _1.BattleSelectCardGroupId;
		}
		if (_1.PVPInfo_ != null)
		{
			if (PVPInfo_ == null)
			{
				PVPInfo_ = new ProSouShenPVPInfo();
			}
			PVPInfo.MergeFrom(_1.PVPInfo);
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
			case 8u:
				DLCTime = _1.ReadInt32();
				break;
			case 18u:
				MonsterCardIds_.AddEntriesFrom(_1, _repeated_MonsterCardIds_codec);
				break;
			case 26u:
				SpellCardIds_.AddEntriesFrom(_1, _repeated_SpellCardIds_codec);
				break;
			case 34u:
				CardGroups_.AddEntriesFrom(_1, _repeated_CardGroups_codec);
				break;
			case 42u:
				OnlinedMonsterRefiners_.AddEntriesFrom(_1, _repeated_OnlinedMonsterRefiners_codec);
				break;
			case 50u:
				CanOnlinedMonsterRefiners_.AddEntriesFrom(_1, _repeated_CanOnlinedMonsterRefiners_codec);
				break;
			case 56u:
				GuildHallMonsterRefinerLastFresh = _1.ReadInt64();
				break;
			case 66u:
				BossChallenges_.AddEntriesFrom(_1, _repeated_BossChallenges_codec);
				break;
			case 74u:
				MissionNPCs_.AddEntriesFrom(_1, _repeated_MissionNPCs_codec);
				break;
			case 80u:
				ResourceInited = _1.ReadBool();
				break;
			case 88u:
				BattleSelectCardGroupId = _1.ReadInt32();
				break;
			case 98u:
				if (PVPInfo_ == null)
				{
					PVPInfo_ = new ProSouShenPVPInfo();
				}
				_1.ReadMessage(PVPInfo_);
				break;
			}
		}
	}
}
