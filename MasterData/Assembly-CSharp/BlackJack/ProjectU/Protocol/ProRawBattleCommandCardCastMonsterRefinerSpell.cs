using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandCardCastMonsterRefinerSpell : IMessage<ProRawBattleCommandCardCastMonsterRefinerSpell>, IMessage, IEquatable<ProRawBattleCommandCardCastMonsterRefinerSpell>, IDeepCloneable<ProRawBattleCommandCardCastMonsterRefinerSpell>
{
	private static readonly MessageParser<ProRawBattleCommandCardCastMonsterRefinerSpell> _parser = new MessageParser<ProRawBattleCommandCardCastMonsterRefinerSpell>(() => new ProRawBattleCommandCardCastMonsterRefinerSpell());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int Param1FieldNumber = 3;

	private ProGrid2D Param1_;

	public const int Param2FieldNumber = 4;

	private ProGrid2D Param2_;

	public const int FightStepFieldNumber = 5;

	private int FightStep_;

	public const int ExtraIntParamFieldNumber = 6;

	private int ExtraIntParam_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandCardCastMonsterRefinerSpell> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(34);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ControllerId
	{
		get
		{
			return ControllerId_;
		}
		set
		{
			ControllerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGrid2D Param1
	{
		get
		{
			return Param1_;
		}
		set
		{
			Param1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGrid2D Param2
	{
		get
		{
			return Param2_;
		}
		set
		{
			Param2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FightStep
	{
		get
		{
			return FightStep_;
		}
		set
		{
			FightStep_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExtraIntParam
	{
		get
		{
			return ExtraIntParam_;
		}
		set
		{
			ExtraIntParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandCardCastMonsterRefinerSpell()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandCardCastMonsterRefinerSpell(ProRawBattleCommandCardCastMonsterRefinerSpell _1)
		: this()
	{
		ControllerId_ = _1.ControllerId_;
		Param1_ = ((_1.Param1_ != null) ? _1.Param1_.Clone() : null);
		Param2_ = ((_1.Param2_ != null) ? _1.Param2_.Clone() : null);
		FightStep_ = _1.FightStep_;
		ExtraIntParam_ = _1.ExtraIntParam_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandCardCastMonsterRefinerSpell Clone()
	{
		return new ProRawBattleCommandCardCastMonsterRefinerSpell(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRawBattleCommandCardCastMonsterRefinerSpell);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandCardCastMonsterRefinerSpell _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ControllerId != _1.ControllerId)
		{
			return false;
		}
		if (!object.Equals(Param1, _1.Param1))
		{
			return false;
		}
		if (!object.Equals(Param2, _1.Param2))
		{
			return false;
		}
		if (FightStep != _1.FightStep)
		{
			return false;
		}
		if (ExtraIntParam != _1.ExtraIntParam)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ControllerId != 0)
		{
			num ^= ControllerId.GetHashCode();
		}
		if (Param1_ != null)
		{
			num ^= Param1.GetHashCode();
		}
		if (Param2_ != null)
		{
			num ^= Param2.GetHashCode();
		}
		if (FightStep != 0)
		{
			num ^= FightStep.GetHashCode();
		}
		if (ExtraIntParam != 0)
		{
			num ^= ExtraIntParam.GetHashCode();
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
		if (ControllerId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ControllerId);
		}
		if (Param1_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(Param1);
		}
		if (Param2_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(Param2);
		}
		if (FightStep != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(FightStep);
		}
		if (ExtraIntParam != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ExtraIntParam);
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
		if (ControllerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControllerId);
		}
		if (Param1_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Param1);
		}
		if (Param2_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Param2);
		}
		if (FightStep != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FightStep);
		}
		if (ExtraIntParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraIntParam);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRawBattleCommandCardCastMonsterRefinerSpell _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ControllerId != 0)
		{
			ControllerId = _1.ControllerId;
		}
		if (_1.Param1_ != null)
		{
			if (Param1_ == null)
			{
				Param1_ = new ProGrid2D();
			}
			Param1.MergeFrom(_1.Param1);
		}
		if (_1.Param2_ != null)
		{
			if (Param2_ == null)
			{
				Param2_ = new ProGrid2D();
			}
			Param2.MergeFrom(_1.Param2);
		}
		if (_1.FightStep != 0)
		{
			FightStep = _1.FightStep;
		}
		if (_1.ExtraIntParam != 0)
		{
			ExtraIntParam = _1.ExtraIntParam;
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
			case 8u:
				ControllerId = _1.ReadInt32();
				break;
			case 26u:
				if (Param1_ == null)
				{
					Param1_ = new ProGrid2D();
				}
				_1.ReadMessage(Param1_);
				break;
			case 34u:
				if (Param2_ == null)
				{
					Param2_ = new ProGrid2D();
				}
				_1.ReadMessage(Param2_);
				break;
			case 40u:
				FightStep = _1.ReadInt32();
				break;
			case 48u:
				ExtraIntParam = _1.ReadInt32();
				break;
			}
		}
	}
}
