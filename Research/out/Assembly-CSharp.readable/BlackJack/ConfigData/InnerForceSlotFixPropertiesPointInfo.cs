using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class InnerForceSlotFixPropertiesPointInfo : IMessage<InnerForceSlotFixPropertiesPointInfo>, IMessage, IEquatable<InnerForceSlotFixPropertiesPointInfo>, IDeepCloneable<InnerForceSlotFixPropertiesPointInfo>
{
	private static readonly MessageParser<InnerForceSlotFixPropertiesPointInfo> _parser = new MessageParser<InnerForceSlotFixPropertiesPointInfo>(() => new InnerForceSlotFixPropertiesPointInfo());

	private UnknownFieldSet _unknownFields;

	public const int SlotIdFieldNumber = 1;

	private int SlotId_;

	public const int PropertiesPointIdFieldNumber = 2;

	private int PropertiesPointId_;

	[DebuggerNonUserCode]
	public static MessageParser<InnerForceSlotFixPropertiesPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(122);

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
	public int PropertiesPointId
	{
		get
		{
			return PropertiesPointId_;
		}
		set
		{
			PropertiesPointId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public InnerForceSlotFixPropertiesPointInfo()
	{
	}

	[DebuggerNonUserCode]
	public InnerForceSlotFixPropertiesPointInfo(InnerForceSlotFixPropertiesPointInfo p1)
		: this()
	{
		SlotId_ = p1.SlotId_;
		PropertiesPointId_ = p1.PropertiesPointId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public InnerForceSlotFixPropertiesPointInfo Clone()
	{
		return new InnerForceSlotFixPropertiesPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as InnerForceSlotFixPropertiesPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(InnerForceSlotFixPropertiesPointInfo p1)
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
		if (PropertiesPointId != p1.PropertiesPointId)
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
		if (PropertiesPointId != 0)
		{
			num ^= PropertiesPointId.GetHashCode();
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
		if (PropertiesPointId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(PropertiesPointId);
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
		if (PropertiesPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PropertiesPointId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(InnerForceSlotFixPropertiesPointInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SlotId != 0)
			{
				SlotId = p1.SlotId;
			}
			if (p1.PropertiesPointId != 0)
			{
				PropertiesPointId = p1.PropertiesPointId;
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
				PropertiesPointId = p1.ReadInt32();
				break;
			}
		}
	}
}
