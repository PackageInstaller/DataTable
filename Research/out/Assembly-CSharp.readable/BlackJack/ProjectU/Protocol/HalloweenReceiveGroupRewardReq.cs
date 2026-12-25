using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HalloweenReceiveGroupRewardReq : IMessage<HalloweenReceiveGroupRewardReq>, IMessage, IEquatable<HalloweenReceiveGroupRewardReq>, IDeepCloneable<HalloweenReceiveGroupRewardReq>
{
	private static readonly MessageParser<HalloweenReceiveGroupRewardReq> _parser = new MessageParser<HalloweenReceiveGroupRewardReq>(() => new HalloweenReceiveGroupRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int GroupIdFieldNumber = 1;

	private int GroupId_;

	[DebuggerNonUserCode]
	public static MessageParser<HalloweenReceiveGroupRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HalloweenReflection.Descriptor.MessageTypes.get_Item(0);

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
	public HalloweenReceiveGroupRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public HalloweenReceiveGroupRewardReq(HalloweenReceiveGroupRewardReq p1)
		: this()
	{
		GroupId_ = p1.GroupId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HalloweenReceiveGroupRewardReq Clone()
	{
		return new HalloweenReceiveGroupRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HalloweenReceiveGroupRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(HalloweenReceiveGroupRewardReq p1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HalloweenReceiveGroupRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.GroupId != 0)
			{
				GroupId = p1.GroupId;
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
				GroupId = p1.ReadInt32();
			}
		}
	}
}
