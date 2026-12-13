using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class SectionShow : IMessage<SectionShow>, IMessage, IEquatable<SectionShow>, IDeepCloneable<SectionShow>
{
	private static readonly MessageParser<SectionShow> _parser = new MessageParser<SectionShow>(() => new SectionShow());

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private int ItemId_;

	public const int PosIndexFieldNumber = 2;

	private int PosIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<SectionShow> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(180);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PosIndex
	{
		get
		{
			return PosIndex_;
		}
		set
		{
			PosIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SectionShow()
	{
	}

	[DebuggerNonUserCode]
	public SectionShow(SectionShow _1)
		: this()
	{
		ItemId_ = _1.ItemId_;
		PosIndex_ = _1.PosIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SectionShow Clone()
	{
		return new SectionShow(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SectionShow);
	}

	[DebuggerNonUserCode]
	public bool Equals(SectionShow _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ItemId != _1.ItemId)
		{
			return false;
		}
		if (PosIndex != _1.PosIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (PosIndex != 0)
		{
			num ^= PosIndex.GetHashCode();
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
		if (ItemId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ItemId);
		}
		if (PosIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PosIndex);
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
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (PosIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PosIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SectionShow _1)
	{
		if (_1 != null)
		{
			if (_1.ItemId != 0)
			{
				ItemId = _1.ItemId;
			}
			if (_1.PosIndex != 0)
			{
				PosIndex = _1.PosIndex;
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
				ItemId = _1.ReadInt32();
				break;
			case 16u:
				PosIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
