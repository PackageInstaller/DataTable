using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMountainEventNodeInfo : IMessage<ProMountainEventNodeInfo>, IMessage, IEquatable<ProMountainEventNodeInfo>, IDeepCloneable<ProMountainEventNodeInfo>
{
	private static readonly MessageParser<ProMountainEventNodeInfo> _parser = new MessageParser<ProMountainEventNodeInfo>(() => new ProMountainEventNodeInfo());

	private UnknownFieldSet _unknownFields;

	public const int NodeFieldNumber = 1;

	private int Node_;

	public const int EventInfosFieldNumber = 2;

	private static readonly FieldCodec<ProMountainEventInfo> _repeated_EventInfos_codec = FieldCodec.ForMessage(18u, ProMountainEventInfo.Parser);

	private readonly RepeatedField<ProMountainEventInfo> EventInfos_ = new RepeatedField<ProMountainEventInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProMountainEventNodeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(143);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Node
	{
		get
		{
			return Node_;
		}
		set
		{
			Node_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProMountainEventInfo> EventInfos => EventInfos_;

	[DebuggerNonUserCode]
	public ProMountainEventNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProMountainEventNodeInfo(ProMountainEventNodeInfo p1)
		: this()
	{
		Node_ = p1.Node_;
		EventInfos_ = p1.EventInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMountainEventNodeInfo Clone()
	{
		return new ProMountainEventNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProMountainEventNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMountainEventNodeInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Node != p1.Node)
		{
			return false;
		}
		if (!EventInfos_.Equals(p1.EventInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Node != 0)
		{
			num ^= Node.GetHashCode();
		}
		num ^= EventInfos_.GetHashCode();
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
		if (Node != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Node);
		}
		EventInfos_.WriteTo(p1, _repeated_EventInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Node != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Node);
		}
		num += EventInfos_.CalculateSize(_repeated_EventInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMountainEventNodeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Node != 0)
			{
				Node = p1.Node;
			}
			EventInfos_.Add(p1.EventInfos_);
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
				Node = p1.ReadInt32();
				break;
			case 18u:
				EventInfos_.AddEntriesFrom(p1, _repeated_EventInfos_codec);
				break;
			}
		}
	}
}
