using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SweepFortuitousWayPointsReq : IMessage<SweepFortuitousWayPointsReq>, IMessage, IEquatable<SweepFortuitousWayPointsReq>, IDeepCloneable<SweepFortuitousWayPointsReq>
{
	private static readonly MessageParser<SweepFortuitousWayPointsReq> _parser = new MessageParser<SweepFortuitousWayPointsReq>(() => new SweepFortuitousWayPointsReq());

	private UnknownFieldSet _unknownFields;

	public const int WayPointIdAndEventIdFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_WayPointIdAndEventId_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> WayPointIdAndEventId_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<SweepFortuitousWayPointsReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WorldMapReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> WayPointIdAndEventId => WayPointIdAndEventId_;

	[DebuggerNonUserCode]
	public SweepFortuitousWayPointsReq()
	{
	}

	[DebuggerNonUserCode]
	public SweepFortuitousWayPointsReq(SweepFortuitousWayPointsReq _1)
		: this()
	{
		WayPointIdAndEventId_ = _1.WayPointIdAndEventId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SweepFortuitousWayPointsReq Clone()
	{
		return new SweepFortuitousWayPointsReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SweepFortuitousWayPointsReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SweepFortuitousWayPointsReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!WayPointIdAndEventId.Equals(_1.WayPointIdAndEventId))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= WayPointIdAndEventId.GetHashCode();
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
		WayPointIdAndEventId_.WriteTo(_1, _map_WayPointIdAndEventId_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += WayPointIdAndEventId_.CalculateSize(_map_WayPointIdAndEventId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SweepFortuitousWayPointsReq _1)
	{
		if (_1 != null)
		{
			WayPointIdAndEventId_.Add(_1.WayPointIdAndEventId_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				WayPointIdAndEventId_.AddEntriesFrom(_1, _map_WayPointIdAndEventId_codec);
			}
		}
	}
}
