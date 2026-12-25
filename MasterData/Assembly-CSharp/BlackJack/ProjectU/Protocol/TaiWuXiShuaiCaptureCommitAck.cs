using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TaiWuXiShuaiCaptureCommitAck : IMessage<TaiWuXiShuaiCaptureCommitAck>, IMessage, IEquatable<TaiWuXiShuaiCaptureCommitAck>, IDeepCloneable<TaiWuXiShuaiCaptureCommitAck>
{
	private static readonly MessageParser<TaiWuXiShuaiCaptureCommitAck> _parser = new MessageParser<TaiWuXiShuaiCaptureCommitAck>(() => new TaiWuXiShuaiCaptureCommitAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int SessionIdFieldNumber = 3;

	private long SessionId_;

	public const int GridIndexFieldNumber = 4;

	private int GridIndex_;

	public const int CatchPointIdFieldNumber = 5;

	private int CatchPointId_;

	public const int CricketInfoFieldNumber = 6;

	private ProTaiWuXiShuaiCricketInfo CricketInfo_;

	public const int CricketLuckFieldNumber = 7;

	private int CricketLuck_;

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXiShuaiCaptureCommitAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(16);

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
	public int CatchPointId
	{
		get
		{
			return CatchPointId_;
		}
		set
		{
			CatchPointId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCricketInfo CricketInfo
	{
		get
		{
			return CricketInfo_;
		}
		set
		{
			CricketInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CricketLuck
	{
		get
		{
			return CricketLuck_;
		}
		set
		{
			CricketLuck_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCaptureCommitAck()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCaptureCommitAck(TaiWuXiShuaiCaptureCommitAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		SessionId_ = p1.SessionId_;
		GridIndex_ = p1.GridIndex_;
		CatchPointId_ = p1.CatchPointId_;
		CricketInfo_ = ((p1.CricketInfo_ != null) ? p1.CricketInfo_.Clone() : null);
		CricketLuck_ = p1.CricketLuck_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCaptureCommitAck Clone()
	{
		return new TaiWuXiShuaiCaptureCommitAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TaiWuXiShuaiCaptureCommitAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiCaptureCommitAck p1)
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
		if (GridIndex != p1.GridIndex)
		{
			return false;
		}
		if (CatchPointId != p1.CatchPointId)
		{
			return false;
		}
		if (!object.Equals(CricketInfo, p1.CricketInfo))
		{
			return false;
		}
		if (CricketLuck != p1.CricketLuck)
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
		if (GridIndex != 0)
		{
			num ^= GridIndex.GetHashCode();
		}
		if (CatchPointId != 0)
		{
			num ^= CatchPointId.GetHashCode();
		}
		if (CricketInfo_ != null)
		{
			num ^= CricketInfo.GetHashCode();
		}
		if (CricketLuck != 0)
		{
			num ^= CricketLuck.GetHashCode();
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
		if (GridIndex != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(GridIndex);
		}
		if (CatchPointId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CatchPointId);
		}
		if (CricketInfo_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(CricketInfo);
		}
		if (CricketLuck != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(CricketLuck);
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
		if (GridIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridIndex);
		}
		if (CatchPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CatchPointId);
		}
		if (CricketInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CricketInfo);
		}
		if (CricketLuck != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CricketLuck);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaiWuXiShuaiCaptureCommitAck p1)
	{
		if (p1 == null)
		{
			return;
		}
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
		if (p1.GridIndex != 0)
		{
			GridIndex = p1.GridIndex;
		}
		if (p1.CatchPointId != 0)
		{
			CatchPointId = p1.CatchPointId;
		}
		if (p1.CricketInfo_ != null)
		{
			if (CricketInfo_ == null)
			{
				CricketInfo_ = new ProTaiWuXiShuaiCricketInfo();
			}
			CricketInfo.MergeFrom(p1.CricketInfo);
		}
		if (p1.CricketLuck != 0)
		{
			CricketLuck = p1.CricketLuck;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				GridIndex = p1.ReadInt32();
				break;
			case 40u:
				CatchPointId = p1.ReadInt32();
				break;
			case 50u:
				if (CricketInfo_ == null)
				{
					CricketInfo_ = new ProTaiWuXiShuaiCricketInfo();
				}
				p1.ReadMessage(CricketInfo_);
				break;
			case 56u:
				CricketLuck = p1.ReadInt32();
				break;
			}
		}
	}
}
