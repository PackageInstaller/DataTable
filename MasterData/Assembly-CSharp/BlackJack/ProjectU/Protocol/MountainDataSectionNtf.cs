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
	public MountainDataSectionNtf(MountainDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		MountainId_ = _1.MountainId_;
		CurNodeIndex_ = _1.CurNodeIndex_;
		CurNodeSelectIndex_ = _1.CurNodeSelectIndex_;
		CurDialogNodeSelectIndex_ = _1.CurDialogNodeSelectIndex_;
		CurNodeIsAngry_ = _1.CurNodeIsAngry_;
		CurBattleUseArtifact_ = _1.CurBattleUseArtifact_;
		NextRefreshTime_ = _1.NextRefreshTime_;
		ManualBattleTimes_ = _1.ManualBattleTimes_;
		KillEnemyCount_ = _1.KillEnemyCount_;
		CharId2Buff_ = _1.CharId2Buff_.Clone();
		GotRewards_ = _1.GotRewards_.Clone();
		CharDeathTimes_ = _1.CharDeathTimes_;
		GotArtifactIds_ = _1.GotArtifactIds_.Clone();
		DeadCharIds_ = _1.DeadCharIds_.Clone();
		Events_ = _1.Events_.Clone();
		CurNodeShopBoughtIndexes_ = _1.CurNodeShopBoughtIndexes_.Clone();
		ShopBuyTimes_ = _1.ShopBuyTimes_;
		MountainId2CompletedMaxNodeIndex_ = _1.MountainId2CompletedMaxNodeIndex_.Clone();
		SweepLevel_ = _1.SweepLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MountainDataSectionNtf Clone()
	{
		return new MountainDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MountainDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(MountainDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (MountainId != _1.MountainId)
		{
			return false;
		}
		if (CurNodeIndex != _1.CurNodeIndex)
		{
			return false;
		}
		if (CurNodeSelectIndex != _1.CurNodeSelectIndex)
		{
			return false;
		}
		if (CurDialogNodeSelectIndex != _1.CurDialogNodeSelectIndex)
		{
			return false;
		}
		if (CurNodeIsAngry != _1.CurNodeIsAngry)
		{
			return false;
		}
		if (CurBattleUseArtifact != _1.CurBattleUseArtifact)
		{
			return false;
		}
		if (NextRefreshTime != _1.NextRefreshTime)
		{
			return false;
		}
		if (ManualBattleTimes != _1.ManualBattleTimes)
		{
			return false;
		}
		if (KillEnemyCount != _1.KillEnemyCount)
		{
			return false;
		}
		if (!CharId2Buff_.Equals(_1.CharId2Buff_))
		{
			return false;
		}
		if (!GotRewards_.Equals(_1.GotRewards_))
		{
			return false;
		}
		if (CharDeathTimes != _1.CharDeathTimes)
		{
			return false;
		}
		if (!GotArtifactIds_.Equals(_1.GotArtifactIds_))
		{
			return false;
		}
		if (!DeadCharIds_.Equals(_1.DeadCharIds_))
		{
			return false;
		}
		if (!Events_.Equals(_1.Events_))
		{
			return false;
		}
		if (!CurNodeShopBoughtIndexes_.Equals(_1.CurNodeShopBoughtIndexes_))
		{
			return false;
		}
		if (ShopBuyTimes != _1.ShopBuyTimes)
		{
			return false;
		}
		if (!MountainId2CompletedMaxNodeIndex_.Equals(_1.MountainId2CompletedMaxNodeIndex_))
		{
			return false;
		}
		if (SweepLevel != _1.SweepLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Version);
		}
		if (MountainId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MountainId);
		}
		if (CurNodeIndex != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CurNodeIndex);
		}
		if (CurNodeSelectIndex != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CurNodeSelectIndex);
		}
		if (CurDialogNodeSelectIndex != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CurDialogNodeSelectIndex);
		}
		if (CurNodeIsAngry)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(CurNodeIsAngry);
		}
		if (CurBattleUseArtifact != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(CurBattleUseArtifact);
		}
		if (NextRefreshTime != 0L)
		{
			_1.WriteRawTag(64);
			_1.WriteInt64(NextRefreshTime);
		}
		if (ManualBattleTimes != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(ManualBattleTimes);
		}
		if (KillEnemyCount != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(KillEnemyCount);
		}
		CharId2Buff_.WriteTo(_1, _repeated_CharId2Buff_codec);
		GotRewards_.WriteTo(_1, _repeated_GotRewards_codec);
		if (CharDeathTimes != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(CharDeathTimes);
		}
		GotArtifactIds_.WriteTo(_1, _repeated_GotArtifactIds_codec);
		DeadCharIds_.WriteTo(_1, _repeated_DeadCharIds_codec);
		Events_.WriteTo(_1, _repeated_Events_codec);
		CurNodeShopBoughtIndexes_.WriteTo(_1, _repeated_CurNodeShopBoughtIndexes_codec);
		if (ShopBuyTimes != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(ShopBuyTimes);
		}
		MountainId2CompletedMaxNodeIndex_.WriteTo(_1, _repeated_MountainId2CompletedMaxNodeIndex_codec);
		if (SweepLevel != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(SweepLevel);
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
	public void MergeFrom(MountainDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			if (_1.MountainId != 0)
			{
				MountainId = _1.MountainId;
			}
			if (_1.CurNodeIndex != 0)
			{
				CurNodeIndex = _1.CurNodeIndex;
			}
			if (_1.CurNodeSelectIndex != 0)
			{
				CurNodeSelectIndex = _1.CurNodeSelectIndex;
			}
			if (_1.CurDialogNodeSelectIndex != 0)
			{
				CurDialogNodeSelectIndex = _1.CurDialogNodeSelectIndex;
			}
			if (_1.CurNodeIsAngry)
			{
				CurNodeIsAngry = _1.CurNodeIsAngry;
			}
			if (_1.CurBattleUseArtifact != 0)
			{
				CurBattleUseArtifact = _1.CurBattleUseArtifact;
			}
			if (_1.NextRefreshTime != 0L)
			{
				NextRefreshTime = _1.NextRefreshTime;
			}
			if (_1.ManualBattleTimes != 0)
			{
				ManualBattleTimes = _1.ManualBattleTimes;
			}
			if (_1.KillEnemyCount != 0)
			{
				KillEnemyCount = _1.KillEnemyCount;
			}
			CharId2Buff_.Add(_1.CharId2Buff_);
			GotRewards_.Add(_1.GotRewards_);
			if (_1.CharDeathTimes != 0)
			{
				CharDeathTimes = _1.CharDeathTimes;
			}
			GotArtifactIds_.Add(_1.GotArtifactIds_);
			DeadCharIds_.Add(_1.DeadCharIds_);
			Events_.Add(_1.Events_);
			CurNodeShopBoughtIndexes_.Add(_1.CurNodeShopBoughtIndexes_);
			if (_1.ShopBuyTimes != 0)
			{
				ShopBuyTimes = _1.ShopBuyTimes;
			}
			MountainId2CompletedMaxNodeIndex_.Add(_1.MountainId2CompletedMaxNodeIndex_);
			if (_1.SweepLevel != 0)
			{
				SweepLevel = _1.SweepLevel;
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
			case 8u:
				Version = _1.ReadInt32();
				break;
			case 16u:
				MountainId = _1.ReadInt32();
				break;
			case 24u:
				CurNodeIndex = _1.ReadInt32();
				break;
			case 32u:
				CurNodeSelectIndex = _1.ReadInt32();
				break;
			case 40u:
				CurDialogNodeSelectIndex = _1.ReadInt32();
				break;
			case 48u:
				CurNodeIsAngry = _1.ReadBool();
				break;
			case 56u:
				CurBattleUseArtifact = _1.ReadInt32();
				break;
			case 64u:
				NextRefreshTime = _1.ReadInt64();
				break;
			case 72u:
				ManualBattleTimes = _1.ReadInt32();
				break;
			case 80u:
				KillEnemyCount = _1.ReadInt32();
				break;
			case 90u:
				CharId2Buff_.AddEntriesFrom(_1, _repeated_CharId2Buff_codec);
				break;
			case 98u:
				GotRewards_.AddEntriesFrom(_1, _repeated_GotRewards_codec);
				break;
			case 104u:
				CharDeathTimes = _1.ReadInt32();
				break;
			case 112u:
			case 114u:
				GotArtifactIds_.AddEntriesFrom(_1, _repeated_GotArtifactIds_codec);
				break;
			case 120u:
			case 122u:
				DeadCharIds_.AddEntriesFrom(_1, _repeated_DeadCharIds_codec);
				break;
			case 130u:
				Events_.AddEntriesFrom(_1, _repeated_Events_codec);
				break;
			case 136u:
			case 138u:
				CurNodeShopBoughtIndexes_.AddEntriesFrom(_1, _repeated_CurNodeShopBoughtIndexes_codec);
				break;
			case 144u:
				ShopBuyTimes = _1.ReadInt32();
				break;
			case 154u:
				MountainId2CompletedMaxNodeIndex_.AddEntriesFrom(_1, _repeated_MountainId2CompletedMaxNodeIndex_codec);
				break;
			case 160u:
				SweepLevel = _1.ReadInt32();
				break;
			}
		}
	}
}
