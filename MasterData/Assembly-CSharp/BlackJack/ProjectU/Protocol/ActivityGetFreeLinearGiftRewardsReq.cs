using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ActivityGetFreeLinearGiftRewardsReq : IMessage<ActivityGetFreeLinearGiftRewardsReq>, IMessage, IEquatable<ActivityGetFreeLinearGiftRewardsReq>, IDeepCloneable<ActivityGetFreeLinearGiftRewardsReq>
{
	private static readonly MessageParser<ActivityGetFreeLinearGiftRewardsReq> _parser = new MessageParser<ActivityGetFreeLinearGiftRewardsReq>(() => new ActivityGetFreeLinearGiftRewardsReq());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int GiftIdFieldNumber = 2;

	private int GiftId_;

	[DebuggerNonUserCode]
	public static MessageParser<ActivityGetFreeLinearGiftRewardsReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(46);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GiftId
	{
		get
		{
			return GiftId_;
		}
		set
		{
			GiftId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActivityGetFreeLinearGiftRewardsReq()
	{
	}

	[DebuggerNonUserCode]
	public ActivityGetFreeLinearGiftRewardsReq(ActivityGetFreeLinearGiftRewardsReq _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		GiftId_ = _1.GiftId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityGetFreeLinearGiftRewardsReq Clone()
	{
		return new ActivityGetFreeLinearGiftRewardsReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ActivityGetFreeLinearGiftRewardsReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityGetFreeLinearGiftRewardsReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (GiftId != _1.GiftId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (GiftId != 0)
		{
			num ^= GiftId.GetHashCode();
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
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(InstanceId);
		}
		if (GiftId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(GiftId);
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
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (GiftId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GiftId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ActivityGetFreeLinearGiftRewardsReq _1)
	{
		if (_1 != null)
		{
			if (_1.InstanceId != 0L)
			{
				InstanceId = _1.InstanceId;
			}
			if (_1.GiftId != 0)
			{
				GiftId = _1.GiftId;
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
				InstanceId = _1.ReadUInt64();
				break;
			case 16u:
				GiftId = _1.ReadInt32();
				break;
			}
		}
	}
}
