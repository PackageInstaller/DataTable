using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWayPointEventGroupInfo : IMessage<ConfigDataWayPointEventGroupInfo>, IMessage, IEquatable<ConfigDataWayPointEventGroupInfo>, IDeepCloneable<ConfigDataWayPointEventGroupInfo>
{
	private static readonly MessageParser<ConfigDataWayPointEventGroupInfo> _parser = new MessageParser<ConfigDataWayPointEventGroupInfo>(() => new ConfigDataWayPointEventGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int DescFieldNumber = 4;

	private string Desc_ = "";

	public const int EventIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_EventIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> EventIds_ = CommonFields.DefaultInts;

	public const int ReleaseEventIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_ReleaseEventIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> ReleaseEventIds_ = CommonFields.DefaultInts;

	public const int TotalTimesLimitFieldNumber = 7;

	private int TotalTimesLimit_;

	public const int DailyTimesLimitFieldNumber = 8;

	private int DailyTimesLimit_;

	public const int ActivityIdFieldNumber = 9;

	private int ActivityId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWayPointEventGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWayPointEventGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Desc
	{
		get
		{
			return Desc_;
		}
		set
		{
			Desc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EventIds => EventIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ReleaseEventIds => ReleaseEventIds_;

	[DebuggerNonUserCode]
	public int TotalTimesLimit
	{
		get
		{
			return TotalTimesLimit_;
		}
		set
		{
			TotalTimesLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DailyTimesLimit
	{
		get
		{
			return DailyTimesLimit_;
		}
		set
		{
			DailyTimesLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointEventGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointEventGroupInfo(ConfigDataWayPointEventGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		Desc_ = _1.Desc_;
		EventIds_ = _1.EventIds_.Clone();
		ReleaseEventIds_ = _1.ReleaseEventIds_.Clone();
		TotalTimesLimit_ = _1.TotalTimesLimit_;
		DailyTimesLimit_ = _1.DailyTimesLimit_;
		ActivityId_ = _1.ActivityId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWayPointEventGroupInfo Clone()
	{
		return new ConfigDataWayPointEventGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataWayPointEventGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWayPointEventGroupInfo _1)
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
		if (Name != _1.Name)
		{
			return false;
		}
		if (Desc != _1.Desc)
		{
			return false;
		}
		if (!EventIds_.Equals(_1.EventIds_))
		{
			return false;
		}
		if (!ReleaseEventIds_.Equals(_1.ReleaseEventIds_))
		{
			return false;
		}
		if (TotalTimesLimit != _1.TotalTimesLimit)
		{
			return false;
		}
		if (DailyTimesLimit != _1.DailyTimesLimit)
		{
			return false;
		}
		if (ActivityId != _1.ActivityId)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Desc.Length != 0)
		{
			num ^= Desc.GetHashCode();
		}
		num ^= EventIds_.GetHashCode();
		num ^= ReleaseEventIds_.GetHashCode();
		if (TotalTimesLimit != 0)
		{
			num ^= TotalTimesLimit.GetHashCode();
		}
		if (DailyTimesLimit != 0)
		{
			num ^= DailyTimesLimit.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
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
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		if (Desc.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Desc);
		}
		EventIds_.WriteTo(_1, _repeated_EventIds_codec);
		ReleaseEventIds_.WriteTo(_1, _repeated_ReleaseEventIds_codec);
		if (TotalTimesLimit != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(TotalTimesLimit);
		}
		if (DailyTimesLimit != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(DailyTimesLimit);
		}
		if (ActivityId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(ActivityId);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Desc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc);
		}
		num += EventIds_.CalculateSize(_repeated_EventIds_codec);
		num += ReleaseEventIds_.CalculateSize(_repeated_ReleaseEventIds_codec);
		if (TotalTimesLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalTimesLimit);
		}
		if (DailyTimesLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyTimesLimit);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWayPointEventGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Name.Length != 0)
		{
			Name = _1.Name;
		}
		if (_1.Desc.Length != 0)
		{
			Desc = _1.Desc;
		}
		if (EventIds_ == CommonFields.DefaultInts)
		{
			EventIds_ = CommonFields.TempInts;
			EventIds_.Add(_1.EventIds_);
			if (EventIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EventIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EventIds_.Add(_1.EventIds_);
		}
		if (ReleaseEventIds_ == CommonFields.DefaultInts)
		{
			ReleaseEventIds_ = CommonFields.TempInts;
			ReleaseEventIds_.Add(_1.ReleaseEventIds_);
			if (ReleaseEventIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ReleaseEventIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ReleaseEventIds_.Add(_1.ReleaseEventIds_);
		}
		if (_1.TotalTimesLimit != 0)
		{
			TotalTimesLimit = _1.TotalTimesLimit;
		}
		if (_1.DailyTimesLimit != 0)
		{
			DailyTimesLimit = _1.DailyTimesLimit;
		}
		if (_1.ActivityId != 0)
		{
			ActivityId = _1.ActivityId;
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
			case 26u:
				Name = string.Intern(_1.ReadString());
				break;
			case 34u:
				Desc = string.Intern(_1.ReadString());
				break;
			case 40u:
			case 42u:
				if (EventIds_ == CommonFields.DefaultInts)
				{
					EventIds_ = CommonFields.TempInts;
					EventIds_.AddEntriesFrom(_1, _repeated_EventIds_codec);
					if (EventIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EventIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EventIds_.AddEntriesFrom(_1, _repeated_EventIds_codec);
				}
				break;
			case 48u:
			case 50u:
				if (ReleaseEventIds_ == CommonFields.DefaultInts)
				{
					ReleaseEventIds_ = CommonFields.TempInts;
					ReleaseEventIds_.AddEntriesFrom(_1, _repeated_ReleaseEventIds_codec);
					if (ReleaseEventIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ReleaseEventIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ReleaseEventIds_.AddEntriesFrom(_1, _repeated_ReleaseEventIds_codec);
				}
				break;
			case 56u:
				TotalTimesLimit = _1.ReadInt32();
				break;
			case 64u:
				DailyTimesLimit = _1.ReadInt32();
				break;
			case 72u:
				ActivityId = _1.ReadInt32();
				break;
			}
		}
	}
}
