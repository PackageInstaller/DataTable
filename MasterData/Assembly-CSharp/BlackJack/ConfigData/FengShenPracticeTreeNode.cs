using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class FengShenPracticeTreeNode : IMessage<FengShenPracticeTreeNode>, IMessage, IEquatable<FengShenPracticeTreeNode>, IDeepCloneable<FengShenPracticeTreeNode>
{
	private static readonly MessageParser<FengShenPracticeTreeNode> _parser = new MessageParser<FengShenPracticeTreeNode>(() => new FengShenPracticeTreeNode());

	private UnknownFieldSet _unknownFields;

	public const int LayerFieldNumber = 1;

	private int Layer_;

	public const int NodeIdFieldNumber = 2;

	private int NodeId_;

	[DebuggerNonUserCode]
	public static MessageParser<FengShenPracticeTreeNode> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(95);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Layer
	{
		get
		{
			return Layer_;
		}
		set
		{
			Layer_ = value;
		}
	}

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
	public FengShenPracticeTreeNode()
	{
	}

	[DebuggerNonUserCode]
	public FengShenPracticeTreeNode(FengShenPracticeTreeNode p1)
		: this()
	{
		Layer_ = p1.Layer_;
		NodeId_ = p1.NodeId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenPracticeTreeNode Clone()
	{
		return new FengShenPracticeTreeNode(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FengShenPracticeTreeNode);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenPracticeTreeNode p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Layer != p1.Layer)
		{
			return false;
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
		if (Layer != 0)
		{
			num ^= Layer.GetHashCode();
		}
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
		if (Layer != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Layer);
		}
		if (NodeId != 0)
		{
			p1.WriteRawTag(16);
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
		if (Layer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Layer);
		}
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
	public void MergeFrom(FengShenPracticeTreeNode p1)
	{
		if (p1 != null)
		{
			if (p1.Layer != 0)
			{
				Layer = p1.Layer;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Layer = p1.ReadInt32();
				break;
			case 16u:
				NodeId = p1.ReadInt32();
				break;
			}
		}
	}
}
