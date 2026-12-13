using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRiftReviewLevelInfo : IMessage<ConfigDataRiftReviewLevelInfo>, IMessage, IEquatable<ConfigDataRiftReviewLevelInfo>, IDeepCloneable<ConfigDataRiftReviewLevelInfo>
{
	private static readonly MessageParser<ConfigDataRiftReviewLevelInfo> _parser = new MessageParser<ConfigDataRiftReviewLevelInfo>(() => new ConfigDataRiftReviewLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FirstEnergySuccessFieldNumber = 3;

	private int FirstEnergySuccess_;

	public const int EnergySuccessFieldNumber = 4;

	private int EnergySuccess_;

	public const int EnergyFailFieldNumber = 5;

	private int EnergyFail_;

	public const int BattleSceneIdFieldNumber = 6;

	private int BattleSceneId_;

	public const int FirstCharacterExpRewardFieldNumber = 7;

	private int FirstCharacterExpReward_;

	public const int CharacterExpRewardFieldNumber = 8;

	private int CharacterExpReward_;

	public const int FirstPlayerExpRewardFieldNumber = 9;

	private int FirstPlayerExpReward_;

	public const int PlayerExpRewardFieldNumber = 10;

	private int PlayerExpReward_;

	public const int FirstRewardDropIdFieldNumber = 11;

	private int FirstRewardDropId_;

	public const int AttackTeamBufGridsFieldNumber = 12;

	private static readonly FieldCodec<ConfActorPose> _repeated_AttackTeamBufGrids_codec = FieldCodec.ForMessage(98u, ConfActorPose.Parser);

	private RepeatedField<ConfActorPose> AttackTeamBufGrids_ = CommonFields.DefaultConfActorPoses;

	public const int AttackTeamBufIdFieldNumber = 13;

	private int AttackTeamBufId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRiftReviewLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRiftReviewLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FirstEnergySuccess
	{
		get
		{
			return FirstEnergySuccess_;
		}
		set
		{
			FirstEnergySuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnergySuccess
	{
		get
		{
			return EnergySuccess_;
		}
		set
		{
			EnergySuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnergyFail
	{
		get
		{
			return EnergyFail_;
		}
		set
		{
			EnergyFail_ = value;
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
	public int FirstCharacterExpReward
	{
		get
		{
			return FirstCharacterExpReward_;
		}
		set
		{
			FirstCharacterExpReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterExpReward
	{
		get
		{
			return CharacterExpReward_;
		}
		set
		{
			CharacterExpReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstPlayerExpReward
	{
		get
		{
			return FirstPlayerExpReward_;
		}
		set
		{
			FirstPlayerExpReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerExpReward
	{
		get
		{
			return PlayerExpReward_;
		}
		set
		{
			PlayerExpReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FirstRewardDropId
	{
		get
		{
			return FirstRewardDropId_;
		}
		set
		{
			FirstRewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConfActorPose> AttackTeamBufGrids => AttackTeamBufGrids_;

	[DebuggerNonUserCode]
	public int AttackTeamBufId
	{
		get
		{
			return AttackTeamBufId_;
		}
		set
		{
			AttackTeamBufId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewLevelInfo(ConfigDataRiftReviewLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FirstEnergySuccess_ = _1.FirstEnergySuccess_;
		EnergySuccess_ = _1.EnergySuccess_;
		EnergyFail_ = _1.EnergyFail_;
		BattleSceneId_ = _1.BattleSceneId_;
		FirstCharacterExpReward_ = _1.FirstCharacterExpReward_;
		CharacterExpReward_ = _1.CharacterExpReward_;
		FirstPlayerExpReward_ = _1.FirstPlayerExpReward_;
		PlayerExpReward_ = _1.PlayerExpReward_;
		FirstRewardDropId_ = _1.FirstRewardDropId_;
		AttackTeamBufGrids_ = _1.AttackTeamBufGrids_.Clone();
		AttackTeamBufId_ = _1.AttackTeamBufId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewLevelInfo Clone()
	{
		return new ConfigDataRiftReviewLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRiftReviewLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRiftReviewLevelInfo _1)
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
		if (FirstEnergySuccess != _1.FirstEnergySuccess)
		{
			return false;
		}
		if (EnergySuccess != _1.EnergySuccess)
		{
			return false;
		}
		if (EnergyFail != _1.EnergyFail)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (FirstCharacterExpReward != _1.FirstCharacterExpReward)
		{
			return false;
		}
		if (CharacterExpReward != _1.CharacterExpReward)
		{
			return false;
		}
		if (FirstPlayerExpReward != _1.FirstPlayerExpReward)
		{
			return false;
		}
		if (PlayerExpReward != _1.PlayerExpReward)
		{
			return false;
		}
		if (FirstRewardDropId != _1.FirstRewardDropId)
		{
			return false;
		}
		if (!AttackTeamBufGrids_.Equals(_1.AttackTeamBufGrids_))
		{
			return false;
		}
		if (AttackTeamBufId != _1.AttackTeamBufId)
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
		if (FirstEnergySuccess != 0)
		{
			num ^= FirstEnergySuccess.GetHashCode();
		}
		if (EnergySuccess != 0)
		{
			num ^= EnergySuccess.GetHashCode();
		}
		if (EnergyFail != 0)
		{
			num ^= EnergyFail.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (FirstCharacterExpReward != 0)
		{
			num ^= FirstCharacterExpReward.GetHashCode();
		}
		if (CharacterExpReward != 0)
		{
			num ^= CharacterExpReward.GetHashCode();
		}
		if (FirstPlayerExpReward != 0)
		{
			num ^= FirstPlayerExpReward.GetHashCode();
		}
		if (PlayerExpReward != 0)
		{
			num ^= PlayerExpReward.GetHashCode();
		}
		if (FirstRewardDropId != 0)
		{
			num ^= FirstRewardDropId.GetHashCode();
		}
		num ^= AttackTeamBufGrids_.GetHashCode();
		if (AttackTeamBufId != 0)
		{
			num ^= AttackTeamBufId.GetHashCode();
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
		if (FirstEnergySuccess != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(FirstEnergySuccess);
		}
		if (EnergySuccess != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(EnergySuccess);
		}
		if (EnergyFail != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(EnergyFail);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BattleSceneId);
		}
		if (FirstCharacterExpReward != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(FirstCharacterExpReward);
		}
		if (CharacterExpReward != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(CharacterExpReward);
		}
		if (FirstPlayerExpReward != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(FirstPlayerExpReward);
		}
		if (PlayerExpReward != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(PlayerExpReward);
		}
		if (FirstRewardDropId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(FirstRewardDropId);
		}
		AttackTeamBufGrids_.WriteTo(_1, _repeated_AttackTeamBufGrids_codec);
		if (AttackTeamBufId != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(AttackTeamBufId);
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
		if (FirstEnergySuccess != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstEnergySuccess);
		}
		if (EnergySuccess != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergySuccess);
		}
		if (EnergyFail != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyFail);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (FirstCharacterExpReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstCharacterExpReward);
		}
		if (CharacterExpReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterExpReward);
		}
		if (FirstPlayerExpReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstPlayerExpReward);
		}
		if (PlayerExpReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExpReward);
		}
		if (FirstRewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstRewardDropId);
		}
		num += AttackTeamBufGrids_.CalculateSize(_repeated_AttackTeamBufGrids_codec);
		if (AttackTeamBufId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttackTeamBufId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRiftReviewLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.FirstEnergySuccess != 0)
		{
			FirstEnergySuccess = _1.FirstEnergySuccess;
		}
		if (_1.EnergySuccess != 0)
		{
			EnergySuccess = _1.EnergySuccess;
		}
		if (_1.EnergyFail != 0)
		{
			EnergyFail = _1.EnergyFail;
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (_1.FirstCharacterExpReward != 0)
		{
			FirstCharacterExpReward = _1.FirstCharacterExpReward;
		}
		if (_1.CharacterExpReward != 0)
		{
			CharacterExpReward = _1.CharacterExpReward;
		}
		if (_1.FirstPlayerExpReward != 0)
		{
			FirstPlayerExpReward = _1.FirstPlayerExpReward;
		}
		if (_1.PlayerExpReward != 0)
		{
			PlayerExpReward = _1.PlayerExpReward;
		}
		if (_1.FirstRewardDropId != 0)
		{
			FirstRewardDropId = _1.FirstRewardDropId;
		}
		if (AttackTeamBufGrids_ == CommonFields.DefaultConfActorPoses)
		{
			AttackTeamBufGrids_ = CommonFields.TempConfActorPoses;
			AttackTeamBufGrids_.Add(_1.AttackTeamBufGrids_);
			if (AttackTeamBufGrids_.Count != 0)
			{
				CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
			}
			else
			{
				AttackTeamBufGrids_ = CommonFields.DefaultConfActorPoses;
			}
		}
		else
		{
			AttackTeamBufGrids_.Add(_1.AttackTeamBufGrids_);
		}
		if (_1.AttackTeamBufId != 0)
		{
			AttackTeamBufId = _1.AttackTeamBufId;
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
				FirstEnergySuccess = _1.ReadInt32();
				break;
			case 32u:
				EnergySuccess = _1.ReadInt32();
				break;
			case 40u:
				EnergyFail = _1.ReadInt32();
				break;
			case 48u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 56u:
				FirstCharacterExpReward = _1.ReadInt32();
				break;
			case 64u:
				CharacterExpReward = _1.ReadInt32();
				break;
			case 72u:
				FirstPlayerExpReward = _1.ReadInt32();
				break;
			case 80u:
				PlayerExpReward = _1.ReadInt32();
				break;
			case 88u:
				FirstRewardDropId = _1.ReadInt32();
				break;
			case 98u:
				if (AttackTeamBufGrids_ == CommonFields.DefaultConfActorPoses)
				{
					AttackTeamBufGrids_ = CommonFields.TempConfActorPoses;
					AttackTeamBufGrids_.AddEntriesFrom(_1, _repeated_AttackTeamBufGrids_codec);
					if (AttackTeamBufGrids_.Count != 0)
					{
						CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
					}
					else
					{
						AttackTeamBufGrids_ = CommonFields.DefaultConfActorPoses;
					}
				}
				else
				{
					AttackTeamBufGrids_.AddEntriesFrom(_1, _repeated_AttackTeamBufGrids_codec);
				}
				break;
			case 104u:
				AttackTeamBufId = _1.ReadInt32();
				break;
			}
		}
	}
}
