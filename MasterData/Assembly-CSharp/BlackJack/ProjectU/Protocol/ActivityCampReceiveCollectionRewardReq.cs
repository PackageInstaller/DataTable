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
	public ActivityCampReceiveCollectionRewardReq(ActivityCampReceiveCollectionRewardReq _1)
		: this()
	{
		CollectionId_ = _1.CollectionId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityCampReceiveCollectionRewardReq Clone()
	{
		return new ActivityCampReceiveCollectionRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ActivityCampReceiveCollectionRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityCampReceiveCollectionRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CollectionId != _1.CollectionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CollectionId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CollectionId);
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
	public void MergeFrom(ActivityCampReceiveCollectionRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.CollectionId != 0)
			{
				CollectionId = _1.CollectionId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				CollectionId = _1.ReadInt32();
			}
		}
	}
}
