using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaFlagSetReq : IMessage<PeakArenaFlagSetReq>, IMessage, IEquatable<PeakArenaFlagSetReq>, IDeepCloneable<PeakArenaFlagSetReq>
{
	private static readonly MessageParser<PeakArenaFlagSetReq> _parser = new MessageParser<PeakArenaFlagSetReq>(() => new PeakArenaFlagSetReq());

	private UnknownFieldSet _unknownFields;

	public const int PeakArenaFlagFieldNumber = 1;

	private int PeakArenaFlag_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaFlagSetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public PeakArenaFlagSetReq()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaFlagSetReq(PeakArenaFlagSetReq _1)
		: this()
	{
		PeakArenaFlag_ = _1.PeakArenaFlag_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaFlagSetReq Clone()
	{
		return new PeakArenaFlagSetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaFlagSetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaFlagSetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PeakArenaFlag != _1.PeakArenaFlag)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (PeakArenaFlag != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PeakArenaFlag);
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
	public void MergeFrom(PeakArenaFlagSetReq _1)
	{
		if (_1 != null)
		{
			if (_1.PeakArenaFlag != 0)
			{
				PeakArenaFlag = _1.PeakArenaFlag;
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
				PeakArenaFlag = _1.ReadInt32();
			}
		}
	}
}
