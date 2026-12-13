using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProClimbTowerWayPointInitInfo : IMessage<ProClimbTowerWayPointInitInfo>, IMessage, IEquatable<ProClimbTowerWayPointInitInfo>, IDeepCloneable<ProClimbTowerWayPointInitInfo>
{
	private static readonly MessageParser<ProClimbTowerWayPointInitInfo> _parser = new MessageParser<ProClimbTowerWayPointInitInfo>(() => new ProClimbTowerWayPointInitInfo());

	private UnknownFieldSet _unknownFields;

	public const int WayPointIdFieldNumber = 1;

	private int WayPointId_;

	public const int InitEventIdFieldNumber = 2;

	private int InitEventId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProClimbTowerWayPointInitInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(215);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int WayPointId
	{
		get
		{
			return WayPointId_;
		}
		set
		{
			WayPointId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitEventId
	{
		get
		{
			return InitEventId_;
		}
		set
		{
			InitEventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProClimbTowerWayPointInitInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProClimbTowerWayPointInitInfo(ProClimbTowerWayPointInitInfo _1)
		: this()
	{
		WayPointId_ = _1.WayPointId_;
		InitEventId_ = _1.InitEventId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProClimbTowerWayPointInitInfo Clone()
	{
		return new ProClimbTowerWayPointInitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProClimbTowerWayPointInitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProClimbTowerWayPointInitInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (WayPointId != _1.WayPointId)
		{
			return false;
		}
		if (InitEventId != _1.InitEventId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (WayPointId != 0)
		{
			num ^= WayPointId.GetHashCode();
		}
		if (InitEventId != 0)
		{
			num ^= InitEventId.GetHashCode();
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
		if (WayPointId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(WayPointId);
		}
		if (InitEventId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(InitEventId);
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
		if (WayPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WayPointId);
		}
		if (InitEventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitEventId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProClimbTowerWayPointInitInfo _1)
	{
		if (_1 != null)
		{
			if (_1.WayPointId != 0)
			{
				WayPointId = _1.WayPointId;
			}
			if (_1.InitEventId != 0)
			{
				InitEventId = _1.InitEventId;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				WayPointId = _1.ReadInt32();
				break;
			case 16u:
				InitEventId = _1.ReadInt32();
				break;
			}
		}
	}
}
