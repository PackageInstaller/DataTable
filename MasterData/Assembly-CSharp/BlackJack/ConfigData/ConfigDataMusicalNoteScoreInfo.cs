using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMusicalNoteScoreInfo : IMessage<ConfigDataMusicalNoteScoreInfo>, IMessage, IEquatable<ConfigDataMusicalNoteScoreInfo>, IDeepCloneable<ConfigDataMusicalNoteScoreInfo>
{
	private static readonly MessageParser<ConfigDataMusicalNoteScoreInfo> _parser = new MessageParser<ConfigDataMusicalNoteScoreInfo>(() => new ConfigDataMusicalNoteScoreInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NoteTypeFieldNumber = 3;

	private MusicalNoteType NoteType_;

	public const int ExcellentScoreFieldNumber = 4;

	private int ExcellentScore_;

	public const int PerfectScoreFieldNumber = 5;

	private int PerfectScore_;

	public const int GoodScoreFieldNumber = 6;

	private int GoodScore_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMusicalNoteScoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMusicalNoteScoreInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ExcellentScore
	{
		get
		{
			return ExcellentScore_;
		}
		set
		{
			ExcellentScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PerfectScore
	{
		get
		{
			return PerfectScore_;
		}
		set
		{
			PerfectScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GoodScore
	{
		get
		{
			return GoodScore_;
		}
		set
		{
			GoodScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataMusicalNoteScoreInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMusicalNoteScoreInfo(ConfigDataMusicalNoteScoreInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NoteType_ = _1.NoteType_;
		ExcellentScore_ = _1.ExcellentScore_;
		PerfectScore_ = _1.PerfectScore_;
		GoodScore_ = _1.GoodScore_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMusicalNoteScoreInfo Clone()
	{
		return new ConfigDataMusicalNoteScoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMusicalNoteScoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMusicalNoteScoreInfo _1)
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
		if (NoteType != _1.NoteType)
		{
			return false;
		}
		if (ExcellentScore != _1.ExcellentScore)
		{
			return false;
		}
		if (PerfectScore != _1.PerfectScore)
		{
			return false;
		}
		if (GoodScore != _1.GoodScore)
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
		if (NoteType != MusicalNoteType.MusicalNoteType_Left)
		{
			num ^= NoteType.GetHashCode();
		}
		if (ExcellentScore != 0)
		{
			num ^= ExcellentScore.GetHashCode();
		}
		if (PerfectScore != 0)
		{
			num ^= PerfectScore.GetHashCode();
		}
		if (GoodScore != 0)
		{
			num ^= GoodScore.GetHashCode();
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
		if (NoteType != MusicalNoteType.MusicalNoteType_Left)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)NoteType);
		}
		if (ExcellentScore != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ExcellentScore);
		}
		if (PerfectScore != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PerfectScore);
		}
		if (GoodScore != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(GoodScore);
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
		if (NoteType != MusicalNoteType.MusicalNoteType_Left)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NoteType);
		}
		if (ExcellentScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExcellentScore);
		}
		if (PerfectScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PerfectScore);
		}
		if (GoodScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GoodScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMusicalNoteScoreInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.NoteType != MusicalNoteType.MusicalNoteType_Left)
			{
				NoteType = _1.NoteType;
			}
			if (_1.ExcellentScore != 0)
			{
				ExcellentScore = _1.ExcellentScore;
			}
			if (_1.PerfectScore != 0)
			{
				PerfectScore = _1.PerfectScore;
			}
			if (_1.GoodScore != 0)
			{
				GoodScore = _1.GoodScore;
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
				NoteType_ = (MusicalNoteType)_1.ReadEnum();
				break;
			case 32u:
				ExcellentScore = _1.ReadInt32();
				break;
			case 40u:
				PerfectScore = _1.ReadInt32();
				break;
			case 48u:
				GoodScore = _1.ReadInt32();
				break;
			}
		}
	}
}
