using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulRemakeSelectedReq : IMessage<SoulRemakeSelectedReq>, IMessage, IEquatable<SoulRemakeSelectedReq>, IDeepCloneable<SoulRemakeSelectedReq>
{
	private static readonly MessageParser<SoulRemakeSelectedReq> _parser = new MessageParser<SoulRemakeSelectedReq>(() => new SoulRemakeSelectedReq());

	private UnknownFieldSet _unknownFields;

	public const int SelectedSoulInsIdFieldNumber = 1;

	private long SelectedSoulInsId_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulRemakeSelectedReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long SelectedSoulInsId
	{
		get
		{
			return SelectedSoulInsId_;
		}
		set
		{
			SelectedSoulInsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SoulRemakeSelectedReq()
	{
	}

	[DebuggerNonUserCode]
	public SoulRemakeSelectedReq(SoulRemakeSelectedReq _1)
		: this()
	{
		SelectedSoulInsId_ = _1.SelectedSoulInsId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulRemakeSelectedReq Clone()
	{
		return new SoulRemakeSelectedReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulRemakeSelectedReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulRemakeSelectedReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SelectedSoulInsId != _1.SelectedSoulInsId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SelectedSoulInsId != 0L)
		{
			num ^= SelectedSoulInsId.GetHashCode();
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
		if (SelectedSoulInsId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(SelectedSoulInsId);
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
		if (SelectedSoulInsId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SelectedSoulInsId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulRemakeSelectedReq _1)
	{
		if (_1 != null)
		{
			if (_1.SelectedSoulInsId != 0L)
			{
				SelectedSoulInsId = _1.SelectedSoulInsId;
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
				SelectedSoulInsId = _1.ReadInt64();
			}
		}
	}
}
