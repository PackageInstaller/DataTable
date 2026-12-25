using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouAddInitItemsNtf : IMessage<SBSectHuanShouAddInitItemsNtf>, IMessage, IEquatable<SBSectHuanShouAddInitItemsNtf>, IDeepCloneable<SBSectHuanShouAddInitItemsNtf>
{
	private static readonly MessageParser<SBSectHuanShouAddInitItemsNtf> _parser = new MessageParser<SBSectHuanShouAddInitItemsNtf>(() => new SBSectHuanShouAddInitItemsNtf());

	private UnknownFieldSet _unknownFields;

	public const int ItemListFieldNumber = 1;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_ItemList_codec = FieldCodec.ForMessage(10u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> ItemList_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouAddInitItemsNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(38);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> ItemList => ItemList_;

	[DebuggerNonUserCode]
	public SBSectHuanShouAddInitItemsNtf()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouAddInitItemsNtf(SBSectHuanShouAddInitItemsNtf p1)
		: this()
	{
		ItemList_ = p1.ItemList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouAddInitItemsNtf Clone()
	{
		return new SBSectHuanShouAddInitItemsNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouAddInitItemsNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouAddInitItemsNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!ItemList_.Equals(p1.ItemList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ItemList_.GetHashCode();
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
		ItemList_.WriteTo(p1, _repeated_ItemList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += ItemList_.CalculateSize(_repeated_ItemList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouAddInitItemsNtf p1)
	{
		if (p1 != null)
		{
			ItemList_.Add(p1.ItemList_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				ItemList_.AddEntriesFrom(p1, _repeated_ItemList_codec);
			}
		}
	}
}
