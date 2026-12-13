using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TaiWuXiShuaiHandbookRewardReceiveReq : IMessage<TaiWuXiShuaiHandbookRewardReceiveReq>, IMessage, IEquatable<TaiWuXiShuaiHandbookRewardReceiveReq>, IDeepCloneable<TaiWuXiShuaiHandbookRewardReceiveReq>
{
	private static readonly MessageParser<TaiWuXiShuaiHandbookRewardReceiveReq> _parser = new MessageParser<TaiWuXiShuaiHandbookRewardReceiveReq>(() => new TaiWuXiShuaiHandbookRewardReceiveReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int XiShuaiNumFieldNumber = 2;

	private int XiShuaiNum_;

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXiShuaiHandbookRewardReceiveReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(27);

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
	public int XiShuaiNum
	{
		get
		{
			return XiShuaiNum_;
		}
		set
		{
			XiShuaiNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiHandbookRewardReceiveReq()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiHandbookRewardReceiveReq(TaiWuXiShuaiHandbookRewardReceiveReq _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		XiShuaiNum_ = _1.XiShuaiNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiHandbookRewardReceiveReq Clone()
	{
		return new TaiWuXiShuaiHandbookRewardReceiveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TaiWuXiShuaiHandbookRewardReceiveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiHandbookRewardReceiveReq _1)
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
		if (XiShuaiNum != _1.XiShuaiNum)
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
		if (XiShuaiNum != 0)
		{
			num ^= XiShuaiNum.GetHashCode();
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
		if (XiShuaiNum != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(XiShuaiNum);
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
		if (XiShuaiNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(XiShuaiNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaiWuXiShuaiHandbookRewardReceiveReq _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.XiShuaiNum != 0)
			{
				XiShuaiNum = _1.XiShuaiNum;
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
				XiShuaiNum = _1.ReadInt32();
				break;
			}
		}
	}
}
