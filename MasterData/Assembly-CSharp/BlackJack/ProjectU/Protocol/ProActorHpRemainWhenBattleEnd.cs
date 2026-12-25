using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProActorHpRemainWhenBattleEnd : IMessage<ProActorHpRemainWhenBattleEnd>, IMessage, IEquatable<ProActorHpRemainWhenBattleEnd>, IDeepCloneable<ProActorHpRemainWhenBattleEnd>
{
	private static readonly MessageParser<ProActorHpRemainWhenBattleEnd> _parser = new MessageParser<ProActorHpRemainWhenBattleEnd>(() => new ProActorHpRemainWhenBattleEnd());

	private UnknownFieldSet _unknownFields;

	public const int ActorIdFieldNumber = 1;

	private int ActorId_;

	public const int CharIdFieldNumber = 2;

	private int CharId_;

	public const int HpRemainPercentFieldNumber = 3;

	private int HpRemainPercent_;

	public const int SourceTypeFieldNumber = 4;

	private int SourceType_;

	public const int BattleTeamTypeFieldNumber = 5;

	private int BattleTeamType_;

	public const int HpRemainValueFieldNumber = 6;

	private int HpRemainValue_;

	[DebuggerNonUserCode]
	public static MessageParser<ProActorHpRemainWhenBattleEnd> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(187);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActorId
	{
		get
		{
			return ActorId_;
		}
		set
		{
			ActorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HpRemainPercent
	{
		get
		{
			return HpRemainPercent_;
		}
		set
		{
			HpRemainPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SourceType
	{
		get
		{
			return SourceType_;
		}
		set
		{
			SourceType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleTeamType
	{
		get
		{
			return BattleTeamType_;
		}
		set
		{
			BattleTeamType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HpRemainValue
	{
		get
		{
			return HpRemainValue_;
		}
		set
		{
			HpRemainValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProActorHpRemainWhenBattleEnd()
	{
	}

	[DebuggerNonUserCode]
	public ProActorHpRemainWhenBattleEnd(ProActorHpRemainWhenBattleEnd p1)
		: this()
	{
		ActorId_ = p1.ActorId_;
		CharId_ = p1.CharId_;
		HpRemainPercent_ = p1.HpRemainPercent_;
		SourceType_ = p1.SourceType_;
		BattleTeamType_ = p1.BattleTeamType_;
		HpRemainValue_ = p1.HpRemainValue_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProActorHpRemainWhenBattleEnd Clone()
	{
		return new ProActorHpRemainWhenBattleEnd(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProActorHpRemainWhenBattleEnd);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProActorHpRemainWhenBattleEnd p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActorId != p1.ActorId)
		{
			return false;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (HpRemainPercent != p1.HpRemainPercent)
		{
			return false;
		}
		if (SourceType != p1.SourceType)
		{
			return false;
		}
		if (BattleTeamType != p1.BattleTeamType)
		{
			return false;
		}
		if (HpRemainValue != p1.HpRemainValue)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActorId != 0)
		{
			num ^= ActorId.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (HpRemainPercent != 0)
		{
			num ^= HpRemainPercent.GetHashCode();
		}
		if (SourceType != 0)
		{
			num ^= SourceType.GetHashCode();
		}
		if (BattleTeamType != 0)
		{
			num ^= BattleTeamType.GetHashCode();
		}
		if (HpRemainValue != 0)
		{
			num ^= HpRemainValue.GetHashCode();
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
		if (ActorId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ActorId);
		}
		if (CharId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CharId);
		}
		if (HpRemainPercent != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(HpRemainPercent);
		}
		if (SourceType != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SourceType);
		}
		if (BattleTeamType != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BattleTeamType);
		}
		if (HpRemainValue != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(HpRemainValue);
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
		if (ActorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorId);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (HpRemainPercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HpRemainPercent);
		}
		if (SourceType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SourceType);
		}
		if (BattleTeamType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleTeamType);
		}
		if (HpRemainValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HpRemainValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProActorHpRemainWhenBattleEnd p1)
	{
		if (p1 != null)
		{
			if (p1.ActorId != 0)
			{
				ActorId = p1.ActorId;
			}
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.HpRemainPercent != 0)
			{
				HpRemainPercent = p1.HpRemainPercent;
			}
			if (p1.SourceType != 0)
			{
				SourceType = p1.SourceType;
			}
			if (p1.BattleTeamType != 0)
			{
				BattleTeamType = p1.BattleTeamType;
			}
			if (p1.HpRemainValue != 0)
			{
				HpRemainValue = p1.HpRemainValue;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				ActorId = p1.ReadInt32();
				break;
			case 16u:
				CharId = p1.ReadInt32();
				break;
			case 24u:
				HpRemainPercent = p1.ReadInt32();
				break;
			case 32u:
				SourceType = p1.ReadInt32();
				break;
			case 40u:
				BattleTeamType = p1.ReadInt32();
				break;
			case 48u:
				HpRemainValue = p1.ReadInt32();
				break;
			}
		}
	}
}
