using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaGradeRewardReq : IMessage<PeakArenaGradeRewardReq>, IMessage, IEquatable<PeakArenaGradeRewardReq>, IDeepCloneable<PeakArenaGradeRewardReq>
{
	private static readonly MessageParser<PeakArenaGradeRewardReq> _parser = new MessageParser<PeakArenaGradeRewardReq>(() => new PeakArenaGradeRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int GradeFieldNumber = 1;

	private int Grade_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaGradeRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Grade
	{
		get
		{
			return Grade_;
		}
		set
		{
			Grade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaGradeRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaGradeRewardReq(PeakArenaGradeRewardReq _1)
		: this()
	{
		Grade_ = _1.Grade_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaGradeRewardReq Clone()
	{
		return new PeakArenaGradeRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaGradeRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaGradeRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Grade != _1.Grade)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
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
		if (Grade != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Grade);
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
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaGradeRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.Grade != 0)
			{
				Grade = _1.Grade;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				Grade = _1.ReadInt32();
			}
		}
	}
}
