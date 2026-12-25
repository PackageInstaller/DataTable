using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulPlanRemoveReq : IMessage<SoulPlanRemoveReq>, IMessage, IEquatable<SoulPlanRemoveReq>, IDeepCloneable<SoulPlanRemoveReq>
{
	private static readonly MessageParser<SoulPlanRemoveReq> _parser = new MessageParser<SoulPlanRemoveReq>(() => new SoulPlanRemoveReq());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private int InstanceId_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulPlanRemoveReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SoulPlanReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SoulPlanRemoveReq()
	{
	}

	[DebuggerNonUserCode]
	public SoulPlanRemoveReq(SoulPlanRemoveReq p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulPlanRemoveReq Clone()
	{
		return new SoulPlanRemoveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulPlanRemoveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulPlanRemoveReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0)
		{
			num ^= InstanceId.GetHashCode();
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
		if (InstanceId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(InstanceId);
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
		if (InstanceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstanceId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulPlanRemoveReq p1)
	{
		if (p1 != null)
		{
			if (p1.InstanceId != 0)
			{
				InstanceId = p1.InstanceId;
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
				InstanceId = p1.ReadInt32();
			}
		}
	}
}
