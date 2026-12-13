using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SelectedPeakArenaIndexSetReq : IMessage<SelectedPeakArenaIndexSetReq>, IMessage, IEquatable<SelectedPeakArenaIndexSetReq>, IDeepCloneable<SelectedPeakArenaIndexSetReq>
{
	private static readonly MessageParser<SelectedPeakArenaIndexSetReq> _parser = new MessageParser<SelectedPeakArenaIndexSetReq>(() => new SelectedPeakArenaIndexSetReq());

	private UnknownFieldSet _unknownFields;

	public const int SelectedPeakArenaIndexFieldNumber = 1;

	private int SelectedPeakArenaIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<SelectedPeakArenaIndexSetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SelectedPeakArenaIndex
	{
		get
		{
			return SelectedPeakArenaIndex_;
		}
		set
		{
			SelectedPeakArenaIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SelectedPeakArenaIndexSetReq()
	{
	}

	[DebuggerNonUserCode]
	public SelectedPeakArenaIndexSetReq(SelectedPeakArenaIndexSetReq _1)
		: this()
	{
		SelectedPeakArenaIndex_ = _1.SelectedPeakArenaIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectedPeakArenaIndexSetReq Clone()
	{
		return new SelectedPeakArenaIndexSetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SelectedPeakArenaIndexSetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectedPeakArenaIndexSetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SelectedPeakArenaIndex != _1.SelectedPeakArenaIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SelectedPeakArenaIndex != 0)
		{
			num ^= SelectedPeakArenaIndex.GetHashCode();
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
		if (SelectedPeakArenaIndex != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SelectedPeakArenaIndex);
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
		if (SelectedPeakArenaIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectedPeakArenaIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SelectedPeakArenaIndexSetReq _1)
	{
		if (_1 != null)
		{
			if (_1.SelectedPeakArenaIndex != 0)
			{
				SelectedPeakArenaIndex = _1.SelectedPeakArenaIndex;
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
				SelectedPeakArenaIndex = _1.ReadInt32();
			}
		}
	}
}
