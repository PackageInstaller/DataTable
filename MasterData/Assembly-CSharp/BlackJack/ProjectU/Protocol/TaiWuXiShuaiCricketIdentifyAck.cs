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
	public TaiWuXiShuaiCricketIdentifyAck(TaiWuXiShuaiCricketIdentifyAck _1)
		: this()
	{
		Result_ = _1.Result_;
		EntryId_ = _1.EntryId_;
		SourceCricketUid_ = _1.SourceCricketUid_;
		Success_ = _1.Success_;
		NewCricketInfo_ = ((_1.NewCricketInfo_ != null) ? _1.NewCricketInfo_.Clone() : null);
		CricketLuck_ = _1.CricketLuck_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCricketIdentifyAck Clone()
	{
		return new TaiWuXiShuaiCricketIdentifyAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TaiWuXiShuaiCricketIdentifyAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiCricketIdentifyAck _1)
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
		if (SourceCricketUid != _1.SourceCricketUid)
		{
			return false;
		}
		if (Success != _1.Success)
		{
			return false;
		}
		if (!object.Equals(NewCricketInfo, _1.NewCricketInfo))
		{
			return false;
		}
		if (CricketLuck != _1.CricketLuck)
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
		if (SourceCricketUid != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(SourceCricketUid);
		}
		if (Success)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(Success);
		}
		if (NewCricketInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(NewCricketInfo);
		}
		if (CricketLuck != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CricketLuck);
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
	public void MergeFrom(TaiWuXiShuaiCricketIdentifyAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.EntryId != 0)
		{
			EntryId = _1.EntryId;
		}
		if (_1.SourceCricketUid != 0L)
		{
			SourceCricketUid = _1.SourceCricketUid;
		}
		if (_1.Success)
		{
			Success = _1.Success;
		}
		if (_1.NewCricketInfo_ != null)
		{
			if (NewCricketInfo_ == null)
			{
				NewCricketInfo_ = new ProTaiWuXiShuaiCricketInfo();
			}
			NewCricketInfo.MergeFrom(_1.NewCricketInfo);
		}
		if (_1.CricketLuck != 0)
		{
			CricketLuck = _1.CricketLuck;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				SourceCricketUid = _1.ReadInt64();
				break;
			case 32u:
				Success = _1.ReadBool();
				break;
			case 42u:
				if (NewCricketInfo_ == null)
				{
					NewCricketInfo_ = new ProTaiWuXiShuaiCricketInfo();
				}
				_1.ReadMessage(NewCricketInfo_);
				break;
			case 48u:
				CricketLuck = _1.ReadInt32();
				break;
			}
		}
	}
}
