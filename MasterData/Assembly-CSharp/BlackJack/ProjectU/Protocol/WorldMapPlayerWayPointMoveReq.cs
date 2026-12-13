using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WorldMapPlayerWayPointMoveReq : IMessage<WorldMapPlayerWayPointMoveReq>, IMessage, IEquatable<WorldMapPlayerWayPointMoveReq>, IDeepCloneable<WorldMapPlayerWayPointMoveReq>
{
	private static readonly MessageParser<WorldMapPlayerWayPointMoveReq> _parser = new MessageParser<WorldMapPlayerWayPointMoveReq>(() => new WorldMapPlayerWayPointMoveReq());

	private UnknownFieldSet _unknownFields;

	public const int DestinationFieldNumber = 1;

	private int Destination_;

	[DebuggerNonUserCode]
	public static MessageParser<WorldMapPlayerWayPointMoveReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WorldMapReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Destination
	{
		get
		{
			return Destination_;
		}
		set
		{
			Destination_ = value;
		}
	}

	[DebuggerNonUserCode]
	public WorldMapPlayerWayPointMoveReq()
	{
	}

	[DebuggerNonUserCode]
	public WorldMapPlayerWayPointMoveReq(WorldMapPlayerWayPointMoveReq _1)
		: this()
	{
		Destination_ = _1.Destination_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WorldMapPlayerWayPointMoveReq Clone()
	{
		return new WorldMapPlayerWayPointMoveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as WorldMapPlayerWayPointMoveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(WorldMapPlayerWayPointMoveReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Destination != _1.Destination)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Destination != 0)
		{
			num ^= Destination.GetHashCode();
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
		if (Destination != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Destination);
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
		if (Destination != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Destination);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WorldMapPlayerWayPointMoveReq _1)
	{
		if (_1 != null)
		{
			if (_1.Destination != 0)
			{
				Destination = _1.Destination;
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
				Destination = _1.ReadInt32();
			}
		}
	}
}
