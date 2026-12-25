using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProChasmNodeInfo : IMessage<ProChasmNodeInfo>, IMessage, IEquatable<ProChasmNodeInfo>, IDeepCloneable<ProChasmNodeInfo>
{
	private static readonly MessageParser<ProChasmNodeInfo> _parser = new MessageParser<ProChasmNodeInfo>(() => new ProChasmNodeInfo());

	private UnknownFieldSet _unknownFields;

	public const int NodeIdFieldNumber = 1;

	private int NodeId_;

	public const int IsCompletedFieldNumber = 2;

	private bool IsCompleted_;

	public const int BossKillerUserIdFieldNumber = 3;

	private string BossKillerUserId_ = "";

	public const int CompletedTimeFieldNumber = 4;

	private long CompletedTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProChasmNodeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GlobalEventReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BossKillerUserId
	{
		get
		{
			return BossKillerUserId_;
		}
		set
		{
			BossKillerUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public ProChasmNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProChasmNodeInfo(ProChasmNodeInfo p1)
		: this()
	{
		NodeId_ = p1.NodeId_;
		IsCompleted_ = p1.IsCompleted_;
		BossKillerUserId_ = p1.BossKillerUserId_;
		CompletedTime_ = p1.CompletedTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChasmNodeInfo Clone()
	{
		return new ProChasmNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProChasmNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChasmNodeInfo p1)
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
		if (IsCompleted != p1.IsCompleted)
		{
			return false;
		}
		if (BossKillerUserId != p1.BossKillerUserId)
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
		if (NodeId != 0)
		{
			num ^= NodeId.GetHashCode();
		}
		if (IsCompleted)
		{
			num ^= IsCompleted.GetHashCode();
		}
		if (BossKillerUserId.Length != 0)
		{
			num ^= BossKillerUserId.GetHashCode();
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
		if (NodeId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(NodeId);
		}
		if (IsCompleted)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsCompleted);
		}
		if (BossKillerUserId.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(BossKillerUserId);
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
		if (NodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NodeId);
		}
		if (IsCompleted)
		{
			num += 2;
		}
		if (BossKillerUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BossKillerUserId);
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
	public void MergeFrom(ProChasmNodeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.NodeId != 0)
			{
				NodeId = p1.NodeId;
			}
			if (p1.IsCompleted)
			{
				IsCompleted = p1.IsCompleted;
			}
			if (p1.BossKillerUserId.Length != 0)
			{
				BossKillerUserId = p1.BossKillerUserId;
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
				NodeId = p1.ReadInt32();
				break;
			case 16u:
				IsCompleted = p1.ReadBool();
				break;
			case 26u:
				BossKillerUserId = p1.ReadString();
				break;
			case 32u:
				CompletedTime = p1.ReadInt64();
				break;
			}
		}
	}
}
