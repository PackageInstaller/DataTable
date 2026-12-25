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
	public SouShenGuildHallRestReq(SouShenGuildHallRestReq p1)
		: this()
	{
		DayPeriodNum_ = p1.DayPeriodNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenGuildHallRestReq Clone()
	{
		return new SouShenGuildHallRestReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenGuildHallRestReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenGuildHallRestReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (DayPeriodNum != p1.DayPeriodNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (DayPeriodNum != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(DayPeriodNum);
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
	public void MergeFrom(SouShenGuildHallRestReq p1)
	{
		if (p1 != null)
		{
			if (p1.DayPeriodNum != 0)
			{
				DayPeriodNum = p1.DayPeriodNum;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				DayPeriodNum = p1.ReadInt32();
			}
		}
	}
}
