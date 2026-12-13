using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMusicalNoteInfo : IMessage<ConfigDataMusicalNoteInfo>, IMessage, IEquatable<ConfigDataMusicalNoteInfo>, IDeepCloneable<ConfigDataMusicalNoteInfo>
{
	private static readonly MessageParser<ConfigDataMusicalNoteInfo> _parser = new MessageParser<ConfigDataMusicalNoteInfo>(() => new ConfigDataMusicalNoteInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TrackInfoIdFieldNumber = 3;

	private int TrackInfoId_;

	public const int NoteTypeFieldNumber = 4;

	private MusicalNoteType NoteType_;

	public const int ArriveTsFieldNumber = 5;

	private string ArriveTs_ = "";

	public const int StayEndTsFieldNumber = 6;

	private string StayEndTs_ = "";

	public const int DurationFieldNumber = 7;

	private string Duration_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMusicalNoteInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMusicalNoteInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int TrackInfoId
	{
		get
		{
			return TrackInfoId_;
		}
		set
		{
			TrackInfoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MusicalNoteType NoteType
	{
		get
		{
			return NoteType_;
		}
		set
		{
			NoteType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ArriveTs
	{
		get
		{
			return ArriveTs_;
		}
		set
		{
			ArriveTs_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string StayEndTs
	{
		get
		{
			return StayEndTs_;
		}
		set
		{
			StayEndTs_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Duration
	{
		get
		{
			return Duration_;
		}
		set
		{
			Duration_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataMusicalNoteInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMusicalNoteInfo(ConfigDataMusicalNoteInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		TrackInfoId_ = _1.TrackInfoId_;
		NoteType_ = _1.NoteType_;
		ArriveTs_ = _1.ArriveTs_;
		StayEndTs_ = _1.StayEndTs_;
		Duration_ = _1.Duration_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMusicalNoteInfo Clone()
	{
		return new ConfigDataMusicalNoteInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMusicalNoteInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMusicalNoteInfo _1)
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
		if (TrackInfoId != _1.TrackInfoId)
		{
			return false;
		}
		if (NoteType != _1.NoteType)
		{
			return false;
		}
		if (ArriveTs != _1.ArriveTs)
		{
			return false;
		}
		if (StayEndTs != _1.StayEndTs)
		{
			return false;
		}
		if (Duration != _1.Duration)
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
		if (TrackInfoId != 0)
		{
			num ^= TrackInfoId.GetHashCode();
		}
		if (NoteType != MusicalNoteType.MusicalNoteType_Left)
		{
			num ^= NoteType.GetHashCode();
		}
		if (ArriveTs.Length != 0)
		{
			num ^= ArriveTs.GetHashCode();
		}
		if (StayEndTs.Length != 0)
		{
			num ^= StayEndTs.GetHashCode();
		}
		if (Duration.Length != 0)
		{
			num ^= Duration.GetHashCode();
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
		if (TrackInfoId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(TrackInfoId);
		}
		if (NoteType != MusicalNoteType.MusicalNoteType_Left)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)NoteType);
		}
		if (ArriveTs.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(ArriveTs);
		}
		if (StayEndTs.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(StayEndTs);
		}
		if (Duration.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(Duration);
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
		if (TrackInfoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrackInfoId);
		}
		if (NoteType != MusicalNoteType.MusicalNoteType_Left)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NoteType);
		}
		if (ArriveTs.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ArriveTs);
		}
		if (StayEndTs.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StayEndTs);
		}
		if (Duration.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Duration);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMusicalNoteInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.TrackInfoId != 0)
			{
				TrackInfoId = _1.TrackInfoId;
			}
			if (_1.NoteType != MusicalNoteType.MusicalNoteType_Left)
			{
				NoteType = _1.NoteType;
			}
			if (_1.ArriveTs.Length != 0)
			{
				ArriveTs = _1.ArriveTs;
			}
			if (_1.StayEndTs.Length != 0)
			{
				StayEndTs = _1.StayEndTs;
			}
			if (_1.Duration.Length != 0)
			{
				Duration = _1.Duration;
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
				TrackInfoId = _1.ReadInt32();
				break;
			case 32u:
				NoteType_ = (MusicalNoteType)_1.ReadEnum();
				break;
			case 42u:
				ArriveTs = string.Intern(_1.ReadString());
				break;
			case 50u:
				StayEndTs = string.Intern(_1.ReadString());
				break;
			case 58u:
				Duration = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
