using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRiftLevelInfo : IMessage<ConfigDataRiftLevelInfo>, IMessage, IEquatable<ConfigDataRiftLevelInfo>, IDeepCloneable<ConfigDataRiftLevelInfo>
{
	public ConfigDataBattleSceneInfo BattleSceneInfo;

	public int SectionId;

	private static readonly MessageParser<ConfigDataRiftLevelInfo> _parser = new MessageParser<ConfigDataRiftLevelInfo>(() => new ConfigDataRiftLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ChallengeNumsFieldNumber = 3;

	private int ChallengeNums_;

	public const int FirstEnergySuccessFieldNumber = 4;

	private int FirstEnergySuccess_;

	public const int EnergySuccessFieldNumber = 5;

	private int EnergySuccess_;

	public const int EnergyFailFieldNumber = 6;

	private int EnergyFail_;

	public const int BattleSceneIdFieldNumber = 7;

	private int BattleSceneId_;

	public const int DefaultNpcLevelFieldNumber = 8;

	private int DefaultNpcLevel_;

	public const int FirstCharacterExpRewardFieldNumber = 9;

	private int FirstCharacterExpReward_;

	public const int CharacterExpRewardFieldNumber = 10;

	private int CharacterExpReward_;

	public const int RaidRewardFieldNumber = 11;

	private int RaidReward_;

	public const int DropIdFieldNumber = 12;

	private int DropId_;

	public const int NoviceSpeedRewardFieldNumber = 13;

	private int NoviceSpeedReward_;

	public const int YongIdsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_YongIds_codec = FieldCodec.ForInt32(114u);

	private RepeatedField<int> YongIds_ = CommonFields.DefaultInts;

	public const int YongLevelIncFieldNumber = 15;

	private int YongLevelInc_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRiftLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRiftLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ChallengeNums
	{
		get
		{
			return ChallengeNums_;
		}
		set
		{
			ChallengeNums_ = value;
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
	public int DefaultNpcLevel
	{
		get
		{
			return DefaultNpcLevel_;
		}
		set
		{
			DefaultNpcLevel_ = value;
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
	public int RaidReward
	{
		get
		{
			return RaidReward_;
		}
		set
		{
			RaidReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NoviceSpeedReward
	{
		get
		{
			return NoviceSpeedReward_;
		}
		set
		{
			NoviceSpeedReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> YongIds => YongIds_;

	[DebuggerNonUserCode]
	public int YongLevelInc
	{
		get
		{
			return YongLevelInc_;
		}
		set
		{
			YongLevelInc_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftLevelInfo(ConfigDataRiftLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ChallengeNums_ = p1.ChallengeNums_;
		FirstEnergySuccess_ = p1.FirstEnergySuccess_;
		EnergySuccess_ = p1.EnergySuccess_;
		EnergyFail_ = p1.EnergyFail_;
		BattleSceneId_ = p1.BattleSceneId_;
		DefaultNpcLevel_ = p1.DefaultNpcLevel_;
		FirstCharacterExpReward_ = p1.FirstCharacterExpReward_;
		CharacterExpReward_ = p1.CharacterExpReward_;
		RaidReward_ = p1.RaidReward_;
		DropId_ = p1.DropId_;
		NoviceSpeedReward_ = p1.NoviceSpeedReward_;
		YongIds_ = p1.YongIds_.Clone();
		YongLevelInc_ = p1.YongLevelInc_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftLevelInfo Clone()
	{
		return new ConfigDataRiftLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRiftLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRiftLevelInfo p1)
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
		if (ChallengeNums != p1.ChallengeNums)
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
		if (DefaultNpcLevel != p1.DefaultNpcLevel)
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
		if (RaidReward != p1.RaidReward)
		{
			return false;
		}
		if (DropId != p1.DropId)
		{
			return false;
		}
		if (NoviceSpeedReward != p1.NoviceSpeedReward)
		{
			return false;
		}
		if (!YongIds_.Equals(p1.YongIds_))
		{
			return false;
		}
		if (YongLevelInc != p1.YongLevelInc)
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
		if (ChallengeNums != 0)
		{
			num ^= ChallengeNums.GetHashCode();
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
		if (DefaultNpcLevel != 0)
		{
			num ^= DefaultNpcLevel.GetHashCode();
		}
		if (FirstCharacterExpReward != 0)
		{
			num ^= FirstCharacterExpReward.GetHashCode();
		}
		if (CharacterExpReward != 0)
		{
			num ^= CharacterExpReward.GetHashCode();
		}
		if (RaidReward != 0)
		{
			num ^= RaidReward.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		if (NoviceSpeedReward != 0)
		{
			num ^= NoviceSpeedReward.GetHashCode();
		}
		num ^= YongIds_.GetHashCode();
		if (YongLevelInc != 0)
		{
			num ^= YongLevelInc.GetHashCode();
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
		if (ChallengeNums != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ChallengeNums);
		}
		if (FirstEnergySuccess != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(FirstEnergySuccess);
		}
		if (EnergySuccess != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(EnergySuccess);
		}
		if (EnergyFail != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(EnergyFail);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(BattleSceneId);
		}
		if (DefaultNpcLevel != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(DefaultNpcLevel);
		}
		if (FirstCharacterExpReward != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(FirstCharacterExpReward);
		}
		if (CharacterExpReward != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(CharacterExpReward);
		}
		if (RaidReward != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(RaidReward);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(DropId);
		}
		if (NoviceSpeedReward != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(NoviceSpeedReward);
		}
		YongIds_.WriteTo(p1, _repeated_YongIds_codec);
		if (YongLevelInc != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(YongLevelInc);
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
		if (ChallengeNums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeNums);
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
		if (DefaultNpcLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefaultNpcLevel);
		}
		if (FirstCharacterExpReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstCharacterExpReward);
		}
		if (CharacterExpReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterExpReward);
		}
		if (RaidReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RaidReward);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (NoviceSpeedReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NoviceSpeedReward);
		}
		num += YongIds_.CalculateSize(_repeated_YongIds_codec);
		if (YongLevelInc != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(YongLevelInc);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRiftLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ChallengeNums != 0)
		{
			ChallengeNums = p1.ChallengeNums;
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
		if (p1.DefaultNpcLevel != 0)
		{
			DefaultNpcLevel = p1.DefaultNpcLevel;
		}
		if (p1.FirstCharacterExpReward != 0)
		{
			FirstCharacterExpReward = p1.FirstCharacterExpReward;
		}
		if (p1.CharacterExpReward != 0)
		{
			CharacterExpReward = p1.CharacterExpReward;
		}
		if (p1.RaidReward != 0)
		{
			RaidReward = p1.RaidReward;
		}
		if (p1.DropId != 0)
		{
			DropId = p1.DropId;
		}
		if (p1.NoviceSpeedReward != 0)
		{
			NoviceSpeedReward = p1.NoviceSpeedReward;
		}
		if (YongIds_ == CommonFields.DefaultInts)
		{
			YongIds_ = CommonFields.TempInts;
			YongIds_.Add(p1.YongIds_);
			if (YongIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				YongIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			YongIds_.Add(p1.YongIds_);
		}
		if (p1.YongLevelInc != 0)
		{
			YongLevelInc = p1.YongLevelInc;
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
				ChallengeNums = p1.ReadInt32();
				break;
			case 32u:
				FirstEnergySuccess = p1.ReadInt32();
				break;
			case 40u:
				EnergySuccess = p1.ReadInt32();
				break;
			case 48u:
				EnergyFail = p1.ReadInt32();
				break;
			case 56u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 64u:
				DefaultNpcLevel = p1.ReadInt32();
				break;
			case 72u:
				FirstCharacterExpReward = p1.ReadInt32();
				break;
			case 80u:
				CharacterExpReward = p1.ReadInt32();
				break;
			case 88u:
				RaidReward = p1.ReadInt32();
				break;
			case 96u:
				DropId = p1.ReadInt32();
				break;
			case 104u:
				NoviceSpeedReward = p1.ReadInt32();
				break;
			case 112u:
			case 114u:
				if (YongIds_ == CommonFields.DefaultInts)
				{
					YongIds_ = CommonFields.TempInts;
					YongIds_.AddEntriesFrom(p1, _repeated_YongIds_codec);
					if (YongIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						YongIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					YongIds_.AddEntriesFrom(p1, _repeated_YongIds_codec);
				}
				break;
			case 120u:
				YongLevelInc = p1.ReadInt32();
				break;
			}
		}
	}
}
