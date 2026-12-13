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
	public InnerForceSlotFixPropertiesPointInfo(InnerForceSlotFixPropertiesPointInfo _1)
		: this()
	{
		SlotId_ = _1.SlotId_;
		PropertiesPointId_ = _1.PropertiesPointId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public InnerForceSlotFixPropertiesPointInfo Clone()
	{
		return new InnerForceSlotFixPropertiesPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as InnerForceSlotFixPropertiesPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(InnerForceSlotFixPropertiesPointInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SlotId != _1.SlotId)
		{
			return false;
		}
		if (PropertiesPointId != _1.PropertiesPointId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SlotId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SlotId);
		}
		if (PropertiesPointId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PropertiesPointId);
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
	public void MergeFrom(InnerForceSlotFixPropertiesPointInfo _1)
	{
		if (_1 != null)
		{
			if (_1.SlotId != 0)
			{
				SlotId = _1.SlotId;
			}
			if (_1.PropertiesPointId != 0)
			{
				PropertiesPointId = _1.PropertiesPointId;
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
				SlotId = _1.ReadInt32();
				break;
			case 16u:
				PropertiesPointId = _1.ReadInt32();
				break;
			}
		}
	}
}
