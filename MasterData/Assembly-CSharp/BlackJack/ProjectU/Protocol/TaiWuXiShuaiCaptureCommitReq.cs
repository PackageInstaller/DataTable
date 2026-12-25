using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TaiWuXiShuaiCaptureCommitReq : IMessage<TaiWuXiShuaiCaptureCommitReq>, IMessage, IEquatable<TaiWuXiShuaiCaptureCommitReq>, IDeepCloneable<TaiWuXiShuaiCaptureCommitReq>
{
	private static readonly MessageParser<TaiWuXiShuaiCaptureCommitReq> _parser = new MessageParser<TaiWuXiShuaiCaptureCommitReq>(() => new TaiWuXiShuaiCaptureCommitReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int SessionIdFieldNumber = 2;

	private long SessionId_;

	public const int GridIndexFieldNumber = 3;

	private int GridIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXiShuaiCaptureCommitReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(15);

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
	public int GridIndex
	{
		get
		{
			return GridIndex_;
		}
		set
		{
			GridIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCaptureCommitReq()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCaptureCommitReq(TaiWuXiShuaiCaptureCommitReq p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		SessionId_ = p1.SessionId_;
		GridIndex_ = p1.GridIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCaptureCommitReq Clone()
	{
		return new TaiWuXiShuaiCaptureCommitReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TaiWuXiShuaiCaptureCommitReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiCaptureCommitReq p1)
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
		if (GridIndex != p1.GridIndex)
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
		if (GridIndex != 0)
		{
			num ^= GridIndex.GetHashCode();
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
		if (GridIndex != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GridIndex);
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
		if (GridIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaiWuXiShuaiCaptureCommitReq p1)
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
			if (p1.GridIndex != 0)
			{
				GridIndex = p1.GridIndex;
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
				GridIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
