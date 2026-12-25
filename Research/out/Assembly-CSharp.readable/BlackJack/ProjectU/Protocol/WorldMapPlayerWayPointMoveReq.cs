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
	public WorldMapPlayerWayPointMoveReq(WorldMapPlayerWayPointMoveReq p1)
		: this()
	{
		Destination_ = p1.Destination_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WorldMapPlayerWayPointMoveReq Clone()
	{
		return new WorldMapPlayerWayPointMoveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as WorldMapPlayerWayPointMoveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(WorldMapPlayerWayPointMoveReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Destination != p1.Destination)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Destination != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Destination);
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
	public void MergeFrom(WorldMapPlayerWayPointMoveReq p1)
	{
		if (p1 != null)
		{
			if (p1.Destination != 0)
			{
				Destination = p1.Destination;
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
				Destination = p1.ReadInt32();
			}
		}
	}
}
