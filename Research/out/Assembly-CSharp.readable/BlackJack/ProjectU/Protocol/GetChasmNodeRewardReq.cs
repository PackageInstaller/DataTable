using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetChasmNodeRewardReq : IMessage<GetChasmNodeRewardReq>, IMessage, IEquatable<GetChasmNodeRewardReq>, IDeepCloneable<GetChasmNodeRewardReq>
{
	private static readonly MessageParser<GetChasmNodeRewardReq> _parser = new MessageParser<GetChasmNodeRewardReq>(() => new GetChasmNodeRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int ChasmIdFieldNumber = 1;

	private int ChasmId_;

	public const int NodeIdFieldNumber = 2;

	private int NodeId_;

	[DebuggerNonUserCode]
	public static MessageParser<GetChasmNodeRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GlobalEventReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ChasmId
	{
		get
		{
			return ChasmId_;
		}
		set
		{
			ChasmId_ = value;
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
	public GetChasmNodeRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public GetChasmNodeRewardReq(GetChasmNodeRewardReq p1)
		: this()
	{
		ChasmId_ = p1.ChasmId_;
		NodeId_ = p1.NodeId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetChasmNodeRewardReq Clone()
	{
		return new GetChasmNodeRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GetChasmNodeRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetChasmNodeRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ChasmId != p1.ChasmId)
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
		if (ChasmId != 0)
		{
			num ^= ChasmId.GetHashCode();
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
		if (ChasmId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ChasmId);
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
		if (ChasmId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChasmId);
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
	public void MergeFrom(GetChasmNodeRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.ChasmId != 0)
			{
				ChasmId = p1.ChasmId;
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
				ChasmId = p1.ReadInt32();
				break;
			case 16u:
				NodeId = p1.ReadInt32();
				break;
			}
		}
	}
}
