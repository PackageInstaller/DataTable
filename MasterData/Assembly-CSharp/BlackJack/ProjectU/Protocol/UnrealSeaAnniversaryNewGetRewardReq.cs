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
	public UnrealSeaAnniversaryNewGetRewardReq(UnrealSeaAnniversaryNewGetRewardReq p1)
		: this()
	{
		ActivityId_ = p1.ActivityId_;
		NewsId_ = p1.NewsId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UnrealSeaAnniversaryNewGetRewardReq Clone()
	{
		return new UnrealSeaAnniversaryNewGetRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as UnrealSeaAnniversaryNewGetRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(UnrealSeaAnniversaryNewGetRewardReq p1)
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
		if (NewsId != p1.NewsId)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ActivityId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ActivityId);
		}
		if (NewsId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NewsId);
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
	public void MergeFrom(UnrealSeaAnniversaryNewGetRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
			}
			if (p1.NewsId != 0)
			{
				NewsId = p1.NewsId;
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
				NewsId = p1.ReadInt32();
				break;
			}
		}
	}
}
