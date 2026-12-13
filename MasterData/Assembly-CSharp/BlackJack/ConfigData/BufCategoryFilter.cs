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
	public BufCategoryFilter(BufCategoryFilter _1)
		: this()
	{
		BufCategory_ = _1.BufCategory_;
		IsInclude_ = _1.IsInclude_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BufCategoryFilter Clone()
	{
		return new BufCategoryFilter(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BufCategoryFilter);
	}

	[DebuggerNonUserCode]
	public bool Equals(BufCategoryFilter _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BufCategory != _1.BufCategory)
		{
			return false;
		}
		if (IsInclude != _1.IsInclude)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (BufCategory != BufCategory.BufCategory_None)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)BufCategory);
		}
		if (IsInclude != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(IsInclude);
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
	public void MergeFrom(BufCategoryFilter _1)
	{
		if (_1 != null)
		{
			if (_1.BufCategory != BufCategory.BufCategory_None)
			{
				BufCategory = _1.BufCategory;
			}
			if (_1.IsInclude != 0)
			{
				IsInclude = _1.IsInclude;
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
				BufCategory_ = (BufCategory)_1.ReadEnum();
				break;
			case 16u:
				IsInclude = _1.ReadInt32();
				break;
			}
		}
	}
}
