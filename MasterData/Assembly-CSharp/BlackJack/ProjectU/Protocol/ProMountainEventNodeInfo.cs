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
	public ProMountainEventNodeInfo(ProMountainEventNodeInfo _1)
		: this()
	{
		Node_ = _1.Node_;
		EventInfos_ = _1.EventInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMountainEventNodeInfo Clone()
	{
		return new ProMountainEventNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProMountainEventNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMountainEventNodeInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Node != _1.Node)
		{
			return false;
		}
		if (!EventInfos_.Equals(_1.EventInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Node != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Node);
		}
		EventInfos_.WriteTo(_1, _repeated_EventInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProMountainEventNodeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Node != 0)
			{
				Node = _1.Node;
			}
			EventInfos_.Add(_1.EventInfos_);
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
				Node = _1.ReadInt32();
				break;
			case 18u:
				EventInfos_.AddEntriesFrom(_1, _repeated_EventInfos_codec);
				break;
			}
		}
	}
}
