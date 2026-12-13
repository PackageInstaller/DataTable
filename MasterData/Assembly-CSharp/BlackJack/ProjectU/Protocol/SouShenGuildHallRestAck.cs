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
	public SouShenGuildHallRestAck(SouShenGuildHallRestAck _1)
		: this()
	{
		Result_ = _1.Result_;
		DayPeriodNum_ = _1.DayPeriodNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenGuildHallRestAck Clone()
	{
		return new SouShenGuildHallRestAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenGuildHallRestAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenGuildHallRestAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (DayPeriodNum != 0)
		{
			_1.WriteRawTag(16);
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
	public void MergeFrom(SouShenGuildHallRestAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				DayPeriodNum = _1.ReadInt32();
				break;
			}
		}
	}
}
