using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UnlockFlowerPoolNodeCompletedNtf : IMessage<UnlockFlowerPoolNodeCompletedNtf>, IMessage, IEquatable<UnlockFlowerPoolNodeCompletedNtf>, IDeepCloneable<UnlockFlowerPoolNodeCompletedNtf>
{
	private static readonly MessageParser<UnlockFlowerPoolNodeCompletedNtf> _parser = new MessageParser<UnlockFlowerPoolNodeCompletedNtf>(() => new UnlockFlowerPoolNodeCompletedNtf());

	private UnknownFieldSet _unknownFields;

	public const int NodeIdFieldNumber = 1;

	private int NodeId_;

	[DebuggerNonUserCode]
	public static MessageParser<UnlockFlowerPoolNodeCompletedNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(8);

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
	public UnlockFlowerPoolNodeCompletedNtf()
	{
	}

	[DebuggerNonUserCode]
	public UnlockFlowerPoolNodeCompletedNtf(UnlockFlowerPoolNodeCompletedNtf p1)
		: this()
	{
		NodeId_ = p1.NodeId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UnlockFlowerPoolNodeCompletedNtf Clone()
	{
		return new UnlockFlowerPoolNodeCompletedNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as UnlockFlowerPoolNodeCompletedNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(UnlockFlowerPoolNodeCompletedNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (NodeId != p1.NodeId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (NodeId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(NodeId);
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
	public void MergeFrom(UnlockFlowerPoolNodeCompletedNtf p1)
	{
		if (p1 != null)
		{
			if (p1.NodeId != 0)
			{
				NodeId = p1.NodeId;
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
				NodeId = p1.ReadInt32();
			}
		}
	}
}
