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
	public ProChasmNodeInfo(ProChasmNodeInfo _1)
		: this()
	{
		NodeId_ = _1.NodeId_;
		IsCompleted_ = _1.IsCompleted_;
		BossKillerUserId_ = _1.BossKillerUserId_;
		CompletedTime_ = _1.CompletedTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChasmNodeInfo Clone()
	{
		return new ProChasmNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProChasmNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChasmNodeInfo _1)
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
		if (IsCompleted != _1.IsCompleted)
		{
			return false;
		}
		if (BossKillerUserId != _1.BossKillerUserId)
		{
			return false;
		}
		if (CompletedTime != _1.CompletedTime)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (NodeId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(NodeId);
		}
		if (IsCompleted)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsCompleted);
		}
		if (BossKillerUserId.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(BossKillerUserId);
		}
		if (CompletedTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(CompletedTime);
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
	public void MergeFrom(ProChasmNodeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.NodeId != 0)
			{
				NodeId = _1.NodeId;
			}
			if (_1.IsCompleted)
			{
				IsCompleted = _1.IsCompleted;
			}
			if (_1.BossKillerUserId.Length != 0)
			{
				BossKillerUserId = _1.BossKillerUserId;
			}
			if (_1.CompletedTime != 0L)
			{
				CompletedTime = _1.CompletedTime;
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
				NodeId = _1.ReadInt32();
				break;
			case 16u:
				IsCompleted = _1.ReadBool();
				break;
			case 26u:
				BossKillerUserId = _1.ReadString();
				break;
			case 32u:
				CompletedTime = _1.ReadInt64();
				break;
			}
		}
	}
}
