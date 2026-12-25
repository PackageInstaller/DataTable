using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouGameInfo : IMessage<ProXiyouGameInfo>, IMessage, IEquatable<ProXiyouGameInfo>, IDeepCloneable<ProXiyouGameInfo>
{
	private static readonly MessageParser<ProXiyouGameInfo> _parser = new MessageParser<ProXiyouGameInfo>(() => new ProXiyouGameInfo());

	private UnknownFieldSet _unknownFields;

	public const int GameConfIdFieldNumber = 1;

	private int GameConfId_;

	public const int DifficultyConfIdFieldNumber = 2;

	private int DifficultyConfId_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int GoldFieldNumber = 4;

	private int Gold_;

	public const int IsFinishFieldNumber = 5;

	private bool IsFinish_;

	public const int CardGroupInfoFieldNumber = 6;

	private ProSouShenCardGroupInfo CardGroupInfo_;

	public const int CurWayPointFieldNumber = 7;

	private ProXiyouWayPointInfo CurWayPoint_;

	public const int MapInfoFieldNumber = 8;

	private ProXiyouMapInfo MapInfo_;

	public const int SelectedWayPointIdxListFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_SelectedWayPointIdxList_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> SelectedWayPointIdxList_ = new RepeatedField<int>();

	public const int CompletedWayPointIdListFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_CompletedWayPointIdList_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> CompletedWayPointIdList_ = new RepeatedField<int>();

	public const int CardShopInfoFieldNumber = 11;

	private ProXiyouCardShopInfo CardShopInfo_;

	public const int RelicInfosFieldNumber = 12;

	private static readonly FieldCodec<ProXiyouRelicInfo> _repeated_RelicInfos_codec = FieldCodec.ForMessage(98u, ProXiyouRelicInfo.Parser);

	private readonly RepeatedField<ProXiyouRelicInfo> RelicInfos_ = new RepeatedField<ProXiyouRelicInfo>();

	public const int FacultyIdsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_FacultyIds_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> FacultyIds_ = new RepeatedField<int>();

	public const int GameRecordSavedFieldNumber = 14;

	private int GameRecordSaved_;

	public const int RandomSeedFieldNumber = 15;

	private int RandomSeed_;

	public const int MosterRefinerCurHpFieldNumber = 16;

	private int MosterRefinerCurHp_;

	public const int MosterRefinerHpMaxFieldNumber = 17;

	private int MosterRefinerHpMax_;

	public const int MonsterRefinerIdFieldNumber = 18;

	private int MonsterRefinerId_;

	public const int CompleteEventIdsFieldNumber = 19;

	private static readonly FieldCodec<int> _repeated_CompleteEventIds_codec = FieldCodec.ForInt32(154u);

	private readonly RepeatedField<int> CompleteEventIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouGameInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(370);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GameConfId
	{
		get
		{
			return GameConfId_;
		}
		set
		{
			GameConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DifficultyConfId
	{
		get
		{
			return DifficultyConfId_;
		}
		set
		{
			DifficultyConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Gold
	{
		get
		{
			return Gold_;
		}
		set
		{
			Gold_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsFinish
	{
		get
		{
			return IsFinish_;
		}
		set
		{
			IsFinish_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenCardGroupInfo CardGroupInfo
	{
		get
		{
			return CardGroupInfo_;
		}
		set
		{
			CardGroupInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouWayPointInfo CurWayPoint
	{
		get
		{
			return CurWayPoint_;
		}
		set
		{
			CurWayPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouMapInfo MapInfo
	{
		get
		{
			return MapInfo_;
		}
		set
		{
			MapInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedWayPointIdxList => SelectedWayPointIdxList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CompletedWayPointIdList => CompletedWayPointIdList_;

	[DebuggerNonUserCode]
	public ProXiyouCardShopInfo CardShopInfo
	{
		get
		{
			return CardShopInfo_;
		}
		set
		{
			CardShopInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProXiyouRelicInfo> RelicInfos => RelicInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FacultyIds => FacultyIds_;

	[DebuggerNonUserCode]
	public int GameRecordSaved
	{
		get
		{
			return GameRecordSaved_;
		}
		set
		{
			GameRecordSaved_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RandomSeed
	{
		get
		{
			return RandomSeed_;
		}
		set
		{
			RandomSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MosterRefinerCurHp
	{
		get
		{
			return MosterRefinerCurHp_;
		}
		set
		{
			MosterRefinerCurHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MosterRefinerHpMax
	{
		get
		{
			return MosterRefinerHpMax_;
		}
		set
		{
			MosterRefinerHpMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MonsterRefinerId
	{
		get
		{
			return MonsterRefinerId_;
		}
		set
		{
			MonsterRefinerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CompleteEventIds => CompleteEventIds_;

	[DebuggerNonUserCode]
	public ProXiyouGameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouGameInfo(ProXiyouGameInfo p1)
		: this()
	{
		GameConfId_ = p1.GameConfId_;
		DifficultyConfId_ = p1.DifficultyConfId_;
		Level_ = p1.Level_;
		Gold_ = p1.Gold_;
		IsFinish_ = p1.IsFinish_;
		CardGroupInfo_ = ((p1.CardGroupInfo_ != null) ? p1.CardGroupInfo_.Clone() : null);
		CurWayPoint_ = ((p1.CurWayPoint_ != null) ? p1.CurWayPoint_.Clone() : null);
		MapInfo_ = ((p1.MapInfo_ != null) ? p1.MapInfo_.Clone() : null);
		SelectedWayPointIdxList_ = p1.SelectedWayPointIdxList_.Clone();
		CompletedWayPointIdList_ = p1.CompletedWayPointIdList_.Clone();
		CardShopInfo_ = ((p1.CardShopInfo_ != null) ? p1.CardShopInfo_.Clone() : null);
		RelicInfos_ = p1.RelicInfos_.Clone();
		FacultyIds_ = p1.FacultyIds_.Clone();
		GameRecordSaved_ = p1.GameRecordSaved_;
		RandomSeed_ = p1.RandomSeed_;
		MosterRefinerCurHp_ = p1.MosterRefinerCurHp_;
		MosterRefinerHpMax_ = p1.MosterRefinerHpMax_;
		MonsterRefinerId_ = p1.MonsterRefinerId_;
		CompleteEventIds_ = p1.CompleteEventIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouGameInfo Clone()
	{
		return new ProXiyouGameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProXiyouGameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouGameInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GameConfId != p1.GameConfId)
		{
			return false;
		}
		if (DifficultyConfId != p1.DifficultyConfId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (Gold != p1.Gold)
		{
			return false;
		}
		if (IsFinish != p1.IsFinish)
		{
			return false;
		}
		if (!object.Equals(CardGroupInfo, p1.CardGroupInfo))
		{
			return false;
		}
		if (!object.Equals(CurWayPoint, p1.CurWayPoint))
		{
			return false;
		}
		if (!object.Equals(MapInfo, p1.MapInfo))
		{
			return false;
		}
		if (!SelectedWayPointIdxList_.Equals(p1.SelectedWayPointIdxList_))
		{
			return false;
		}
		if (!CompletedWayPointIdList_.Equals(p1.CompletedWayPointIdList_))
		{
			return false;
		}
		if (!object.Equals(CardShopInfo, p1.CardShopInfo))
		{
			return false;
		}
		if (!RelicInfos_.Equals(p1.RelicInfos_))
		{
			return false;
		}
		if (!FacultyIds_.Equals(p1.FacultyIds_))
		{
			return false;
		}
		if (GameRecordSaved != p1.GameRecordSaved)
		{
			return false;
		}
		if (RandomSeed != p1.RandomSeed)
		{
			return false;
		}
		if (MosterRefinerCurHp != p1.MosterRefinerCurHp)
		{
			return false;
		}
		if (MosterRefinerHpMax != p1.MosterRefinerHpMax)
		{
			return false;
		}
		if (MonsterRefinerId != p1.MonsterRefinerId)
		{
			return false;
		}
		if (!CompleteEventIds_.Equals(p1.CompleteEventIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameConfId != 0)
		{
			num ^= GameConfId.GetHashCode();
		}
		if (DifficultyConfId != 0)
		{
			num ^= DifficultyConfId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Gold != 0)
		{
			num ^= Gold.GetHashCode();
		}
		if (IsFinish)
		{
			num ^= IsFinish.GetHashCode();
		}
		if (CardGroupInfo_ != null)
		{
			num ^= CardGroupInfo.GetHashCode();
		}
		if (CurWayPoint_ != null)
		{
			num ^= CurWayPoint.GetHashCode();
		}
		if (MapInfo_ != null)
		{
			num ^= MapInfo.GetHashCode();
		}
		num ^= SelectedWayPointIdxList_.GetHashCode();
		num ^= CompletedWayPointIdList_.GetHashCode();
		if (CardShopInfo_ != null)
		{
			num ^= CardShopInfo.GetHashCode();
		}
		num ^= RelicInfos_.GetHashCode();
		num ^= FacultyIds_.GetHashCode();
		if (GameRecordSaved != 0)
		{
			num ^= GameRecordSaved.GetHashCode();
		}
		if (RandomSeed != 0)
		{
			num ^= RandomSeed.GetHashCode();
		}
		if (MosterRefinerCurHp != 0)
		{
			num ^= MosterRefinerCurHp.GetHashCode();
		}
		if (MosterRefinerHpMax != 0)
		{
			num ^= MosterRefinerHpMax.GetHashCode();
		}
		if (MonsterRefinerId != 0)
		{
			num ^= MonsterRefinerId.GetHashCode();
		}
		num ^= CompleteEventIds_.GetHashCode();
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
		if (GameConfId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GameConfId);
		}
		if (DifficultyConfId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(DifficultyConfId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Level);
		}
		if (Gold != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Gold);
		}
		if (IsFinish)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsFinish);
		}
		if (CardGroupInfo_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(CardGroupInfo);
		}
		if (CurWayPoint_ != null)
		{
			p1.WriteRawTag(58);
			p1.WriteMessage(CurWayPoint);
		}
		if (MapInfo_ != null)
		{
			p1.WriteRawTag(66);
			p1.WriteMessage(MapInfo);
		}
		SelectedWayPointIdxList_.WriteTo(p1, _repeated_SelectedWayPointIdxList_codec);
		CompletedWayPointIdList_.WriteTo(p1, _repeated_CompletedWayPointIdList_codec);
		if (CardShopInfo_ != null)
		{
			p1.WriteRawTag(90);
			p1.WriteMessage(CardShopInfo);
		}
		RelicInfos_.WriteTo(p1, _repeated_RelicInfos_codec);
		FacultyIds_.WriteTo(p1, _repeated_FacultyIds_codec);
		if (GameRecordSaved != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(GameRecordSaved);
		}
		if (RandomSeed != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(RandomSeed);
		}
		if (MosterRefinerCurHp != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(MosterRefinerCurHp);
		}
		if (MosterRefinerHpMax != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(MosterRefinerHpMax);
		}
		if (MonsterRefinerId != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(MonsterRefinerId);
		}
		CompleteEventIds_.WriteTo(p1, _repeated_CompleteEventIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GameConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameConfId);
		}
		if (DifficultyConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DifficultyConfId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Gold != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Gold);
		}
		if (IsFinish)
		{
			num += 2;
		}
		if (CardGroupInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CardGroupInfo);
		}
		if (CurWayPoint_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CurWayPoint);
		}
		if (MapInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MapInfo);
		}
		num += SelectedWayPointIdxList_.CalculateSize(_repeated_SelectedWayPointIdxList_codec);
		num += CompletedWayPointIdList_.CalculateSize(_repeated_CompletedWayPointIdList_codec);
		if (CardShopInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CardShopInfo);
		}
		num += RelicInfos_.CalculateSize(_repeated_RelicInfos_codec);
		num += FacultyIds_.CalculateSize(_repeated_FacultyIds_codec);
		if (GameRecordSaved != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameRecordSaved);
		}
		if (RandomSeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomSeed);
		}
		if (MosterRefinerCurHp != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MosterRefinerCurHp);
		}
		if (MosterRefinerHpMax != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MosterRefinerHpMax);
		}
		if (MonsterRefinerId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MonsterRefinerId);
		}
		num += CompleteEventIds_.CalculateSize(_repeated_CompleteEventIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouGameInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.GameConfId != 0)
		{
			GameConfId = p1.GameConfId;
		}
		if (p1.DifficultyConfId != 0)
		{
			DifficultyConfId = p1.DifficultyConfId;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.Gold != 0)
		{
			Gold = p1.Gold;
		}
		if (p1.IsFinish)
		{
			IsFinish = p1.IsFinish;
		}
		if (p1.CardGroupInfo_ != null)
		{
			if (CardGroupInfo_ == null)
			{
				CardGroupInfo_ = new ProSouShenCardGroupInfo();
			}
			CardGroupInfo.MergeFrom(p1.CardGroupInfo);
		}
		if (p1.CurWayPoint_ != null)
		{
			if (CurWayPoint_ == null)
			{
				CurWayPoint_ = new ProXiyouWayPointInfo();
			}
			CurWayPoint.MergeFrom(p1.CurWayPoint);
		}
		if (p1.MapInfo_ != null)
		{
			if (MapInfo_ == null)
			{
				MapInfo_ = new ProXiyouMapInfo();
			}
			MapInfo.MergeFrom(p1.MapInfo);
		}
		SelectedWayPointIdxList_.Add(p1.SelectedWayPointIdxList_);
		CompletedWayPointIdList_.Add(p1.CompletedWayPointIdList_);
		if (p1.CardShopInfo_ != null)
		{
			if (CardShopInfo_ == null)
			{
				CardShopInfo_ = new ProXiyouCardShopInfo();
			}
			CardShopInfo.MergeFrom(p1.CardShopInfo);
		}
		RelicInfos_.Add(p1.RelicInfos_);
		FacultyIds_.Add(p1.FacultyIds_);
		if (p1.GameRecordSaved != 0)
		{
			GameRecordSaved = p1.GameRecordSaved;
		}
		if (p1.RandomSeed != 0)
		{
			RandomSeed = p1.RandomSeed;
		}
		if (p1.MosterRefinerCurHp != 0)
		{
			MosterRefinerCurHp = p1.MosterRefinerCurHp;
		}
		if (p1.MosterRefinerHpMax != 0)
		{
			MosterRefinerHpMax = p1.MosterRefinerHpMax;
		}
		if (p1.MonsterRefinerId != 0)
		{
			MonsterRefinerId = p1.MonsterRefinerId;
		}
		CompleteEventIds_.Add(p1.CompleteEventIds_);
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
			case 8u:
				GameConfId = p1.ReadInt32();
				break;
			case 16u:
				DifficultyConfId = p1.ReadInt32();
				break;
			case 24u:
				Level = p1.ReadInt32();
				break;
			case 32u:
				Gold = p1.ReadInt32();
				break;
			case 40u:
				IsFinish = p1.ReadBool();
				break;
			case 50u:
				if (CardGroupInfo_ == null)
				{
					CardGroupInfo_ = new ProSouShenCardGroupInfo();
				}
				p1.ReadMessage(CardGroupInfo_);
				break;
			case 58u:
				if (CurWayPoint_ == null)
				{
					CurWayPoint_ = new ProXiyouWayPointInfo();
				}
				p1.ReadMessage(CurWayPoint_);
				break;
			case 66u:
				if (MapInfo_ == null)
				{
					MapInfo_ = new ProXiyouMapInfo();
				}
				p1.ReadMessage(MapInfo_);
				break;
			case 72u:
			case 74u:
				SelectedWayPointIdxList_.AddEntriesFrom(p1, _repeated_SelectedWayPointIdxList_codec);
				break;
			case 80u:
			case 82u:
				CompletedWayPointIdList_.AddEntriesFrom(p1, _repeated_CompletedWayPointIdList_codec);
				break;
			case 90u:
				if (CardShopInfo_ == null)
				{
					CardShopInfo_ = new ProXiyouCardShopInfo();
				}
				p1.ReadMessage(CardShopInfo_);
				break;
			case 98u:
				RelicInfos_.AddEntriesFrom(p1, _repeated_RelicInfos_codec);
				break;
			case 104u:
			case 106u:
				FacultyIds_.AddEntriesFrom(p1, _repeated_FacultyIds_codec);
				break;
			case 112u:
				GameRecordSaved = p1.ReadInt32();
				break;
			case 120u:
				RandomSeed = p1.ReadInt32();
				break;
			case 128u:
				MosterRefinerCurHp = p1.ReadInt32();
				break;
			case 136u:
				MosterRefinerHpMax = p1.ReadInt32();
				break;
			case 144u:
				MonsterRefinerId = p1.ReadInt32();
				break;
			case 152u:
			case 154u:
				CompleteEventIds_.AddEntriesFrom(p1, _repeated_CompleteEventIds_codec);
				break;
			}
		}
	}
}
