using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SelfBuildSectDataSectionNtf : IMessage<SelfBuildSectDataSectionNtf>, IMessage, IEquatable<SelfBuildSectDataSectionNtf>, IDeepCloneable<SelfBuildSectDataSectionNtf>
{
	private static readonly MessageParser<SelfBuildSectDataSectionNtf> _parser = new MessageParser<SelfBuildSectDataSectionNtf>(() => new SelfBuildSectDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int SBSectInitedFieldNumber = 2;

	private bool SBSectInited_;

	public const int SectCharListFieldNumber = 3;

	private static readonly FieldCodec<ProSBSectCharacterInfo> _repeated_SectCharList_codec = FieldCodec.ForMessage(26u, ProSBSectCharacterInfo.Parser);

	private readonly RepeatedField<ProSBSectCharacterInfo> SectCharList_ = new RepeatedField<ProSBSectCharacterInfo>();

	public const int ShiTuRelationIsReadyFieldNumber = 4;

	private bool ShiTuRelationIsReady_;

	public const int CustomizedActorInfoFieldNumber = 5;

	private ProSBSectCustomizedActorInfo CustomizedActorInfo_;

	public const int HomeStyleIdFieldNumber = 6;

	private int HomeStyleId_;

	public const int PlaqueStyleIdFieldNumber = 7;

	private int PlaqueStyleId_;

	public const int HomeStyleIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_HomeStyleIds_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> HomeStyleIds_ = new RepeatedField<int>();

	public const int PlaqueStyleIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_PlaqueStyleIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> PlaqueStyleIds_ = new RepeatedField<int>();

	public const int ShiFuInfosFieldNumber = 10;

	private static readonly FieldCodec<ProDictionary> _repeated_ShiFuInfos_codec = FieldCodec.ForMessage(82u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> ShiFuInfos_ = new RepeatedField<ProDictionary>();

	public const int TuDiInfosFieldNumber = 11;

	private static readonly FieldCodec<ProDictionary> _repeated_TuDiInfos_codec = FieldCodec.ForMessage(90u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> TuDiInfos_ = new RepeatedField<ProDictionary>();

	public const int CurSeasonInfoFieldNumber = 12;

	private ProSBSectSeasonInfo CurSeasonInfo_;

	public const int ReputationClaimedLevelFieldNumber = 13;

	private int ReputationClaimedLevel_;

	public const int OrganSurgeryInfosFieldNumber = 14;

	private static readonly FieldCodec<ProSBSectOrganSurgeryInfo> _repeated_OrganSurgeryInfos_codec = FieldCodec.ForMessage(114u, ProSBSectOrganSurgeryInfo.Parser);

	private readonly RepeatedField<ProSBSectOrganSurgeryInfo> OrganSurgeryInfos_ = new RepeatedField<ProSBSectOrganSurgeryInfo>();

	public const int OrganInfosFieldNumber = 15;

	private static readonly FieldCodec<ProSBSectOrganInfo> _repeated_OrganInfos_codec = FieldCodec.ForMessage(122u, ProSBSectOrganInfo.Parser);

	private readonly RepeatedField<ProSBSectOrganInfo> OrganInfos_ = new RepeatedField<ProSBSectOrganInfo>();

	public const int HuanShouCommonInfoFieldNumber = 16;

	private ProSBSectHuanShouCommonInfo HuanShouCommonInfo_;

	public const int ServerSeasonIdFieldNumber = 17;

	private int ServerSeasonId_;

	public const int ServerSeasonStageFieldNumber = 18;

	private int ServerSeasonStage_;

	public const int ForceFieldNumber = 19;

	private int Force_;

	public const int IsServerInitedFieldNumber = 20;

	private bool IsServerInited_;

	[DebuggerNonUserCode]
	public static MessageParser<SelfBuildSectDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(69);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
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
	public bool SBSectInited
	{
		get
		{
			return SBSectInited_;
		}
		set
		{
			SBSectInited_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectCharacterInfo> SectCharList => SectCharList_;

	[DebuggerNonUserCode]
	public bool ShiTuRelationIsReady
	{
		get
		{
			return ShiTuRelationIsReady_;
		}
		set
		{
			ShiTuRelationIsReady_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectCustomizedActorInfo CustomizedActorInfo
	{
		get
		{
			return CustomizedActorInfo_;
		}
		set
		{
			CustomizedActorInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HomeStyleId
	{
		get
		{
			return HomeStyleId_;
		}
		set
		{
			HomeStyleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlaqueStyleId
	{
		get
		{
			return PlaqueStyleId_;
		}
		set
		{
			PlaqueStyleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HomeStyleIds => HomeStyleIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PlaqueStyleIds => PlaqueStyleIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> ShiFuInfos => ShiFuInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> TuDiInfos => TuDiInfos_;

	[DebuggerNonUserCode]
	public ProSBSectSeasonInfo CurSeasonInfo
	{
		get
		{
			return CurSeasonInfo_;
		}
		set
		{
			CurSeasonInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ReputationClaimedLevel
	{
		get
		{
			return ReputationClaimedLevel_;
		}
		set
		{
			ReputationClaimedLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectOrganSurgeryInfo> OrganSurgeryInfos => OrganSurgeryInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectOrganInfo> OrganInfos => OrganInfos_;

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCommonInfo HuanShouCommonInfo
	{
		get
		{
			return HuanShouCommonInfo_;
		}
		set
		{
			HuanShouCommonInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ServerSeasonId
	{
		get
		{
			return ServerSeasonId_;
		}
		set
		{
			ServerSeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ServerSeasonStage
	{
		get
		{
			return ServerSeasonStage_;
		}
		set
		{
			ServerSeasonStage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Force
	{
		get
		{
			return Force_;
		}
		set
		{
			Force_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsServerInited
	{
		get
		{
			return IsServerInited_;
		}
		set
		{
			IsServerInited_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SelfBuildSectDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public SelfBuildSectDataSectionNtf(SelfBuildSectDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		SBSectInited_ = _1.SBSectInited_;
		SectCharList_ = _1.SectCharList_.Clone();
		ShiTuRelationIsReady_ = _1.ShiTuRelationIsReady_;
		CustomizedActorInfo_ = ((_1.CustomizedActorInfo_ != null) ? _1.CustomizedActorInfo_.Clone() : null);
		HomeStyleId_ = _1.HomeStyleId_;
		PlaqueStyleId_ = _1.PlaqueStyleId_;
		HomeStyleIds_ = _1.HomeStyleIds_.Clone();
		PlaqueStyleIds_ = _1.PlaqueStyleIds_.Clone();
		ShiFuInfos_ = _1.ShiFuInfos_.Clone();
		TuDiInfos_ = _1.TuDiInfos_.Clone();
		CurSeasonInfo_ = ((_1.CurSeasonInfo_ != null) ? _1.CurSeasonInfo_.Clone() : null);
		ReputationClaimedLevel_ = _1.ReputationClaimedLevel_;
		OrganSurgeryInfos_ = _1.OrganSurgeryInfos_.Clone();
		OrganInfos_ = _1.OrganInfos_.Clone();
		HuanShouCommonInfo_ = ((_1.HuanShouCommonInfo_ != null) ? _1.HuanShouCommonInfo_.Clone() : null);
		ServerSeasonId_ = _1.ServerSeasonId_;
		ServerSeasonStage_ = _1.ServerSeasonStage_;
		Force_ = _1.Force_;
		IsServerInited_ = _1.IsServerInited_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelfBuildSectDataSectionNtf Clone()
	{
		return new SelfBuildSectDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SelfBuildSectDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelfBuildSectDataSectionNtf _1)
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
		if (SBSectInited != _1.SBSectInited)
		{
			return false;
		}
		if (!SectCharList_.Equals(_1.SectCharList_))
		{
			return false;
		}
		if (ShiTuRelationIsReady != _1.ShiTuRelationIsReady)
		{
			return false;
		}
		if (!object.Equals(CustomizedActorInfo, _1.CustomizedActorInfo))
		{
			return false;
		}
		if (HomeStyleId != _1.HomeStyleId)
		{
			return false;
		}
		if (PlaqueStyleId != _1.PlaqueStyleId)
		{
			return false;
		}
		if (!HomeStyleIds_.Equals(_1.HomeStyleIds_))
		{
			return false;
		}
		if (!PlaqueStyleIds_.Equals(_1.PlaqueStyleIds_))
		{
			return false;
		}
		if (!ShiFuInfos_.Equals(_1.ShiFuInfos_))
		{
			return false;
		}
		if (!TuDiInfos_.Equals(_1.TuDiInfos_))
		{
			return false;
		}
		if (!object.Equals(CurSeasonInfo, _1.CurSeasonInfo))
		{
			return false;
		}
		if (ReputationClaimedLevel != _1.ReputationClaimedLevel)
		{
			return false;
		}
		if (!OrganSurgeryInfos_.Equals(_1.OrganSurgeryInfos_))
		{
			return false;
		}
		if (!OrganInfos_.Equals(_1.OrganInfos_))
		{
			return false;
		}
		if (!object.Equals(HuanShouCommonInfo, _1.HuanShouCommonInfo))
		{
			return false;
		}
		if (ServerSeasonId != _1.ServerSeasonId)
		{
			return false;
		}
		if (ServerSeasonStage != _1.ServerSeasonStage)
		{
			return false;
		}
		if (Force != _1.Force)
		{
			return false;
		}
		if (IsServerInited != _1.IsServerInited)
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
		if (SBSectInited)
		{
			num ^= SBSectInited.GetHashCode();
		}
		num ^= SectCharList_.GetHashCode();
		if (ShiTuRelationIsReady)
		{
			num ^= ShiTuRelationIsReady.GetHashCode();
		}
		if (CustomizedActorInfo_ != null)
		{
			num ^= CustomizedActorInfo.GetHashCode();
		}
		if (HomeStyleId != 0)
		{
			num ^= HomeStyleId.GetHashCode();
		}
		if (PlaqueStyleId != 0)
		{
			num ^= PlaqueStyleId.GetHashCode();
		}
		num ^= HomeStyleIds_.GetHashCode();
		num ^= PlaqueStyleIds_.GetHashCode();
		num ^= ShiFuInfos_.GetHashCode();
		num ^= TuDiInfos_.GetHashCode();
		if (CurSeasonInfo_ != null)
		{
			num ^= CurSeasonInfo.GetHashCode();
		}
		if (ReputationClaimedLevel != 0)
		{
			num ^= ReputationClaimedLevel.GetHashCode();
		}
		num ^= OrganSurgeryInfos_.GetHashCode();
		num ^= OrganInfos_.GetHashCode();
		if (HuanShouCommonInfo_ != null)
		{
			num ^= HuanShouCommonInfo.GetHashCode();
		}
		if (ServerSeasonId != 0)
		{
			num ^= ServerSeasonId.GetHashCode();
		}
		if (ServerSeasonStage != 0)
		{
			num ^= ServerSeasonStage.GetHashCode();
		}
		if (Force != 0)
		{
			num ^= Force.GetHashCode();
		}
		if (IsServerInited)
		{
			num ^= IsServerInited.GetHashCode();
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
			_1.WriteUInt32(Version);
		}
		if (SBSectInited)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(SBSectInited);
		}
		SectCharList_.WriteTo(_1, _repeated_SectCharList_codec);
		if (ShiTuRelationIsReady)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(ShiTuRelationIsReady);
		}
		if (CustomizedActorInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(CustomizedActorInfo);
		}
		if (HomeStyleId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(HomeStyleId);
		}
		if (PlaqueStyleId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(PlaqueStyleId);
		}
		HomeStyleIds_.WriteTo(_1, _repeated_HomeStyleIds_codec);
		PlaqueStyleIds_.WriteTo(_1, _repeated_PlaqueStyleIds_codec);
		ShiFuInfos_.WriteTo(_1, _repeated_ShiFuInfos_codec);
		TuDiInfos_.WriteTo(_1, _repeated_TuDiInfos_codec);
		if (CurSeasonInfo_ != null)
		{
			_1.WriteRawTag(98);
			_1.WriteMessage(CurSeasonInfo);
		}
		if (ReputationClaimedLevel != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(ReputationClaimedLevel);
		}
		OrganSurgeryInfos_.WriteTo(_1, _repeated_OrganSurgeryInfos_codec);
		OrganInfos_.WriteTo(_1, _repeated_OrganInfos_codec);
		if (HuanShouCommonInfo_ != null)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteMessage(HuanShouCommonInfo);
		}
		if (ServerSeasonId != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(ServerSeasonId);
		}
		if (ServerSeasonStage != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(ServerSeasonStage);
		}
		if (Force != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(Force);
		}
		if (IsServerInited)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteBool(IsServerInited);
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
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		if (SBSectInited)
		{
			num += 2;
		}
		num += SectCharList_.CalculateSize(_repeated_SectCharList_codec);
		if (ShiTuRelationIsReady)
		{
			num += 2;
		}
		if (CustomizedActorInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CustomizedActorInfo);
		}
		if (HomeStyleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HomeStyleId);
		}
		if (PlaqueStyleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlaqueStyleId);
		}
		num += HomeStyleIds_.CalculateSize(_repeated_HomeStyleIds_codec);
		num += PlaqueStyleIds_.CalculateSize(_repeated_PlaqueStyleIds_codec);
		num += ShiFuInfos_.CalculateSize(_repeated_ShiFuInfos_codec);
		num += TuDiInfos_.CalculateSize(_repeated_TuDiInfos_codec);
		if (CurSeasonInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CurSeasonInfo);
		}
		if (ReputationClaimedLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReputationClaimedLevel);
		}
		num += OrganSurgeryInfos_.CalculateSize(_repeated_OrganSurgeryInfos_codec);
		num += OrganInfos_.CalculateSize(_repeated_OrganInfos_codec);
		if (HuanShouCommonInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HuanShouCommonInfo);
		}
		if (ServerSeasonId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ServerSeasonId);
		}
		if (ServerSeasonStage != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ServerSeasonStage);
		}
		if (Force != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Force);
		}
		if (IsServerInited)
		{
			num += 3;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SelfBuildSectDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		if (_1.SBSectInited)
		{
			SBSectInited = _1.SBSectInited;
		}
		SectCharList_.Add(_1.SectCharList_);
		if (_1.ShiTuRelationIsReady)
		{
			ShiTuRelationIsReady = _1.ShiTuRelationIsReady;
		}
		if (_1.CustomizedActorInfo_ != null)
		{
			if (CustomizedActorInfo_ == null)
			{
				CustomizedActorInfo_ = new ProSBSectCustomizedActorInfo();
			}
			CustomizedActorInfo.MergeFrom(_1.CustomizedActorInfo);
		}
		if (_1.HomeStyleId != 0)
		{
			HomeStyleId = _1.HomeStyleId;
		}
		if (_1.PlaqueStyleId != 0)
		{
			PlaqueStyleId = _1.PlaqueStyleId;
		}
		HomeStyleIds_.Add(_1.HomeStyleIds_);
		PlaqueStyleIds_.Add(_1.PlaqueStyleIds_);
		ShiFuInfos_.Add(_1.ShiFuInfos_);
		TuDiInfos_.Add(_1.TuDiInfos_);
		if (_1.CurSeasonInfo_ != null)
		{
			if (CurSeasonInfo_ == null)
			{
				CurSeasonInfo_ = new ProSBSectSeasonInfo();
			}
			CurSeasonInfo.MergeFrom(_1.CurSeasonInfo);
		}
		if (_1.ReputationClaimedLevel != 0)
		{
			ReputationClaimedLevel = _1.ReputationClaimedLevel;
		}
		OrganSurgeryInfos_.Add(_1.OrganSurgeryInfos_);
		OrganInfos_.Add(_1.OrganInfos_);
		if (_1.HuanShouCommonInfo_ != null)
		{
			if (HuanShouCommonInfo_ == null)
			{
				HuanShouCommonInfo_ = new ProSBSectHuanShouCommonInfo();
			}
			HuanShouCommonInfo.MergeFrom(_1.HuanShouCommonInfo);
		}
		if (_1.ServerSeasonId != 0)
		{
			ServerSeasonId = _1.ServerSeasonId;
		}
		if (_1.ServerSeasonStage != 0)
		{
			ServerSeasonStage = _1.ServerSeasonStage;
		}
		if (_1.Force != 0)
		{
			Force = _1.Force;
		}
		if (_1.IsServerInited)
		{
			IsServerInited = _1.IsServerInited;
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
				Version = _1.ReadUInt32();
				break;
			case 16u:
				SBSectInited = _1.ReadBool();
				break;
			case 26u:
				SectCharList_.AddEntriesFrom(_1, _repeated_SectCharList_codec);
				break;
			case 32u:
				ShiTuRelationIsReady = _1.ReadBool();
				break;
			case 42u:
				if (CustomizedActorInfo_ == null)
				{
					CustomizedActorInfo_ = new ProSBSectCustomizedActorInfo();
				}
				_1.ReadMessage(CustomizedActorInfo_);
				break;
			case 48u:
				HomeStyleId = _1.ReadInt32();
				break;
			case 56u:
				PlaqueStyleId = _1.ReadInt32();
				break;
			case 64u:
			case 66u:
				HomeStyleIds_.AddEntriesFrom(_1, _repeated_HomeStyleIds_codec);
				break;
			case 72u:
			case 74u:
				PlaqueStyleIds_.AddEntriesFrom(_1, _repeated_PlaqueStyleIds_codec);
				break;
			case 82u:
				ShiFuInfos_.AddEntriesFrom(_1, _repeated_ShiFuInfos_codec);
				break;
			case 90u:
				TuDiInfos_.AddEntriesFrom(_1, _repeated_TuDiInfos_codec);
				break;
			case 98u:
				if (CurSeasonInfo_ == null)
				{
					CurSeasonInfo_ = new ProSBSectSeasonInfo();
				}
				_1.ReadMessage(CurSeasonInfo_);
				break;
			case 104u:
				ReputationClaimedLevel = _1.ReadInt32();
				break;
			case 114u:
				OrganSurgeryInfos_.AddEntriesFrom(_1, _repeated_OrganSurgeryInfos_codec);
				break;
			case 122u:
				OrganInfos_.AddEntriesFrom(_1, _repeated_OrganInfos_codec);
				break;
			case 130u:
				if (HuanShouCommonInfo_ == null)
				{
					HuanShouCommonInfo_ = new ProSBSectHuanShouCommonInfo();
				}
				_1.ReadMessage(HuanShouCommonInfo_);
				break;
			case 136u:
				ServerSeasonId = _1.ReadInt32();
				break;
			case 144u:
				ServerSeasonStage = _1.ReadInt32();
				break;
			case 152u:
				Force = _1.ReadInt32();
				break;
			case 160u:
				IsServerInited = _1.ReadBool();
				break;
			}
		}
	}
}
