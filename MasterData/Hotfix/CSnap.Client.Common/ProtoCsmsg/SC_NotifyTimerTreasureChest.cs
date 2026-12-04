using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyTimerTreasureChest : IMessage<SC_NotifyTimerTreasureChest>, IMessage, IEquatable<SC_NotifyTimerTreasureChest>, IDeepCloneable<SC_NotifyTimerTreasureChest>
{
	private static readonly MessageParser<SC_NotifyTimerTreasureChest> _parser = new MessageParser<SC_NotifyTimerTreasureChest>(() => new SC_NotifyTimerTreasureChest());

	private UnknownFieldSet _unknownFields;

	public const int TimeTreasureChestSlotListFieldNumber = 1;

	private TimeTreasureChestSlotList timeTreasureChestSlotList_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyTimerTreasureChest> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TreasureChestReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public TimeTreasureChestSlotList TimeTreasureChestSlotList
	{
		get
		{
			return timeTreasureChestSlotList_;
		}
		set
		{
			timeTreasureChestSlotList_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_NotifyTimerTreasureChest()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyTimerTreasureChest(SC_NotifyTimerTreasureChest other)
		: this()
	{
		timeTreasureChestSlotList_ = ((other.timeTreasureChestSlotList_ != null) ? other.timeTreasureChestSlotList_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyTimerTreasureChest Clone()
	{
		return new SC_NotifyTimerTreasureChest(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyTimerTreasureChest);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyTimerTreasureChest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(TimeTreasureChestSlotList, other.TimeTreasureChestSlotList))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (timeTreasureChestSlotList_ != null)
		{
			num ^= TimeTreasureChestSlotList.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (timeTreasureChestSlotList_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(TimeTreasureChestSlotList);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (timeTreasureChestSlotList_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TimeTreasureChestSlotList);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyTimerTreasureChest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.timeTreasureChestSlotList_ != null)
		{
			if (timeTreasureChestSlotList_ == null)
			{
				TimeTreasureChestSlotList = new TimeTreasureChestSlotList();
			}
			TimeTreasureChestSlotList.MergeFrom(other.TimeTreasureChestSlotList);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				continue;
			}
			if (timeTreasureChestSlotList_ == null)
			{
				TimeTreasureChestSlotList = new TimeTreasureChestSlotList();
			}
			input.ReadMessage(TimeTreasureChestSlotList);
		}
	}
}
