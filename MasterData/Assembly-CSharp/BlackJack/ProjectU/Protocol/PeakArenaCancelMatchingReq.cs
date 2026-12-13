using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaCancelMatchingReq : IMessage<PeakArenaCancelMatchingReq>, IMessage, IEquatable<PeakArenaCancelMatchingReq>, IDeepCloneable<PeakArenaCancelMatchingReq>
{
	private static readonly MessageParser<PeakArenaCancelMatchingReq> _parser = new MessageParser<PeakArenaCancelMatchingReq>(() => new PeakArenaCancelMatchingReq());

	private UnknownFieldSet _unknownFields;

	public const int BattleTypeFieldNumber = 1;

	private int BattleType_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaCancelMatchingReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BattleType
	{
		get
		{
			return BattleType_;
		}
		set
		{
			BattleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaCancelMatchingReq()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaCancelMatchingReq(PeakArenaCancelMatchingReq _1)
		: this()
	{
		BattleType_ = _1.BattleType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaCancelMatchingReq Clone()
	{
		return new PeakArenaCancelMatchingReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaCancelMatchingReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaCancelMatchingReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BattleType != _1.BattleType)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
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
		if (BattleType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(BattleType);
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
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaCancelMatchingReq _1)
	{
		if (_1 != null)
		{
			if (_1.BattleType != 0)
			{
				BattleType = _1.BattleType;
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
				BattleType = _1.ReadInt32();
			}
		}
	}
}
