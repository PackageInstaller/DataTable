using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ItemTreasureBoxAutoDecomposeAck : IMessage<ItemTreasureBoxAutoDecomposeAck>, IMessage, IEquatable<ItemTreasureBoxAutoDecomposeAck>, IDeepCloneable<ItemTreasureBoxAutoDecomposeAck>
{
	private static readonly MessageParser<ItemTreasureBoxAutoDecomposeAck> _parser = new MessageParser<ItemTreasureBoxAutoDecomposeAck>(() => new ItemTreasureBoxAutoDecomposeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int DecomposeItemIdsFieldNumber = 2;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_DecomposeItemIds_codec = FieldCodec.ForMessage(18u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> DecomposeItemIds_ = new RepeatedField<ProBagItemInfo>();

	public const int GetMaterialsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_GetMaterials_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> GetMaterials_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ItemTreasureBoxAutoDecomposeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> DecomposeItemIds => DecomposeItemIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> GetMaterials => GetMaterials_;

	[DebuggerNonUserCode]
	public ItemTreasureBoxAutoDecomposeAck()
	{
	}

	[DebuggerNonUserCode]
	public ItemTreasureBoxAutoDecomposeAck(ItemTreasureBoxAutoDecomposeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		DecomposeItemIds_ = p1.DecomposeItemIds_.Clone();
		GetMaterials_ = p1.GetMaterials_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ItemTreasureBoxAutoDecomposeAck Clone()
	{
		return new ItemTreasureBoxAutoDecomposeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ItemTreasureBoxAutoDecomposeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ItemTreasureBoxAutoDecomposeAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (!DecomposeItemIds_.Equals(p1.DecomposeItemIds_))
		{
			return false;
		}
		if (!GetMaterials_.Equals(p1.GetMaterials_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		num ^= DecomposeItemIds_.GetHashCode();
		num ^= GetMaterials_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		DecomposeItemIds_.WriteTo(p1, _repeated_DecomposeItemIds_codec);
		GetMaterials_.WriteTo(p1, _repeated_GetMaterials_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += DecomposeItemIds_.CalculateSize(_repeated_DecomposeItemIds_codec);
		num += GetMaterials_.CalculateSize(_repeated_GetMaterials_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ItemTreasureBoxAutoDecomposeAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			DecomposeItemIds_.Add(p1.DecomposeItemIds_);
			GetMaterials_.Add(p1.GetMaterials_);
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
				Result = p1.ReadInt32();
				break;
			case 18u:
				DecomposeItemIds_.AddEntriesFrom(p1, _repeated_DecomposeItemIds_codec);
				break;
			case 26u:
				GetMaterials_.AddEntriesFrom(p1, _repeated_GetMaterials_codec);
				break;
			}
		}
	}
}
