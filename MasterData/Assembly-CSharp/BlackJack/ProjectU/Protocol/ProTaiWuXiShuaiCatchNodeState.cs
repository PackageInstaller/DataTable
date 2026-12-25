using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTaiWuXiShuaiCatchNodeState : IMessage<ProTaiWuXiShuaiCatchNodeState>, IMessage, IEquatable<ProTaiWuXiShuaiCatchNodeState>, IDeepCloneable<ProTaiWuXiShuaiCatchNodeState>
{
	private static readonly MessageParser<ProTaiWuXiShuaiCatchNodeState> _parser = new MessageParser<ProTaiWuXiShuaiCatchNodeState>(() => new ProTaiWuXiShuaiCatchNodeState());

	private UnknownFieldSet _unknownFields;

	public const int CatchNodeIdFieldNumber = 1;

	private int CatchNodeId_;

	public const int CurrentCountFieldNumber = 2;

	private int CurrentCount_;

	public const int LastRecoverTimeFieldNumber = 3;

	private int LastRecoverTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTaiWuXiShuaiCatchNodeState> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CatchNodeId
	{
		get
		{
			return CatchNodeId_;
		}
		set
		{
			CatchNodeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurrentCount
	{
		get
		{
			return CurrentCount_;
		}
		set
		{
			CurrentCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastRecoverTime
	{
		get
		{
			return LastRecoverTime_;
		}
		set
		{
			LastRecoverTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCatchNodeState()
	{
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCatchNodeState(ProTaiWuXiShuaiCatchNodeState p1)
		: this()
	{
		CatchNodeId_ = p1.CatchNodeId_;
		CurrentCount_ = p1.CurrentCount_;
		LastRecoverTime_ = p1.LastRecoverTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCatchNodeState Clone()
	{
		return new ProTaiWuXiShuaiCatchNodeState(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTaiWuXiShuaiCatchNodeState);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiCatchNodeState p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CatchNodeId != p1.CatchNodeId)
		{
			return false;
		}
		if (CurrentCount != p1.CurrentCount)
		{
			return false;
		}
		if (LastRecoverTime != p1.LastRecoverTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CatchNodeId != 0)
		{
			num ^= CatchNodeId.GetHashCode();
		}
		if (CurrentCount != 0)
		{
			num ^= CurrentCount.GetHashCode();
		}
		if (LastRecoverTime != 0)
		{
			num ^= LastRecoverTime.GetHashCode();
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
		if (CatchNodeId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CatchNodeId);
		}
		if (CurrentCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CurrentCount);
		}
		if (LastRecoverTime != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LastRecoverTime);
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
		if (CatchNodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CatchNodeId);
		}
		if (CurrentCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentCount);
		}
		if (LastRecoverTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastRecoverTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTaiWuXiShuaiCatchNodeState p1)
	{
		if (p1 != null)
		{
			if (p1.CatchNodeId != 0)
			{
				CatchNodeId = p1.CatchNodeId;
			}
			if (p1.CurrentCount != 0)
			{
				CurrentCount = p1.CurrentCount;
			}
			if (p1.LastRecoverTime != 0)
			{
				LastRecoverTime = p1.LastRecoverTime;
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
				CatchNodeId = p1.ReadInt32();
				break;
			case 16u:
				CurrentCount = p1.ReadInt32();
				break;
			case 24u:
				LastRecoverTime = p1.ReadInt32();
				break;
			}
		}
	}
}
