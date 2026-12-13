using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UnrealSeaAnniversaryNewGetRewardReq : IMessage<UnrealSeaAnniversaryNewGetRewardReq>, IMessage, IEquatable<UnrealSeaAnniversaryNewGetRewardReq>, IDeepCloneable<UnrealSeaAnniversaryNewGetRewardReq>
{
	private static readonly MessageParser<UnrealSeaAnniversaryNewGetRewardReq> _parser = new MessageParser<UnrealSeaAnniversaryNewGetRewardReq>(() => new UnrealSeaAnniversaryNewGetRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 2;

	private int ActivityId_;

	public const int NewsIdFieldNumber = 3;

	private int NewsId_;

	[DebuggerNonUserCode]
	public static MessageParser<UnrealSeaAnniversaryNewGetRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UnrealSeaReflection.Descriptor.MessageTypes.get_Item(14);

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
	public int NewsId
	{
		get
		{
			return NewsId_;
		}
		set
		{
			NewsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UnrealSeaAnniversaryNewGetRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public UnrealSeaAnniversaryNewGetRewardReq(UnrealSeaAnniversaryNewGetRewardReq _1)
		: this()
	{
		ActivityId_ = _1.ActivityId_;
		NewsId_ = _1.NewsId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UnrealSeaAnniversaryNewGetRewardReq Clone()
	{
		return new UnrealSeaAnniversaryNewGetRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as UnrealSeaAnniversaryNewGetRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(UnrealSeaAnniversaryNewGetRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (NewsId != _1.NewsId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (NewsId != 0)
		{
			num ^= NewsId.GetHashCode();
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
		if (ActivityId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ActivityId);
		}
		if (NewsId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(NewsId);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (NewsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewsId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UnrealSeaAnniversaryNewGetRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
			}
			if (_1.NewsId != 0)
			{
				NewsId = _1.NewsId;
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
			case 16u:
				ActivityId = _1.ReadInt32();
				break;
			case 24u:
				NewsId = _1.ReadInt32();
				break;
			}
		}
	}
}
