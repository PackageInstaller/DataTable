using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaFlagClearReq : IMessage<PeakArenaFlagClearReq>, IMessage, IEquatable<PeakArenaFlagClearReq>, IDeepCloneable<PeakArenaFlagClearReq>
{
	private static readonly MessageParser<PeakArenaFlagClearReq> _parser = new MessageParser<PeakArenaFlagClearReq>(() => new PeakArenaFlagClearReq());

	private UnknownFieldSet _unknownFields;

	public const int PeakArenaFlagFieldNumber = 1;

	private int PeakArenaFlag_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaFlagClearReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(17);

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
	public PeakArenaFlagClearReq()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaFlagClearReq(PeakArenaFlagClearReq p1)
		: this()
	{
		PeakArenaFlag_ = p1.PeakArenaFlag_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaFlagClearReq Clone()
	{
		return new PeakArenaFlagClearReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaFlagClearReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaFlagClearReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (PeakArenaFlag != 0)
		{
			p1.WriteRawTag(8);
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
	public void MergeFrom(PeakArenaFlagClearReq p1)
	{
		if (p1 != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				PeakArenaFlag = p1.ReadInt32();
			}
		}
	}
}
