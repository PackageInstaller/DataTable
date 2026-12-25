using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SelectWishJewelrySetTrackItemReq : IMessage<SelectWishJewelrySetTrackItemReq>, IMessage, IEquatable<SelectWishJewelrySetTrackItemReq>, IDeepCloneable<SelectWishJewelrySetTrackItemReq>
{
	private static readonly MessageParser<SelectWishJewelrySetTrackItemReq> _parser = new MessageParser<SelectWishJewelrySetTrackItemReq>(() => new SelectWishJewelrySetTrackItemReq());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 2;

	private int ActivityId_;

	public const int PoolIdFieldNumber = 3;

	private int PoolId_;

	public const int TrackItemIdFieldNumber = 4;

	private int TrackItemId_;

	[DebuggerNonUserCode]
	public static MessageParser<SelectWishJewelrySetTrackItemReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectWishJewelryReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SelectWishJewelrySetTrackItemReq()
	{
	}

	[DebuggerNonUserCode]
	public SelectWishJewelrySetTrackItemReq(SelectWishJewelrySetTrackItemReq p1)
		: this()
	{
		ActivityId_ = p1.ActivityId_;
		PoolId_ = p1.PoolId_;
		TrackItemId_ = p1.TrackItemId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectWishJewelrySetTrackItemReq Clone()
	{
		return new SelectWishJewelrySetTrackItemReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SelectWishJewelrySetTrackItemReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectWishJewelrySetTrackItemReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (PoolId != p1.PoolId)
		{
			return false;
		}
		if (TrackItemId != p1.TrackItemId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ActivityId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ActivityId);
		}
		if (PoolId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PoolId);
		}
		if (TrackItemId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TrackItemId);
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
	public void MergeFrom(SelectWishJewelrySetTrackItemReq p1)
	{
		if (p1 != null)
		{
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
			}
			if (p1.PoolId != 0)
			{
				PoolId = p1.PoolId;
			}
			if (p1.TrackItemId != 0)
			{
				TrackItemId = p1.TrackItemId;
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
			case 16u:
				ActivityId = p1.ReadInt32();
				break;
			case 24u:
				PoolId = p1.ReadInt32();
				break;
			case 32u:
				TrackItemId = p1.ReadInt32();
				break;
			}
		}
	}
}
