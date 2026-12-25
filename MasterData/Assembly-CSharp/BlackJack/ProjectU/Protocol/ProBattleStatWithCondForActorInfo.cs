using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleStatWithCondForActorInfo : IMessage<ProBattleStatWithCondForActorInfo>, IMessage, IEquatable<ProBattleStatWithCondForActorInfo>, IDeepCloneable<ProBattleStatWithCondForActorInfo>
{
	private static readonly MessageParser<ProBattleStatWithCondForActorInfo> _parser = new MessageParser<ProBattleStatWithCondForActorInfo>(() => new ProBattleStatWithCondForActorInfo());

	private UnknownFieldSet _unknownFields;

	public const int CondIdFieldNumber = 1;

	private int CondId_;

	public const int CharacterIdFieldNumber = 2;

	private int CharacterId_;

	public const int ActorIdFieldNumber = 3;

	private int ActorId_;

	public const int TurnFieldNumber = 4;

	private int Turn_;

	public const int LocationFieldNumber = 5;

	private int Location_;

	public const int FacilitieStateFieldNumber = 6;

	private int FacilitieState_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleStatWithCondForActorInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(193);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CondId
	{
		get
		{
			return CondId_;
		}
		set
		{
			CondId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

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
	public int Turn
	{
		get
		{
			return Turn_;
		}
		set
		{
			Turn_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Location
	{
		get
		{
			return Location_;
		}
		set
		{
			Location_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FacilitieState
	{
		get
		{
			return FacilitieState_;
		}
		set
		{
			FacilitieState_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleStatWithCondForActorInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleStatWithCondForActorInfo(ProBattleStatWithCondForActorInfo p1)
		: this()
	{
		CondId_ = p1.CondId_;
		CharacterId_ = p1.CharacterId_;
		ActorId_ = p1.ActorId_;
		Turn_ = p1.Turn_;
		Location_ = p1.Location_;
		FacilitieState_ = p1.FacilitieState_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleStatWithCondForActorInfo Clone()
	{
		return new ProBattleStatWithCondForActorInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBattleStatWithCondForActorInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleStatWithCondForActorInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CondId != p1.CondId)
		{
			return false;
		}
		if (CharacterId != p1.CharacterId)
		{
			return false;
		}
		if (ActorId != p1.ActorId)
		{
			return false;
		}
		if (Turn != p1.Turn)
		{
			return false;
		}
		if (Location != p1.Location)
		{
			return false;
		}
		if (FacilitieState != p1.FacilitieState)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CondId != 0)
		{
			num ^= CondId.GetHashCode();
		}
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (ActorId != 0)
		{
			num ^= ActorId.GetHashCode();
		}
		if (Turn != 0)
		{
			num ^= Turn.GetHashCode();
		}
		if (Location != 0)
		{
			num ^= Location.GetHashCode();
		}
		if (FacilitieState != 0)
		{
			num ^= FacilitieState.GetHashCode();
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
		if (CondId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CondId);
		}
		if (CharacterId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CharacterId);
		}
		if (ActorId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ActorId);
		}
		if (Turn != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Turn);
		}
		if (Location != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Location);
		}
		if (FacilitieState != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(FacilitieState);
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
		if (CondId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CondId);
		}
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (ActorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorId);
		}
		if (Turn != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Turn);
		}
		if (Location != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Location);
		}
		if (FacilitieState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FacilitieState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleStatWithCondForActorInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CondId != 0)
			{
				CondId = p1.CondId;
			}
			if (p1.CharacterId != 0)
			{
				CharacterId = p1.CharacterId;
			}
			if (p1.ActorId != 0)
			{
				ActorId = p1.ActorId;
			}
			if (p1.Turn != 0)
			{
				Turn = p1.Turn;
			}
			if (p1.Location != 0)
			{
				Location = p1.Location;
			}
			if (p1.FacilitieState != 0)
			{
				FacilitieState = p1.FacilitieState;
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
				CondId = p1.ReadInt32();
				break;
			case 16u:
				CharacterId = p1.ReadInt32();
				break;
			case 24u:
				ActorId = p1.ReadInt32();
				break;
			case 32u:
				Turn = p1.ReadInt32();
				break;
			case 40u:
				Location = p1.ReadInt32();
				break;
			case 48u:
				FacilitieState = p1.ReadInt32();
				break;
			}
		}
	}
}
