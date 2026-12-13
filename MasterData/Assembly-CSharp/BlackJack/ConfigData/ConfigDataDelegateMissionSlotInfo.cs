using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDelegateMissionSlotInfo : IMessage<ConfigDataDelegateMissionSlotInfo>, IMessage, IEquatable<ConfigDataDelegateMissionSlotInfo>, IDeepCloneable<ConfigDataDelegateMissionSlotInfo>
{
	private static readonly MessageParser<ConfigDataDelegateMissionSlotInfo> _parser = new MessageParser<ConfigDataDelegateMissionSlotInfo>(() => new ConfigDataDelegateMissionSlotInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int SlotFieldNumber = 4;

	private int Slot_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDelegateMissionSlotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDelegateMissionSlotInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Slot
	{
		get
		{
			return Slot_;
		}
		set
		{
			Slot_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataDelegateMissionSlotInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDelegateMissionSlotInfo(ConfigDataDelegateMissionSlotInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Level_ = _1.Level_;
		Slot_ = _1.Slot_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDelegateMissionSlotInfo Clone()
	{
		return new ConfigDataDelegateMissionSlotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDelegateMissionSlotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDelegateMissionSlotInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Slot != _1.Slot)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Slot != 0)
		{
			num ^= Slot.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Level);
		}
		if (Slot != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Slot);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Slot != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Slot);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDelegateMissionSlotInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.Slot != 0)
			{
				Slot = _1.Slot;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				Level = _1.ReadInt32();
				break;
			case 32u:
				Slot = _1.ReadInt32();
				break;
			}
		}
	}
}
