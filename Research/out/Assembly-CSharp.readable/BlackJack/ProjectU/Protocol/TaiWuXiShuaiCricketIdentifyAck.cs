using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TaiWuXiShuaiCricketIdentifyAck : IMessage<TaiWuXiShuaiCricketIdentifyAck>, IMessage, IEquatable<TaiWuXiShuaiCricketIdentifyAck>, IDeepCloneable<TaiWuXiShuaiCricketIdentifyAck>
{
	private static readonly MessageParser<TaiWuXiShuaiCricketIdentifyAck> _parser = new MessageParser<TaiWuXiShuaiCricketIdentifyAck>(() => new TaiWuXiShuaiCricketIdentifyAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int SourceCricketUidFieldNumber = 3;

	private long SourceCricketUid_;

	public const int SuccessFieldNumber = 4;

	private bool Success_;

	public const int NewCricketInfoFieldNumber = 5;

	private ProTaiWuXiShuaiCricketInfo NewCricketInfo_;

	public const int CricketLuckFieldNumber = 6;

	private int CricketLuck_;

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXiShuaiCricketIdentifyAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(26);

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
	public long SourceCricketUid
	{
		get
		{
			return SourceCricketUid_;
		}
		set
		{
			SourceCricketUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Success
	{
		get
		{
			return Success_;
		}
		set
		{
			Success_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCricketInfo NewCricketInfo
	{
		get
		{
			return NewCricketInfo_;
		}
		set
		{
			NewCricketInfo_ = value;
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
	public TaiWuXiShuaiCricketIdentifyAck()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCricketIdentifyAck(TaiWuXiShuaiCricketIdentifyAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		SourceCricketUid_ = p1.SourceCricketUid_;
		Success_ = p1.Success_;
		NewCricketInfo_ = ((p1.NewCricketInfo_ != null) ? p1.NewCricketInfo_.Clone() : null);
		CricketLuck_ = p1.CricketLuck_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCricketIdentifyAck Clone()
	{
		return new TaiWuXiShuaiCricketIdentifyAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TaiWuXiShuaiCricketIdentifyAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiCricketIdentifyAck p1)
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
		if (SourceCricketUid != p1.SourceCricketUid)
		{
			return false;
		}
		if (Success != p1.Success)
		{
			return false;
		}
		if (!object.Equals(NewCricketInfo, p1.NewCricketInfo))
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
		if (SourceCricketUid != 0L)
		{
			num ^= SourceCricketUid.GetHashCode();
		}
		if (Success)
		{
			num ^= Success.GetHashCode();
		}
		if (NewCricketInfo_ != null)
		{
			num ^= NewCricketInfo.GetHashCode();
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
		if (SourceCricketUid != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(SourceCricketUid);
		}
		if (Success)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(Success);
		}
		if (NewCricketInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(NewCricketInfo);
		}
		if (CricketLuck != 0)
		{
			p1.WriteRawTag(48);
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
		if (SourceCricketUid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SourceCricketUid);
		}
		if (Success)
		{
			num += 2;
		}
		if (NewCricketInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NewCricketInfo);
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
	public void MergeFrom(TaiWuXiShuaiCricketIdentifyAck p1)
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
		if (p1.SourceCricketUid != 0L)
		{
			SourceCricketUid = p1.SourceCricketUid;
		}
		if (p1.Success)
		{
			Success = p1.Success;
		}
		if (p1.NewCricketInfo_ != null)
		{
			if (NewCricketInfo_ == null)
			{
				NewCricketInfo_ = new ProTaiWuXiShuaiCricketInfo();
			}
			NewCricketInfo.MergeFrom(p1.NewCricketInfo);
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
				SourceCricketUid = p1.ReadInt64();
				break;
			case 32u:
				Success = p1.ReadBool();
				break;
			case 42u:
				if (NewCricketInfo_ == null)
				{
					NewCricketInfo_ = new ProTaiWuXiShuaiCricketInfo();
				}
				p1.ReadMessage(NewCricketInfo_);
				break;
			case 48u:
				CricketLuck = p1.ReadInt32();
				break;
			}
		}
	}
}
