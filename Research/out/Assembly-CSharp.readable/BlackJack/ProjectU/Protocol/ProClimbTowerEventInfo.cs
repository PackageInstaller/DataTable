using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProClimbTowerEventInfo : IMessage<ProClimbTowerEventInfo>, IMessage, IEquatable<ProClimbTowerEventInfo>, IDeepCloneable<ProClimbTowerEventInfo>
{
	private static readonly MessageParser<ProClimbTowerEventInfo> _parser = new MessageParser<ProClimbTowerEventInfo>(() => new ProClimbTowerEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int EventIdFieldNumber = 1;

	private int EventId_;

	public const int IsEventCompletedFieldNumber = 2;

	private bool IsEventCompleted_;

	public const int TreasureCardDropCardsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_TreasureCardDropCards_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> TreasureCardDropCards_ = new RepeatedField<int>();

	public const int TreasureCardStoreItemsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_TreasureCardStoreItems_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> TreasureCardStoreItems_ = new RepeatedField<int>();

	public const int TreasureCardStoreItemsForSaleFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_TreasureCardStoreItemsForSale_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> TreasureCardStoreItemsForSale_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProClimbTowerEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(214);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EventId
	{
		get
		{
			return EventId_;
		}
		set
		{
			EventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsEventCompleted
	{
		get
		{
			return IsEventCompleted_;
		}
		set
		{
			IsEventCompleted_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TreasureCardDropCards => TreasureCardDropCards_;

	[DebuggerNonUserCode]
	public RepeatedField<int> TreasureCardStoreItems => TreasureCardStoreItems_;

	[DebuggerNonUserCode]
	public RepeatedField<int> TreasureCardStoreItemsForSale => TreasureCardStoreItemsForSale_;

	[DebuggerNonUserCode]
	public ProClimbTowerEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProClimbTowerEventInfo(ProClimbTowerEventInfo p1)
		: this()
	{
		EventId_ = p1.EventId_;
		IsEventCompleted_ = p1.IsEventCompleted_;
		TreasureCardDropCards_ = p1.TreasureCardDropCards_.Clone();
		TreasureCardStoreItems_ = p1.TreasureCardStoreItems_.Clone();
		TreasureCardStoreItemsForSale_ = p1.TreasureCardStoreItemsForSale_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProClimbTowerEventInfo Clone()
	{
		return new ProClimbTowerEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProClimbTowerEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProClimbTowerEventInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EventId != p1.EventId)
		{
			return false;
		}
		if (IsEventCompleted != p1.IsEventCompleted)
		{
			return false;
		}
		if (!TreasureCardDropCards_.Equals(p1.TreasureCardDropCards_))
		{
			return false;
		}
		if (!TreasureCardStoreItems_.Equals(p1.TreasureCardStoreItems_))
		{
			return false;
		}
		if (!TreasureCardStoreItemsForSale_.Equals(p1.TreasureCardStoreItemsForSale_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (IsEventCompleted)
		{
			num ^= IsEventCompleted.GetHashCode();
		}
		num ^= TreasureCardDropCards_.GetHashCode();
		num ^= TreasureCardStoreItems_.GetHashCode();
		num ^= TreasureCardStoreItemsForSale_.GetHashCode();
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
		if (EventId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EventId);
		}
		if (IsEventCompleted)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsEventCompleted);
		}
		TreasureCardDropCards_.WriteTo(p1, _repeated_TreasureCardDropCards_codec);
		TreasureCardStoreItems_.WriteTo(p1, _repeated_TreasureCardStoreItems_codec);
		TreasureCardStoreItemsForSale_.WriteTo(p1, _repeated_TreasureCardStoreItemsForSale_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (IsEventCompleted)
		{
			num += 2;
		}
		num += TreasureCardDropCards_.CalculateSize(_repeated_TreasureCardDropCards_codec);
		num += TreasureCardStoreItems_.CalculateSize(_repeated_TreasureCardStoreItems_codec);
		num += TreasureCardStoreItemsForSale_.CalculateSize(_repeated_TreasureCardStoreItemsForSale_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProClimbTowerEventInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EventId != 0)
			{
				EventId = p1.EventId;
			}
			if (p1.IsEventCompleted)
			{
				IsEventCompleted = p1.IsEventCompleted;
			}
			TreasureCardDropCards_.Add(p1.TreasureCardDropCards_);
			TreasureCardStoreItems_.Add(p1.TreasureCardStoreItems_);
			TreasureCardStoreItemsForSale_.Add(p1.TreasureCardStoreItemsForSale_);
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
				EventId = p1.ReadInt32();
				break;
			case 16u:
				IsEventCompleted = p1.ReadBool();
				break;
			case 24u:
			case 26u:
				TreasureCardDropCards_.AddEntriesFrom(p1, _repeated_TreasureCardDropCards_codec);
				break;
			case 32u:
			case 34u:
				TreasureCardStoreItems_.AddEntriesFrom(p1, _repeated_TreasureCardStoreItems_codec);
				break;
			case 40u:
			case 42u:
				TreasureCardStoreItemsForSale_.AddEntriesFrom(p1, _repeated_TreasureCardStoreItemsForSale_codec);
				break;
			}
		}
	}
}
