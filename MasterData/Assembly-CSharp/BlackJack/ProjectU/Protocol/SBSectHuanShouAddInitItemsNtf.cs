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
	public SBSectHuanShouAddInitItemsNtf(SBSectHuanShouAddInitItemsNtf _1)
		: this()
	{
		ItemList_ = _1.ItemList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouAddInitItemsNtf Clone()
	{
		return new SBSectHuanShouAddInitItemsNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectHuanShouAddInitItemsNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouAddInitItemsNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!ItemList_.Equals(_1.ItemList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		ItemList_.WriteTo(_1, _repeated_ItemList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(SBSectHuanShouAddInitItemsNtf _1)
	{
		if (_1 != null)
		{
			ItemList_.Add(_1.ItemList_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				ItemList_.AddEntriesFrom(_1, _repeated_ItemList_codec);
			}
		}
	}
}
