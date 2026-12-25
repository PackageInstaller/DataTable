using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGameSessionInitInfo : IMessage<ProGameSessionInitInfo>, IMessage, IEquatable<ProGameSessionInitInfo>, IDeepCloneable<ProGameSessionInitInfo>
{
	private static readonly MessageParser<ProGameSessionInitInfo> _parser = new MessageParser<ProGameSessionInitInfo>(() => new ProGameSessionInitInfo());

	private UnknownFieldSet _unknownFields;

	public const int BattleTypeFieldNumber = 1;

	private int BattleType_;

	public const int BattleParamsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_BattleParams_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> BattleParams_ = new RepeatedField<int>();

	public const int BattleSceneIdFieldNumber = 2;

	private int BattleSceneId_;

	public const int BattleRandomSeedFieldNumber = 3;

	private int BattleRandomSeed_;

	public const int FormationInfosFieldNumber = 4;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationInfo> _repeated_FormationInfos_codec = FieldCodec.ForMessage(34u, ProPlayerTeamBattleFormationInfo.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationInfo> FormationInfos_ = new RepeatedField<ProPlayerTeamBattleFormationInfo>();

	public const int ControllerInfosFieldNumber = 5;

	private static readonly FieldCodec<ProGameSessionControllerInfo> _repeated_ControllerInfos_codec = FieldCodec.ForMessage(42u, ProGameSessionControllerInfo.Parser);

	private readonly RepeatedField<ProGameSessionControllerInfo> ControllerInfos_ = new RepeatedField<ProGameSessionControllerInfo>();

	public const int PlayerEnvInfosFieldNumber = 7;

	private static readonly FieldCodec<ProPlayerEnvironmentInfo> _repeated_PlayerEnvInfos_codec = FieldCodec.ForMessage(58u, ProPlayerEnvironmentInfo.Parser);

	private readonly RepeatedField<ProPlayerEnvironmentInfo> PlayerEnvInfos_ = new RepeatedField<ProPlayerEnvironmentInfo>();

	public const int TeamTypeFieldNumber = 8;

	private int TeamType_;

	public const int TeamIdFieldNumber = 9;

	private int TeamId_;

	public const int AttackBattleAssistIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_AttackBattleAssistIds_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> AttackBattleAssistIds_ = new RepeatedField<int>();

	public const int DefendBattleAssistIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_DefendBattleAssistIds_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> DefendBattleAssistIds_ = new RepeatedField<int>();

	public const int PublicBoxPlayerCountFieldNumber = 12;

	private int PublicBoxPlayerCount_;

	public const int BattleParamExtsFieldNumber = 13;

	private static readonly MapField<int, int>.Codec _map_BattleParamExts_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 106u);

	private readonly MapField<int, int> BattleParamExts_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGameSessionInitInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(127);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BattleType
	{
		get
		{
			return BattleType_;
		}
		set
		{
			BattleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BattleParams => BattleParams_;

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
	public int BattleRandomSeed
	{
		get
		{
			return BattleRandomSeed_;
		}
		set
		{
			BattleRandomSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPlayerTeamBattleFormationInfo> FormationInfos => FormationInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProGameSessionControllerInfo> ControllerInfos => ControllerInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProPlayerEnvironmentInfo> PlayerEnvInfos => PlayerEnvInfos_;

	[DebuggerNonUserCode]
	public int TeamType
	{
		get
		{
			return TeamType_;
		}
		set
		{
			TeamType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamId
	{
		get
		{
			return TeamId_;
		}
		set
		{
			TeamId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AttackBattleAssistIds => AttackBattleAssistIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DefendBattleAssistIds => DefendBattleAssistIds_;

	[DebuggerNonUserCode]
	public int PublicBoxPlayerCount
	{
		get
		{
			return PublicBoxPlayerCount_;
		}
		set
		{
			PublicBoxPlayerCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> BattleParamExts => BattleParamExts_;

	[DebuggerNonUserCode]
	public ProGameSessionInitInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGameSessionInitInfo(ProGameSessionInitInfo p1)
		: this()
	{
		BattleType_ = p1.BattleType_;
		BattleParams_ = p1.BattleParams_.Clone();
		BattleSceneId_ = p1.BattleSceneId_;
		BattleRandomSeed_ = p1.BattleRandomSeed_;
		FormationInfos_ = p1.FormationInfos_.Clone();
		ControllerInfos_ = p1.ControllerInfos_.Clone();
		PlayerEnvInfos_ = p1.PlayerEnvInfos_.Clone();
		TeamType_ = p1.TeamType_;
		TeamId_ = p1.TeamId_;
		AttackBattleAssistIds_ = p1.AttackBattleAssistIds_.Clone();
		DefendBattleAssistIds_ = p1.DefendBattleAssistIds_.Clone();
		PublicBoxPlayerCount_ = p1.PublicBoxPlayerCount_;
		BattleParamExts_ = p1.BattleParamExts_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGameSessionInitInfo Clone()
	{
		return new ProGameSessionInitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGameSessionInitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGameSessionInitInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BattleType != p1.BattleType)
		{
			return false;
		}
		if (!BattleParams_.Equals(p1.BattleParams_))
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (BattleRandomSeed != p1.BattleRandomSeed)
		{
			return false;
		}
		if (!FormationInfos_.Equals(p1.FormationInfos_))
		{
			return false;
		}
		if (!ControllerInfos_.Equals(p1.ControllerInfos_))
		{
			return false;
		}
		if (!PlayerEnvInfos_.Equals(p1.PlayerEnvInfos_))
		{
			return false;
		}
		if (TeamType != p1.TeamType)
		{
			return false;
		}
		if (TeamId != p1.TeamId)
		{
			return false;
		}
		if (!AttackBattleAssistIds_.Equals(p1.AttackBattleAssistIds_))
		{
			return false;
		}
		if (!DefendBattleAssistIds_.Equals(p1.DefendBattleAssistIds_))
		{
			return false;
		}
		if (PublicBoxPlayerCount != p1.PublicBoxPlayerCount)
		{
			return false;
		}
		if (!BattleParamExts.Equals(p1.BattleParamExts))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		num ^= BattleParams_.GetHashCode();
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (BattleRandomSeed != 0)
		{
			num ^= BattleRandomSeed.GetHashCode();
		}
		num ^= FormationInfos_.GetHashCode();
		num ^= ControllerInfos_.GetHashCode();
		num ^= PlayerEnvInfos_.GetHashCode();
		if (TeamType != 0)
		{
			num ^= TeamType.GetHashCode();
		}
		if (TeamId != 0)
		{
			num ^= TeamId.GetHashCode();
		}
		num ^= AttackBattleAssistIds_.GetHashCode();
		num ^= DefendBattleAssistIds_.GetHashCode();
		if (PublicBoxPlayerCount != 0)
		{
			num ^= PublicBoxPlayerCount.GetHashCode();
		}
		num ^= BattleParamExts.GetHashCode();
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
		if (BattleType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(BattleType);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattleSceneId);
		}
		if (BattleRandomSeed != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleRandomSeed);
		}
		FormationInfos_.WriteTo(p1, _repeated_FormationInfos_codec);
		ControllerInfos_.WriteTo(p1, _repeated_ControllerInfos_codec);
		BattleParams_.WriteTo(p1, _repeated_BattleParams_codec);
		PlayerEnvInfos_.WriteTo(p1, _repeated_PlayerEnvInfos_codec);
		if (TeamType != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(TeamType);
		}
		if (TeamId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(TeamId);
		}
		AttackBattleAssistIds_.WriteTo(p1, _repeated_AttackBattleAssistIds_codec);
		DefendBattleAssistIds_.WriteTo(p1, _repeated_DefendBattleAssistIds_codec);
		if (PublicBoxPlayerCount != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(PublicBoxPlayerCount);
		}
		BattleParamExts_.WriteTo(p1, _map_BattleParamExts_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		num += BattleParams_.CalculateSize(_repeated_BattleParams_codec);
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (BattleRandomSeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleRandomSeed);
		}
		num += FormationInfos_.CalculateSize(_repeated_FormationInfos_codec);
		num += ControllerInfos_.CalculateSize(_repeated_ControllerInfos_codec);
		num += PlayerEnvInfos_.CalculateSize(_repeated_PlayerEnvInfos_codec);
		if (TeamType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamType);
		}
		if (TeamId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamId);
		}
		num += AttackBattleAssistIds_.CalculateSize(_repeated_AttackBattleAssistIds_codec);
		num += DefendBattleAssistIds_.CalculateSize(_repeated_DefendBattleAssistIds_codec);
		if (PublicBoxPlayerCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PublicBoxPlayerCount);
		}
		num += BattleParamExts_.CalculateSize(_map_BattleParamExts_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGameSessionInitInfo p1)
	{
		if (p1 != null)
		{
			if (p1.BattleType != 0)
			{
				BattleType = p1.BattleType;
			}
			BattleParams_.Add(p1.BattleParams_);
			if (p1.BattleSceneId != 0)
			{
				BattleSceneId = p1.BattleSceneId;
			}
			if (p1.BattleRandomSeed != 0)
			{
				BattleRandomSeed = p1.BattleRandomSeed;
			}
			FormationInfos_.Add(p1.FormationInfos_);
			ControllerInfos_.Add(p1.ControllerInfos_);
			PlayerEnvInfos_.Add(p1.PlayerEnvInfos_);
			if (p1.TeamType != 0)
			{
				TeamType = p1.TeamType;
			}
			if (p1.TeamId != 0)
			{
				TeamId = p1.TeamId;
			}
			AttackBattleAssistIds_.Add(p1.AttackBattleAssistIds_);
			DefendBattleAssistIds_.Add(p1.DefendBattleAssistIds_);
			if (p1.PublicBoxPlayerCount != 0)
			{
				PublicBoxPlayerCount = p1.PublicBoxPlayerCount;
			}
			BattleParamExts_.Add(p1.BattleParamExts_);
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
				BattleType = p1.ReadInt32();
				break;
			case 16u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 24u:
				BattleRandomSeed = p1.ReadInt32();
				break;
			case 34u:
				FormationInfos_.AddEntriesFrom(p1, _repeated_FormationInfos_codec);
				break;
			case 42u:
				ControllerInfos_.AddEntriesFrom(p1, _repeated_ControllerInfos_codec);
				break;
			case 48u:
			case 50u:
				BattleParams_.AddEntriesFrom(p1, _repeated_BattleParams_codec);
				break;
			case 58u:
				PlayerEnvInfos_.AddEntriesFrom(p1, _repeated_PlayerEnvInfos_codec);
				break;
			case 64u:
				TeamType = p1.ReadInt32();
				break;
			case 72u:
				TeamId = p1.ReadInt32();
				break;
			case 80u:
			case 82u:
				AttackBattleAssistIds_.AddEntriesFrom(p1, _repeated_AttackBattleAssistIds_codec);
				break;
			case 88u:
			case 90u:
				DefendBattleAssistIds_.AddEntriesFrom(p1, _repeated_DefendBattleAssistIds_codec);
				break;
			case 96u:
				PublicBoxPlayerCount = p1.ReadInt32();
				break;
			case 106u:
				BattleParamExts_.AddEntriesFrom(p1, _map_BattleParamExts_codec);
				break;
			}
		}
	}
}
