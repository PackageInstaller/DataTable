using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CompletedMakeMoneyGameAck : IMessage<CompletedMakeMoneyGameAck>, IMessage, IEquatable<CompletedMakeMoneyGameAck>, IDeepCloneable<CompletedMakeMoneyGameAck>
{
	private static readonly MessageParser<CompletedMakeMoneyGameAck> _parser = new MessageParser<CompletedMakeMoneyGameAck>(() => new CompletedMakeMoneyGameAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int Enemy2CountMapFieldNumber = 2;

	private static readonly MapField<int, int>.Codec _map_Enemy2CountMap_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<int, int> Enemy2CountMap_ = new MapField<int, int>();

	public const int BagItemsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_BagItems_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> BagItems_ = new RepeatedField<ProBagItemInfo>();

	public const int ScoreOffsetFieldNumber = 4;

	private int ScoreOffset_;

	[DebuggerNonUserCode]
	public static MessageParser<CompletedMakeMoneyGameAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(35);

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
	public MapField<int, int> Enemy2CountMap => Enemy2CountMap_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> BagItems => BagItems_;

	[DebuggerNonUserCode]
	public int ScoreOffset
	{
		get
		{
			return ScoreOffset_;
		}
		set
		{
			ScoreOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CompletedMakeMoneyGameAck()
	{
	}

	[DebuggerNonUserCode]
	public CompletedMakeMoneyGameAck(CompletedMakeMoneyGameAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Enemy2CountMap_ = p1.Enemy2CountMap_.Clone();
		BagItems_ = p1.BagItems_.Clone();
		ScoreOffset_ = p1.ScoreOffset_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CompletedMakeMoneyGameAck Clone()
	{
		return new CompletedMakeMoneyGameAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CompletedMakeMoneyGameAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CompletedMakeMoneyGameAck p1)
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
		if (!Enemy2CountMap.Equals(p1.Enemy2CountMap))
		{
			return false;
		}
		if (!BagItems_.Equals(p1.BagItems_))
		{
			return false;
		}
		if (ScoreOffset != p1.ScoreOffset)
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
		num ^= Enemy2CountMap.GetHashCode();
		num ^= BagItems_.GetHashCode();
		if (ScoreOffset != 0)
		{
			num ^= ScoreOffset.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		Enemy2CountMap_.WriteTo(p1, _map_Enemy2CountMap_codec);
		BagItems_.WriteTo(p1, _repeated_BagItems_codec);
		if (ScoreOffset != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ScoreOffset);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += Enemy2CountMap_.CalculateSize(_map_Enemy2CountMap_codec);
		num += BagItems_.CalculateSize(_repeated_BagItems_codec);
		if (ScoreOffset != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreOffset);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CompletedMakeMoneyGameAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			Enemy2CountMap_.Add(p1.Enemy2CountMap_);
			BagItems_.Add(p1.BagItems_);
			if (p1.ScoreOffset != 0)
			{
				ScoreOffset = p1.ScoreOffset;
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
				Result = p1.ReadInt32();
				break;
			case 18u:
				Enemy2CountMap_.AddEntriesFrom(p1, _map_Enemy2CountMap_codec);
				break;
			case 26u:
				BagItems_.AddEntriesFrom(p1, _repeated_BagItems_codec);
				break;
			case 32u:
				ScoreOffset = p1.ReadInt32();
				break;
			}
		}
	}
}
