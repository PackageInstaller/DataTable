using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChasmNodeCompletedNtf : IMessage<ChasmNodeCompletedNtf>, IMessage, IEquatable<ChasmNodeCompletedNtf>, IDeepCloneable<ChasmNodeCompletedNtf>
{
	private static readonly MessageParser<ChasmNodeCompletedNtf> _parser = new MessageParser<ChasmNodeCompletedNtf>(() => new ChasmNodeCompletedNtf());

	private UnknownFieldSet _unknownFields;

	public const int ChasmIdFieldNumber = 1;

	private int ChasmId_;

	public const int NodeIdFieldNumber = 2;

	private int NodeId_;

	public const int IsCompletedFieldNumber = 3;

	private bool IsCompleted_;

	public const int CompletedTimeFieldNumber = 4;

	private long CompletedTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ChasmNodeCompletedNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GlobalEventReflection.Descriptor.MessageTypes.get_Item(4);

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
	public bool IsCompleted
	{
		get
		{
			return IsCompleted_;
		}
		set
		{
			IsCompleted_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long CompletedTime
	{
		get
		{
			return CompletedTime_;
		}
		set
		{
			CompletedTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ChasmNodeCompletedNtf()
	{
	}

	[DebuggerNonUserCode]
	public ChasmNodeCompletedNtf(ChasmNodeCompletedNtf p1)
		: this()
	{
		ChasmId_ = p1.ChasmId_;
		NodeId_ = p1.NodeId_;
		IsCompleted_ = p1.IsCompleted_;
		CompletedTime_ = p1.CompletedTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChasmNodeCompletedNtf Clone()
	{
		return new ChasmNodeCompletedNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ChasmNodeCompletedNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChasmNodeCompletedNtf p1)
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
		if (IsCompleted != p1.IsCompleted)
		{
			return false;
		}
		if (CompletedTime != p1.CompletedTime)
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
		if (IsCompleted)
		{
			num ^= IsCompleted.GetHashCode();
		}
		if (CompletedTime != 0L)
		{
			num ^= CompletedTime.GetHashCode();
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
		if (IsCompleted)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsCompleted);
		}
		if (CompletedTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(CompletedTime);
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
		if (IsCompleted)
		{
			num += 2;
		}
		if (CompletedTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CompletedTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChasmNodeCompletedNtf p1)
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
			if (p1.IsCompleted)
			{
				IsCompleted = p1.IsCompleted;
			}
			if (p1.CompletedTime != 0L)
			{
				CompletedTime = p1.CompletedTime;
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
			case 24u:
				IsCompleted = p1.ReadBool();
				break;
			case 32u:
				CompletedTime = p1.ReadInt64();
				break;
			}
		}
	}
}
