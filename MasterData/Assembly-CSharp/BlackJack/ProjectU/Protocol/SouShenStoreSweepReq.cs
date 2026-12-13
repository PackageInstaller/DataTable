using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenStoreSweepReq : IMessage<SouShenStoreSweepReq>, IMessage, IEquatable<SouShenStoreSweepReq>, IDeepCloneable<SouShenStoreSweepReq>
{
	private static readonly MessageParser<SouShenStoreSweepReq> _parser = new MessageParser<SouShenStoreSweepReq>(() => new SouShenStoreSweepReq());

	private UnknownFieldSet _unknownFields;

	public const int SweepIdFieldNumber = 1;

	private int SweepId_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenStoreSweepReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(46);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SweepId
	{
		get
		{
			return SweepId_;
		}
		set
		{
			SweepId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenStoreSweepReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenStoreSweepReq(SouShenStoreSweepReq _1)
		: this()
	{
		SweepId_ = _1.SweepId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenStoreSweepReq Clone()
	{
		return new SouShenStoreSweepReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenStoreSweepReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenStoreSweepReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SweepId != _1.SweepId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SweepId != 0)
		{
			num ^= SweepId.GetHashCode();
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
		if (SweepId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SweepId);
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
		if (SweepId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SweepId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenStoreSweepReq _1)
	{
		if (_1 != null)
		{
			if (_1.SweepId != 0)
			{
				SweepId = _1.SweepId;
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
				SweepId = _1.ReadInt32();
			}
		}
	}
}
