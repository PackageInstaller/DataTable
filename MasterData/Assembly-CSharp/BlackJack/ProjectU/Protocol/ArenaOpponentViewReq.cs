using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaOpponentViewReq : IMessage<ArenaOpponentViewReq>, IMessage, IEquatable<ArenaOpponentViewReq>, IDeepCloneable<ArenaOpponentViewReq>
{
	private static readonly MessageParser<ArenaOpponentViewReq> _parser = new MessageParser<ArenaOpponentViewReq>(() => new ArenaOpponentViewReq());

	private UnknownFieldSet _unknownFields;

	public const int OpponentIndexFieldNumber = 1;

	private int OpponentIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaOpponentViewReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int OpponentIndex
	{
		get
		{
			return OpponentIndex_;
		}
		set
		{
			OpponentIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaOpponentViewReq()
	{
	}

	[DebuggerNonUserCode]
	public ArenaOpponentViewReq(ArenaOpponentViewReq _1)
		: this()
	{
		OpponentIndex_ = _1.OpponentIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaOpponentViewReq Clone()
	{
		return new ArenaOpponentViewReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaOpponentViewReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaOpponentViewReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (OpponentIndex != _1.OpponentIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OpponentIndex != 0)
		{
			num ^= OpponentIndex.GetHashCode();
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
		if (OpponentIndex != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(OpponentIndex);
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
		if (OpponentIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OpponentIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaOpponentViewReq _1)
	{
		if (_1 != null)
		{
			if (_1.OpponentIndex != 0)
			{
				OpponentIndex = _1.OpponentIndex;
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
				OpponentIndex = _1.ReadInt32();
			}
		}
	}
}
