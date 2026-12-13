using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleMapResInfo : IMessage<ConfigDataBattleMapResInfo>, IMessage, IEquatable<ConfigDataBattleMapResInfo>, IDeepCloneable<ConfigDataBattleMapResInfo>
{
	private static readonly MessageParser<ConfigDataBattleMapResInfo> _parser = new MessageParser<ConfigDataBattleMapResInfo>(() => new ConfigDataBattleMapResInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleMapIdFieldNumber = 3;

	private int BattleMapId_;

	public const int ResFieldNumber = 4;

	private string Res_ = "";

	public const int AttackTeamFormationGridsFieldNumber = 5;

	private static readonly FieldCodec<MapActorPose> _repeated_AttackTeamFormationGrids_codec = FieldCodec.ForMessage(42u, MapActorPose.Parser);

	private RepeatedField<MapActorPose> AttackTeamFormationGrids_ = CommonFields.DefaultMapActorPoses;

	public const int DefendTeamFormationGridsFieldNumber = 6;

	private static readonly FieldCodec<MapActorPose> _repeated_DefendTeamFormationGrids_codec = FieldCodec.ForMessage(50u, MapActorPose.Parser);

	private RepeatedField<MapActorPose> DefendTeamFormationGrids_ = CommonFields.DefaultMapActorPoses;

	public const int NeutralTeamFormationGridsFieldNumber = 7;

	private static readonly FieldCodec<MapActorPose> _repeated_NeutralTeamFormationGrids_codec = FieldCodec.ForMessage(58u, MapActorPose.Parser);

	private RepeatedField<MapActorPose> NeutralTeamFormationGrids_ = CommonFields.DefaultMapActorPoses;

	public const int SceneObjectListFieldNumber = 8;

	private static readonly FieldCodec<BattleSceneObjectInfo> _repeated_SceneObjectList_codec = FieldCodec.ForMessage(66u, BattleSceneObjectInfo.Parser);

	private RepeatedField<BattleSceneObjectInfo> SceneObjectList_ = CommonFields.DefaultBattleSceneObjectInfos;

	public const int FaciliteActorSetupsFieldNumber = 9;

	private static readonly FieldCodec<BattleSceneFaciliteActorSetupInfo> _repeated_FaciliteActorSetups_codec = FieldCodec.ForMessage(74u, BattleSceneFaciliteActorSetupInfo.Parser);

	private RepeatedField<BattleSceneFaciliteActorSetupInfo> FaciliteActorSetups_ = CommonFields.DefaultBattleSceneFaciliteActorSetupInfos;

	public const int CameraDefaultPositionFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_CameraDefaultPosition_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> CameraDefaultPosition_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleMapResInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleMapResInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BattleMapId
	{
		get
		{
			return BattleMapId_;
		}
		set
		{
			BattleMapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Res
	{
		get
		{
			return Res_;
		}
		set
		{
			Res_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<MapActorPose> AttackTeamFormationGrids => AttackTeamFormationGrids_;

	[DebuggerNonUserCode]
	public RepeatedField<MapActorPose> DefendTeamFormationGrids => DefendTeamFormationGrids_;

	[DebuggerNonUserCode]
	public RepeatedField<MapActorPose> NeutralTeamFormationGrids => NeutralTeamFormationGrids_;

	[DebuggerNonUserCode]
	public RepeatedField<BattleSceneObjectInfo> SceneObjectList => SceneObjectList_;

	[DebuggerNonUserCode]
	public RepeatedField<BattleSceneFaciliteActorSetupInfo> FaciliteActorSetups => FaciliteActorSetups_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CameraDefaultPosition => CameraDefaultPosition_;

	[DebuggerNonUserCode]
	public ConfigDataBattleMapResInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleMapResInfo(ConfigDataBattleMapResInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BattleMapId_ = _1.BattleMapId_;
		Res_ = _1.Res_;
		AttackTeamFormationGrids_ = _1.AttackTeamFormationGrids_.Clone();
		DefendTeamFormationGrids_ = _1.DefendTeamFormationGrids_.Clone();
		NeutralTeamFormationGrids_ = _1.NeutralTeamFormationGrids_.Clone();
		SceneObjectList_ = _1.SceneObjectList_.Clone();
		FaciliteActorSetups_ = _1.FaciliteActorSetups_.Clone();
		CameraDefaultPosition_ = _1.CameraDefaultPosition_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleMapResInfo Clone()
	{
		return new ConfigDataBattleMapResInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleMapResInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleMapResInfo _1)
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
		if (BattleMapId != _1.BattleMapId)
		{
			return false;
		}
		if (Res != _1.Res)
		{
			return false;
		}
		if (!AttackTeamFormationGrids_.Equals(_1.AttackTeamFormationGrids_))
		{
			return false;
		}
		if (!DefendTeamFormationGrids_.Equals(_1.DefendTeamFormationGrids_))
		{
			return false;
		}
		if (!NeutralTeamFormationGrids_.Equals(_1.NeutralTeamFormationGrids_))
		{
			return false;
		}
		if (!SceneObjectList_.Equals(_1.SceneObjectList_))
		{
			return false;
		}
		if (!FaciliteActorSetups_.Equals(_1.FaciliteActorSetups_))
		{
			return false;
		}
		if (!CameraDefaultPosition_.Equals(_1.CameraDefaultPosition_))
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
		if (BattleMapId != 0)
		{
			num ^= BattleMapId.GetHashCode();
		}
		if (Res.Length != 0)
		{
			num ^= Res.GetHashCode();
		}
		num ^= AttackTeamFormationGrids_.GetHashCode();
		num ^= DefendTeamFormationGrids_.GetHashCode();
		num ^= NeutralTeamFormationGrids_.GetHashCode();
		num ^= SceneObjectList_.GetHashCode();
		num ^= FaciliteActorSetups_.GetHashCode();
		num ^= CameraDefaultPosition_.GetHashCode();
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
		if (BattleMapId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleMapId);
		}
		if (Res.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Res);
		}
		AttackTeamFormationGrids_.WriteTo(_1, _repeated_AttackTeamFormationGrids_codec);
		DefendTeamFormationGrids_.WriteTo(_1, _repeated_DefendTeamFormationGrids_codec);
		NeutralTeamFormationGrids_.WriteTo(_1, _repeated_NeutralTeamFormationGrids_codec);
		SceneObjectList_.WriteTo(_1, _repeated_SceneObjectList_codec);
		FaciliteActorSetups_.WriteTo(_1, _repeated_FaciliteActorSetups_codec);
		CameraDefaultPosition_.WriteTo(_1, _repeated_CameraDefaultPosition_codec);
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
		if (BattleMapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleMapId);
		}
		if (Res.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Res);
		}
		num += AttackTeamFormationGrids_.CalculateSize(_repeated_AttackTeamFormationGrids_codec);
		num += DefendTeamFormationGrids_.CalculateSize(_repeated_DefendTeamFormationGrids_codec);
		num += NeutralTeamFormationGrids_.CalculateSize(_repeated_NeutralTeamFormationGrids_codec);
		num += SceneObjectList_.CalculateSize(_repeated_SceneObjectList_codec);
		num += FaciliteActorSetups_.CalculateSize(_repeated_FaciliteActorSetups_codec);
		num += CameraDefaultPosition_.CalculateSize(_repeated_CameraDefaultPosition_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleMapResInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.BattleMapId != 0)
		{
			BattleMapId = _1.BattleMapId;
		}
		if (_1.Res.Length != 0)
		{
			Res = _1.Res;
		}
		if (AttackTeamFormationGrids_ == CommonFields.DefaultMapActorPoses)
		{
			AttackTeamFormationGrids_ = CommonFields.TempMapActorPoses;
			AttackTeamFormationGrids_.Add(_1.AttackTeamFormationGrids_);
			if (AttackTeamFormationGrids_.Count != 0)
			{
				CommonFields.TempMapActorPoses = new RepeatedField<MapActorPose>();
			}
			else
			{
				AttackTeamFormationGrids_ = CommonFields.DefaultMapActorPoses;
			}
		}
		else
		{
			AttackTeamFormationGrids_.Add(_1.AttackTeamFormationGrids_);
		}
		if (DefendTeamFormationGrids_ == CommonFields.DefaultMapActorPoses)
		{
			DefendTeamFormationGrids_ = CommonFields.TempMapActorPoses;
			DefendTeamFormationGrids_.Add(_1.DefendTeamFormationGrids_);
			if (DefendTeamFormationGrids_.Count != 0)
			{
				CommonFields.TempMapActorPoses = new RepeatedField<MapActorPose>();
			}
			else
			{
				DefendTeamFormationGrids_ = CommonFields.DefaultMapActorPoses;
			}
		}
		else
		{
			DefendTeamFormationGrids_.Add(_1.DefendTeamFormationGrids_);
		}
		if (NeutralTeamFormationGrids_ == CommonFields.DefaultMapActorPoses)
		{
			NeutralTeamFormationGrids_ = CommonFields.TempMapActorPoses;
			NeutralTeamFormationGrids_.Add(_1.NeutralTeamFormationGrids_);
			if (NeutralTeamFormationGrids_.Count != 0)
			{
				CommonFields.TempMapActorPoses = new RepeatedField<MapActorPose>();
			}
			else
			{
				NeutralTeamFormationGrids_ = CommonFields.DefaultMapActorPoses;
			}
		}
		else
		{
			NeutralTeamFormationGrids_.Add(_1.NeutralTeamFormationGrids_);
		}
		if (SceneObjectList_ == CommonFields.DefaultBattleSceneObjectInfos)
		{
			SceneObjectList_ = CommonFields.TempBattleSceneObjectInfos;
			SceneObjectList_.Add(_1.SceneObjectList_);
			if (SceneObjectList_.Count != 0)
			{
				CommonFields.TempBattleSceneObjectInfos = new RepeatedField<BattleSceneObjectInfo>();
			}
			else
			{
				SceneObjectList_ = CommonFields.DefaultBattleSceneObjectInfos;
			}
		}
		else
		{
			SceneObjectList_.Add(_1.SceneObjectList_);
		}
		if (FaciliteActorSetups_ == CommonFields.DefaultBattleSceneFaciliteActorSetupInfos)
		{
			FaciliteActorSetups_ = CommonFields.TempBattleSceneFaciliteActorSetupInfos;
			FaciliteActorSetups_.Add(_1.FaciliteActorSetups_);
			if (FaciliteActorSetups_.Count != 0)
			{
				CommonFields.TempBattleSceneFaciliteActorSetupInfos = new RepeatedField<BattleSceneFaciliteActorSetupInfo>();
			}
			else
			{
				FaciliteActorSetups_ = CommonFields.DefaultBattleSceneFaciliteActorSetupInfos;
			}
		}
		else
		{
			FaciliteActorSetups_.Add(_1.FaciliteActorSetups_);
		}
		if (CameraDefaultPosition_ == CommonFields.DefaultInts)
		{
			CameraDefaultPosition_ = CommonFields.TempInts;
			CameraDefaultPosition_.Add(_1.CameraDefaultPosition_);
			if (CameraDefaultPosition_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CameraDefaultPosition_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CameraDefaultPosition_.Add(_1.CameraDefaultPosition_);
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
				BattleMapId = _1.ReadInt32();
				break;
			case 34u:
				Res = string.Intern(_1.ReadString());
				break;
			case 42u:
				if (AttackTeamFormationGrids_ == CommonFields.DefaultMapActorPoses)
				{
					AttackTeamFormationGrids_ = CommonFields.TempMapActorPoses;
					AttackTeamFormationGrids_.AddEntriesFrom(_1, _repeated_AttackTeamFormationGrids_codec);
					if (AttackTeamFormationGrids_.Count != 0)
					{
						CommonFields.TempMapActorPoses = new RepeatedField<MapActorPose>();
					}
					else
					{
						AttackTeamFormationGrids_ = CommonFields.DefaultMapActorPoses;
					}
				}
				else
				{
					AttackTeamFormationGrids_.AddEntriesFrom(_1, _repeated_AttackTeamFormationGrids_codec);
				}
				break;
			case 50u:
				if (DefendTeamFormationGrids_ == CommonFields.DefaultMapActorPoses)
				{
					DefendTeamFormationGrids_ = CommonFields.TempMapActorPoses;
					DefendTeamFormationGrids_.AddEntriesFrom(_1, _repeated_DefendTeamFormationGrids_codec);
					if (DefendTeamFormationGrids_.Count != 0)
					{
						CommonFields.TempMapActorPoses = new RepeatedField<MapActorPose>();
					}
					else
					{
						DefendTeamFormationGrids_ = CommonFields.DefaultMapActorPoses;
					}
				}
				else
				{
					DefendTeamFormationGrids_.AddEntriesFrom(_1, _repeated_DefendTeamFormationGrids_codec);
				}
				break;
			case 58u:
				if (NeutralTeamFormationGrids_ == CommonFields.DefaultMapActorPoses)
				{
					NeutralTeamFormationGrids_ = CommonFields.TempMapActorPoses;
					NeutralTeamFormationGrids_.AddEntriesFrom(_1, _repeated_NeutralTeamFormationGrids_codec);
					if (NeutralTeamFormationGrids_.Count != 0)
					{
						CommonFields.TempMapActorPoses = new RepeatedField<MapActorPose>();
					}
					else
					{
						NeutralTeamFormationGrids_ = CommonFields.DefaultMapActorPoses;
					}
				}
				else
				{
					NeutralTeamFormationGrids_.AddEntriesFrom(_1, _repeated_NeutralTeamFormationGrids_codec);
				}
				break;
			case 66u:
				if (SceneObjectList_ == CommonFields.DefaultBattleSceneObjectInfos)
				{
					SceneObjectList_ = CommonFields.TempBattleSceneObjectInfos;
					SceneObjectList_.AddEntriesFrom(_1, _repeated_SceneObjectList_codec);
					if (SceneObjectList_.Count != 0)
					{
						CommonFields.TempBattleSceneObjectInfos = new RepeatedField<BattleSceneObjectInfo>();
					}
					else
					{
						SceneObjectList_ = CommonFields.DefaultBattleSceneObjectInfos;
					}
				}
				else
				{
					SceneObjectList_.AddEntriesFrom(_1, _repeated_SceneObjectList_codec);
				}
				break;
			case 74u:
				if (FaciliteActorSetups_ == CommonFields.DefaultBattleSceneFaciliteActorSetupInfos)
				{
					FaciliteActorSetups_ = CommonFields.TempBattleSceneFaciliteActorSetupInfos;
					FaciliteActorSetups_.AddEntriesFrom(_1, _repeated_FaciliteActorSetups_codec);
					if (FaciliteActorSetups_.Count != 0)
					{
						CommonFields.TempBattleSceneFaciliteActorSetupInfos = new RepeatedField<BattleSceneFaciliteActorSetupInfo>();
					}
					else
					{
						FaciliteActorSetups_ = CommonFields.DefaultBattleSceneFaciliteActorSetupInfos;
					}
				}
				else
				{
					FaciliteActorSetups_.AddEntriesFrom(_1, _repeated_FaciliteActorSetups_codec);
				}
				break;
			case 80u:
			case 82u:
				if (CameraDefaultPosition_ == CommonFields.DefaultInts)
				{
					CameraDefaultPosition_ = CommonFields.TempInts;
					CameraDefaultPosition_.AddEntriesFrom(_1, _repeated_CameraDefaultPosition_codec);
					if (CameraDefaultPosition_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CameraDefaultPosition_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CameraDefaultPosition_.AddEntriesFrom(_1, _repeated_CameraDefaultPosition_codec);
				}
				break;
			}
		}
	}
}
