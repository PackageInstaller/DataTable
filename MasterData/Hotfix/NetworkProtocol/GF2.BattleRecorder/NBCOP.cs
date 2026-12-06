using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace GF2.BattleRecorder;

public sealed class NBCOP : IMessage<NBCOP>, IMessage, IEquatable<NBCOP>, IDeepCloneable<NBCOP>, IBufferMessage
{
	public enum FieldOneofCase
	{
		None = 0,
		RoleAction = 1,
		EndRound = 2,
		AutoBattle = 3,
		TacticSkill = 4,
		TackticSubSkill = 5,
		NBCSystemBattleFinish = 6,
		SystemAutoCombatContinue = 7,
		SystemGM = 8,
		AIRoleAction = 9,
		RoleAutoEndRound = 10,
		EstimateRoleAction = 13,
		TriggerEasterEgg = 14,
		EmbattleRole = 15
	}

	private static readonly MessageParser<NBCOP> _parser = new MessageParser<NBCOP>(() => new NBCOP());

	private UnknownFieldSet _unknownFields;

	public const int RoleActionFieldNumber = 1;

	public const int EndRoundFieldNumber = 2;

	public const int AutoBattleFieldNumber = 3;

	public const int TacticSkillFieldNumber = 4;

	public const int TackticSubSkillFieldNumber = 5;

	public const int NBCSystemBattleFinishFieldNumber = 6;

	public const int SystemAutoCombatContinueFieldNumber = 7;

	public const int SystemGMFieldNumber = 8;

	public const int AIRoleActionFieldNumber = 9;

	public const int RoleAutoEndRoundFieldNumber = 10;

	public const int EstimateRoleActionFieldNumber = 13;

	public const int TriggerEasterEggFieldNumber = 14;

	public const int EmbattleRoleFieldNumber = 15;

	public const int DerivativeFieldNumber = 11;

	private bool derivative_;

	public const int RandomDatasFieldNumber = 12;

	private static readonly FieldCodec<FMPFMDFHMBD> _repeated_randomDatas_codec = FieldCodec.ForMessage(98u, FMPFMDFHMBD.IDHIIDONIOL);

	private readonly RepeatedField<FMPFMDFHMBD> randomDatas_ = new RepeatedField<FMPFMDFHMBD>();

	private object field_;

