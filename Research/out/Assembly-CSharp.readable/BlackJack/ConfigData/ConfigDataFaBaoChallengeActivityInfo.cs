using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoChallengeActivityInfo : IMessage<ConfigDataFaBaoChallengeActivityInfo>, IMessage, IEquatable<ConfigDataFaBaoChallengeActivityInfo>, IDeepCloneable<ConfigDataFaBaoChallengeActivityInfo>
{
	private static readonly MessageParser<ConfigDataFaBaoChallengeActivityInfo> _parser = new MessageParser<ConfigDataFaBaoChallengeActivityInfo>(() => new ConfigDataFaBaoChallengeActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_LevelIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> LevelIds_ = CommonFields.DefaultInts;

	public const int RuleIdFieldNumber = 4;

	private int RuleId_;

	public const int MissionIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_MissionIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> MissionIds_ = CommonFields.DefaultInts;

	public const int MonsterFieldNumber = 6;

	private int Monster_;

	public const int MonsterSkillFieldNumber = 7;

	private int MonsterSkill_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoChallengeActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoChallengeActivityInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> LevelIds => LevelIds_;

	[DebuggerNonUserCode]
	public int RuleId
	{
		get
		{
			return RuleId_;
		}
		set
		{
			RuleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MissionIds => MissionIds_;

	[DebuggerNonUserCode]
	public int Monster
	{
		get
		{
			return Monster_;
		}
		set
		{
			Monster_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MonsterSkill
	{
		get
		{
			return MonsterSkill_;
		}
		set
		{
			MonsterSkill_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoChallengeActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoChallengeActivityInfo(ConfigDataFaBaoChallengeActivityInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LevelIds_ = p1.LevelIds_.Clone();
		RuleId_ = p1.RuleId_;
		MissionIds_ = p1.MissionIds_.Clone();
		Monster_ = p1.Monster_;
		MonsterSkill_ = p1.MonsterSkill_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoChallengeActivityInfo Clone()
	{
		return new ConfigDataFaBaoChallengeActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoChallengeActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoChallengeActivityInfo p1)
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
		if (!LevelIds_.Equals(p1.LevelIds_))
		{
			return false;
		}
		if (RuleId != p1.RuleId)
		{
			return false;
		}
		if (!MissionIds_.Equals(p1.MissionIds_))
		{
			return false;
		}
		if (Monster != p1.Monster)
		{
			return false;
		}
		if (MonsterSkill != p1.MonsterSkill)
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
		num ^= LevelIds_.GetHashCode();
		if (RuleId != 0)
		{
			num ^= RuleId.GetHashCode();
		}
		num ^= MissionIds_.GetHashCode();
		if (Monster != 0)
		{
			num ^= Monster.GetHashCode();
		}
		if (MonsterSkill != 0)
		{
			num ^= MonsterSkill.GetHashCode();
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
		LevelIds_.WriteTo(p1, _repeated_LevelIds_codec);
		if (RuleId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RuleId);
		}
		MissionIds_.WriteTo(p1, _repeated_MissionIds_codec);
		if (Monster != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Monster);
		}
		if (MonsterSkill != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(MonsterSkill);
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
		num += LevelIds_.CalculateSize(_repeated_LevelIds_codec);
		if (RuleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RuleId);
		}
		num += MissionIds_.CalculateSize(_repeated_MissionIds_codec);
		if (Monster != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Monster);
		}
		if (MonsterSkill != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterSkill);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoChallengeActivityInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (LevelIds_ == CommonFields.DefaultInts)
		{
			LevelIds_ = CommonFields.TempInts;
			LevelIds_.Add(p1.LevelIds_);
			if (LevelIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelIds_.Add(p1.LevelIds_);
		}
		if (p1.RuleId != 0)
		{
			RuleId = p1.RuleId;
		}
		if (MissionIds_ == CommonFields.DefaultInts)
		{
			MissionIds_ = CommonFields.TempInts;
			MissionIds_.Add(p1.MissionIds_);
			if (MissionIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MissionIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MissionIds_.Add(p1.MissionIds_);
		}
		if (p1.Monster != 0)
		{
			Monster = p1.Monster;
		}
		if (p1.MonsterSkill != 0)
		{
			MonsterSkill = p1.MonsterSkill;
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
			case 26u:
				if (LevelIds_ == CommonFields.DefaultInts)
				{
					LevelIds_ = CommonFields.TempInts;
					LevelIds_.AddEntriesFrom(p1, _repeated_LevelIds_codec);
					if (LevelIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelIds_.AddEntriesFrom(p1, _repeated_LevelIds_codec);
				}
				break;
			case 32u:
				RuleId = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (MissionIds_ == CommonFields.DefaultInts)
				{
					MissionIds_ = CommonFields.TempInts;
					MissionIds_.AddEntriesFrom(p1, _repeated_MissionIds_codec);
					if (MissionIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MissionIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MissionIds_.AddEntriesFrom(p1, _repeated_MissionIds_codec);
				}
				break;
			case 48u:
				Monster = p1.ReadInt32();
				break;
			case 56u:
				MonsterSkill = p1.ReadInt32();
				break;
			}
		}
	}
}
