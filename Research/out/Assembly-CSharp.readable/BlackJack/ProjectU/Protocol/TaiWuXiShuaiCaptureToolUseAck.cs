using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TaiWuXiShuaiCaptureToolUseAck : IMessage<TaiWuXiShuaiCaptureToolUseAck>, IMessage, IEquatable<TaiWuXiShuaiCaptureToolUseAck>, IDeepCloneable<TaiWuXiShuaiCaptureToolUseAck>
{
	private static readonly MessageParser<TaiWuXiShuaiCaptureToolUseAck> _parser = new MessageParser<TaiWuXiShuaiCaptureToolUseAck>(() => new TaiWuXiShuaiCaptureToolUseAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int SessionIdFieldNumber = 3;

	private long SessionId_;

	public const int ToolIdFieldNumber = 4;

	private int ToolId_;

	public const int ToolCountFieldNumber = 5;

	private int ToolCount_;

	public const int UsedCountFieldNumber = 6;

	private int UsedCount_;

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXiShuaiCaptureToolUseAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(14);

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
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long SessionId
	{
		get
		{
			return SessionId_;
		}
		set
		{
			SessionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ToolId
	{
		get
		{
			return ToolId_;
		}
		set
		{
			ToolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ToolCount
	{
		get
		{
			return ToolCount_;
		}
		set
		{
			ToolCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UsedCount
	{
		get
		{
			return UsedCount_;
		}
		set
		{
			UsedCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCaptureToolUseAck()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCaptureToolUseAck(TaiWuXiShuaiCaptureToolUseAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		SessionId_ = p1.SessionId_;
		ToolId_ = p1.ToolId_;
		ToolCount_ = p1.ToolCount_;
		UsedCount_ = p1.UsedCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCaptureToolUseAck Clone()
	{
		return new TaiWuXiShuaiCaptureToolUseAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TaiWuXiShuaiCaptureToolUseAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiCaptureToolUseAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (SessionId != p1.SessionId)
		{
			return false;
		}
		if (ToolId != p1.ToolId)
		{
			return false;
		}
		if (ToolCount != p1.ToolCount)
		{
			return false;
		}
		if (UsedCount != p1.UsedCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (SessionId != 0L)
		{
			num ^= SessionId.GetHashCode();
		}
		if (ToolId != 0)
		{
			num ^= ToolId.GetHashCode();
		}
		if (ToolCount != 0)
		{
			num ^= ToolCount.GetHashCode();
		}
		if (UsedCount != 0)
		{
			num ^= UsedCount.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		if (SessionId != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(SessionId);
		}
		if (ToolId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ToolId);
		}
		if (ToolCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ToolCount);
		}
		if (UsedCount != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(UsedCount);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (SessionId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SessionId);
		}
		if (ToolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ToolId);
		}
		if (ToolCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ToolCount);
		}
		if (UsedCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UsedCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaiWuXiShuaiCaptureToolUseAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.SessionId != 0L)
			{
				SessionId = p1.SessionId;
			}
			if (p1.ToolId != 0)
			{
				ToolId = p1.ToolId;
			}
			if (p1.ToolCount != 0)
			{
				ToolCount = p1.ToolCount;
			}
			if (p1.UsedCount != 0)
			{
				UsedCount = p1.UsedCount;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				EntryId = p1.ReadInt32();
				break;
			case 24u:
				SessionId = p1.ReadInt64();
				break;
			case 32u:
				ToolId = p1.ReadInt32();
				break;
			case 40u:
				ToolCount = p1.ReadInt32();
				break;
			case 48u:
				UsedCount = p1.ReadInt32();
				break;
			}
		}
	}
}
