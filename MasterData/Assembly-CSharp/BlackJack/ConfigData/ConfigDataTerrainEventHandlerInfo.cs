using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTerrainEventHandlerInfo : IMessage<ConfigDataTerrainEventHandlerInfo>, IMessage, IEquatable<ConfigDataTerrainEventHandlerInfo>, IDeepCloneable<ConfigDataTerrainEventHandlerInfo>
{
	private static readonly MessageParser<ConfigDataTerrainEventHandlerInfo> _parser = new MessageParser<ConfigDataTerrainEventHandlerInfo>(() => new ConfigDataTerrainEventHandlerInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EventTypeFieldNumber = 3;

	private TerrainEventType EventType_;

	public const int ActionListFieldNumber = 4;

	private static readonly FieldCodec<TerrainAction> _repeated_ActionList_codec = FieldCodec.ForMessage(34u, TerrainAction.Parser);

	private RepeatedField<TerrainAction> ActionList_ = CommonFields.DefaultTerrainActions;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTerrainEventHandlerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTerrainEventHandlerInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public TerrainEventType EventType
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
	public RepeatedField<TerrainAction> ActionList => ActionList_;

	[DebuggerNonUserCode]
	public ConfigDataTerrainEventHandlerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTerrainEventHandlerInfo(ConfigDataTerrainEventHandlerInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EventType_ = p1.EventType_;
		ActionList_ = p1.ActionList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTerrainEventHandlerInfo Clone()
	{
		return new ConfigDataTerrainEventHandlerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTerrainEventHandlerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTerrainEventHandlerInfo p1)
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
		if (!ActionList_.Equals(p1.ActionList_))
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
		if (EventType != TerrainEventType.TerrainEventType_OnBattleTurnStart)
		{
			num ^= EventType.GetHashCode();
		}
		num ^= ActionList_.GetHashCode();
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
		if (EventType != TerrainEventType.TerrainEventType_OnBattleTurnStart)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)EventType);
		}
		ActionList_.WriteTo(p1, _repeated_ActionList_codec);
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
		if (EventType != TerrainEventType.TerrainEventType_OnBattleTurnStart)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EventType);
		}
		num += ActionList_.CalculateSize(_repeated_ActionList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTerrainEventHandlerInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.EventType != TerrainEventType.TerrainEventType_OnBattleTurnStart)
		{
			EventType = p1.EventType;
		}
		if (ActionList_ == CommonFields.DefaultTerrainActions)
		{
			ActionList_ = CommonFields.TempTerrainActions;
			ActionList_.Add(p1.ActionList_);
			if (ActionList_.Count != 0)
			{
				CommonFields.TempTerrainActions = new RepeatedField<TerrainAction>();
			}
			else
			{
				ActionList_ = CommonFields.DefaultTerrainActions;
			}
		}
		else
		{
			ActionList_.Add(p1.ActionList_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				EventType_ = (TerrainEventType)p1.ReadEnum();
				break;
			case 34u:
				if (ActionList_ == CommonFields.DefaultTerrainActions)
				{
					ActionList_ = CommonFields.TempTerrainActions;
					ActionList_.AddEntriesFrom(p1, _repeated_ActionList_codec);
					if (ActionList_.Count != 0)
					{
						CommonFields.TempTerrainActions = new RepeatedField<TerrainAction>();
					}
					else
					{
						ActionList_ = CommonFields.DefaultTerrainActions;
					}
				}
				else
				{
					ActionList_.AddEntriesFrom(p1, _repeated_ActionList_codec);
				}
				break;
			}
		}
	}
}
