using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAIPriorityTargetInfo : IMessage<ConfigDataAIPriorityTargetInfo>, IMessage, IEquatable<ConfigDataAIPriorityTargetInfo>, IDeepCloneable<ConfigDataAIPriorityTargetInfo>
{
	private static readonly MessageParser<ConfigDataAIPriorityTargetInfo> _parser = new MessageParser<ConfigDataAIPriorityTargetInfo>(() => new ConfigDataAIPriorityTargetInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AITargetFlagFieldNumber = 3;

	private AITargetFlag AITargetFlag_;

	public const int FightLogicFlagFieldNumber = 4;

	private FightLogicFlag FightLogicFlag_;

	public const int GenderFieldNumber = 5;

	private static readonly FieldCodec<ActorGender> _repeated_Gender_codec = FieldCodec.ForEnum(42u, (ActorGender result) => (int)result, (int result) => (ActorGender)result);

	private RepeatedField<ActorGender> Gender_ = CommonFields.DefaultActorGenders;

	public const int ActorSignFieldNumber = 6;

	private static readonly FieldCodec<ActorSign> _repeated_ActorSign_codec = FieldCodec.ForEnum(50u, (ActorSign result) => (int)result, (int result) => (ActorSign)result);

	private RepeatedField<ActorSign> ActorSign_ = CommonFields.DefaultActorSigns;

	public const int EthnicFieldNumber = 7;

	private static readonly FieldCodec<EthnicType> _repeated_Ethnic_codec = FieldCodec.ForEnum(58u, (EthnicType result) => (int)result, (int result) => (EthnicType)result);

	private RepeatedField<EthnicType> Ethnic_ = CommonFields.DefaultEthnicTypes;

	public const int CareerFieldNumber = 8;

	private static readonly FieldCodec<CareerType> _repeated_Career_codec = FieldCodec.ForEnum(66u, (CareerType result) => (int)result, (int result) => (CareerType)result);

	private RepeatedField<CareerType> Career_ = CommonFields.DefaultCareerTypes;

	public const int CliqueFieldNumber = 9;

	private static readonly FieldCodec<CliqueType> _repeated_Clique_codec = FieldCodec.ForEnum(74u, (CliqueType result) => (int)result, (int result) => (CliqueType)result);

	private RepeatedField<CliqueType> Clique_ = CommonFields.DefaultCliqueTypes;

	public const int MoveTypeFieldNumber = 10;

	private int MoveType_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAIPriorityTargetInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAIPriorityTargetInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public AITargetFlag AITargetFlag
	{
		get
		{
			return AITargetFlag_;
		}
		set
		{
			AITargetFlag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FightLogicFlag FightLogicFlag
	{
		get
		{
			return FightLogicFlag_;
		}
		set
		{
			FightLogicFlag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ActorGender> Gender => Gender_;

	[DebuggerNonUserCode]
	public RepeatedField<ActorSign> ActorSign => ActorSign_;

	[DebuggerNonUserCode]
	public RepeatedField<EthnicType> Ethnic => Ethnic_;

	[DebuggerNonUserCode]
	public RepeatedField<CareerType> Career => Career_;

	[DebuggerNonUserCode]
	public RepeatedField<CliqueType> Clique => Clique_;

	[DebuggerNonUserCode]
	public int MoveType
	{
		get
		{
			return MoveType_;
		}
		set
		{
			MoveType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataAIPriorityTargetInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAIPriorityTargetInfo(ConfigDataAIPriorityTargetInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		AITargetFlag_ = _1.AITargetFlag_;
		FightLogicFlag_ = _1.FightLogicFlag_;
		Gender_ = _1.Gender_.Clone();
		ActorSign_ = _1.ActorSign_.Clone();
		Ethnic_ = _1.Ethnic_.Clone();
		Career_ = _1.Career_.Clone();
		Clique_ = _1.Clique_.Clone();
		MoveType_ = _1.MoveType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAIPriorityTargetInfo Clone()
	{
		return new ConfigDataAIPriorityTargetInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAIPriorityTargetInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAIPriorityTargetInfo _1)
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
		if (AITargetFlag != _1.AITargetFlag)
		{
			return false;
		}
		if (FightLogicFlag != _1.FightLogicFlag)
		{
			return false;
		}
		if (!Gender_.Equals(_1.Gender_))
		{
			return false;
		}
		if (!ActorSign_.Equals(_1.ActorSign_))
		{
			return false;
		}
		if (!Ethnic_.Equals(_1.Ethnic_))
		{
			return false;
		}
		if (!Career_.Equals(_1.Career_))
		{
			return false;
		}
		if (!Clique_.Equals(_1.Clique_))
		{
			return false;
		}
		if (MoveType != _1.MoveType)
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
		if (AITargetFlag != AITargetFlag.AITargetFlag_None)
		{
			num ^= AITargetFlag.GetHashCode();
		}
		if (FightLogicFlag != FightLogicFlag.FightLogicFlag_Unknow)
		{
			num ^= FightLogicFlag.GetHashCode();
		}
		num ^= Gender_.GetHashCode();
		num ^= ActorSign_.GetHashCode();
		num ^= Ethnic_.GetHashCode();
		num ^= Career_.GetHashCode();
		num ^= Clique_.GetHashCode();
		if (MoveType != 0)
		{
			num ^= MoveType.GetHashCode();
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
		if (AITargetFlag != AITargetFlag.AITargetFlag_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)AITargetFlag);
		}
		if (FightLogicFlag != FightLogicFlag.FightLogicFlag_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)FightLogicFlag);
		}
		Gender_.WriteTo(_1, _repeated_Gender_codec);
		ActorSign_.WriteTo(_1, _repeated_ActorSign_codec);
		Ethnic_.WriteTo(_1, _repeated_Ethnic_codec);
		Career_.WriteTo(_1, _repeated_Career_codec);
		Clique_.WriteTo(_1, _repeated_Clique_codec);
		if (MoveType != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(MoveType);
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
		if (AITargetFlag != AITargetFlag.AITargetFlag_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AITargetFlag);
		}
		if (FightLogicFlag != FightLogicFlag.FightLogicFlag_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FightLogicFlag);
		}
		num += Gender_.CalculateSize(_repeated_Gender_codec);
		num += ActorSign_.CalculateSize(_repeated_ActorSign_codec);
		num += Ethnic_.CalculateSize(_repeated_Ethnic_codec);
		num += Career_.CalculateSize(_repeated_Career_codec);
		num += Clique_.CalculateSize(_repeated_Clique_codec);
		if (MoveType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoveType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAIPriorityTargetInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.AITargetFlag != AITargetFlag.AITargetFlag_None)
		{
			AITargetFlag = _1.AITargetFlag;
		}
		if (_1.FightLogicFlag != FightLogicFlag.FightLogicFlag_Unknow)
		{
			FightLogicFlag = _1.FightLogicFlag;
		}
		if (Gender_ == CommonFields.DefaultActorGenders)
		{
			Gender_ = CommonFields.TempActorGenders;
			Gender_.Add(_1.Gender_);
			if (Gender_.Count != 0)
			{
				CommonFields.TempActorGenders = new RepeatedField<ActorGender>();
			}
			else
			{
				Gender_ = CommonFields.DefaultActorGenders;
			}
		}
		else
		{
			Gender_.Add(_1.Gender_);
		}
		if (ActorSign_ == CommonFields.DefaultActorSigns)
		{
			ActorSign_ = CommonFields.TempActorSigns;
			ActorSign_.Add(_1.ActorSign_);
			if (ActorSign_.Count != 0)
			{
				CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
			}
			else
			{
				ActorSign_ = CommonFields.DefaultActorSigns;
			}
		}
		else
		{
			ActorSign_.Add(_1.ActorSign_);
		}
		if (Ethnic_ == CommonFields.DefaultEthnicTypes)
		{
			Ethnic_ = CommonFields.TempEthnicTypes;
			Ethnic_.Add(_1.Ethnic_);
			if (Ethnic_.Count != 0)
			{
				CommonFields.TempEthnicTypes = new RepeatedField<EthnicType>();
			}
			else
			{
				Ethnic_ = CommonFields.DefaultEthnicTypes;
			}
		}
		else
		{
			Ethnic_.Add(_1.Ethnic_);
		}
		if (Career_ == CommonFields.DefaultCareerTypes)
		{
			Career_ = CommonFields.TempCareerTypes;
			Career_.Add(_1.Career_);
			if (Career_.Count != 0)
			{
				CommonFields.TempCareerTypes = new RepeatedField<CareerType>();
			}
			else
			{
				Career_ = CommonFields.DefaultCareerTypes;
			}
		}
		else
		{
			Career_.Add(_1.Career_);
		}
		if (Clique_ == CommonFields.DefaultCliqueTypes)
		{
			Clique_ = CommonFields.TempCliqueTypes;
			Clique_.Add(_1.Clique_);
			if (Clique_.Count != 0)
			{
				CommonFields.TempCliqueTypes = new RepeatedField<CliqueType>();
			}
			else
			{
				Clique_ = CommonFields.DefaultCliqueTypes;
			}
		}
		else
		{
			Clique_.Add(_1.Clique_);
		}
		if (_1.MoveType != 0)
		{
			MoveType = _1.MoveType;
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
				AITargetFlag_ = (AITargetFlag)_1.ReadEnum();
				break;
			case 32u:
				FightLogicFlag_ = (FightLogicFlag)_1.ReadEnum();
				break;
			case 40u:
			case 42u:
				if (Gender_ == CommonFields.DefaultActorGenders)
				{
					Gender_ = CommonFields.TempActorGenders;
					Gender_.AddEntriesFrom(_1, _repeated_Gender_codec);
					if (Gender_.Count != 0)
					{
						CommonFields.TempActorGenders = new RepeatedField<ActorGender>();
					}
					else
					{
						Gender_ = CommonFields.DefaultActorGenders;
					}
				}
				else
				{
					Gender_.AddEntriesFrom(_1, _repeated_Gender_codec);
				}
				break;
			case 48u:
			case 50u:
				if (ActorSign_ == CommonFields.DefaultActorSigns)
				{
					ActorSign_ = CommonFields.TempActorSigns;
					ActorSign_.AddEntriesFrom(_1, _repeated_ActorSign_codec);
					if (ActorSign_.Count != 0)
					{
						CommonFields.TempActorSigns = new RepeatedField<ActorSign>();
					}
					else
					{
						ActorSign_ = CommonFields.DefaultActorSigns;
					}
				}
				else
				{
					ActorSign_.AddEntriesFrom(_1, _repeated_ActorSign_codec);
				}
				break;
			case 56u:
			case 58u:
				if (Ethnic_ == CommonFields.DefaultEthnicTypes)
				{
					Ethnic_ = CommonFields.TempEthnicTypes;
					Ethnic_.AddEntriesFrom(_1, _repeated_Ethnic_codec);
					if (Ethnic_.Count != 0)
					{
						CommonFields.TempEthnicTypes = new RepeatedField<EthnicType>();
					}
					else
					{
						Ethnic_ = CommonFields.DefaultEthnicTypes;
					}
				}
				else
				{
					Ethnic_.AddEntriesFrom(_1, _repeated_Ethnic_codec);
				}
				break;
			case 64u:
			case 66u:
				if (Career_ == CommonFields.DefaultCareerTypes)
				{
					Career_ = CommonFields.TempCareerTypes;
					Career_.AddEntriesFrom(_1, _repeated_Career_codec);
					if (Career_.Count != 0)
					{
						CommonFields.TempCareerTypes = new RepeatedField<CareerType>();
					}
					else
					{
						Career_ = CommonFields.DefaultCareerTypes;
					}
				}
				else
				{
					Career_.AddEntriesFrom(_1, _repeated_Career_codec);
				}
				break;
			case 72u:
			case 74u:
				if (Clique_ == CommonFields.DefaultCliqueTypes)
				{
					Clique_ = CommonFields.TempCliqueTypes;
					Clique_.AddEntriesFrom(_1, _repeated_Clique_codec);
					if (Clique_.Count != 0)
					{
						CommonFields.TempCliqueTypes = new RepeatedField<CliqueType>();
					}
					else
					{
						Clique_ = CommonFields.DefaultCliqueTypes;
					}
				}
				else
				{
					Clique_.AddEntriesFrom(_1, _repeated_Clique_codec);
				}
				break;
			case 80u:
				MoveType = _1.ReadInt32();
				break;
			}
		}
	}
}
