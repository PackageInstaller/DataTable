using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaCurrentPlayOffStartTimeUpdateNtf : IMessage<PeakArenaCurrentPlayOffStartTimeUpdateNtf>, IMessage, IEquatable<PeakArenaCurrentPlayOffStartTimeUpdateNtf>, IDeepCloneable<PeakArenaCurrentPlayOffStartTimeUpdateNtf>
{
	private static readonly MessageParser<PeakArenaCurrentPlayOffStartTimeUpdateNtf> _parser = new MessageParser<PeakArenaCurrentPlayOffStartTimeUpdateNtf>(() => new PeakArenaCurrentPlayOffStartTimeUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int StageFieldNumber = 1;

	private int Stage_;

	public const int StartTimeFieldNumber = 2;

	private long StartTime_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaCurrentPlayOffStartTimeUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(47);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Stage
	{
		get
		{
			return Stage_;
		}
		set
		{
			Stage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaCurrentPlayOffStartTimeUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaCurrentPlayOffStartTimeUpdateNtf(PeakArenaCurrentPlayOffStartTimeUpdateNtf p1)
		: this()
	{
		Stage_ = p1.Stage_;
		StartTime_ = p1.StartTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaCurrentPlayOffStartTimeUpdateNtf Clone()
	{
		return new PeakArenaCurrentPlayOffStartTimeUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaCurrentPlayOffStartTimeUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaCurrentPlayOffStartTimeUpdateNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Stage != p1.Stage)
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Stage != 0)
		{
			num ^= Stage.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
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
		if (Stage != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Stage);
		}
		if (StartTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(StartTime);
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
		if (Stage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Stage);
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaCurrentPlayOffStartTimeUpdateNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Stage != 0)
			{
				Stage = p1.Stage;
			}
			if (p1.StartTime != 0L)
			{
				StartTime = p1.StartTime;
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
				Stage = p1.ReadInt32();
				break;
			case 16u:
				StartTime = p1.ReadInt64();
				break;
			}
		}
	}
}
