using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CloudGalleryReceiveScoreRewardReq : IMessage<CloudGalleryReceiveScoreRewardReq>, IMessage, IEquatable<CloudGalleryReceiveScoreRewardReq>, IDeepCloneable<CloudGalleryReceiveScoreRewardReq>
{
	private static readonly MessageParser<CloudGalleryReceiveScoreRewardReq> _parser = new MessageParser<CloudGalleryReceiveScoreRewardReq>(() => new CloudGalleryReceiveScoreRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int TargetScoreRewardIdFieldNumber = 1;

	private int TargetScoreRewardId_;

	[DebuggerNonUserCode]
	public static MessageParser<CloudGalleryReceiveScoreRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CloudGalleryReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TargetScoreRewardId
	{
		get
		{
			return TargetScoreRewardId_;
		}
		set
		{
			TargetScoreRewardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CloudGalleryReceiveScoreRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public CloudGalleryReceiveScoreRewardReq(CloudGalleryReceiveScoreRewardReq p1)
		: this()
	{
		TargetScoreRewardId_ = p1.TargetScoreRewardId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CloudGalleryReceiveScoreRewardReq Clone()
	{
		return new CloudGalleryReceiveScoreRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CloudGalleryReceiveScoreRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CloudGalleryReceiveScoreRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TargetScoreRewardId != p1.TargetScoreRewardId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TargetScoreRewardId != 0)
		{
			num ^= TargetScoreRewardId.GetHashCode();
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
		if (TargetScoreRewardId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TargetScoreRewardId);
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
		if (TargetScoreRewardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetScoreRewardId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CloudGalleryReceiveScoreRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.TargetScoreRewardId != 0)
			{
				TargetScoreRewardId = p1.TargetScoreRewardId;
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
				TargetScoreRewardId = p1.ReadInt32();
			}
		}
	}
}
