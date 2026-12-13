using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UnrealSeaReceiveStarRewardReq : IMessage<UnrealSeaReceiveStarRewardReq>, IMessage, IEquatable<UnrealSeaReceiveStarRewardReq>, IDeepCloneable<UnrealSeaReceiveStarRewardReq>
{
	private static readonly MessageParser<UnrealSeaReceiveStarRewardReq> _parser = new MessageParser<UnrealSeaReceiveStarRewardReq>(() => new UnrealSeaReceiveStarRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int StarRewardTableIdFieldNumber = 1;

	private int StarRewardTableId_;

	public const int ActivityIdFieldNumber = 2;

	private int ActivityId_;

	[DebuggerNonUserCode]
	public static MessageParser<UnrealSeaReceiveStarRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UnrealSeaReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int StarRewardTableId
	{
		get
		{
			return StarRewardTableId_;
		}
		set
		{
			StarRewardTableId_ = value;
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
	public UnrealSeaReceiveStarRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public UnrealSeaReceiveStarRewardReq(UnrealSeaReceiveStarRewardReq _1)
		: this()
	{
		StarRewardTableId_ = _1.StarRewardTableId_;
		ActivityId_ = _1.ActivityId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UnrealSeaReceiveStarRewardReq Clone()
	{
		return new UnrealSeaReceiveStarRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as UnrealSeaReceiveStarRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(UnrealSeaReceiveStarRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (StarRewardTableId != _1.StarRewardTableId)
		{
			return false;
		}
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StarRewardTableId != 0)
		{
			num ^= StarRewardTableId.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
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
		if (StarRewardTableId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(StarRewardTableId);
		}
		if (ActivityId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ActivityId);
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
		if (StarRewardTableId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarRewardTableId);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UnrealSeaReceiveStarRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.StarRewardTableId != 0)
			{
				StarRewardTableId = _1.StarRewardTableId;
			}
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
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
				StarRewardTableId = _1.ReadInt32();
				break;
			case 16u:
				ActivityId = _1.ReadInt32();
				break;
			}
		}
	}
}
