using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class BufCategoryFilter : IMessage<BufCategoryFilter>, IMessage, IEquatable<BufCategoryFilter>, IDeepCloneable<BufCategoryFilter>
{
	private static readonly MessageParser<BufCategoryFilter> _parser = new MessageParser<BufCategoryFilter>(() => new BufCategoryFilter());

	private UnknownFieldSet _unknownFields;

	public const int BufCategoryFieldNumber = 1;

	private BufCategory BufCategory_;

	public const int IsIncludeFieldNumber = 2;

	private int IsInclude_;

	[DebuggerNonUserCode]
	public static MessageParser<BufCategoryFilter> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(33);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public BufCategory BufCategory
	{
		get
		{
			return BufCategory_;
		}
		set
		{
			BufCategory_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IsInclude
	{
		get
		{
			return IsInclude_;
		}
		set
		{
			IsInclude_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BufCategoryFilter()
	{
	}

	[DebuggerNonUserCode]
	public BufCategoryFilter(BufCategoryFilter p1)
		: this()
	{
		BufCategory_ = p1.BufCategory_;
		IsInclude_ = p1.IsInclude_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BufCategoryFilter Clone()
	{
		return new BufCategoryFilter(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BufCategoryFilter);
	}

	[DebuggerNonUserCode]
	public bool Equals(BufCategoryFilter p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BufCategory != p1.BufCategory)
		{
			return false;
		}
		if (IsInclude != p1.IsInclude)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BufCategory != BufCategory.BufCategory_None)
		{
			num ^= BufCategory.GetHashCode();
		}
		if (IsInclude != 0)
		{
			num ^= IsInclude.GetHashCode();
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
		if (BufCategory != BufCategory.BufCategory_None)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)BufCategory);
		}
		if (IsInclude != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(IsInclude);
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
		if (BufCategory != BufCategory.BufCategory_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BufCategory);
		}
		if (IsInclude != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IsInclude);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BufCategoryFilter p1)
	{
		if (p1 != null)
		{
			if (p1.BufCategory != BufCategory.BufCategory_None)
			{
				BufCategory = p1.BufCategory;
			}
			if (p1.IsInclude != 0)
			{
				IsInclude = p1.IsInclude;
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
				BufCategory_ = (BufCategory)p1.ReadEnum();
				break;
			case 16u:
				IsInclude = p1.ReadInt32();
				break;
			}
		}
	}
}
