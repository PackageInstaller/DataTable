using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBusinessCardHeroSet : IMessage<ProBusinessCardHeroSet>, IMessage, IEquatable<ProBusinessCardHeroSet>, IDeepCloneable<ProBusinessCardHeroSet>
{
	private static readonly MessageParser<ProBusinessCardHeroSet> _parser = new MessageParser<ProBusinessCardHeroSet>(() => new ProBusinessCardHeroSet());

	private UnknownFieldSet _unknownFields;

	public const int HeroIdFieldNumber = 1;

	private int HeroId_;

	public const int DirectionFieldNumber = 2;

	private int Direction_;

	public const int ActionFieldNumber = 3;

	private int Action_;

	public const int PositionIndexFieldNumber = 4;

	private int PositionIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBusinessCardHeroSet> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(87);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int HeroId
	{
		get
		{
			return HeroId_;
		}
		set
		{
			HeroId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Direction
	{
		get
		{
			return Direction_;
		}
		set
		{
			Direction_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Action
	{
		get
		{
			return Action_;
		}
		set
		{
			Action_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PositionIndex
	{
		get
		{
			return PositionIndex_;
		}
		set
		{
			PositionIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBusinessCardHeroSet()
	{
	}

	[DebuggerNonUserCode]
	public ProBusinessCardHeroSet(ProBusinessCardHeroSet p1)
		: this()
	{
		HeroId_ = p1.HeroId_;
		Direction_ = p1.Direction_;
		Action_ = p1.Action_;
		PositionIndex_ = p1.PositionIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBusinessCardHeroSet Clone()
	{
		return new ProBusinessCardHeroSet(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBusinessCardHeroSet);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBusinessCardHeroSet p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (HeroId != p1.HeroId)
		{
			return false;
		}
		if (Direction != p1.Direction)
		{
			return false;
		}
		if (Action != p1.Action)
		{
			return false;
		}
		if (PositionIndex != p1.PositionIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HeroId != 0)
		{
			num ^= HeroId.GetHashCode();
		}
		if (Direction != 0)
		{
			num ^= Direction.GetHashCode();
		}
		if (Action != 0)
		{
			num ^= Action.GetHashCode();
		}
		if (PositionIndex != 0)
		{
			num ^= PositionIndex.GetHashCode();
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
		if (HeroId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(HeroId);
		}
		if (Direction != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Direction);
		}
		if (Action != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Action);
		}
		if (PositionIndex != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(PositionIndex);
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
		if (HeroId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeroId);
		}
		if (Direction != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Direction);
		}
		if (Action != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Action);
		}
		if (PositionIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PositionIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBusinessCardHeroSet p1)
	{
		if (p1 != null)
		{
			if (p1.HeroId != 0)
			{
				HeroId = p1.HeroId;
			}
			if (p1.Direction != 0)
			{
				Direction = p1.Direction;
			}
			if (p1.Action != 0)
			{
				Action = p1.Action;
			}
			if (p1.PositionIndex != 0)
			{
				PositionIndex = p1.PositionIndex;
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
				HeroId = p1.ReadInt32();
				break;
			case 16u:
				Direction = p1.ReadInt32();
				break;
			case 24u:
				Action = p1.ReadInt32();
				break;
			case 32u:
				PositionIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
