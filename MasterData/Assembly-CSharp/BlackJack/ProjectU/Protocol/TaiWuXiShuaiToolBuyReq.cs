using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TaiWuXiShuaiToolBuyReq : IMessage<TaiWuXiShuaiToolBuyReq>, IMessage, IEquatable<TaiWuXiShuaiToolBuyReq>, IDeepCloneable<TaiWuXiShuaiToolBuyReq>
{
	private static readonly MessageParser<TaiWuXiShuaiToolBuyReq> _parser = new MessageParser<TaiWuXiShuaiToolBuyReq>(() => new TaiWuXiShuaiToolBuyReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int ToolIdFieldNumber = 2;

	private int ToolId_;

	public const int CountFieldNumber = 3;

	private int Count_;

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXiShuaiToolBuyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(9);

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
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiToolBuyReq()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiToolBuyReq(TaiWuXiShuaiToolBuyReq _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		ToolId_ = _1.ToolId_;
		Count_ = _1.Count_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiToolBuyReq Clone()
	{
		return new TaiWuXiShuaiToolBuyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TaiWuXiShuaiToolBuyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiToolBuyReq _1)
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
		if (ToolId != _1.ToolId)
		{
			return false;
		}
		if (Count != _1.Count)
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
		if (ToolId != 0)
		{
			num ^= ToolId.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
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
		if (ToolId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ToolId);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Count);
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
		if (ToolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ToolId);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaiWuXiShuaiToolBuyReq _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.ToolId != 0)
			{
				ToolId = _1.ToolId;
			}
			if (_1.Count != 0)
			{
				Count = _1.Count;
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
				ToolId = _1.ReadInt32();
				break;
			case 24u:
				Count = _1.ReadInt32();
				break;
			}
		}
	}
}
