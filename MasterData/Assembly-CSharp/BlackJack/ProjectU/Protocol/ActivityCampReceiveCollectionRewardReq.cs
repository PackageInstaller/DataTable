using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ActivityCampReceiveCollectionRewardReq : IMessage<ActivityCampReceiveCollectionRewardReq>, IMessage, IEquatable<ActivityCampReceiveCollectionRewardReq>, IDeepCloneable<ActivityCampReceiveCollectionRewardReq>
{
	private static readonly MessageParser<ActivityCampReceiveCollectionRewardReq> _parser = new MessageParser<ActivityCampReceiveCollectionRewardReq>(() => new ActivityCampReceiveCollectionRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int CollectionIdFieldNumber = 1;

	private int CollectionId_;

	[DebuggerNonUserCode]
	public static MessageParser<ActivityCampReceiveCollectionRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityCampReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CollectionId
	{
		get
		{
			return CollectionId_;
		}
		set
		{
			CollectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActivityCampReceiveCollectionRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public ActivityCampReceiveCollectionRewardReq(ActivityCampReceiveCollectionRewardReq p1)
		: this()
	{
		CollectionId_ = p1.CollectionId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityCampReceiveCollectionRewardReq Clone()
	{
		return new ActivityCampReceiveCollectionRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ActivityCampReceiveCollectionRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityCampReceiveCollectionRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CollectionId != p1.CollectionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CollectionId != 0)
		{
			num ^= CollectionId.GetHashCode();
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
		if (CollectionId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CollectionId);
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
		if (CollectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CollectionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ActivityCampReceiveCollectionRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.CollectionId != 0)
			{
				CollectionId = p1.CollectionId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				CollectionId = p1.ReadInt32();
			}
		}
	}
}
