using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class RelationForSkillBatchChange : IMessage<RelationForSkillBatchChange>, IMessage, IEquatable<RelationForSkillBatchChange>, IDeepCloneable<RelationForSkillBatchChange>
{
	private static readonly MessageParser<RelationForSkillBatchChange> _parser = new MessageParser<RelationForSkillBatchChange>(() => new RelationForSkillBatchChange());

	private UnknownFieldSet _unknownFields;

	public const int SkillIdFromFieldNumber = 1;

	private int SkillIdFrom_;

	public const int SkillIdToFieldNumber = 2;

	private int SkillIdTo_;

	[DebuggerNonUserCode]
	public static MessageParser<RelationForSkillBatchChange> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(172);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SkillIdFrom
	{
		get
		{
			return SkillIdFrom_;
		}
		set
		{
			SkillIdFrom_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillIdTo
	{
		get
		{
			return SkillIdTo_;
		}
		set
		{
			SkillIdTo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RelationForSkillBatchChange()
	{
	}

	[DebuggerNonUserCode]
	public RelationForSkillBatchChange(RelationForSkillBatchChange _1)
		: this()
	{
		SkillIdFrom_ = _1.SkillIdFrom_;
		SkillIdTo_ = _1.SkillIdTo_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RelationForSkillBatchChange Clone()
	{
		return new RelationForSkillBatchChange(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RelationForSkillBatchChange);
	}

	[DebuggerNonUserCode]
	public bool Equals(RelationForSkillBatchChange _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SkillIdFrom != _1.SkillIdFrom)
		{
			return false;
		}
		if (SkillIdTo != _1.SkillIdTo)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SkillIdFrom != 0)
		{
			num ^= SkillIdFrom.GetHashCode();
		}
		if (SkillIdTo != 0)
		{
			num ^= SkillIdTo.GetHashCode();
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
		if (SkillIdFrom != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SkillIdFrom);
		}
		if (SkillIdTo != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SkillIdTo);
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
		if (SkillIdFrom != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillIdFrom);
		}
		if (SkillIdTo != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillIdTo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RelationForSkillBatchChange _1)
	{
		if (_1 != null)
		{
			if (_1.SkillIdFrom != 0)
			{
				SkillIdFrom = _1.SkillIdFrom;
			}
			if (_1.SkillIdTo != 0)
			{
				SkillIdTo = _1.SkillIdTo;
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
				SkillIdFrom = _1.ReadInt32();
				break;
			case 16u:
				SkillIdTo = _1.ReadInt32();
				break;
			}
		}
	}
}
