using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MountainDataSectionNtf : IMessage<MountainDataSectionNtf>, IMessage, IEquatable<MountainDataSectionNtf>, IDeepCloneable<MountainDataSectionNtf>
{
	private static readonly MessageParser<MountainDataSectionNtf> _parser = new MessageParser<MountainDataSectionNtf>(() => new MountainDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int MountainIdFieldNumber = 2;

	private int MountainId_;

	public const int CurNodeIndexFieldNumber = 3;

	private int CurNodeIndex_;

	public const int CurNodeSelectIndexFieldNumber = 4;

	private int CurNodeSelectIndex_;

	public const int CurDialogNodeSelectIndexFieldNumber = 5;

	private int CurDialogNodeSelectIndex_;

	public const int CurNodeIsAngryFieldNumber = 6;

	private bool CurNodeIsAngry_;

	public const int CurBattleUseArtifactFieldNumber = 7;

	private int CurBattleUseArtifact_;

	public const int NextRefreshTimeFieldNumber = 8;

	private long NextRefreshTime_;

	public const int ManualBattleTimesFieldNumber = 9;

	private int ManualBattleTimes_;

	public const int KillEnemyCountFieldNumber = 10;

	private int KillEnemyCount_;

	public const int CharId2BuffFieldNumber = 11;

	private static readonly FieldCodec<ProDictionary> _repeated_CharId2Buff_codec = FieldCodec.ForMessage(90u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> CharId2Buff_ = new RepeatedField<ProDictionary>();

	public const int GotRewardsFieldNumber = 12;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_GotRewards_codec = FieldCodec.ForMessage(98u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> GotRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int CharDeathTimesFieldNumber = 13;

	private int CharDeathTimes_;

	public const int GotArtifactIdsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_GotArtifactIds_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> GotArtifactIds_ = new RepeatedField<int>();

	public const int DeadCharIdsFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_DeadCharIds_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> DeadCharIds_ = new RepeatedField<int>();

	public const int EventsFieldNumber = 16;

	private static readonly FieldCodec<ProMountainEventNodeInfo> _repeated_Events_codec = FieldCodec.ForMessage(130u, ProMountainEventNodeInfo.Parser);

	private readonly RepeatedField<ProMountainEventNodeInfo> Events_ = new RepeatedField<ProMountainEventNodeInfo>();

	public const int CurNodeShopBoughtIndexesFieldNumber = 17;

	private static readonly FieldCodec<int> _repeated_CurNodeShopBoughtIndexes_codec = FieldCodec.ForInt32(138u);

	private readonly RepeatedField<int> CurNodeShopBoughtIndexes_ = new RepeatedField<int>();

	public const int ShopBuyTimesFieldNumber = 18;

	private int ShopBuyTimes_;

	public const int MountainId2CompletedMaxNodeIndexFieldNumber = 19;

	private static readonly FieldCodec<ProDictionary> _repeated_MountainId2CompletedMaxNodeIndex_codec = FieldCodec.ForMessage(154u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> MountainId2CompletedMaxNodeIndex_ = new RepeatedField<ProDictionary>();

	public const int SweepLevelFieldNumber = 20;

	private int SweepLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<MountainDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MountainId
	{
		get
		{
			return MountainId_;
		}
		set
		{
			MountainId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurNodeIndex
	{
		get
		{
			return CurNodeIndex_;
		}
		set
		{
			CurNodeIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurNodeSelectIndex
	{
		get
		{
			return CurNodeSelectIndex_;
		}
		set
		{
			CurNodeSelectIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurDialogNodeSelectIndex
	{
		get
		{
			return CurDialogNodeSelectIndex_;
		}
		set
		{
			CurDialogNodeSelectIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CurNodeIsAngry
	{
		get
		{
			return CurNodeIsAngry_;
		}
		set
		{
			CurNodeIsAngry_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurBattleUseArtifact
	{
		get
		{
			return CurBattleUseArtifact_;
		}
		set
		{
			CurBattleUseArtifact_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long NextRefreshTime
	{
		get
		{
			return NextRefreshTime_;
		}
		set
		{
			NextRefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ManualBattleTimes
	{
		get
		{
			return ManualBattleTimes_;
		}
		set
		{
			ManualBattleTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KillEnemyCount
	{
		get
		{
			return KillEnemyCount_;
		}
		set
		{
			KillEnemyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> CharId2Buff => CharId2Buff_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> GotRewards => GotRewards_;

	[DebuggerNonUserCode]
	public int CharDeathTimes
	{
		get
		{
			return CharDeathTimes_;
		}
		set
		{
			CharDeathTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GotArtifactIds => GotArtifactIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DeadCharIds => DeadCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProMountainEventNodeInfo> Events => Events_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CurNodeShopBoughtIndexes => CurNodeShopBoughtIndexes_;

	[DebuggerNonUserCode]
	public int ShopBuyTimes
	{
		get
		{
			return ShopBuyTimes_;
		}
		set
		{
			ShopBuyTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> MountainId2CompletedMaxNodeIndex => MountainId2CompletedMaxNodeIndex_;

	[DebuggerNonUserCode]
	public int SweepLevel
	{
		get
		{
			return SweepLevel_;
		}
		set
		{
			SweepLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MountainDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public MountainDataSectionNtf(MountainDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		MountainId_ = p1.MountainId_;
		CurNodeIndex_ = p1.CurNodeIndex_;
		CurNodeSelectIndex_ = p1.CurNodeSelectIndex_;
		CurDialogNodeSelectIndex_ = p1.CurDialogNodeSelectIndex_;
		CurNodeIsAngry_ = p1.CurNodeIsAngry_;
		CurBattleUseArtifact_ = p1.CurBattleUseArtifact_;
		NextRefreshTime_ = p1.NextRefreshTime_;
		ManualBattleTimes_ = p1.ManualBattleTimes_;
		KillEnemyCount_ = p1.KillEnemyCount_;
		CharId2Buff_ = p1.CharId2Buff_.Clone();
		GotRewards_ = p1.GotRewards_.Clone();
		CharDeathTimes_ = p1.CharDeathTimes_;
		GotArtifactIds_ = p1.GotArtifactIds_.Clone();
		DeadCharIds_ = p1.DeadCharIds_.Clone();
		Events_ = p1.Events_.Clone();
		CurNodeShopBoughtIndexes_ = p1.CurNodeShopBoughtIndexes_.Clone();
		ShopBuyTimes_ = p1.ShopBuyTimes_;
		MountainId2CompletedMaxNodeIndex_ = p1.MountainId2CompletedMaxNodeIndex_.Clone();
		SweepLevel_ = p1.SweepLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MountainDataSectionNtf Clone()
	{
		return new MountainDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MountainDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(MountainDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (MountainId != p1.MountainId)
		{
			return false;
		}
		if (CurNodeIndex != p1.CurNodeIndex)
		{
			return false;
		}
		if (CurNodeSelectIndex != p1.CurNodeSelectIndex)
		{
			return false;
		}
		if (CurDialogNodeSelectIndex != p1.CurDialogNodeSelectIndex)
		{
			return false;
		}
		if (CurNodeIsAngry != p1.CurNodeIsAngry)
		{
			return false;
		}
		if (CurBattleUseArtifact != p1.CurBattleUseArtifact)
		{
			return false;
		}
		if (NextRefreshTime != p1.NextRefreshTime)
		{
			return false;
		}
		if (ManualBattleTimes != p1.ManualBattleTimes)
		{
			return false;
		}
		if (KillEnemyCount != p1.KillEnemyCount)
		{
			return false;
		}
		if (!CharId2Buff_.Equals(p1.CharId2Buff_))
		{
			return false;
		}
		if (!GotRewards_.Equals(p1.GotRewards_))
		{
			return false;
		}
		if (CharDeathTimes != p1.CharDeathTimes)
		{
			return false;
		}
		if (!GotArtifactIds_.Equals(p1.GotArtifactIds_))
		{
			return false;
		}
		if (!DeadCharIds_.Equals(p1.DeadCharIds_))
		{
			return false;
		}
		if (!Events_.Equals(p1.Events_))
		{
			return false;
		}
		if (!CurNodeShopBoughtIndexes_.Equals(p1.CurNodeShopBoughtIndexes_))
		{
			return false;
		}
		if (ShopBuyTimes != p1.ShopBuyTimes)
		{
			return false;
		}
		if (!MountainId2CompletedMaxNodeIndex_.Equals(p1.MountainId2CompletedMaxNodeIndex_))
		{
			return false;
		}
		if (SweepLevel != p1.SweepLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (MountainId != 0)
		{
			num ^= MountainId.GetHashCode();
		}
		if (CurNodeIndex != 0)
		{
			num ^= CurNodeIndex.GetHashCode();
		}
		if (CurNodeSelectIndex != 0)
		{
			num ^= CurNodeSelectIndex.GetHashCode();
		}
		if (CurDialogNodeSelectIndex != 0)
		{
			num ^= CurDialogNodeSelectIndex.GetHashCode();
		}
		if (CurNodeIsAngry)
		{
			num ^= CurNodeIsAngry.GetHashCode();
		}
		if (CurBattleUseArtifact != 0)
		{
			num ^= CurBattleUseArtifact.GetHashCode();
		}
		if (NextRefreshTime != 0L)
		{
			num ^= NextRefreshTime.GetHashCode();
		}
		if (ManualBattleTimes != 0)
		{
			num ^= ManualBattleTimes.GetHashCode();
		}
		if (KillEnemyCount != 0)
		{
			num ^= KillEnemyCount.GetHashCode();
		}
		num ^= CharId2Buff_.GetHashCode();
		num ^= GotRewards_.GetHashCode();
		if (CharDeathTimes != 0)
		{
			num ^= CharDeathTimes.GetHashCode();
		}
		num ^= GotArtifactIds_.GetHashCode();
		num ^= DeadCharIds_.GetHashCode();
		num ^= Events_.GetHashCode();
		num ^= CurNodeShopBoughtIndexes_.GetHashCode();
		if (ShopBuyTimes != 0)
		{
			num ^= ShopBuyTimes.GetHashCode();
		}
		num ^= MountainId2CompletedMaxNodeIndex_.GetHashCode();
		if (SweepLevel != 0)
		{
			num ^= SweepLevel.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Version);
		}
		if (MountainId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MountainId);
		}
		if (CurNodeIndex != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CurNodeIndex);
		}
		if (CurNodeSelectIndex != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CurNodeSelectIndex);
		}
		if (CurDialogNodeSelectIndex != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CurDialogNodeSelectIndex);
		}
		if (CurNodeIsAngry)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(CurNodeIsAngry);
		}
		if (CurBattleUseArtifact != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(CurBattleUseArtifact);
		}
		if (NextRefreshTime != 0L)
		{
			p1.WriteRawTag(64);
			p1.WriteInt64(NextRefreshTime);
		}
		if (ManualBattleTimes != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(ManualBattleTimes);
		}
		if (KillEnemyCount != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(KillEnemyCount);
		}
		CharId2Buff_.WriteTo(p1, _repeated_CharId2Buff_codec);
		GotRewards_.WriteTo(p1, _repeated_GotRewards_codec);
		if (CharDeathTimes != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(CharDeathTimes);
		}
		GotArtifactIds_.WriteTo(p1, _repeated_GotArtifactIds_codec);
		DeadCharIds_.WriteTo(p1, _repeated_DeadCharIds_codec);
		Events_.WriteTo(p1, _repeated_Events_codec);
		CurNodeShopBoughtIndexes_.WriteTo(p1, _repeated_CurNodeShopBoughtIndexes_codec);
		if (ShopBuyTimes != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(ShopBuyTimes);
		}
		MountainId2CompletedMaxNodeIndex_.WriteTo(p1, _repeated_MountainId2CompletedMaxNodeIndex_codec);
		if (SweepLevel != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(SweepLevel);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (MountainId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MountainId);
		}
		if (CurNodeIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurNodeIndex);
		}
		if (CurNodeSelectIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurNodeSelectIndex);
		}
		if (CurDialogNodeSelectIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurDialogNodeSelectIndex);
		}
		if (CurNodeIsAngry)
		{
			num += 2;
		}
		if (CurBattleUseArtifact != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurBattleUseArtifact);
		}
		if (NextRefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextRefreshTime);
		}
		if (ManualBattleTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ManualBattleTimes);
		}
		if (KillEnemyCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillEnemyCount);
		}
		num += CharId2Buff_.CalculateSize(_repeated_CharId2Buff_codec);
		num += GotRewards_.CalculateSize(_repeated_GotRewards_codec);
		if (CharDeathTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharDeathTimes);
		}
		num += GotArtifactIds_.CalculateSize(_repeated_GotArtifactIds_codec);
		num += DeadCharIds_.CalculateSize(_repeated_DeadCharIds_codec);
		num += Events_.CalculateSize(_repeated_Events_codec);
		num += CurNodeShopBoughtIndexes_.CalculateSize(_repeated_CurNodeShopBoughtIndexes_codec);
		if (ShopBuyTimes != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ShopBuyTimes);
		}
		num += MountainId2CompletedMaxNodeIndex_.CalculateSize(_repeated_MountainId2CompletedMaxNodeIndex_codec);
		if (SweepLevel != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SweepLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MountainDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			if (p1.MountainId != 0)
			{
				MountainId = p1.MountainId;
			}
			if (p1.CurNodeIndex != 0)
			{
				CurNodeIndex = p1.CurNodeIndex;
			}
			if (p1.CurNodeSelectIndex != 0)
			{
				CurNodeSelectIndex = p1.CurNodeSelectIndex;
			}
			if (p1.CurDialogNodeSelectIndex != 0)
			{
				CurDialogNodeSelectIndex = p1.CurDialogNodeSelectIndex;
			}
			if (p1.CurNodeIsAngry)
			{
				CurNodeIsAngry = p1.CurNodeIsAngry;
			}
			if (p1.CurBattleUseArtifact != 0)
			{
				CurBattleUseArtifact = p1.CurBattleUseArtifact;
			}
			if (p1.NextRefreshTime != 0L)
			{
				NextRefreshTime = p1.NextRefreshTime;
			}
			if (p1.ManualBattleTimes != 0)
			{
				ManualBattleTimes = p1.ManualBattleTimes;
			}
			if (p1.KillEnemyCount != 0)
			{
				KillEnemyCount = p1.KillEnemyCount;
			}
			CharId2Buff_.Add(p1.CharId2Buff_);
			GotRewards_.Add(p1.GotRewards_);
			if (p1.CharDeathTimes != 0)
			{
				CharDeathTimes = p1.CharDeathTimes;
			}
			GotArtifactIds_.Add(p1.GotArtifactIds_);
			DeadCharIds_.Add(p1.DeadCharIds_);
			Events_.Add(p1.Events_);
			CurNodeShopBoughtIndexes_.Add(p1.CurNodeShopBoughtIndexes_);
			if (p1.ShopBuyTimes != 0)
			{
				ShopBuyTimes = p1.ShopBuyTimes;
			}
			MountainId2CompletedMaxNodeIndex_.Add(p1.MountainId2CompletedMaxNodeIndex_);
			if (p1.SweepLevel != 0)
			{
				SweepLevel = p1.SweepLevel;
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
				Version = p1.ReadInt32();
				break;
			case 16u:
				MountainId = p1.ReadInt32();
				break;
			case 24u:
				CurNodeIndex = p1.ReadInt32();
				break;
			case 32u:
				CurNodeSelectIndex = p1.ReadInt32();
				break;
			case 40u:
				CurDialogNodeSelectIndex = p1.ReadInt32();
				break;
			case 48u:
				CurNodeIsAngry = p1.ReadBool();
				break;
			case 56u:
				CurBattleUseArtifact = p1.ReadInt32();
				break;
			case 64u:
				NextRefreshTime = p1.ReadInt64();
				break;
			case 72u:
				ManualBattleTimes = p1.ReadInt32();
				break;
			case 80u:
				KillEnemyCount = p1.ReadInt32();
				break;
			case 90u:
				CharId2Buff_.AddEntriesFrom(p1, _repeated_CharId2Buff_codec);
				break;
			case 98u:
				GotRewards_.AddEntriesFrom(p1, _repeated_GotRewards_codec);
				break;
			case 104u:
				CharDeathTimes = p1.ReadInt32();
				break;
			case 112u:
			case 114u:
				GotArtifactIds_.AddEntriesFrom(p1, _repeated_GotArtifactIds_codec);
				break;
			case 120u:
			case 122u:
				DeadCharIds_.AddEntriesFrom(p1, _repeated_DeadCharIds_codec);
				break;
			case 130u:
				Events_.AddEntriesFrom(p1, _repeated_Events_codec);
				break;
			case 136u:
			case 138u:
				CurNodeShopBoughtIndexes_.AddEntriesFrom(p1, _repeated_CurNodeShopBoughtIndexes_codec);
				break;
			case 144u:
				ShopBuyTimes = p1.ReadInt32();
				break;
			case 154u:
				MountainId2CompletedMaxNodeIndex_.AddEntriesFrom(p1, _repeated_MountainId2CompletedMaxNodeIndex_codec);
				break;
			case 160u:
				SweepLevel = p1.ReadInt32();
				break;
			}
		}
	}
}
