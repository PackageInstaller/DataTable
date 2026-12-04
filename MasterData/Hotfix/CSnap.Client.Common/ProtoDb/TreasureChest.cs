using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDb;

public sealed class TreasureChest : IMessage<TreasureChest>, IMessage, IEquatable<TreasureChest>, IDeepCloneable<TreasureChest>
{
	private static readonly MessageParser<TreasureChest> _parser = new MessageParser<TreasureChest>(() => new TreasureChest());

	private UnknownFieldSet _unknownFields;

	public const int TimeTreasureChestSlotListFieldNumber = 1;

	private static readonly FieldCodec<TimeTreasureChestSlot> _repeated_timeTreasureChestSlotList_codec = FieldCodec.ForMessage(10u, TimeTreasureChestSlot.Parser);

	private readonly RepeatedField<TimeTreasureChestSlot> timeTreasureChestSlotList_ = new RepeatedField<TimeTreasureChestSlot>();

	public const int TemporaryTimeTreasureChestMapFieldNumber = 2;

	private static readonly MapField<int, int>.Codec _map_temporaryTimeTreasureChestMap_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<int, int> temporaryTimeTreasureChestMap_ = new MapField<int, int>();

	public const int UnlockChestIdQueueFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_unlockChestIdQueue_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> unlockChestIdQueue_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<TreasureChest> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TreasureChestReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<TimeTreasureChestSlot> TimeTreasureChestSlotList => timeTreasureChestSlotList_;

	[DebuggerNonUserCode]
	public MapField<int, int> TemporaryTimeTreasureChestMap => temporaryTimeTreasureChestMap_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockChestIdQueue => unlockChestIdQueue_;

	[DebuggerNonUserCode]
	public TreasureChest()
	{
	}

	[DebuggerNonUserCode]
	public TreasureChest(TreasureChest other)
		: this()
	{
		timeTreasureChestSlotList_ = other.timeTreasureChestSlotList_.Clone();
		temporaryTimeTreasureChestMap_ = other.temporaryTimeTreasureChestMap_.Clone();
		unlockChestIdQueue_ = other.unlockChestIdQueue_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public TreasureChest Clone()
	{
		return new TreasureChest(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as TreasureChest);
	}

	[DebuggerNonUserCode]
	public bool Equals(TreasureChest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!timeTreasureChestSlotList_.Equals(other.timeTreasureChestSlotList_))
		{
			return false;
		}
		if (!TemporaryTimeTreasureChestMap.Equals(other.TemporaryTimeTreasureChestMap))
		{
			return false;
		}
		if (!unlockChestIdQueue_.Equals(other.unlockChestIdQueue_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= timeTreasureChestSlotList_.GetHashCode();
		num ^= TemporaryTimeTreasureChestMap.GetHashCode();
		num ^= unlockChestIdQueue_.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		timeTreasureChestSlotList_.WriteTo(output, _repeated_timeTreasureChestSlotList_codec);
		temporaryTimeTreasureChestMap_.WriteTo(output, _map_temporaryTimeTreasureChestMap_codec);
		unlockChestIdQueue_.WriteTo(output, _repeated_unlockChestIdQueue_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += timeTreasureChestSlotList_.CalculateSize(_repeated_timeTreasureChestSlotList_codec);
		num += temporaryTimeTreasureChestMap_.CalculateSize(_map_temporaryTimeTreasureChestMap_codec);
		num += unlockChestIdQueue_.CalculateSize(_repeated_unlockChestIdQueue_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TreasureChest other)
	{
		if (other != null)
		{
			timeTreasureChestSlotList_.Add(other.timeTreasureChestSlotList_);
			temporaryTimeTreasureChestMap_.Add(other.temporaryTimeTreasureChestMap_);
			unlockChestIdQueue_.Add(other.unlockChestIdQueue_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 10u:
				timeTreasureChestSlotList_.AddEntriesFrom(input, _repeated_timeTreasureChestSlotList_codec);
				break;
			case 18u:
				temporaryTimeTreasureChestMap_.AddEntriesFrom(input, _map_temporaryTimeTreasureChestMap_codec);
				break;
			case 24u:
			case 26u:
				unlockChestIdQueue_.AddEntriesFrom(input, _repeated_unlockChestIdQueue_codec);
				break;
			}
		}
	}
}
