using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TaiWuXiShuaiCommonCricketSetReq : IMessage<TaiWuXiShuaiCommonCricketSetReq>, IMessage, IEquatable<TaiWuXiShuaiCommonCricketSetReq>, IDeepCloneable<TaiWuXiShuaiCommonCricketSetReq>
{
	private static readonly MessageParser<TaiWuXiShuaiCommonCricketSetReq> _parser = new MessageParser<TaiWuXiShuaiCommonCricketSetReq>(() => new TaiWuXiShuaiCommonCricketSetReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int CricketUidsFieldNumber = 2;

	private static readonly FieldCodec<long> _repeated_CricketUids_codec = FieldCodec.ForInt64(18u);

	private readonly RepeatedField<long> CricketUids_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXiShuaiCommonCricketSetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(23);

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
	public RepeatedField<long> CricketUids => CricketUids_;

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCommonCricketSetReq()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCommonCricketSetReq(TaiWuXiShuaiCommonCricketSetReq _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		CricketUids_ = _1.CricketUids_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCommonCricketSetReq Clone()
	{
		return new TaiWuXiShuaiCommonCricketSetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TaiWuXiShuaiCommonCricketSetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiCommonCricketSetReq _1)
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
		if (!CricketUids_.Equals(_1.CricketUids_))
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
		num ^= CricketUids_.GetHashCode();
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
		CricketUids_.WriteTo(_1, _repeated_CricketUids_codec);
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
		num += CricketUids_.CalculateSize(_repeated_CricketUids_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaiWuXiShuaiCommonCricketSetReq _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			CricketUids_.Add(_1.CricketUids_);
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
			case 18u:
				CricketUids_.AddEntriesFrom(_1, _repeated_CricketUids_codec);
				break;
			}
		}
	}
}
