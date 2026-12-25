using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateHandbookChapterProgressRewardReceiveReq : IMessage<TearlessGateHandbookChapterProgressRewardReceiveReq>, IMessage, IEquatable<TearlessGateHandbookChapterProgressRewardReceiveReq>, IDeepCloneable<TearlessGateHandbookChapterProgressRewardReceiveReq>
{
	private static readonly MessageParser<TearlessGateHandbookChapterProgressRewardReceiveReq> _parser = new MessageParser<TearlessGateHandbookChapterProgressRewardReceiveReq>(() => new TearlessGateHandbookChapterProgressRewardReceiveReq());

	private UnknownFieldSet _unknownFields;

	public const int ChapterIdFieldNumber = 1;

	private int ChapterId_;

	public const int ProgressFieldNumber = 2;

	private int Progress_;

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateHandbookChapterProgressRewardReceiveReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(66);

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
	public int Progress
	{
		get
		{
			return Progress_;
		}
		set
		{
			Progress_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TearlessGateHandbookChapterProgressRewardReceiveReq()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateHandbookChapterProgressRewardReceiveReq(TearlessGateHandbookChapterProgressRewardReceiveReq p1)
		: this()
	{
		ChapterId_ = p1.ChapterId_;
		Progress_ = p1.Progress_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateHandbookChapterProgressRewardReceiveReq Clone()
	{
		return new TearlessGateHandbookChapterProgressRewardReceiveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TearlessGateHandbookChapterProgressRewardReceiveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateHandbookChapterProgressRewardReceiveReq p1)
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
		if (Progress != p1.Progress)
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
		if (Progress != 0)
		{
			num ^= Progress.GetHashCode();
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
		if (Progress != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Progress);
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
		if (Progress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Progress);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TearlessGateHandbookChapterProgressRewardReceiveReq p1)
	{
		if (p1 != null)
		{
			if (p1.ChapterId != 0)
			{
				ChapterId = p1.ChapterId;
			}
			if (p1.Progress != 0)
			{
				Progress = p1.Progress;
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
				Progress = p1.ReadInt32();
				break;
			}
		}
	}
}
