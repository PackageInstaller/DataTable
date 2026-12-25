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
	public ConfigDataRiftReviewLevelInfo(ConfigDataRiftReviewLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FirstEnergySuccess_ = p1.FirstEnergySuccess_;
		EnergySuccess_ = p1.EnergySuccess_;
		EnergyFail_ = p1.EnergyFail_;
		BattleSceneId_ = p1.BattleSceneId_;
		FirstCharacterExpReward_ = p1.FirstCharacterExpReward_;
		CharacterExpReward_ = p1.CharacterExpReward_;
		FirstPlayerExpReward_ = p1.FirstPlayerExpReward_;
		PlayerExpReward_ = p1.PlayerExpReward_;
		FirstRewardDropId_ = p1.FirstRewardDropId_;
		AttackTeamBufGrids_ = p1.AttackTeamBufGrids_.Clone();
		AttackTeamBufId_ = p1.AttackTeamBufId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftReviewLevelInfo Clone()
	{
		return new ConfigDataRiftReviewLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRiftReviewLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRiftReviewLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (FirstEnergySuccess != p1.FirstEnergySuccess)
		{
			return false;
		}
		if (EnergySuccess != p1.EnergySuccess)
		{
			return false;
		}
		if (EnergyFail != p1.EnergyFail)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (FirstCharacterExpReward != p1.FirstCharacterExpReward)
		{
			return false;
		}
		if (CharacterExpReward != p1.CharacterExpReward)
		{
			return false;
		}
		if (FirstPlayerExpReward != p1.FirstPlayerExpReward)
		{
			return false;
		}
		if (PlayerExpReward != p1.PlayerExpReward)
		{
			return false;
		}
		if (FirstRewardDropId != p1.FirstRewardDropId)
		{
			return false;
		}
		if (!AttackTeamBufGrids_.Equals(p1.AttackTeamBufGrids_))
		{
			return false;
		}
		if (AttackTeamBufId != p1.AttackTeamBufId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (FirstEnergySuccess != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FirstEnergySuccess);
		}
		if (EnergySuccess != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(EnergySuccess);
		}
		if (EnergyFail != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(EnergyFail);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BattleSceneId);
		}
		if (FirstCharacterExpReward != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(FirstCharacterExpReward);
		}
		if (CharacterExpReward != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CharacterExpReward);
		}
		if (FirstPlayerExpReward != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(FirstPlayerExpReward);
		}
		if (PlayerExpReward != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(PlayerExpReward);
		}
		if (FirstRewardDropId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(FirstRewardDropId);
		}
		AttackTeamBufGrids_.WriteTo(p1, _repeated_AttackTeamBufGrids_codec);
		if (AttackTeamBufId != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(AttackTeamBufId);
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
	public void MergeFrom(ConfigDataRiftReviewLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.FirstEnergySuccess != 0)
		{
			FirstEnergySuccess = p1.FirstEnergySuccess;
		}
		if (p1.EnergySuccess != 0)
		{
			EnergySuccess = p1.EnergySuccess;
		}
		if (p1.EnergyFail != 0)
		{
			EnergyFail = p1.EnergyFail;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (p1.FirstCharacterExpReward != 0)
		{
			FirstCharacterExpReward = p1.FirstCharacterExpReward;
		}
		if (p1.CharacterExpReward != 0)
		{
			CharacterExpReward = p1.CharacterExpReward;
		}
		if (p1.FirstPlayerExpReward != 0)
		{
			FirstPlayerExpReward = p1.FirstPlayerExpReward;
		}
		if (p1.PlayerExpReward != 0)
		{
			PlayerExpReward = p1.PlayerExpReward;
		}
		if (p1.FirstRewardDropId != 0)
		{
			FirstRewardDropId = p1.FirstRewardDropId;
		}
		if (AttackTeamBufGrids_ == CommonFields.DefaultConfActorPoses)
		{
			AttackTeamBufGrids_ = CommonFields.TempConfActorPoses;
			AttackTeamBufGrids_.Add(p1.AttackTeamBufGrids_);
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
			AttackTeamBufGrids_.Add(p1.AttackTeamBufGrids_);
		}
		if (p1.AttackTeamBufId != 0)
		{
			AttackTeamBufId = p1.AttackTeamBufId;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				FirstEnergySuccess = p1.ReadInt32();
				break;
			case 32u:
				EnergySuccess = p1.ReadInt32();
				break;
			case 40u:
				EnergyFail = p1.ReadInt32();
				break;
			case 48u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 56u:
				FirstCharacterExpReward = p1.ReadInt32();
				break;
			case 64u:
				CharacterExpReward = p1.ReadInt32();
				break;
			case 72u:
				FirstPlayerExpReward = p1.ReadInt32();
				break;
			case 80u:
				PlayerExpReward = p1.ReadInt32();
				break;
			case 88u:
				FirstRewardDropId = p1.ReadInt32();
				break;
			case 98u:
				if (AttackTeamBufGrids_ == CommonFields.DefaultConfActorPoses)
				{
					AttackTeamBufGrids_ = CommonFields.TempConfActorPoses;
					AttackTeamBufGrids_.AddEntriesFrom(p1, _repeated_AttackTeamBufGrids_codec);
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
					AttackTeamBufGrids_.AddEntriesFrom(p1, _repeated_AttackTeamBufGrids_codec);
				}
				break;
			case 104u:
				AttackTeamBufId = p1.ReadInt32();
				break;
			}
		}
	}
}
