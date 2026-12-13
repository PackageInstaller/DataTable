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
	public CloudGalleryReceiveScoreRewardReq(CloudGalleryReceiveScoreRewardReq _1)
		: this()
	{
		TargetScoreRewardId_ = _1.TargetScoreRewardId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CloudGalleryReceiveScoreRewardReq Clone()
	{
		return new CloudGalleryReceiveScoreRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CloudGalleryReceiveScoreRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CloudGalleryReceiveScoreRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TargetScoreRewardId != _1.TargetScoreRewardId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (TargetScoreRewardId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TargetScoreRewardId);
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
	public void MergeFrom(CloudGalleryReceiveScoreRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.TargetScoreRewardId != 0)
			{
				TargetScoreRewardId = _1.TargetScoreRewardId;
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
				TargetScoreRewardId = _1.ReadInt32();
			}
		}
	}
}
