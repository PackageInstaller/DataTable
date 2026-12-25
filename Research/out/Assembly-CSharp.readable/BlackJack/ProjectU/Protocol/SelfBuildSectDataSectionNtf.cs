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
	public SelfBuildSectDataSectionNtf(SelfBuildSectDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		SBSectInited_ = p1.SBSectInited_;
		SectCharList_ = p1.SectCharList_.Clone();
		ShiTuRelationIsReady_ = p1.ShiTuRelationIsReady_;
		CustomizedActorInfo_ = ((p1.CustomizedActorInfo_ != null) ? p1.CustomizedActorInfo_.Clone() : null);
		HomeStyleId_ = p1.HomeStyleId_;
		PlaqueStyleId_ = p1.PlaqueStyleId_;
		HomeStyleIds_ = p1.HomeStyleIds_.Clone();
		PlaqueStyleIds_ = p1.PlaqueStyleIds_.Clone();
		ShiFuInfos_ = p1.ShiFuInfos_.Clone();
		TuDiInfos_ = p1.TuDiInfos_.Clone();
		CurSeasonInfo_ = ((p1.CurSeasonInfo_ != null) ? p1.CurSeasonInfo_.Clone() : null);
		ReputationClaimedLevel_ = p1.ReputationClaimedLevel_;
		OrganSurgeryInfos_ = p1.OrganSurgeryInfos_.Clone();
		OrganInfos_ = p1.OrganInfos_.Clone();
		HuanShouCommonInfo_ = ((p1.HuanShouCommonInfo_ != null) ? p1.HuanShouCommonInfo_.Clone() : null);
		ServerSeasonId_ = p1.ServerSeasonId_;
		ServerSeasonStage_ = p1.ServerSeasonStage_;
		Force_ = p1.Force_;
		IsServerInited_ = p1.IsServerInited_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelfBuildSectDataSectionNtf Clone()
	{
		return new SelfBuildSectDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SelfBuildSectDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelfBuildSectDataSectionNtf p1)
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
		if (SBSectInited != p1.SBSectInited)
		{
			return false;
		}
		if (!SectCharList_.Equals(p1.SectCharList_))
		{
			return false;
		}
		if (ShiTuRelationIsReady != p1.ShiTuRelationIsReady)
		{
			return false;
		}
		if (!object.Equals(CustomizedActorInfo, p1.CustomizedActorInfo))
		{
			return false;
		}
		if (HomeStyleId != p1.HomeStyleId)
		{
			return false;
		}
		if (PlaqueStyleId != p1.PlaqueStyleId)
		{
			return false;
		}
		if (!HomeStyleIds_.Equals(p1.HomeStyleIds_))
		{
			return false;
		}
		if (!PlaqueStyleIds_.Equals(p1.PlaqueStyleIds_))
		{
			return false;
		}
		if (!ShiFuInfos_.Equals(p1.ShiFuInfos_))
		{
			return false;
		}
		if (!TuDiInfos_.Equals(p1.TuDiInfos_))
		{
			return false;
		}
		if (!object.Equals(CurSeasonInfo, p1.CurSeasonInfo))
		{
			return false;
		}
		if (ReputationClaimedLevel != p1.ReputationClaimedLevel)
		{
			return false;
		}
		if (!OrganSurgeryInfos_.Equals(p1.OrganSurgeryInfos_))
		{
			return false;
		}
		if (!OrganInfos_.Equals(p1.OrganInfos_))
		{
			return false;
		}
		if (!object.Equals(HuanShouCommonInfo, p1.HuanShouCommonInfo))
		{
			return false;
		}
		if (ServerSeasonId != p1.ServerSeasonId)
		{
			return false;
		}
		if (ServerSeasonStage != p1.ServerSeasonStage)
		{
			return false;
		}
		if (Force != p1.Force)
		{
			return false;
		}
		if (IsServerInited != p1.IsServerInited)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		if (SBSectInited)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(SBSectInited);
		}
		SectCharList_.WriteTo(p1, _repeated_SectCharList_codec);
		if (ShiTuRelationIsReady)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(ShiTuRelationIsReady);
		}
		if (CustomizedActorInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(CustomizedActorInfo);
		}
		if (HomeStyleId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(HomeStyleId);
		}
		if (PlaqueStyleId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(PlaqueStyleId);
		}
		HomeStyleIds_.WriteTo(p1, _repeated_HomeStyleIds_codec);
		PlaqueStyleIds_.WriteTo(p1, _repeated_PlaqueStyleIds_codec);
		ShiFuInfos_.WriteTo(p1, _repeated_ShiFuInfos_codec);
		TuDiInfos_.WriteTo(p1, _repeated_TuDiInfos_codec);
		if (CurSeasonInfo_ != null)
		{
			p1.WriteRawTag(98);
			p1.WriteMessage(CurSeasonInfo);
		}
		if (ReputationClaimedLevel != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(ReputationClaimedLevel);
		}
		OrganSurgeryInfos_.WriteTo(p1, _repeated_OrganSurgeryInfos_codec);
		OrganInfos_.WriteTo(p1, _repeated_OrganInfos_codec);
		if (HuanShouCommonInfo_ != null)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteMessage(HuanShouCommonInfo);
		}
		if (ServerSeasonId != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(ServerSeasonId);
		}
		if (ServerSeasonStage != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(ServerSeasonStage);
		}
		if (Force != 0)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteInt32(Force);
		}
		if (IsServerInited)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteBool(IsServerInited);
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
	public void MergeFrom(SelfBuildSectDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		if (p1.SBSectInited)
		{
			SBSectInited = p1.SBSectInited;
		}
		SectCharList_.Add(p1.SectCharList_);
		if (p1.ShiTuRelationIsReady)
		{
			ShiTuRelationIsReady = p1.ShiTuRelationIsReady;
		}
		if (p1.CustomizedActorInfo_ != null)
		{
			if (CustomizedActorInfo_ == null)
			{
				CustomizedActorInfo_ = new ProSBSectCustomizedActorInfo();
			}
			CustomizedActorInfo.MergeFrom(p1.CustomizedActorInfo);
		}
		if (p1.HomeStyleId != 0)
		{
			HomeStyleId = p1.HomeStyleId;
		}
		if (p1.PlaqueStyleId != 0)
		{
			PlaqueStyleId = p1.PlaqueStyleId;
		}
		HomeStyleIds_.Add(p1.HomeStyleIds_);
		PlaqueStyleIds_.Add(p1.PlaqueStyleIds_);
		ShiFuInfos_.Add(p1.ShiFuInfos_);
		TuDiInfos_.Add(p1.TuDiInfos_);
		if (p1.CurSeasonInfo_ != null)
		{
			if (CurSeasonInfo_ == null)
			{
				CurSeasonInfo_ = new ProSBSectSeasonInfo();
			}
			CurSeasonInfo.MergeFrom(p1.CurSeasonInfo);
		}
		if (p1.ReputationClaimedLevel != 0)
		{
			ReputationClaimedLevel = p1.ReputationClaimedLevel;
		}
		OrganSurgeryInfos_.Add(p1.OrganSurgeryInfos_);
		OrganInfos_.Add(p1.OrganInfos_);
		if (p1.HuanShouCommonInfo_ != null)
		{
			if (HuanShouCommonInfo_ == null)
			{
				HuanShouCommonInfo_ = new ProSBSectHuanShouCommonInfo();
			}
			HuanShouCommonInfo.MergeFrom(p1.HuanShouCommonInfo);
		}
		if (p1.ServerSeasonId != 0)
		{
			ServerSeasonId = p1.ServerSeasonId;
		}
		if (p1.ServerSeasonStage != 0)
		{
			ServerSeasonStage = p1.ServerSeasonStage;
		}
		if (p1.Force != 0)
		{
			Force = p1.Force;
		}
		if (p1.IsServerInited)
		{
			IsServerInited = p1.IsServerInited;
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
			case 8u:
				Version = p1.ReadUInt32();
				break;
			case 16u:
				SBSectInited = p1.ReadBool();
				break;
			case 26u:
				SectCharList_.AddEntriesFrom(p1, _repeated_SectCharList_codec);
				break;
			case 32u:
				ShiTuRelationIsReady = p1.ReadBool();
				break;
			case 42u:
				if (CustomizedActorInfo_ == null)
				{
					CustomizedActorInfo_ = new ProSBSectCustomizedActorInfo();
				}
				p1.ReadMessage(CustomizedActorInfo_);
				break;
			case 48u:
				HomeStyleId = p1.ReadInt32();
				break;
			case 56u:
				PlaqueStyleId = p1.ReadInt32();
				break;
			case 64u:
			case 66u:
				HomeStyleIds_.AddEntriesFrom(p1, _repeated_HomeStyleIds_codec);
				break;
			case 72u:
			case 74u:
				PlaqueStyleIds_.AddEntriesFrom(p1, _repeated_PlaqueStyleIds_codec);
				break;
			case 82u:
				ShiFuInfos_.AddEntriesFrom(p1, _repeated_ShiFuInfos_codec);
				break;
			case 90u:
				TuDiInfos_.AddEntriesFrom(p1, _repeated_TuDiInfos_codec);
				break;
			case 98u:
				if (CurSeasonInfo_ == null)
				{
					CurSeasonInfo_ = new ProSBSectSeasonInfo();
				}
				p1.ReadMessage(CurSeasonInfo_);
				break;
			case 104u:
				ReputationClaimedLevel = p1.ReadInt32();
				break;
			case 114u:
				OrganSurgeryInfos_.AddEntriesFrom(p1, _repeated_OrganSurgeryInfos_codec);
				break;
			case 122u:
				OrganInfos_.AddEntriesFrom(p1, _repeated_OrganInfos_codec);
				break;
			case 130u:
				if (HuanShouCommonInfo_ == null)
				{
					HuanShouCommonInfo_ = new ProSBSectHuanShouCommonInfo();
				}
				p1.ReadMessage(HuanShouCommonInfo_);
				break;
			case 136u:
				ServerSeasonId = p1.ReadInt32();
				break;
			case 144u:
				ServerSeasonStage = p1.ReadInt32();
				break;
			case 152u:
				Force = p1.ReadInt32();
				break;
			case 160u:
				IsServerInited = p1.ReadBool();
				break;
			}
		}
	}
}
