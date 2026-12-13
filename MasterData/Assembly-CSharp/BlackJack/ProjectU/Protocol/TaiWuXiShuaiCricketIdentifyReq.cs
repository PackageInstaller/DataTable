using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TaiWuXiShuaiCricketIdentifyReq : IMessage<TaiWuXiShuaiCricketIdentifyReq>, IMessage, IEquatable<TaiWuXiShuaiCricketIdentifyReq>, IDeepCloneable<TaiWuXiShuaiCricketIdentifyReq>
{
	private static readonly MessageParser<TaiWuXiShuaiCricketIdentifyReq> _parser = new MessageParser<TaiWuXiShuaiCricketIdentifyReq>(() => new TaiWuXiShuaiCricketIdentifyReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int CricketUidFieldNumber = 2;

	private long CricketUid_;

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXiShuaiCricketIdentifyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(25);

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
	public long CricketUid
	{
		get
		{
			return CricketUid_;
		}
		set
		{
			CricketUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCricketIdentifyReq()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCricketIdentifyReq(TaiWuXiShuaiCricketIdentifyReq _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		CricketUid_ = _1.CricketUid_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCricketIdentifyReq Clone()
	{
		return new TaiWuXiShuaiCricketIdentifyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TaiWuXiShuaiCricketIdentifyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiCricketIdentifyReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (CricketUid != _1.CricketUid)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (CricketUid != 0L)
		{
			num ^= CricketUid.GetHashCode();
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
		if (EntryId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EntryId);
		}
		if (CricketUid != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(CricketUid);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (CricketUid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CricketUid);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaiWuXiShuaiCricketIdentifyReq _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.CricketUid != 0L)
			{
				CricketUid = _1.CricketUid;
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
				EntryId = _1.ReadInt32();
				break;
			case 16u:
				CricketUid = _1.ReadInt64();
				break;
			}
		}
	}
}
