using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFaBaoForgeSlotInfo : IMessage<ProFaBaoForgeSlotInfo>, IMessage, IEquatable<ProFaBaoForgeSlotInfo>, IDeepCloneable<ProFaBaoForgeSlotInfo>
{
	private static readonly MessageParser<ProFaBaoForgeSlotInfo> _parser = new MessageParser<ProFaBaoForgeSlotInfo>(() => new ProFaBaoForgeSlotInfo());

	private UnknownFieldSet _unknownFields;

	public const int SlotIdFieldNumber = 1;

	private int SlotId_;

	public const int ActivedFieldNumber = 2;

	private bool Actived_;

	[DebuggerNonUserCode]
	public static MessageParser<ProFaBaoForgeSlotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(333);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SlotId
	{
		get
		{
			return SlotId_;
		}
		set
		{
			SlotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Actived
	{
		get
		{
			return Actived_;
		}
		set
		{
			Actived_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFaBaoForgeSlotInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFaBaoForgeSlotInfo(ProFaBaoForgeSlotInfo p1)
		: this()
	{
		SlotId_ = p1.SlotId_;
		Actived_ = p1.Actived_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFaBaoForgeSlotInfo Clone()
	{
		return new ProFaBaoForgeSlotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFaBaoForgeSlotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFaBaoForgeSlotInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SlotId != p1.SlotId)
		{
			return false;
		}
		if (Actived != p1.Actived)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (Actived)
		{
			num ^= Actived.GetHashCode();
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
		if (SlotId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SlotId);
		}
		if (Actived)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(Actived);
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
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (Actived)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFaBaoForgeSlotInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SlotId != 0)
			{
				SlotId = p1.SlotId;
			}
			if (p1.Actived)
			{
				Actived = p1.Actived;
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
				SlotId = p1.ReadInt32();
				break;
			case 16u:
				Actived = p1.ReadBool();
				break;
			}
		}
	}
}
