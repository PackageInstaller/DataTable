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
	public ProClimbTowerWayPointInitInfo(ProClimbTowerWayPointInitInfo p1)
		: this()
	{
		WayPointId_ = p1.WayPointId_;
		InitEventId_ = p1.InitEventId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProClimbTowerWayPointInitInfo Clone()
	{
		return new ProClimbTowerWayPointInitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProClimbTowerWayPointInitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProClimbTowerWayPointInitInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (WayPointId != p1.WayPointId)
		{
			return false;
		}
		if (InitEventId != p1.InitEventId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (WayPointId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(WayPointId);
		}
		if (InitEventId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(InitEventId);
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
	public void MergeFrom(ProClimbTowerWayPointInitInfo p1)
	{
		if (p1 != null)
		{
			if (p1.WayPointId != 0)
			{
				WayPointId = p1.WayPointId;
			}
			if (p1.InitEventId != 0)
			{
				InitEventId = p1.InitEventId;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				WayPointId = p1.ReadInt32();
				break;
			case 16u:
				InitEventId = p1.ReadInt32();
				break;
			}
		}
	}
}
