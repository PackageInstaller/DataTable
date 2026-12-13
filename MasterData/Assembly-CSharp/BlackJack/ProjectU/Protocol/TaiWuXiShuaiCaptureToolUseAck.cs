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
	public TaiWuXiShuaiCaptureToolUseAck(TaiWuXiShuaiCaptureToolUseAck _1)
		: this()
	{
		Result_ = _1.Result_;
		EntryId_ = _1.EntryId_;
		SessionId_ = _1.SessionId_;
		ToolId_ = _1.ToolId_;
		ToolCount_ = _1.ToolCount_;
		UsedCount_ = _1.UsedCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCaptureToolUseAck Clone()
	{
		return new TaiWuXiShuaiCaptureToolUseAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TaiWuXiShuaiCaptureToolUseAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiCaptureToolUseAck _1)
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
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (SessionId != _1.SessionId)
		{
			return false;
		}
		if (ToolId != _1.ToolId)
		{
			return false;
		}
		if (ToolCount != _1.ToolCount)
		{
			return false;
		}
		if (UsedCount != _1.UsedCount)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (EntryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EntryId);
		}
		if (SessionId != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(SessionId);
		}
		if (ToolId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ToolId);
		}
		if (ToolCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ToolCount);
		}
		if (UsedCount != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(UsedCount);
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
	public void MergeFrom(TaiWuXiShuaiCaptureToolUseAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.SessionId != 0L)
			{
				SessionId = _1.SessionId;
			}
			if (_1.ToolId != 0)
			{
				ToolId = _1.ToolId;
			}
			if (_1.ToolCount != 0)
			{
				ToolCount = _1.ToolCount;
			}
			if (_1.UsedCount != 0)
			{
				UsedCount = _1.UsedCount;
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
				EntryId = _1.ReadInt32();
				break;
			case 24u:
				SessionId = _1.ReadInt64();
				break;
			case 32u:
				ToolId = _1.ReadInt32();
				break;
			case 40u:
				ToolCount = _1.ReadInt32();
				break;
			case 48u:
				UsedCount = _1.ReadInt32();
				break;
			}
		}
	}
}
