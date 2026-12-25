using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSwordCompetitionBattleInfo : IMessage<ConfigDataSwordCompetitionBattleInfo>, IMessage, IEquatable<ConfigDataSwordCompetitionBattleInfo>, IDeepCloneable<ConfigDataSwordCompetitionBattleInfo>
{
	private static readonly MessageParser<ConfigDataSwordCompetitionBattleInfo> _parser = new MessageParser<ConfigDataSwordCompetitionBattleInfo>(() => new ConfigDataSwordCompetitionBattleInfo());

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

	public const int FirstPlayerExpRewardFieldNumber = 7;

	private int FirstPlayerExpReward_;

	public const int PlayerExpRewardFieldNumber = 8;

	private int PlayerExpReward_;

	public const int FirstCharacterExpRewardFieldNumber = 9;

	private int FirstCharacterExpReward_;

	public const int CharacterExpRewardFieldNumber = 10;

	private int CharacterExpReward_;

	public const int FirstDropIdFieldNumber = 11;

	private int FirstDropId_;

	public const int DropIdFieldNumber = 12;

	private int DropId_;

	public const int YongIdsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_YongIds_codec = FieldCodec.ForInt32(106u);

	private RepeatedField<int> YongIds_ = CommonFields.DefaultInts;

	public const int YongLevelIncFieldNumber = 14;

	private int YongLevelInc_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSwordCompetitionBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSwordCompetitionBattleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FirstDropId
	{
		get
		{
			return FirstDropId_;
		}
		set
		{
			FirstDropId_ = value;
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
	public ConfigDataSwordCompetitionBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSwordCompetitionBattleInfo(ConfigDataSwordCompetitionBattleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FirstEnergySuccess_ = p1.FirstEnergySuccess_;
		EnergySuccess_ = p1.EnergySuccess_;
		EnergyFail_ = p1.EnergyFail_;
		BattleSceneId_ = p1.BattleSceneId_;
		FirstPlayerExpReward_ = p1.FirstPlayerExpReward_;
		PlayerExpReward_ = p1.PlayerExpReward_;
		FirstCharacterExpReward_ = p1.FirstCharacterExpReward_;
		CharacterExpReward_ = p1.CharacterExpReward_;
		FirstDropId_ = p1.FirstDropId_;
		DropId_ = p1.DropId_;
		YongIds_ = p1.YongIds_.Clone();
		YongLevelInc_ = p1.YongLevelInc_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSwordCompetitionBattleInfo Clone()
	{
		return new ConfigDataSwordCompetitionBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSwordCompetitionBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSwordCompetitionBattleInfo p1)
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
		if (FirstPlayerExpReward != p1.FirstPlayerExpReward)
		{
			return false;
		}
		if (PlayerExpReward != p1.PlayerExpReward)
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
		if (FirstDropId != p1.FirstDropId)
		{
			return false;
		}
		if (DropId != p1.DropId)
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
		if (FirstPlayerExpReward != 0)
		{
			num ^= FirstPlayerExpReward.GetHashCode();
		}
		if (PlayerExpReward != 0)
		{
			num ^= PlayerExpReward.GetHashCode();
		}
		if (FirstCharacterExpReward != 0)
		{
			num ^= FirstCharacterExpReward.GetHashCode();
		}
		if (CharacterExpReward != 0)
		{
			num ^= CharacterExpReward.GetHashCode();
		}
		if (FirstDropId != 0)
		{
			num ^= FirstDropId.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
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
		if (FirstPlayerExpReward != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(FirstPlayerExpReward);
		}
		if (PlayerExpReward != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(PlayerExpReward);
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
		if (FirstDropId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(FirstDropId);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(DropId);
		}
		YongIds_.WriteTo(p1, _repeated_YongIds_codec);
		if (YongLevelInc != 0)
		{
			p1.WriteRawTag(112);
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
		if (FirstPlayerExpReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstPlayerExpReward);
		}
		if (PlayerExpReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExpReward);
		}
		if (FirstCharacterExpReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstCharacterExpReward);
		}
		if (CharacterExpReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterExpReward);
		}
		if (FirstDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstDropId);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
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
	public void MergeFrom(ConfigDataSwordCompetitionBattleInfo p1)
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
		if (p1.FirstPlayerExpReward != 0)
		{
			FirstPlayerExpReward = p1.FirstPlayerExpReward;
		}
		if (p1.PlayerExpReward != 0)
		{
			PlayerExpReward = p1.PlayerExpReward;
		}
		if (p1.FirstCharacterExpReward != 0)
		{
			FirstCharacterExpReward = p1.FirstCharacterExpReward;
		}
		if (p1.CharacterExpReward != 0)
		{
			CharacterExpReward = p1.CharacterExpReward;
		}
		if (p1.FirstDropId != 0)
		{
			FirstDropId = p1.FirstDropId;
		}
		if (p1.DropId != 0)
		{
			DropId = p1.DropId;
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
				FirstPlayerExpReward = p1.ReadInt32();
				break;
			case 64u:
				PlayerExpReward = p1.ReadInt32();
				break;
			case 72u:
				FirstCharacterExpReward = p1.ReadInt32();
				break;
			case 80u:
				CharacterExpReward = p1.ReadInt32();
				break;
			case 88u:
				FirstDropId = p1.ReadInt32();
				break;
			case 96u:
				DropId = p1.ReadInt32();
				break;
			case 104u:
			case 106u:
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
			case 112u:
				YongLevelInc = p1.ReadInt32();
				break;
			}
		}
	}
}
