using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TaiWuXiShuaiCaptureToolUseReq : IMessage<TaiWuXiShuaiCaptureToolUseReq>, IMessage, IEquatable<TaiWuXiShuaiCaptureToolUseReq>, IDeepCloneable<TaiWuXiShuaiCaptureToolUseReq>
{
	private static readonly MessageParser<TaiWuXiShuaiCaptureToolUseReq> _parser = new MessageParser<TaiWuXiShuaiCaptureToolUseReq>(() => new TaiWuXiShuaiCaptureToolUseReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int SessionIdFieldNumber = 2;

	private long SessionId_;

	public const int ToolIdFieldNumber = 3;

	private int ToolId_;

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXiShuaiCaptureToolUseReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public TaiWuXiShuaiCaptureToolUseReq()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCaptureToolUseReq(TaiWuXiShuaiCaptureToolUseReq p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		SessionId_ = p1.SessionId_;
		ToolId_ = p1.ToolId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCaptureToolUseReq Clone()
	{
		return new TaiWuXiShuaiCaptureToolUseReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TaiWuXiShuaiCaptureToolUseReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiCaptureToolUseReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (SessionId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(SessionId);
		}
		if (ToolId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ToolId);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaiWuXiShuaiCaptureToolUseReq p1)
	{
		if (p1 != null)
		{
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
				EntryId = p1.ReadInt32();
				break;
			case 16u:
				SessionId = p1.ReadInt64();
				break;
			case 24u:
				ToolId = p1.ReadInt32();
				break;
			}
		}
	}
}
