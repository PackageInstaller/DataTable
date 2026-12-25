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
	public ActivityGetFreeLinearGiftRewardsReq(ActivityGetFreeLinearGiftRewardsReq p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		GiftId_ = p1.GiftId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityGetFreeLinearGiftRewardsReq Clone()
	{
		return new ActivityGetFreeLinearGiftRewardsReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ActivityGetFreeLinearGiftRewardsReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityGetFreeLinearGiftRewardsReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (GiftId != p1.GiftId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(InstanceId);
		}
		if (GiftId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(GiftId);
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
	public void MergeFrom(ActivityGetFreeLinearGiftRewardsReq p1)
	{
		if (p1 != null)
		{
			if (p1.InstanceId != 0L)
			{
				InstanceId = p1.InstanceId;
			}
			if (p1.GiftId != 0)
			{
				GiftId = p1.GiftId;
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
				InstanceId = p1.ReadUInt64();
				break;
			case 16u:
				GiftId = p1.ReadInt32();
				break;
			}
		}
	}
}
