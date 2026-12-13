using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ClimbTowerAdjustTreasureCardCount : IMessage<ClimbTowerAdjustTreasureCardCount>, IMessage, IEquatable<ClimbTowerAdjustTreasureCardCount>, IDeepCloneable<ClimbTowerAdjustTreasureCardCount>
{
	private static readonly MessageParser<ClimbTowerAdjustTreasureCardCount> _parser = new MessageParser<ClimbTowerAdjustTreasureCardCount>(() => new ClimbTowerAdjustTreasureCardCount());

	private UnknownFieldSet _unknownFields;

	public const int EventIdFieldNumber = 1;

	private int EventId_;

	public const int AddCountFieldNumber = 2;

	private int AddCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ClimbTowerAdjustTreasureCardCount> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(47);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EventId
	{
		get
		{
			return EventId_;
		}
		set
		{
			EventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AddCount
	{
		get
		{
			return AddCount_;
		}
		set
		{
			AddCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ClimbTowerAdjustTreasureCardCount()
	{
	}

	[DebuggerNonUserCode]
	public ClimbTowerAdjustTreasureCardCount(ClimbTowerAdjustTreasureCardCount _1)
		: this()
	{
		EventId_ = _1.EventId_;
		AddCount_ = _1.AddCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerAdjustTreasureCardCount Clone()
	{
		return new ClimbTowerAdjustTreasureCardCount(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ClimbTowerAdjustTreasureCardCount);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerAdjustTreasureCardCount _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EventId != _1.EventId)
		{
			return false;
		}
		if (AddCount != _1.AddCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (AddCount != 0)
		{
			num ^= AddCount.GetHashCode();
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
		if (EventId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EventId);
		}
		if (AddCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(AddCount);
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
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (AddCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AddCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ClimbTowerAdjustTreasureCardCount _1)
	{
		if (_1 != null)
		{
			if (_1.EventId != 0)
			{
				EventId = _1.EventId;
			}
			if (_1.AddCount != 0)
			{
				AddCount = _1.AddCount;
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
				EventId = _1.ReadInt32();
				break;
			case 16u:
				AddCount = _1.ReadInt32();
				break;
			}
		}
	}
}
