using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandCardPlayCard : IMessage<ProRawBattleCommandCardPlayCard>, IMessage, IEquatable<ProRawBattleCommandCardPlayCard>, IDeepCloneable<ProRawBattleCommandCardPlayCard>
{
	private static readonly MessageParser<ProRawBattleCommandCardPlayCard> _parser = new MessageParser<ProRawBattleCommandCardPlayCard>(() => new ProRawBattleCommandCardPlayCard());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int Param1FieldNumber = 2;

	private ProGrid2D Param1_;

	public const int Param2FieldNumber = 3;

	private ProGrid2D Param2_;

	public const int CardInstanceIdFieldNumber = 4;

	private int CardInstanceId_;

	public const int FightStepFieldNumber = 5;

	private int FightStep_;

	public const int ExtraIntParamFieldNumber = 6;

	private int ExtraIntParam_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandCardPlayCard> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(32);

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
	public int CardInstanceId
	{
		get
		{
			return CardInstanceId_;
		}
		set
		{
			CardInstanceId_ = value;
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
	public ProRawBattleCommandCardPlayCard()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandCardPlayCard(ProRawBattleCommandCardPlayCard p1)
		: this()
	{
		ControllerId_ = p1.ControllerId_;
		Param1_ = ((p1.Param1_ != null) ? p1.Param1_.Clone() : null);
		Param2_ = ((p1.Param2_ != null) ? p1.Param2_.Clone() : null);
		CardInstanceId_ = p1.CardInstanceId_;
		FightStep_ = p1.FightStep_;
		ExtraIntParam_ = p1.ExtraIntParam_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandCardPlayCard Clone()
	{
		return new ProRawBattleCommandCardPlayCard(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRawBattleCommandCardPlayCard);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandCardPlayCard p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ControllerId != p1.ControllerId)
		{
			return false;
		}
		if (!object.Equals(Param1, p1.Param1))
		{
			return false;
		}
		if (!object.Equals(Param2, p1.Param2))
		{
			return false;
		}
		if (CardInstanceId != p1.CardInstanceId)
		{
			return false;
		}
		if (FightStep != p1.FightStep)
		{
			return false;
		}
		if (ExtraIntParam != p1.ExtraIntParam)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
		if (CardInstanceId != 0)
		{
			num ^= CardInstanceId.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ControllerId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ControllerId);
		}
		if (Param1_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(Param1);
		}
		if (Param2_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(Param2);
		}
		if (CardInstanceId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CardInstanceId);
		}
		if (FightStep != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FightStep);
		}
		if (ExtraIntParam != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ExtraIntParam);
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
		if (CardInstanceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardInstanceId);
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
	public void MergeFrom(ProRawBattleCommandCardPlayCard p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ControllerId != 0)
		{
			ControllerId = p1.ControllerId;
		}
		if (p1.Param1_ != null)
		{
			if (Param1_ == null)
			{
				Param1_ = new ProGrid2D();
			}
			Param1.MergeFrom(p1.Param1);
		}
		if (p1.Param2_ != null)
		{
			if (Param2_ == null)
			{
				Param2_ = new ProGrid2D();
			}
			Param2.MergeFrom(p1.Param2);
		}
		if (p1.CardInstanceId != 0)
		{
			CardInstanceId = p1.CardInstanceId;
		}
		if (p1.FightStep != 0)
		{
			FightStep = p1.FightStep;
		}
		if (p1.ExtraIntParam != 0)
		{
			ExtraIntParam = p1.ExtraIntParam;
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
			case 8u:
				ControllerId = p1.ReadInt32();
				break;
			case 18u:
				if (Param1_ == null)
				{
					Param1_ = new ProGrid2D();
				}
				p1.ReadMessage(Param1_);
				break;
			case 26u:
				if (Param2_ == null)
				{
					Param2_ = new ProGrid2D();
				}
				p1.ReadMessage(Param2_);
				break;
			case 32u:
				CardInstanceId = p1.ReadInt32();
				break;
			case 40u:
				FightStep = p1.ReadInt32();
				break;
			case 48u:
				ExtraIntParam = p1.ReadInt32();
				break;
			}
		}
	}
}
