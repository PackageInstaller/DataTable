using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_ItemUpdateNotify : IMessage<SC_ItemUpdateNotify>, IMessage, IEquatable<SC_ItemUpdateNotify>, IDeepCloneable<SC_ItemUpdateNotify>
{
	private static readonly MessageParser<SC_ItemUpdateNotify> _parser = new MessageParser<SC_ItemUpdateNotify>(() => new SC_ItemUpdateNotify());

	private UnknownFieldSet _unknownFields;

	public const int ItemFieldNumber = 1;

	private static readonly FieldCodec<ItemData> _repeated_item_codec = FieldCodec.ForMessage(10u, ItemData.Parser);

	private readonly RepeatedField<ItemData> item_ = new RepeatedField<ItemData>();

	public const int RewardSourceFieldNumber = 2;

	private int rewardSource_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_ItemUpdateNotify> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ItemReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ItemData> Item => item_;

	[DebuggerNonUserCode]
	public int RewardSource
	{
		get
		{
			return rewardSource_;
		}
		set
		{
			rewardSource_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_ItemUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	public SC_ItemUpdateNotify(SC_ItemUpdateNotify other)
		: this()
	{
		item_ = other.item_.Clone();
		rewardSource_ = other.rewardSource_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ItemUpdateNotify Clone()
	{
		return new SC_ItemUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ItemUpdateNotify);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ItemUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!item_.Equals(other.item_))
		{
			return false;
		}
		if (RewardSource != other.RewardSource)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= item_.GetHashCode();
		if (RewardSource != 0)
		{
			num ^= RewardSource.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		item_.WriteTo(output, _repeated_item_codec);
		if (RewardSource != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(RewardSource);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += item_.CalculateSize(_repeated_item_codec);
		if (RewardSource != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardSource);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ItemUpdateNotify other)
	{
		if (other != null)
		{
			item_.Add(other.item_);
			if (other.RewardSource != 0)
			{
				RewardSource = other.RewardSource;
			}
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
				item_.AddEntriesFrom(input, _repeated_item_codec);
				break;
			case 16u:
				RewardSource = input.ReadInt32();
				break;
			}
		}
	}
}
