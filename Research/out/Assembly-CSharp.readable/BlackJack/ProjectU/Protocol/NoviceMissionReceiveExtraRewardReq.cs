using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class NoviceMissionReceiveExtraRewardReq : IMessage<NoviceMissionReceiveExtraRewardReq>, IMessage, IEquatable<NoviceMissionReceiveExtraRewardReq>, IDeepCloneable<NoviceMissionReceiveExtraRewardReq>
{
	private static readonly MessageParser<NoviceMissionReceiveExtraRewardReq> _parser = new MessageParser<NoviceMissionReceiveExtraRewardReq>(() => new NoviceMissionReceiveExtraRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int GroupIdFieldNumber = 1;

	private int GroupId_;

	public const int PointFieldNumber = 2;

	private int Point_;

	[DebuggerNonUserCode]
	public static MessageParser<NoviceMissionReceiveExtraRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Point
	{
		get
		{
			return Point_;
		}
		set
		{
			Point_ = value;
		}
	}

	[DebuggerNonUserCode]
	public NoviceMissionReceiveExtraRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public NoviceMissionReceiveExtraRewardReq(NoviceMissionReceiveExtraRewardReq p1)
		: this()
	{
		GroupId_ = p1.GroupId_;
		Point_ = p1.Point_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public NoviceMissionReceiveExtraRewardReq Clone()
	{
		return new NoviceMissionReceiveExtraRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as NoviceMissionReceiveExtraRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(NoviceMissionReceiveExtraRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (Point != p1.Point)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (Point != 0)
		{
			num ^= Point.GetHashCode();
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
		if (GroupId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GroupId);
		}
		if (Point != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Point);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (Point != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Point);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NoviceMissionReceiveExtraRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.GroupId != 0)
			{
				GroupId = p1.GroupId;
			}
			if (p1.Point != 0)
			{
				Point = p1.Point;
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
				GroupId = p1.ReadInt32();
				break;
			case 16u:
				Point = p1.ReadInt32();
				break;
			}
		}
	}
}
