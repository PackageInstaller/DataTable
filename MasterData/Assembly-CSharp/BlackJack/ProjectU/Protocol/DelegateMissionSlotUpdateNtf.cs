using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DelegateMissionSlotUpdateNtf : IMessage<DelegateMissionSlotUpdateNtf>, IMessage, IEquatable<DelegateMissionSlotUpdateNtf>, IDeepCloneable<DelegateMissionSlotUpdateNtf>
{
	private static readonly MessageParser<DelegateMissionSlotUpdateNtf> _parser = new MessageParser<DelegateMissionSlotUpdateNtf>(() => new DelegateMissionSlotUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int SlotNumberFieldNumber = 1;

	private int SlotNumber_;

	[DebuggerNonUserCode]
	public static MessageParser<DelegateMissionSlotUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DelegateMissionReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SlotNumber
	{
		get
		{
			return SlotNumber_;
		}
		set
		{
			SlotNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DelegateMissionSlotUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public DelegateMissionSlotUpdateNtf(DelegateMissionSlotUpdateNtf p1)
		: this()
	{
		SlotNumber_ = p1.SlotNumber_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DelegateMissionSlotUpdateNtf Clone()
	{
		return new DelegateMissionSlotUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DelegateMissionSlotUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(DelegateMissionSlotUpdateNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SlotNumber != p1.SlotNumber)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SlotNumber != 0)
		{
			num ^= SlotNumber.GetHashCode();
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
		if (SlotNumber != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SlotNumber);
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
		if (SlotNumber != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotNumber);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DelegateMissionSlotUpdateNtf p1)
	{
		if (p1 != null)
		{
			if (p1.SlotNumber != 0)
			{
				SlotNumber = p1.SlotNumber;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				SlotNumber = p1.ReadInt32();
			}
		}
	}
}
