using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class AddBufInfo : IMessage<AddBufInfo>, IMessage, IEquatable<AddBufInfo>, IDeepCloneable<AddBufInfo>
{
	private static readonly MessageParser<AddBufInfo> _parser = new MessageParser<AddBufInfo>(() => new AddBufInfo());

	private UnknownFieldSet _unknownFields;

	public const int BufIdFieldNumber = 1;

	private int BufId_;

	public const int FilterIdFieldNumber = 2;

	private int FilterId_;

	public const int MaxCountFieldNumber = 3;

	private int MaxCount_;

	[DebuggerNonUserCode]
	public static MessageParser<AddBufInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BufId
	{
		get
		{
			return BufId_;
		}
		set
		{
			BufId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FilterId
	{
		get
		{
			return FilterId_;
		}
		set
		{
			FilterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxCount
	{
		get
		{
			return MaxCount_;
		}
		set
		{
			MaxCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AddBufInfo()
	{
	}

	[DebuggerNonUserCode]
	public AddBufInfo(AddBufInfo p1)
		: this()
	{
		BufId_ = p1.BufId_;
		FilterId_ = p1.FilterId_;
		MaxCount_ = p1.MaxCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AddBufInfo Clone()
	{
		return new AddBufInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AddBufInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(AddBufInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BufId != p1.BufId)
		{
			return false;
		}
		if (FilterId != p1.FilterId)
		{
			return false;
		}
		if (MaxCount != p1.MaxCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BufId != 0)
		{
			num ^= BufId.GetHashCode();
		}
		if (FilterId != 0)
		{
			num ^= FilterId.GetHashCode();
		}
		if (MaxCount != 0)
		{
			num ^= MaxCount.GetHashCode();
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
		if (BufId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(BufId);
		}
		if (FilterId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(FilterId);
		}
		if (MaxCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MaxCount);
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
		if (BufId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BufId);
		}
		if (FilterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FilterId);
		}
		if (MaxCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AddBufInfo p1)
	{
		if (p1 != null)
		{
			if (p1.BufId != 0)
			{
				BufId = p1.BufId;
			}
			if (p1.FilterId != 0)
			{
				FilterId = p1.FilterId;
			}
			if (p1.MaxCount != 0)
			{
				MaxCount = p1.MaxCount;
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
				BufId = p1.ReadInt32();
				break;
			case 16u:
				FilterId = p1.ReadInt32();
				break;
			case 24u:
				MaxCount = p1.ReadInt32();
				break;
			}
		}
	}
}
