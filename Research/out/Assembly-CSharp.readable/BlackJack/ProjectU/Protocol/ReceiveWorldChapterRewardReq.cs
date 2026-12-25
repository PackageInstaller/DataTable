using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ReceiveWorldChapterRewardReq : IMessage<ReceiveWorldChapterRewardReq>, IMessage, IEquatable<ReceiveWorldChapterRewardReq>, IDeepCloneable<ReceiveWorldChapterRewardReq>
{
	private static readonly MessageParser<ReceiveWorldChapterRewardReq> _parser = new MessageParser<ReceiveWorldChapterRewardReq>(() => new ReceiveWorldChapterRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int ChapterIdFieldNumber = 1;

	private int ChapterId_;

	[DebuggerNonUserCode]
	public static MessageParser<ReceiveWorldChapterRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WorldMapReflection.Descriptor.MessageTypes.get_Item(10);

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
	public ReceiveWorldChapterRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public ReceiveWorldChapterRewardReq(ReceiveWorldChapterRewardReq p1)
		: this()
	{
		ChapterId_ = p1.ChapterId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ReceiveWorldChapterRewardReq Clone()
	{
		return new ReceiveWorldChapterRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ReceiveWorldChapterRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ReceiveWorldChapterRewardReq p1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ReceiveWorldChapterRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.ChapterId != 0)
			{
				ChapterId = p1.ChapterId;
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
				ChapterId = p1.ReadInt32();
			}
		}
	}
}
