using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenGuildHallRestReq : IMessage<SouShenGuildHallRestReq>, IMessage, IEquatable<SouShenGuildHallRestReq>, IDeepCloneable<SouShenGuildHallRestReq>
{
	private static readonly MessageParser<SouShenGuildHallRestReq> _parser = new MessageParser<SouShenGuildHallRestReq>(() => new SouShenGuildHallRestReq());

	private UnknownFieldSet _unknownFields;

	public const int DayPeriodNumFieldNumber = 1;

	private int DayPeriodNum_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenGuildHallRestReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int DayPeriodNum
	{
		get
		{
			return DayPeriodNum_;
		}
		set
		{
			DayPeriodNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenGuildHallRestReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenGuildHallRestReq(SouShenGuildHallRestReq _1)
		: this()
	{
		DayPeriodNum_ = _1.DayPeriodNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenGuildHallRestReq Clone()
	{
		return new SouShenGuildHallRestReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenGuildHallRestReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenGuildHallRestReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (DayPeriodNum != _1.DayPeriodNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DayPeriodNum != 0)
		{
			num ^= DayPeriodNum.GetHashCode();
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
		if (DayPeriodNum != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(DayPeriodNum);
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
		if (DayPeriodNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DayPeriodNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenGuildHallRestReq _1)
	{
		if (_1 != null)
		{
			if (_1.DayPeriodNum != 0)
			{
				DayPeriodNum = _1.DayPeriodNum;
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
				DayPeriodNum = _1.ReadInt32();
			}
		}
	}
}
