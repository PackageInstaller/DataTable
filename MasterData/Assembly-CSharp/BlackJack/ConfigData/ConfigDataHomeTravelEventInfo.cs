using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeTravelEventInfo : IMessage<ConfigDataHomeTravelEventInfo>, IMessage, IEquatable<ConfigDataHomeTravelEventInfo>, IDeepCloneable<ConfigDataHomeTravelEventInfo>
{
	private static readonly MessageParser<ConfigDataHomeTravelEventInfo> _parser = new MessageParser<ConfigDataHomeTravelEventInfo>(() => new ConfigDataHomeTravelEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EventPoolTypeFieldNumber = 3;

	private HomeTravelEventPoolType EventPoolType_;

	public const int EventTypeFieldNumber = 4;

	private HomeTravelEventType EventType_;

	public const int GroupIdFieldNumber = 5;

	private int GroupId_;

	public const int CityIdFieldNumber = 6;

	private int CityId_;

	public const int ConditionsFieldNumber = 7;

	private static readonly FieldCodec<ConditionInfo> _repeated_Conditions_codec = FieldCodec.ForMessage(58u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> Conditions_ = CommonFields.DefaultConditionInfos;

	public const int WeightFieldNumber = 8;

	private int Weight_;

	public const int DrscFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_Drsc_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> Drsc_ = CommonFields.DefaultInts;

	public const int NextPoolEventsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_NextPoolEvents_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> NextPoolEvents_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeTravelEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeTravelEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public HomeTravelEventPoolType EventPoolType
	{
		get
		{
			return EventPoolType_;
		}
		set
		{
			EventPoolType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public HomeTravelEventType EventType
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
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CityId
	{
		get
		{
			return CityId_;
		}
		set
		{
			CityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> Conditions => Conditions_;

	[DebuggerNonUserCode]
	public int Weight
	{
		get
		{
			return Weight_;
		}
		set
		{
			Weight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Drsc => Drsc_;

	[DebuggerNonUserCode]
	public RepeatedField<int> NextPoolEvents => NextPoolEvents_;

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelEventInfo(ConfigDataHomeTravelEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EventPoolType_ = _1.EventPoolType_;
		EventType_ = _1.EventType_;
		GroupId_ = _1.GroupId_;
		CityId_ = _1.CityId_;
		Conditions_ = _1.Conditions_.Clone();
		Weight_ = _1.Weight_;
		Drsc_ = _1.Drsc_.Clone();
		NextPoolEvents_ = _1.NextPoolEvents_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelEventInfo Clone()
	{
		return new ConfigDataHomeTravelEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeTravelEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelEventInfo _1)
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
		if (EventPoolType != _1.EventPoolType)
		{
			return false;
		}
		if (EventType != _1.EventType)
		{
			return false;
		}
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (CityId != _1.CityId)
		{
			return false;
		}
		if (!Conditions_.Equals(_1.Conditions_))
		{
			return false;
		}
		if (Weight != _1.Weight)
		{
			return false;
		}
		if (!Drsc_.Equals(_1.Drsc_))
		{
			return false;
		}
		if (!NextPoolEvents_.Equals(_1.NextPoolEvents_))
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
		if (EventPoolType != HomeTravelEventPoolType.HomeTravelEventPoolType_None)
		{
			num ^= EventPoolType.GetHashCode();
		}
		if (EventType != HomeTravelEventType.HomeTravelEventType_None)
		{
			num ^= EventType.GetHashCode();
		}
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (CityId != 0)
		{
			num ^= CityId.GetHashCode();
		}
		num ^= Conditions_.GetHashCode();
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
		}
		num ^= Drsc_.GetHashCode();
		num ^= NextPoolEvents_.GetHashCode();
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
		if (EventPoolType != HomeTravelEventPoolType.HomeTravelEventPoolType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)EventPoolType);
		}
		if (EventType != HomeTravelEventType.HomeTravelEventType_None)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)EventType);
		}
		if (GroupId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(GroupId);
		}
		if (CityId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CityId);
		}
		Conditions_.WriteTo(_1, _repeated_Conditions_codec);
		if (Weight != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(Weight);
		}
		Drsc_.WriteTo(_1, _repeated_Drsc_codec);
		NextPoolEvents_.WriteTo(_1, _repeated_NextPoolEvents_codec);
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
		if (EventPoolType != HomeTravelEventPoolType.HomeTravelEventPoolType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EventPoolType);
		}
		if (EventType != HomeTravelEventType.HomeTravelEventType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EventType);
		}
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (CityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityId);
		}
		num += Conditions_.CalculateSize(_repeated_Conditions_codec);
		if (Weight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		num += Drsc_.CalculateSize(_repeated_Drsc_codec);
		num += NextPoolEvents_.CalculateSize(_repeated_NextPoolEvents_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeTravelEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.EventPoolType != HomeTravelEventPoolType.HomeTravelEventPoolType_None)
		{
			EventPoolType = _1.EventPoolType;
		}
		if (_1.EventType != HomeTravelEventType.HomeTravelEventType_None)
		{
			EventType = _1.EventType;
		}
		if (_1.GroupId != 0)
		{
			GroupId = _1.GroupId;
		}
		if (_1.CityId != 0)
		{
			CityId = _1.CityId;
		}
		if (Conditions_ == CommonFields.DefaultConditionInfos)
		{
			Conditions_ = CommonFields.TempConditionInfos;
			Conditions_.Add(_1.Conditions_);
			if (Conditions_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				Conditions_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			Conditions_.Add(_1.Conditions_);
		}
		if (_1.Weight != 0)
		{
			Weight = _1.Weight;
		}
		if (Drsc_ == CommonFields.DefaultInts)
		{
			Drsc_ = CommonFields.TempInts;
			Drsc_.Add(_1.Drsc_);
			if (Drsc_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Drsc_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Drsc_.Add(_1.Drsc_);
		}
		if (NextPoolEvents_ == CommonFields.DefaultInts)
		{
			NextPoolEvents_ = CommonFields.TempInts;
			NextPoolEvents_.Add(_1.NextPoolEvents_);
			if (NextPoolEvents_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				NextPoolEvents_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			NextPoolEvents_.Add(_1.NextPoolEvents_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				EventPoolType_ = (HomeTravelEventPoolType)_1.ReadEnum();
				break;
			case 32u:
				EventType_ = (HomeTravelEventType)_1.ReadEnum();
				break;
			case 40u:
				GroupId = _1.ReadInt32();
				break;
			case 48u:
				CityId = _1.ReadInt32();
				break;
			case 58u:
				if (Conditions_ == CommonFields.DefaultConditionInfos)
				{
					Conditions_ = CommonFields.TempConditionInfos;
					Conditions_.AddEntriesFrom(_1, _repeated_Conditions_codec);
					if (Conditions_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						Conditions_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					Conditions_.AddEntriesFrom(_1, _repeated_Conditions_codec);
				}
				break;
			case 64u:
				Weight = _1.ReadInt32();
				break;
			case 72u:
			case 74u:
				if (Drsc_ == CommonFields.DefaultInts)
				{
					Drsc_ = CommonFields.TempInts;
					Drsc_.AddEntriesFrom(_1, _repeated_Drsc_codec);
					if (Drsc_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Drsc_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Drsc_.AddEntriesFrom(_1, _repeated_Drsc_codec);
				}
				break;
			case 80u:
			case 82u:
				if (NextPoolEvents_ == CommonFields.DefaultInts)
				{
					NextPoolEvents_ = CommonFields.TempInts;
					NextPoolEvents_.AddEntriesFrom(_1, _repeated_NextPoolEvents_codec);
					if (NextPoolEvents_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						NextPoolEvents_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					NextPoolEvents_.AddEntriesFrom(_1, _repeated_NextPoolEvents_codec);
				}
				break;
			}
		}
	}
}
