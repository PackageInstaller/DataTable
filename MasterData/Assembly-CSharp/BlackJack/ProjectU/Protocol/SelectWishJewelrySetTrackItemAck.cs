using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SelectWishJewelrySetTrackItemAck : IMessage<SelectWishJewelrySetTrackItemAck>, IMessage, IEquatable<SelectWishJewelrySetTrackItemAck>, IDeepCloneable<SelectWishJewelrySetTrackItemAck>
{
	private static readonly MessageParser<SelectWishJewelrySetTrackItemAck> _parser = new MessageParser<SelectWishJewelrySetTrackItemAck>(() => new SelectWishJewelrySetTrackItemAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ActivityIdFieldNumber = 2;

	private int ActivityId_;

	public const int PoolIdFieldNumber = 3;

	private int PoolId_;

	public const int TrackItemIdFieldNumber = 4;

	private int TrackItemId_;

	[DebuggerNonUserCode]
	public static MessageParser<SelectWishJewelrySetTrackItemAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectWishJewelryReflection.Descriptor.MessageTypes.get_Item(6);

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
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PoolId
	{
		get
		{
			return PoolId_;
		}
		set
		{
			PoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TrackItemId
	{
		get
		{
			return TrackItemId_;
		}
		set
		{
			TrackItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SelectWishJewelrySetTrackItemAck()
	{
	}

	[DebuggerNonUserCode]
	public SelectWishJewelrySetTrackItemAck(SelectWishJewelrySetTrackItemAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ActivityId_ = _1.ActivityId_;
		PoolId_ = _1.PoolId_;
		TrackItemId_ = _1.TrackItemId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectWishJewelrySetTrackItemAck Clone()
	{
		return new SelectWishJewelrySetTrackItemAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SelectWishJewelrySetTrackItemAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectWishJewelrySetTrackItemAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (PoolId != _1.PoolId)
		{
			return false;
		}
		if (TrackItemId != _1.TrackItemId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (PoolId != 0)
		{
			num ^= PoolId.GetHashCode();
		}
		if (TrackItemId != 0)
		{
			num ^= TrackItemId.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (ActivityId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ActivityId);
		}
		if (PoolId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PoolId);
		}
		if (TrackItemId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TrackItemId);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (PoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PoolId);
		}
		if (TrackItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrackItemId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SelectWishJewelrySetTrackItemAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
			}
			if (_1.PoolId != 0)
			{
				PoolId = _1.PoolId;
			}
			if (_1.TrackItemId != 0)
			{
				TrackItemId = _1.TrackItemId;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				ActivityId = _1.ReadInt32();
				break;
			case 24u:
				PoolId = _1.ReadInt32();
				break;
			case 32u:
				TrackItemId = _1.ReadInt32();
				break;
			}
		}
	}
}
