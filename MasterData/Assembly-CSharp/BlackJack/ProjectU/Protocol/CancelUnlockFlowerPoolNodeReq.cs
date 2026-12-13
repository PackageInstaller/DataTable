using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CancelUnlockFlowerPoolNodeReq : IMessage<CancelUnlockFlowerPoolNodeReq>, IMessage, IEquatable<CancelUnlockFlowerPoolNodeReq>, IDeepCloneable<CancelUnlockFlowerPoolNodeReq>
{
	private static readonly MessageParser<CancelUnlockFlowerPoolNodeReq> _parser = new MessageParser<CancelUnlockFlowerPoolNodeReq>(() => new CancelUnlockFlowerPoolNodeReq());

	private UnknownFieldSet _unknownFields;

	public const int NodeIdFieldNumber = 1;

	private int NodeId_;

	[DebuggerNonUserCode]
	public static MessageParser<CancelUnlockFlowerPoolNodeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int NodeId
	{
		get
		{
			return NodeId_;
		}
		set
		{
			NodeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CancelUnlockFlowerPoolNodeReq()
	{
	}

	[DebuggerNonUserCode]
	public CancelUnlockFlowerPoolNodeReq(CancelUnlockFlowerPoolNodeReq _1)
		: this()
	{
		NodeId_ = _1.NodeId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CancelUnlockFlowerPoolNodeReq Clone()
	{
		return new CancelUnlockFlowerPoolNodeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CancelUnlockFlowerPoolNodeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CancelUnlockFlowerPoolNodeReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (NodeId != _1.NodeId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NodeId != 0)
		{
			num ^= NodeId.GetHashCode();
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
		if (NodeId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(NodeId);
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
		if (NodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NodeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CancelUnlockFlowerPoolNodeReq _1)
	{
		if (_1 != null)
		{
			if (_1.NodeId != 0)
			{
				NodeId = _1.NodeId;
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
				NodeId = _1.ReadInt32();
			}
		}
	}
}
