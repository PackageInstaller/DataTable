using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenGuildHallRestAck : IMessage<SouShenGuildHallRestAck>, IMessage, IEquatable<SouShenGuildHallRestAck>, IDeepCloneable<SouShenGuildHallRestAck>
{
	private static readonly MessageParser<SouShenGuildHallRestAck> _parser = new MessageParser<SouShenGuildHallRestAck>(() => new SouShenGuildHallRestAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int DayPeriodNumFieldNumber = 2;

	private int DayPeriodNum_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenGuildHallRestAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public SouShenGuildHallRestAck()
	{
	}

	[DebuggerNonUserCode]
	public SouShenGuildHallRestAck(SouShenGuildHallRestAck p1)
		: this()
	{
		Result_ = p1.Result_;
		DayPeriodNum_ = p1.DayPeriodNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenGuildHallRestAck Clone()
	{
		return new SouShenGuildHallRestAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenGuildHallRestAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenGuildHallRestAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (DayPeriodNum != 0)
		{
			p1.WriteRawTag(16);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(SouShenGuildHallRestAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				DayPeriodNum = p1.ReadInt32();
				break;
			}
		}
	}
}