	private FieldOneofCase fieldCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NBCOP> Parser => _parser;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleCommandReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BMELDMHLCHM RoleAction
	{
		get
		{
			if (fieldCase_ != FieldOneofCase.RoleAction)
			{
				return null;
			}
			return (BMELDMHLCHM)field_;
		}
		set
		{
			field_ = value;
			fieldCase_ = ((value != null) ? FieldOneofCase.RoleAction : FieldOneofCase.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBPLGFGMFKN EndRound
	{
		get
		{
			if (fieldCase_ != FieldOneofCase.EndRound)
			{
				return null;
			}
			return (GBPLGFGMFKN)field_;
		}
		set
		{
			field_ = value;
			fieldCase_ = ((value != null) ? FieldOneofCase.EndRound : FieldOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LGCHCEBBIGL AutoBattle
	{
		get
		{
			if (fieldCase_ != FieldOneofCase.AutoBattle)
			{
				return null;
			}
			return (LGCHCEBBIGL)field_;
		}
		set
		{
			field_ = value;
			fieldCase_ = ((value != null) ? FieldOneofCase.AutoBattle : FieldOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DOBBOJEJLLB TacticSkill
	{
		get
		{
			if (fieldCase_ != FieldOneofCase.TacticSkill)
			{
				return null;
			}
			return (DOBBOJEJLLB)field_;
		}
		set
		{
			field_ = value;
			fieldCase_ = ((value != null) ? FieldOneofCase.TacticSkill : FieldOneofCase.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FBHKOCFHDDP TackticSubSkill
	{
		get
		{
			if (fieldCase_ != FieldOneofCase.TackticSubSkill)
			{
				return null;
			}
			return (FBHKOCFHDDP)field_;
		}
		set
		{
			field_ = value;
			fieldCase_ = ((value != null) ? FieldOneofCase.TackticSubSkill : FieldOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPKPPBEPBAI NBCSystemBattleFinish
	{
		get
		{
			if (fieldCase_ != FieldOneofCase.NBCSystemBattleFinish)
			{
				return null;
			}
			return (FPKPPBEPBAI)field_;
		}
		set
		{
			field_ = value;
			fieldCase_ = ((value != null) ? FieldOneofCase.NBCSystemBattleFinish : FieldOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IJEHAJFKJBB SystemAutoCombatContinue
	{
		get
		{
			if (fieldCase_ != FieldOneofCase.SystemAutoCombatContinue)
			{
				return null;
			}
			return (IJEHAJFKJBB)field_;
		}
		set
		{
			field_ = value;
			fieldCase_ = ((value != null) ? FieldOneofCase.SystemAutoCombatContinue : FieldOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OEAAAHNIPEH SystemGM
	{
		get
		{
			if (fieldCase_ != FieldOneofCase.SystemGM)
			{
				return null;
			}
			return (OEAAAHNIPEH)field_;
		}
		set
		{
			field_ = value;
			fieldCase_ = ((value != null) ? FieldOneofCase.SystemGM : FieldOneofCase.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HLGFAGJPJIK AIRoleAction
	{
		get
		{
			if (fieldCase_ != FieldOneofCase.AIRoleAction)
			{
				return null;
			}
			return (HLGFAGJPJIK)field_;
		}
		set
		{
			field_ = value;
			fieldCase_ = ((value != null) ? FieldOneofCase.AIRoleAction : FieldOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public COMBNNCGJBH RoleAutoEndRound
	{
		get
		{
			if (fieldCase_ != FieldOneofCase.RoleAutoEndRound)
			{
				return null;
			}
			return (COMBNNCGJBH)field_;
		}
		set
		{
			field_ = value;
			fieldCase_ = ((value != null) ? FieldOneofCase.RoleAutoEndRound : FieldOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OCLHLDECKLJ EstimateRoleAction
	{
		get
		{
			if (fieldCase_ != FieldOneofCase.EstimateRoleAction)
			{
				return null;
			}
			return (OCLHLDECKLJ)field_;
		}
		set
		{
			field_ = value;
			fieldCase_ = ((value != null) ? FieldOneofCase.EstimateRoleAction : FieldOneofCase.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public APAANHOBJHF TriggerEasterEgg
	{
		get
		{
			if (fieldCase_ != FieldOneofCase.TriggerEasterEgg)
			{
				return null;
			}
			return (APAANHOBJHF)field_;
		}
		set
		{
			field_ = value;
			fieldCase_ = ((value != null) ? FieldOneofCase.TriggerEasterEgg : FieldOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BGADGDFBFMC EmbattleRole
	{
		get
		{
			if (fieldCase_ != FieldOneofCase.EmbattleRole)
			{
				return null;
			}
			return (BGADGDFBFMC)field_;
		}
		set
		{
			field_ = value;
			fieldCase_ = ((value != null) ? FieldOneofCase.EmbattleRole : FieldOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Derivative
	{
		get
		{
			return derivative_;
		}
		set
		{
			derivative_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FMPFMDFHMBD> RandomDatas => randomDatas_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FieldOneofCase FieldCase => fieldCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBCOP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NBCOP(NBCOP other)
		: this()
	{
		derivative_ = other.derivative_;
		randomDatas_ = other.randomDatas_.Clone();
		switch (other.FieldCase)
		{
		case FieldOneofCase.RoleAction:
			RoleAction = other.RoleAction.Clone();
			break;
		case FieldOneofCase.EndRound:
			EndRound = other.EndRound.Clone();
			break;
		case FieldOneofCase.AutoBattle:
			AutoBattle = other.AutoBattle.Clone();
			break;
		case FieldOneofCase.TacticSkill:
			TacticSkill = other.TacticSkill.Clone();
			break;
		case FieldOneofCase.TackticSubSkill:
			TackticSubSkill = other.TackticSubSkill.Clone();
			break;
		case FieldOneofCase.NBCSystemBattleFinish:
			NBCSystemBattleFinish = other.NBCSystemBattleFinish.Clone();
			break;
		case FieldOneofCase.SystemAutoCombatContinue:
			SystemAutoCombatContinue = other.SystemAutoCombatContinue.Clone();
			break;
		case FieldOneofCase.SystemGM:
			SystemGM = other.SystemGM.Clone();
			break;
		case FieldOneofCase.AIRoleAction:
			AIRoleAction = other.AIRoleAction.Clone();
			break;
		case FieldOneofCase.RoleAutoEndRound:
			RoleAutoEndRound = other.RoleAutoEndRound.Clone();
			break;
		case FieldOneofCase.EstimateRoleAction:
			EstimateRoleAction = other.EstimateRoleAction.Clone();
			break;
		case FieldOneofCase.TriggerEasterEgg:
			TriggerEasterEgg = other.TriggerEasterEgg.Clone();
			break;
		case FieldOneofCase.EmbattleRole:
			EmbattleRole = other.EmbattleRole.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NBCOP Clone()
	{
		return new NBCOP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearField()
	{
		fieldCase_ = FieldOneofCase.None;
		field_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NBCOP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NBCOP other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(RoleAction, other.RoleAction))
		{
			return false;
		}
		if (!object.Equals(EndRound, other.EndRound))
		{
			return false;
		}
		if (!object.Equals(AutoBattle, other.AutoBattle))
		{
			return false;
		}
		if (!object.Equals(TacticSkill, other.TacticSkill))
		{
			return false;
		}
		if (!object.Equals(TackticSubSkill, other.TackticSubSkill))
		{
			return false;
		}
		if (!object.Equals(NBCSystemBattleFinish, other.NBCSystemBattleFinish))
		{
			return false;
		}
		if (!object.Equals(SystemAutoCombatContinue, other.SystemAutoCombatContinue))
		{
			return false;
		}
		if (!object.Equals(SystemGM, other.SystemGM))
		{
			return false;
		}
		if (!object.Equals(AIRoleAction, other.AIRoleAction))
		{
			return false;
		}
		if (!object.Equals(RoleAutoEndRound, other.RoleAutoEndRound))
		{
			return false;
		}
		if (!object.Equals(EstimateRoleAction, other.EstimateRoleAction))
		{
			return false;
		}
		if (!object.Equals(TriggerEasterEgg, other.TriggerEasterEgg))
		{
			return false;
		}
		if (!object.Equals(EmbattleRole, other.EmbattleRole))
		{
			return false;
		}
		if (Derivative != other.Derivative)
		{
			return false;
		}
		if (!randomDatas_.Equals(other.randomDatas_))
		{
			return false;
		}
		if (FieldCase != other.FieldCase)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (fieldCase_ == FieldOneofCase.RoleAction)
		{
			num ^= RoleAction.GetHashCode();
		}
		if (fieldCase_ == FieldOneofCase.EndRound)
		{
			num ^= EndRound.GetHashCode();
		}
		if (fieldCase_ == FieldOneofCase.AutoBattle)
		{
			num ^= AutoBattle.GetHashCode();
		}
		if (fieldCase_ == FieldOneofCase.TacticSkill)
		{
			num ^= TacticSkill.GetHashCode();
		}
		if (fieldCase_ == FieldOneofCase.TackticSubSkill)
		{
			num ^= TackticSubSkill.GetHashCode();
		}
		if (fieldCase_ == FieldOneofCase.NBCSystemBattleFinish)
		{
			num ^= NBCSystemBattleFinish.GetHashCode();
		}
		if (fieldCase_ == FieldOneofCase.SystemAutoCombatContinue)
		{
			num ^= SystemAutoCombatContinue.GetHashCode();
		}
		if (fieldCase_ == FieldOneofCase.SystemGM)
		{
			num ^= SystemGM.GetHashCode();
		}
		if (fieldCase_ == FieldOneofCase.AIRoleAction)
		{
			num ^= AIRoleAction.GetHashCode();
		}
		if (fieldCase_ == FieldOneofCase.RoleAutoEndRound)
		{
			num ^= RoleAutoEndRound.GetHashCode();
		}
		if (fieldCase_ == FieldOneofCase.EstimateRoleAction)
		{
			num ^= EstimateRoleAction.GetHashCode();
		}
		if (fieldCase_ == FieldOneofCase.TriggerEasterEgg)
		{
			num ^= TriggerEasterEgg.GetHashCode();
		}
		if (fieldCase_ == FieldOneofCase.EmbattleRole)
		{
			num ^= EmbattleRole.GetHashCode();
		}
		if (Derivative)
		{
			num ^= Derivative.GetHashCode();
		}
		num ^= randomDatas_.GetHashCode();
		num ^= (int)fieldCase_;
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (fieldCase_ == FieldOneofCase.RoleAction)
		{
			output.WriteRawTag(10);
			output.WriteMessage(RoleAction);
		}
		if (fieldCase_ == FieldOneofCase.EndRound)
		{
			output.WriteRawTag(18);
			output.WriteMessage(EndRound);
		}
		if (fieldCase_ == FieldOneofCase.AutoBattle)
		{
			output.WriteRawTag(26);
			output.WriteMessage(AutoBattle);
		}
		if (fieldCase_ == FieldOneofCase.TacticSkill)
		{
			output.WriteRawTag(34);
			output.WriteMessage(TacticSkill);
		}
		if (fieldCase_ == FieldOneofCase.TackticSubSkill)
		{
			output.WriteRawTag(42);
			output.WriteMessage(TackticSubSkill);
		}
		if (fieldCase_ == FieldOneofCase.NBCSystemBattleFinish)
		{
			output.WriteRawTag(50);
			output.WriteMessage(NBCSystemBattleFinish);
		}
		if (fieldCase_ == FieldOneofCase.SystemAutoCombatContinue)
		{
			output.WriteRawTag(58);
			output.WriteMessage(SystemAutoCombatContinue);
		}
		if (fieldCase_ == FieldOneofCase.SystemGM)
		{
			output.WriteRawTag(66);
			output.WriteMessage(SystemGM);
		}
		if (fieldCase_ == FieldOneofCase.AIRoleAction)
		{
			output.WriteRawTag(74);
			output.WriteMessage(AIRoleAction);
		}
		if (fieldCase_ == FieldOneofCase.RoleAutoEndRound)
		{
			output.WriteRawTag(82);
			output.WriteMessage(RoleAutoEndRound);
		}
		if (Derivative)
		{
			output.WriteRawTag(88);
			output.WriteBool(Derivative);
		}
		randomDatas_.WriteTo(ref output, _repeated_randomDatas_codec);
		if (fieldCase_ == FieldOneofCase.EstimateRoleAction)
		{
			output.WriteRawTag(106);
			output.WriteMessage(EstimateRoleAction);
		}
		if (fieldCase_ == FieldOneofCase.TriggerEasterEgg)
		{
			output.WriteRawTag(114);
			output.WriteMessage(TriggerEasterEgg);
		}
		if (fieldCase_ == FieldOneofCase.EmbattleRole)
		{
			output.WriteRawTag(122);
			output.WriteMessage(EmbattleRole);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (fieldCase_ == FieldOneofCase.RoleAction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RoleAction);
		}
		if (fieldCase_ == FieldOneofCase.EndRound)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EndRound);
		}
		if (fieldCase_ == FieldOneofCase.AutoBattle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AutoBattle);
		}
		if (fieldCase_ == FieldOneofCase.TacticSkill)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TacticSkill);
		}
		if (fieldCase_ == FieldOneofCase.TackticSubSkill)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TackticSubSkill);
		}
		if (fieldCase_ == FieldOneofCase.NBCSystemBattleFinish)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NBCSystemBattleFinish);
		}
		if (fieldCase_ == FieldOneofCase.SystemAutoCombatContinue)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SystemAutoCombatContinue);
		}
		if (fieldCase_ == FieldOneofCase.SystemGM)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SystemGM);
		}
		if (fieldCase_ == FieldOneofCase.AIRoleAction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AIRoleAction);
		}
		if (fieldCase_ == FieldOneofCase.RoleAutoEndRound)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RoleAutoEndRound);
		}
		if (fieldCase_ == FieldOneofCase.EstimateRoleAction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EstimateRoleAction);
		}
		if (fieldCase_ == FieldOneofCase.TriggerEasterEgg)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TriggerEasterEgg);
		}
		if (fieldCase_ == FieldOneofCase.EmbattleRole)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EmbattleRole);
		}
		if (Derivative)
		{
			num += 2;
		}
		num += randomDatas_.CalculateSize(_repeated_randomDatas_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NBCOP other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Derivative)
		{
			Derivative = other.Derivative;
		}
		randomDatas_.Add(other.randomDatas_);
		switch (other.FieldCase)
		{
		case FieldOneofCase.RoleAction:
			if (RoleAction == null)
			{
				RoleAction = new BMELDMHLCHM();
			}
			RoleAction.MergeFrom(other.RoleAction);
			break;
		case FieldOneofCase.EndRound:
			if (EndRound == null)
			{
				EndRound = new GBPLGFGMFKN();
			}
			EndRound.MergeFrom(other.EndRound);
			break;
		case FieldOneofCase.AutoBattle:
			if (AutoBattle == null)
			{
				AutoBattle = new LGCHCEBBIGL();
			}
			AutoBattle.MergeFrom(other.AutoBattle);
			break;
		case FieldOneofCase.TacticSkill:
			if (TacticSkill == null)
			{
				TacticSkill = new DOBBOJEJLLB();
			}
			TacticSkill.MergeFrom(other.TacticSkill);
			break;
		case FieldOneofCase.TackticSubSkill:
			if (TackticSubSkill == null)
			{
				TackticSubSkill = new FBHKOCFHDDP();
			}
			TackticSubSkill.MergeFrom(other.TackticSubSkill);
			break;
		case FieldOneofCase.NBCSystemBattleFinish:
			if (NBCSystemBattleFinish == null)
			{
				NBCSystemBattleFinish = new FPKPPBEPBAI();
			}
			NBCSystemBattleFinish.MergeFrom(other.NBCSystemBattleFinish);
			break;
		case FieldOneofCase.SystemAutoCombatContinue:
			if (SystemAutoCombatContinue == null)
			{
				SystemAutoCombatContinue = new IJEHAJFKJBB();
			}
			SystemAutoCombatContinue.MergeFrom(other.SystemAutoCombatContinue);
			break;
		case FieldOneofCase.SystemGM:
			if (SystemGM == null)
			{
				SystemGM = new OEAAAHNIPEH();
			}
			SystemGM.MergeFrom(other.SystemGM);
			break;
		case FieldOneofCase.AIRoleAction:
			if (AIRoleAction == null)
			{
				AIRoleAction = new HLGFAGJPJIK();
			}
			AIRoleAction.MergeFrom(other.AIRoleAction);
			break;
		case FieldOneofCase.RoleAutoEndRound:
			if (RoleAutoEndRound == null)
			{
				RoleAutoEndRound = new COMBNNCGJBH();
			}
			RoleAutoEndRound.MergeFrom(other.RoleAutoEndRound);
			break;
		case FieldOneofCase.EstimateRoleAction:
			if (EstimateRoleAction == null)
			{
				EstimateRoleAction = new OCLHLDECKLJ();
			}
			EstimateRoleAction.MergeFrom(other.EstimateRoleAction);
			break;
		case FieldOneofCase.TriggerEasterEgg:
			if (TriggerEasterEgg == null)
			{
				TriggerEasterEgg = new APAANHOBJHF();
			}
			TriggerEasterEgg.MergeFrom(other.TriggerEasterEgg);
			break;
		case FieldOneofCase.EmbattleRole:
			if (EmbattleRole == null)
			{
				EmbattleRole = new BGADGDFBFMC();
			}
			EmbattleRole.MergeFrom(other.EmbattleRole);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 10u:
			{
				BMELDMHLCHM bMELDMHLCHM = new BMELDMHLCHM();
				if (fieldCase_ == FieldOneofCase.RoleAction)
				{
					bMELDMHLCHM.MergeFrom(RoleAction);
				}
				input.ReadMessage(bMELDMHLCHM);
				RoleAction = bMELDMHLCHM;
				break;
			}
			case 18u:
			{
				GBPLGFGMFKN gBPLGFGMFKN = new GBPLGFGMFKN();
				if (fieldCase_ == FieldOneofCase.EndRound)
				{
					gBPLGFGMFKN.MergeFrom(EndRound);
				}
				input.ReadMessage(gBPLGFGMFKN);
				EndRound = gBPLGFGMFKN;
				break;
			}
			case 26u:
			{
				LGCHCEBBIGL lGCHCEBBIGL = new LGCHCEBBIGL();
				if (fieldCase_ == FieldOneofCase.AutoBattle)
				{
					lGCHCEBBIGL.MergeFrom(AutoBattle);
				}
				input.ReadMessage(lGCHCEBBIGL);
				AutoBattle = lGCHCEBBIGL;
				break;
			}
			case 34u:
			{
				DOBBOJEJLLB dOBBOJEJLLB = new DOBBOJEJLLB();
				if (fieldCase_ == FieldOneofCase.TacticSkill)
				{
					dOBBOJEJLLB.MergeFrom(TacticSkill);
				}
				input.ReadMessage(dOBBOJEJLLB);
				TacticSkill = dOBBOJEJLLB;
				break;
			}
			case 42u:
			{
				FBHKOCFHDDP fBHKOCFHDDP = new FBHKOCFHDDP();
				if (fieldCase_ == FieldOneofCase.TackticSubSkill)
				{
					fBHKOCFHDDP.MergeFrom(TackticSubSkill);
				}
				input.ReadMessage(fBHKOCFHDDP);
				TackticSubSkill = fBHKOCFHDDP;
				break;
			}
			case 50u:
			{
				FPKPPBEPBAI fPKPPBEPBAI = new FPKPPBEPBAI();
				if (fieldCase_ == FieldOneofCase.NBCSystemBattleFinish)
				{
					fPKPPBEPBAI.MergeFrom(NBCSystemBattleFinish);
				}
				input.ReadMessage(fPKPPBEPBAI);
				NBCSystemBattleFinish = fPKPPBEPBAI;
				break;
			}
			case 58u:
			{
				IJEHAJFKJBB iJEHAJFKJBB = new IJEHAJFKJBB();
				if (fieldCase_ == FieldOneofCase.SystemAutoCombatContinue)
				{
					iJEHAJFKJBB.MergeFrom(SystemAutoCombatContinue);
				}
				input.ReadMessage(iJEHAJFKJBB);
				SystemAutoCombatContinue = iJEHAJFKJBB;
				break;
			}
			case 66u:
			{
				OEAAAHNIPEH oEAAAHNIPEH = new OEAAAHNIPEH();
				if (fieldCase_ == FieldOneofCase.SystemGM)
				{
					oEAAAHNIPEH.MergeFrom(SystemGM);
				}
				input.ReadMessage(oEAAAHNIPEH);
				SystemGM = oEAAAHNIPEH;
				break;
			}
			case 74u:
			{
				HLGFAGJPJIK hLGFAGJPJIK = new HLGFAGJPJIK();
				if (fieldCase_ == FieldOneofCase.AIRoleAction)
				{
					hLGFAGJPJIK.MergeFrom(AIRoleAction);
				}
				input.ReadMessage(hLGFAGJPJIK);
				AIRoleAction = hLGFAGJPJIK;
				break;
			}
			case 82u:
			{
				COMBNNCGJBH cOMBNNCGJBH = new COMBNNCGJBH();
				if (fieldCase_ == FieldOneofCase.RoleAutoEndRound)
				{
					cOMBNNCGJBH.MergeFrom(RoleAutoEndRound);
				}
				input.ReadMessage(cOMBNNCGJBH);
				RoleAutoEndRound = cOMBNNCGJBH;
				break;
			}
			case 88u:
				Derivative = input.ReadBool();
				break;
			case 98u:
				randomDatas_.AddEntriesFrom(ref input, _repeated_randomDatas_codec);
				break;
			case 106u:
			{
				OCLHLDECKLJ oCLHLDECKLJ = new OCLHLDECKLJ();
				if (fieldCase_ == FieldOneofCase.EstimateRoleAction)
				{
					oCLHLDECKLJ.MergeFrom(EstimateRoleAction);
				}
				input.ReadMessage(oCLHLDECKLJ);
				EstimateRoleAction = oCLHLDECKLJ;
				break;
			}
			case 114u:
			{
				APAANHOBJHF aPAANHOBJHF = new APAANHOBJHF();
				if (fieldCase_ == FieldOneofCase.TriggerEasterEgg)
				{
					aPAANHOBJHF.MergeFrom(TriggerEasterEgg);
				}
				input.ReadMessage(aPAANHOBJHF);
				TriggerEasterEgg = aPAANHOBJHF;
				break;
			}
			case 122u:
			{
				BGADGDFBFMC bGADGDFBFMC = new BGADGDFBFMC();
				if (fieldCase_ == FieldOneofCase.EmbattleRole)
				{
					bGADGDFBFMC.MergeFrom(EmbattleRole);
				}
				input.ReadMessage(bGADGDFBFMC);
				EmbattleRole = bGADGDFBFMC;
				break;
			}
			}
		}
	}
}
