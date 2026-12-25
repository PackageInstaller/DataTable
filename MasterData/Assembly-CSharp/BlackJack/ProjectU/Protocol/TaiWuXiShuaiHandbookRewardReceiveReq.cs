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
	public TaiWuXiShuaiHandbookRewardReceiveReq(TaiWuXiShuaiHandbookRewardReceiveReq p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		XiShuaiNum_ = p1.XiShuaiNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiHandbookRewardReceiveReq Clone()
	{
		return new TaiWuXiShuaiHandbookRewardReceiveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TaiWuXiShuaiHandbookRewardReceiveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiHandbookRewardReceiveReq p1)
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
		if (XiShuaiNum != p1.XiShuaiNum)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (XiShuaiNum != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(XiShuaiNum);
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
	public void MergeFrom(TaiWuXiShuaiHandbookRewardReceiveReq p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.XiShuaiNum != 0)
			{
				XiShuaiNum = p1.XiShuaiNum;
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
				XiShuaiNum = p1.ReadInt32();
				break;
			}
		}
	}
}
