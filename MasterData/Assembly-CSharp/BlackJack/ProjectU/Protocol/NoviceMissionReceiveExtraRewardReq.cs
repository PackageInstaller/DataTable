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
	public NoviceMissionReceiveExtraRewardReq(NoviceMissionReceiveExtraRewardReq _1)
		: this()
	{
		GroupId_ = _1.GroupId_;
		Point_ = _1.Point_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public NoviceMissionReceiveExtraRewardReq Clone()
	{
		return new NoviceMissionReceiveExtraRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as NoviceMissionReceiveExtraRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(NoviceMissionReceiveExtraRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (Point != _1.Point)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (GroupId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(GroupId);
		}
		if (Point != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Point);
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
	public void MergeFrom(NoviceMissionReceiveExtraRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.GroupId != 0)
			{
				GroupId = _1.GroupId;
			}
			if (_1.Point != 0)
			{
				Point = _1.Point;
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
				GroupId = _1.ReadInt32();
				break;
			case 16u:
				Point = _1.ReadInt32();
				break;
			}
		}
	}
}
