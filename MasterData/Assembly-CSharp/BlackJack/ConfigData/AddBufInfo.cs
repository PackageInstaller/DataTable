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
	public AddBufInfo(AddBufInfo _1)
		: this()
	{
		BufId_ = _1.BufId_;
		FilterId_ = _1.FilterId_;
		MaxCount_ = _1.MaxCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AddBufInfo Clone()
	{
		return new AddBufInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AddBufInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(AddBufInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BufId != _1.BufId)
		{
			return false;
		}
		if (FilterId != _1.FilterId)
		{
			return false;
		}
		if (MaxCount != _1.MaxCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (BufId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(BufId);
		}
		if (FilterId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(FilterId);
		}
		if (MaxCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MaxCount);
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
	public void MergeFrom(AddBufInfo _1)
	{
		if (_1 != null)
		{
			if (_1.BufId != 0)
			{
				BufId = _1.BufId;
			}
			if (_1.FilterId != 0)
			{
				FilterId = _1.FilterId;
			}
			if (_1.MaxCount != 0)
			{
				MaxCount = _1.MaxCount;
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
				BufId = _1.ReadInt32();
				break;
			case 16u:
				FilterId = _1.ReadInt32();
				break;
			case 24u:
				MaxCount = _1.ReadInt32();
				break;
			}
		}
	}
}
