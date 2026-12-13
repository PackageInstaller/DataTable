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
	public ConfigDataSwordCompetitionBattleInfo(ConfigDataSwordCompetitionBattleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FirstEnergySuccess_ = _1.FirstEnergySuccess_;
		EnergySuccess_ = _1.EnergySuccess_;
		EnergyFail_ = _1.EnergyFail_;
		BattleSceneId_ = _1.BattleSceneId_;
		FirstPlayerExpReward_ = _1.FirstPlayerExpReward_;
		PlayerExpReward_ = _1.PlayerExpReward_;
		FirstCharacterExpReward_ = _1.FirstCharacterExpReward_;
		CharacterExpReward_ = _1.CharacterExpReward_;
		FirstDropId_ = _1.FirstDropId_;
		DropId_ = _1.DropId_;
		YongIds_ = _1.YongIds_.Clone();
		YongLevelInc_ = _1.YongLevelInc_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSwordCompetitionBattleInfo Clone()
	{
		return new ConfigDataSwordCompetitionBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSwordCompetitionBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSwordCompetitionBattleInfo _1)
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
		if (FirstPlayerExpReward != _1.FirstPlayerExpReward)
		{
			return false;
		}
		if (PlayerExpReward != _1.PlayerExpReward)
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
		if (FirstDropId != _1.FirstDropId)
		{
			return false;
		}
		if (DropId != _1.DropId)
		{
			return false;
		}
		if (!YongIds_.Equals(_1.YongIds_))
		{
			return false;
		}
		if (YongLevelInc != _1.YongLevelInc)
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
		if (FirstPlayerExpReward != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(FirstPlayerExpReward);
		}
		if (PlayerExpReward != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(PlayerExpReward);
		}
		if (FirstCharacterExpReward != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(FirstCharacterExpReward);
		}
		if (CharacterExpReward != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(CharacterExpReward);
		}
		if (FirstDropId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(FirstDropId);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(DropId);
		}
		YongIds_.WriteTo(_1, _repeated_YongIds_codec);
		if (YongLevelInc != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(YongLevelInc);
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
	public void MergeFrom(ConfigDataSwordCompetitionBattleInfo _1)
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
		if (_1.FirstPlayerExpReward != 0)
		{
			FirstPlayerExpReward = _1.FirstPlayerExpReward;
		}
		if (_1.PlayerExpReward != 0)
		{
			PlayerExpReward = _1.PlayerExpReward;
		}
		if (_1.FirstCharacterExpReward != 0)
		{
			FirstCharacterExpReward = _1.FirstCharacterExpReward;
		}
		if (_1.CharacterExpReward != 0)
		{
			CharacterExpReward = _1.CharacterExpReward;
		}
		if (_1.FirstDropId != 0)
		{
			FirstDropId = _1.FirstDropId;
		}
		if (_1.DropId != 0)
		{
			DropId = _1.DropId;
		}
		if (YongIds_ == CommonFields.DefaultInts)
		{
			YongIds_ = CommonFields.TempInts;
			YongIds_.Add(_1.YongIds_);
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
			YongIds_.Add(_1.YongIds_);
		}
		if (_1.YongLevelInc != 0)
		{
			YongLevelInc = _1.YongLevelInc;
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
				FirstPlayerExpReward = _1.ReadInt32();
				break;
			case 64u:
				PlayerExpReward = _1.ReadInt32();
				break;
			case 72u:
				FirstCharacterExpReward = _1.ReadInt32();
				break;
			case 80u:
				CharacterExpReward = _1.ReadInt32();
				break;
			case 88u:
				FirstDropId = _1.ReadInt32();
				break;
			case 96u:
				DropId = _1.ReadInt32();
				break;
			case 104u:
			case 106u:
				if (YongIds_ == CommonFields.DefaultInts)
				{
					YongIds_ = CommonFields.TempInts;
					YongIds_.AddEntriesFrom(_1, _repeated_YongIds_codec);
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
					YongIds_.AddEntriesFrom(_1, _repeated_YongIds_codec);
				}
				break;
			case 112u:
				YongLevelInc = _1.ReadInt32();
				break;
			}
		}
	}
}
