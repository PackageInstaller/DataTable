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
	public ConfigDataMusicalNoteInfo(ConfigDataMusicalNoteInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		TrackInfoId_ = p1.TrackInfoId_;
		NoteType_ = p1.NoteType_;
		ArriveTs_ = p1.ArriveTs_;
		StayEndTs_ = p1.StayEndTs_;
		Duration_ = p1.Duration_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMusicalNoteInfo Clone()
	{
		return new ConfigDataMusicalNoteInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMusicalNoteInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMusicalNoteInfo p1)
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
		if (TrackInfoId != p1.TrackInfoId)
		{
			return false;
		}
		if (NoteType != p1.NoteType)
		{
			return false;
		}
		if (ArriveTs != p1.ArriveTs)
		{
			return false;
		}
		if (StayEndTs != p1.StayEndTs)
		{
			return false;
		}
		if (Duration != p1.Duration)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (TrackInfoId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(TrackInfoId);
		}
		if (NoteType != MusicalNoteType.MusicalNoteType_Left)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)NoteType);
		}
		if (ArriveTs.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(ArriveTs);
		}
		if (StayEndTs.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(StayEndTs);
		}
		if (Duration.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(Duration);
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
	public void MergeFrom(ConfigDataMusicalNoteInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.TrackInfoId != 0)
			{
				TrackInfoId = p1.TrackInfoId;
			}
			if (p1.NoteType != MusicalNoteType.MusicalNoteType_Left)
			{
				NoteType = p1.NoteType;
			}
			if (p1.ArriveTs.Length != 0)
			{
				ArriveTs = p1.ArriveTs;
			}
			if (p1.StayEndTs.Length != 0)
			{
				StayEndTs = p1.StayEndTs;
			}
			if (p1.Duration.Length != 0)
			{
				Duration = p1.Duration;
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
				TrackInfoId = p1.ReadInt32();
				break;
			case 32u:
				NoteType_ = (MusicalNoteType)p1.ReadEnum();
				break;
			case 42u:
				ArriveTs = string.Intern(p1.ReadString());
				break;
			case 50u:
				StayEndTs = string.Intern(p1.ReadString());
				break;
			case 58u:
				Duration = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
