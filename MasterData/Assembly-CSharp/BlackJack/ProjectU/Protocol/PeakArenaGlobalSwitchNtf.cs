using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaGlobalSwitchNtf : IMessage<PeakArenaGlobalSwitchNtf>, IMessage, IEquatable<PeakArenaGlobalSwitchNtf>, IDeepCloneable<PeakArenaGlobalSwitchNtf>
{
	private static readonly MessageParser<PeakArenaGlobalSwitchNtf> _parser = new MessageParser<PeakArenaGlobalSwitchNtf>(() => new PeakArenaGlobalSwitchNtf());

	private UnknownFieldSet _unknownFields;

	public const int IsPeakArenaClosedFieldNumber = 1;

	private int IsPeakArenaClosed_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaGlobalSwitchNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int IsPeakArenaClosed
	{
		get
		{
			return IsPeakArenaClosed_;
		}
		set
		{
			IsPeakArenaClosed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaGlobalSwitchNtf()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaGlobalSwitchNtf(PeakArenaGlobalSwitchNtf p1)
		: this()
	{
		IsPeakArenaClosed_ = p1.IsPeakArenaClosed_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaGlobalSwitchNtf Clone()
	{
		return new PeakArenaGlobalSwitchNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaGlobalSwitchNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaGlobalSwitchNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (IsPeakArenaClosed != p1.IsPeakArenaClosed)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsPeakArenaClosed != 0)
		{
			num ^= IsPeakArenaClosed.GetHashCode();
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
		if (IsPeakArenaClosed != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(IsPeakArenaClosed);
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
		if (IsPeakArenaClosed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IsPeakArenaClosed);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaGlobalSwitchNtf p1)
	{
		if (p1 != null)
		{
			if (p1.IsPeakArenaClosed != 0)
			{
				IsPeakArenaClosed = p1.IsPeakArenaClosed;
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
				IsPeakArenaClosed = p1.ReadInt32();
			}
		}
	}
}
