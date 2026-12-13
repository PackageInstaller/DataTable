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
	public RiftChapterRewardGainReq(RiftChapterRewardGainReq _1)
		: this()
	{
		ChapterId_ = _1.ChapterId_;
		Index_ = _1.Index_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftChapterRewardGainReq Clone()
	{
		return new RiftChapterRewardGainReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RiftChapterRewardGainReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftChapterRewardGainReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ChapterId != _1.ChapterId)
		{
			return false;
		}
		if (Index != _1.Index)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ChapterId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ChapterId);
		}
		if (Index != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Index);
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
	public void MergeFrom(RiftChapterRewardGainReq _1)
	{
		if (_1 != null)
		{
			if (_1.ChapterId != 0)
			{
				ChapterId = _1.ChapterId;
			}
			if (_1.Index != 0)
			{
				Index = _1.Index;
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
				ChapterId = _1.ReadInt32();
				break;
			case 16u:
				Index = _1.ReadInt32();
				break;
			}
		}
	}
}
