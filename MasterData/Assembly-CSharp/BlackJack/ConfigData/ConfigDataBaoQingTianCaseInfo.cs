using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBaoQingTianCaseInfo : IMessage<ConfigDataBaoQingTianCaseInfo>, IMessage, IEquatable<ConfigDataBaoQingTianCaseInfo>, IDeepCloneable<ConfigDataBaoQingTianCaseInfo>
{
	public List<ConfigDataBaoQingTianCaseDescriptInfo> DescriptConfs = new List<ConfigDataBaoQingTianCaseDescriptInfo>();

	public List<ConfigDataBaoQingTianNoteInfo> NoteConfs = new List<ConfigDataBaoQingTianNoteInfo>();

	public List<ConfigDataBaoQingTianQuestionInfo> QuestionConfs = new List<ConfigDataBaoQingTianQuestionInfo>();

	public List<ConfigDataBaoQingTianQuestionClueInfo> QuestionClueConfs = new List<ConfigDataBaoQingTianQuestionClueInfo>();

	private static readonly MessageParser<ConfigDataBaoQingTianCaseInfo> _parser = new MessageParser<ConfigDataBaoQingTianCaseInfo>(() => new ConfigDataBaoQingTianCaseInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockCondFieldNumber = 3;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockCond_codec = FieldCodec.ForMessage(26u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockCond_ = CommonFields.DefaultConditionInfos;

	public const int BattleSceneIdFieldNumber = 4;

	private int BattleSceneId_;

	public const int CharacterListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_CharacterList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> CharacterList_ = CommonFields.DefaultInts;

	public const int PlayerExpRewardFieldNumber = 6;

	private int PlayerExpReward_;

	public const int CharExpRewardFieldNumber = 7;

	private int CharExpReward_;

	public const int EnergySuccessFieldNumber = 8;

	private int EnergySuccess_;

	public const int RewardDropIdFieldNumber = 9;

	private int RewardDropId_;

	public const int DialogBeforBattleeIdFieldNumber = 10;

	private int DialogBeforBattleeId_;

	public const int DialogAfterBattleIdFieldNumber = 11;

	private int DialogAfterBattleId_;

	public const int CutInVideoIDFieldNumber = 12;

	private int CutInVideoID_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBaoQingTianCaseInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBaoQingTianCaseInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ConditionInfo> UnlockCond => UnlockCond_;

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
	public RepeatedField<int> CharacterList => CharacterList_;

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
	public int CharExpReward
	{
		get
		{
			return CharExpReward_;
		}
		set
		{
			CharExpReward_ = value;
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
	public int RewardDropId
	{
		get
		{
			return RewardDropId_;
		}
		set
		{
			RewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogBeforBattleeId
	{
		get
		{
			return DialogBeforBattleeId_;
		}
		set
		{
			DialogBeforBattleeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogAfterBattleId
	{
		get
		{
			return DialogAfterBattleId_;
		}
		set
		{
			DialogAfterBattleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CutInVideoID
	{
		get
		{
			return CutInVideoID_;
		}
		set
		{
			CutInVideoID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianCaseInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianCaseInfo(ConfigDataBaoQingTianCaseInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockCond_ = _1.UnlockCond_.Clone();
		BattleSceneId_ = _1.BattleSceneId_;
		CharacterList_ = _1.CharacterList_.Clone();
		PlayerExpReward_ = _1.PlayerExpReward_;
		CharExpReward_ = _1.CharExpReward_;
		EnergySuccess_ = _1.EnergySuccess_;
		RewardDropId_ = _1.RewardDropId_;
		DialogBeforBattleeId_ = _1.DialogBeforBattleeId_;
		DialogAfterBattleId_ = _1.DialogAfterBattleId_;
		CutInVideoID_ = _1.CutInVideoID_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBaoQingTianCaseInfo Clone()
	{
		return new ConfigDataBaoQingTianCaseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBaoQingTianCaseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBaoQingTianCaseInfo _1)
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
		if (!UnlockCond_.Equals(_1.UnlockCond_))
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (!CharacterList_.Equals(_1.CharacterList_))
		{
			return false;
		}
		if (PlayerExpReward != _1.PlayerExpReward)
		{
			return false;
		}
		if (CharExpReward != _1.CharExpReward)
		{
			return false;
		}
		if (EnergySuccess != _1.EnergySuccess)
		{
			return false;
		}
		if (RewardDropId != _1.RewardDropId)
		{
			return false;
		}
		if (DialogBeforBattleeId != _1.DialogBeforBattleeId)
		{
			return false;
		}
		if (DialogAfterBattleId != _1.DialogAfterBattleId)
		{
			return false;
		}
		if (CutInVideoID != _1.CutInVideoID)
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
		num ^= UnlockCond_.GetHashCode();
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		num ^= CharacterList_.GetHashCode();
		if (PlayerExpReward != 0)
		{
			num ^= PlayerExpReward.GetHashCode();
		}
		if (CharExpReward != 0)
		{
			num ^= CharExpReward.GetHashCode();
		}
		if (EnergySuccess != 0)
		{
			num ^= EnergySuccess.GetHashCode();
		}
		if (RewardDropId != 0)
		{
			num ^= RewardDropId.GetHashCode();
		}
		if (DialogBeforBattleeId != 0)
		{
			num ^= DialogBeforBattleeId.GetHashCode();
		}
		if (DialogAfterBattleId != 0)
		{
			num ^= DialogAfterBattleId.GetHashCode();
		}
		if (CutInVideoID != 0)
		{
			num ^= CutInVideoID.GetHashCode();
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
		UnlockCond_.WriteTo(_1, _repeated_UnlockCond_codec);
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BattleSceneId);
		}
		CharacterList_.WriteTo(_1, _repeated_CharacterList_codec);
		if (PlayerExpReward != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(PlayerExpReward);
		}
		if (CharExpReward != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(CharExpReward);
		}
		if (EnergySuccess != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(EnergySuccess);
		}
		if (RewardDropId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(RewardDropId);
		}
		if (DialogBeforBattleeId != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(DialogBeforBattleeId);
		}
		if (DialogAfterBattleId != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(DialogAfterBattleId);
		}
		if (CutInVideoID != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(CutInVideoID);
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
		num += UnlockCond_.CalculateSize(_repeated_UnlockCond_codec);
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		num += CharacterList_.CalculateSize(_repeated_CharacterList_codec);
		if (PlayerExpReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExpReward);
		}
		if (CharExpReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharExpReward);
		}
		if (EnergySuccess != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergySuccess);
		}
		if (RewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardDropId);
		}
		if (DialogBeforBattleeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogBeforBattleeId);
		}
		if (DialogAfterBattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogAfterBattleId);
		}
		if (CutInVideoID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CutInVideoID);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBaoQingTianCaseInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (UnlockCond_ == CommonFields.DefaultConditionInfos)
		{
			UnlockCond_ = CommonFields.TempConditionInfos;
			UnlockCond_.Add(_1.UnlockCond_);
			if (UnlockCond_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockCond_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockCond_.Add(_1.UnlockCond_);
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (CharacterList_ == CommonFields.DefaultInts)
		{
			CharacterList_ = CommonFields.TempInts;
			CharacterList_.Add(_1.CharacterList_);
			if (CharacterList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CharacterList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CharacterList_.Add(_1.CharacterList_);
		}
		if (_1.PlayerExpReward != 0)
		{
			PlayerExpReward = _1.PlayerExpReward;
		}
		if (_1.CharExpReward != 0)
		{
			CharExpReward = _1.CharExpReward;
		}
		if (_1.EnergySuccess != 0)
		{
			EnergySuccess = _1.EnergySuccess;
		}
		if (_1.RewardDropId != 0)
		{
			RewardDropId = _1.RewardDropId;
		}
		if (_1.DialogBeforBattleeId != 0)
		{
			DialogBeforBattleeId = _1.DialogBeforBattleeId;
		}
		if (_1.DialogAfterBattleId != 0)
		{
			DialogAfterBattleId = _1.DialogAfterBattleId;
		}
		if (_1.CutInVideoID != 0)
		{
			CutInVideoID = _1.CutInVideoID;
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
			case 26u:
				if (UnlockCond_ == CommonFields.DefaultConditionInfos)
				{
					UnlockCond_ = CommonFields.TempConditionInfos;
					UnlockCond_.AddEntriesFrom(_1, _repeated_UnlockCond_codec);
					if (UnlockCond_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockCond_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockCond_.AddEntriesFrom(_1, _repeated_UnlockCond_codec);
				}
				break;
			case 32u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (CharacterList_ == CommonFields.DefaultInts)
				{
					CharacterList_ = CommonFields.TempInts;
					CharacterList_.AddEntriesFrom(_1, _repeated_CharacterList_codec);
					if (CharacterList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CharacterList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CharacterList_.AddEntriesFrom(_1, _repeated_CharacterList_codec);
				}
				break;
			case 48u:
				PlayerExpReward = _1.ReadInt32();
				break;
			case 56u:
				CharExpReward = _1.ReadInt32();
				break;
			case 64u:
				EnergySuccess = _1.ReadInt32();
				break;
			case 72u:
				RewardDropId = _1.ReadInt32();
				break;
			case 80u:
				DialogBeforBattleeId = _1.ReadInt32();
				break;
			case 88u:
				DialogAfterBattleId = _1.ReadInt32();
				break;
			case 96u:
				CutInVideoID = _1.ReadInt32();
				break;
			}
		}
	}
}
