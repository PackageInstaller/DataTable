using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaFlagClearAck : IMessage<PeakArenaFlagClearAck>, IMessage, IEquatable<PeakArenaFlagClearAck>, IDeepCloneable<PeakArenaFlagClearAck>
{
	private static readonly MessageParser<PeakArenaFlagClearAck> _parser = new MessageParser<PeakArenaFlagClearAck>(() => new PeakArenaFlagClearAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PeakArenaFlagFieldNumber = 2;

	private int PeakArenaFlag_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaFlagClearAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(18);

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
	public int PeakArenaFlag
	{
		get
		{
			return PeakArenaFlag_;
		}
		set
		{
			PeakArenaFlag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaFlagClearAck()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaFlagClearAck(PeakArenaFlagClearAck p1)
		: this()
	{
		Result_ = p1.Result_;
		PeakArenaFlag_ = p1.PeakArenaFlag_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaFlagClearAck Clone()
	{
		return new PeakArenaFlagClearAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaFlagClearAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaFlagClearAck p1)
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
		if (PeakArenaFlag != p1.PeakArenaFlag)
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
		if (PeakArenaFlag != 0)
		{
			num ^= PeakArenaFlag.GetHashCode();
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
		if (PeakArenaFlag != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(PeakArenaFlag);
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
		if (PeakArenaFlag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PeakArenaFlag);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaFlagClearAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.PeakArenaFlag != 0)
			{
				PeakArenaFlag = p1.PeakArenaFlag;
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
				PeakArenaFlag = p1.ReadInt32();
				break;
			}
		}
	}
}
