using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RiftChapterRewardGainReq : IMessage<RiftChapterRewardGainReq>, IMessage, IEquatable<RiftChapterRewardGainReq>, IDeepCloneable<RiftChapterRewardGainReq>
{
	private static readonly MessageParser<RiftChapterRewardGainReq> _parser = new MessageParser<RiftChapterRewardGainReq>(() => new RiftChapterRewardGainReq());

	private UnknownFieldSet _unknownFields;

	public const int ChapterIdFieldNumber = 1;

	private int ChapterId_;

	public const int IndexFieldNumber = 2;

	private int Index_;

	[DebuggerNonUserCode]
	public static MessageParser<RiftChapterRewardGainReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RiftReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ChapterId
	{
		get
		{
			return ChapterId_;
		}
		set
		{
			ChapterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RiftChapterRewardGainReq()
	{
	}

	[DebuggerNonUserCode]
	public RiftChapterRewardGainReq(RiftChapterRewardGainReq p1)
		: this()
	{
		ChapterId_ = p1.ChapterId_;
		Index_ = p1.Index_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftChapterRewardGainReq Clone()
	{
		return new RiftChapterRewardGainReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RiftChapterRewardGainReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftChapterRewardGainReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ChapterId != p1.ChapterId)
		{
			return false;
		}
		if (Index != p1.Index)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ChapterId != 0)
		{
			num ^= ChapterId.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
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
		if (ChapterId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ChapterId);
		}
		if (Index != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Index);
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
		if (ChapterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChapterId);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RiftChapterRewardGainReq p1)
	{
		if (p1 != null)
		{
			if (p1.ChapterId != 0)
			{
				ChapterId = p1.ChapterId;
			}
			if (p1.Index != 0)
			{
				Index = p1.Index;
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
				ChapterId = p1.ReadInt32();
				break;
			case 16u:
				Index = p1.ReadInt32();
				break;
			}
		}
	}
}
