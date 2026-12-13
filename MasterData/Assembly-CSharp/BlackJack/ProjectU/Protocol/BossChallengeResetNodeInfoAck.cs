using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BossChallengeResetNodeInfoAck : IMessage<BossChallengeResetNodeInfoAck>, IMessage, IEquatable<BossChallengeResetNodeInfoAck>, IDeepCloneable<BossChallengeResetNodeInfoAck>
{
	private static readonly MessageParser<BossChallengeResetNodeInfoAck> _parser = new MessageParser<BossChallengeResetNodeInfoAck>(() => new BossChallengeResetNodeInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int NodeIdFieldNumber = 2;

	private int NodeId_;

	[DebuggerNonUserCode]
	public static MessageParser<BossChallengeResetNodeInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BossChallengeReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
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
	public BossChallengeResetNodeInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public BossChallengeResetNodeInfoAck(BossChallengeResetNodeInfoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		NodeId_ = _1.NodeId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BossChallengeResetNodeInfoAck Clone()
	{
		return new BossChallengeResetNodeInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BossChallengeResetNodeInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BossChallengeResetNodeInfoAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (NodeId != 0)
		{
			_1.WriteRawTag(16);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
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
	public void MergeFrom(BossChallengeResetNodeInfoAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				NodeId = _1.ReadInt32();
				break;
			}
		}
	}
}
