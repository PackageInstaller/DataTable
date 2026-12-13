using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ClimbTowerActorUnlockCondition : IMessage<ClimbTowerActorUnlockCondition>, IMessage, IEquatable<ClimbTowerActorUnlockCondition>, IDeepCloneable<ClimbTowerActorUnlockCondition>
{
	private static readonly MessageParser<ClimbTowerActorUnlockCondition> _parser = new MessageParser<ClimbTowerActorUnlockCondition>(() => new ClimbTowerActorUnlockCondition());

	private UnknownFieldSet _unknownFields;

	public const int ActorIdFieldNumber = 1;

	private int ActorId_;

	public const int FinishCountFieldNumber = 2;

	private int FinishCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ClimbTowerActorUnlockCondition> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(46);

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
	public int FinishCount
	{
		get
		{
			return FinishCount_;
		}
		set
		{
			FinishCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ClimbTowerActorUnlockCondition()
	{
	}

	[DebuggerNonUserCode]
	public ClimbTowerActorUnlockCondition(ClimbTowerActorUnlockCondition _1)
		: this()
	{
		ActorId_ = _1.ActorId_;
		FinishCount_ = _1.FinishCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerActorUnlockCondition Clone()
	{
		return new ClimbTowerActorUnlockCondition(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ClimbTowerActorUnlockCondition);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerActorUnlockCondition _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ActorId != _1.ActorId)
		{
			return false;
		}
		if (FinishCount != _1.FinishCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActorId != 0)
		{
			num ^= ActorId.GetHashCode();
		}
		if (FinishCount != 0)
		{
			num ^= FinishCount.GetHashCode();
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
		if (ActorId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ActorId);
		}
		if (FinishCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(FinishCount);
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
		if (ActorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorId);
		}
		if (FinishCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FinishCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ClimbTowerActorUnlockCondition _1)
	{
		if (_1 != null)
		{
			if (_1.ActorId != 0)
			{
				ActorId = _1.ActorId;
			}
			if (_1.FinishCount != 0)
			{
				FinishCount = _1.FinishCount;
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
				ActorId = _1.ReadInt32();
				break;
			case 16u:
				FinishCount = _1.ReadInt32();
				break;
			}
		}
	}
}
