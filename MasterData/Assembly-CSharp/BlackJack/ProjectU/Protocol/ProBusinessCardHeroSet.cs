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
	public ProBusinessCardHeroSet(ProBusinessCardHeroSet _1)
		: this()
	{
		HeroId_ = _1.HeroId_;
		Direction_ = _1.Direction_;
		Action_ = _1.Action_;
		PositionIndex_ = _1.PositionIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBusinessCardHeroSet Clone()
	{
		return new ProBusinessCardHeroSet(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBusinessCardHeroSet);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBusinessCardHeroSet _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (HeroId != _1.HeroId)
		{
			return false;
		}
		if (Direction != _1.Direction)
		{
			return false;
		}
		if (Action != _1.Action)
		{
			return false;
		}
		if (PositionIndex != _1.PositionIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (HeroId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(HeroId);
		}
		if (Direction != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Direction);
		}
		if (Action != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Action);
		}
		if (PositionIndex != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(PositionIndex);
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
	public void MergeFrom(ProBusinessCardHeroSet _1)
	{
		if (_1 != null)
		{
			if (_1.HeroId != 0)
			{
				HeroId = _1.HeroId;
			}
			if (_1.Direction != 0)
			{
				Direction = _1.Direction;
			}
			if (_1.Action != 0)
			{
				Action = _1.Action;
			}
			if (_1.PositionIndex != 0)
			{
				PositionIndex = _1.PositionIndex;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				HeroId = _1.ReadInt32();
				break;
			case 16u:
				Direction = _1.ReadInt32();
				break;
			case 24u:
				Action = _1.ReadInt32();
				break;
			case 32u:
				PositionIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
