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
	public PeakArenaCurrentPlayOffStartTimeUpdateNtf(PeakArenaCurrentPlayOffStartTimeUpdateNtf _1)
		: this()
	{
		Stage_ = _1.Stage_;
		StartTime_ = _1.StartTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaCurrentPlayOffStartTimeUpdateNtf Clone()
	{
		return new PeakArenaCurrentPlayOffStartTimeUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaCurrentPlayOffStartTimeUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaCurrentPlayOffStartTimeUpdateNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Stage != _1.Stage)
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Stage != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Stage);
		}
		if (StartTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(StartTime);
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
	public void MergeFrom(PeakArenaCurrentPlayOffStartTimeUpdateNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Stage != 0)
			{
				Stage = _1.Stage;
			}
			if (_1.StartTime != 0L)
			{
				StartTime = _1.StartTime;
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
				Stage = _1.ReadInt32();
				break;
			case 16u:
				StartTime = _1.ReadInt64();
				break;
			}
		}
	}
}
