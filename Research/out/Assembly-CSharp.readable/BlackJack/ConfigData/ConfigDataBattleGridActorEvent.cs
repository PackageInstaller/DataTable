using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleGridActorEvent : IMessage<ConfigDataBattleGridActorEvent>, IMessage, IEquatable<ConfigDataBattleGridActorEvent>, IDeepCloneable<ConfigDataBattleGridActorEvent>
{
	private static readonly MessageParser<ConfigDataBattleGridActorEvent> _parser = new MessageParser<ConfigDataBattleGridActorEvent>(() => new ConfigDataBattleGridActorEvent());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EventTypeFieldNumber = 3;

	private BattleGridActorEventType EventType_;

	public const int Param1FieldNumber = 4;

	private int Param1_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleGridActorEvent> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleGridActorEventReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BattleGridActorEventType EventType
	{
		get
		{
			return EventType_;
		}
		set
		{
			EventType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param1
	{
		get
		{
			return Param1_;
		}
		set
		{
			Param1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleGridActorEvent()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleGridActorEvent(ConfigDataBattleGridActorEvent p1)
		: this()
	{
		ID_ = p1.ID_;
		EventType_ = p1.EventType_;
		Param1_ = p1.Param1_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleGridActorEvent Clone()
	{
		return new ConfigDataBattleGridActorEvent(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleGridActorEvent);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleGridActorEvent p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (EventType != p1.EventType)
		{
			return false;
		}
		if (Param1 != p1.Param1)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (EventType != BattleGridActorEventType.BattleGridActorEventType_OnBattleTurnStart)
		{
			num ^= EventType.GetHashCode();
		}
		if (Param1 != 0)
		{
			num ^= Param1.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (EventType != BattleGridActorEventType.BattleGridActorEventType_OnBattleTurnStart)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)EventType);
		}
		if (Param1 != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Param1);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (EventType != BattleGridActorEventType.BattleGridActorEventType_OnBattleTurnStart)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EventType);
		}
		if (Param1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param1);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleGridActorEvent p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.EventType != BattleGridActorEventType.BattleGridActorEventType_OnBattleTurnStart)
			{
				EventType = p1.EventType;
			}
			if (p1.Param1 != 0)
			{
				Param1 = p1.Param1;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				EventType_ = (BattleGridActorEventType)p1.ReadEnum();
				break;
			case 32u:
				Param1 = p1.ReadInt32();
				break;
			}
		}
	}
}
