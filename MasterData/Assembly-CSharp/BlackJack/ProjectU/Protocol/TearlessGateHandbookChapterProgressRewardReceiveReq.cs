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
	public TearlessGateHandbookChapterProgressRewardReceiveReq(TearlessGateHandbookChapterProgressRewardReceiveReq _1)
		: this()
	{
		ChapterId_ = _1.ChapterId_;
		Progress_ = _1.Progress_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateHandbookChapterProgressRewardReceiveReq Clone()
	{
		return new TearlessGateHandbookChapterProgressRewardReceiveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TearlessGateHandbookChapterProgressRewardReceiveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateHandbookChapterProgressRewardReceiveReq _1)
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
		if (Progress != _1.Progress)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ChapterId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ChapterId);
		}
		if (Progress != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Progress);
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
	public void MergeFrom(TearlessGateHandbookChapterProgressRewardReceiveReq _1)
	{
		if (_1 != null)
		{
			if (_1.ChapterId != 0)
			{
				ChapterId = _1.ChapterId;
			}
			if (_1.Progress != 0)
			{
				Progress = _1.Progress;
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
				Progress = _1.ReadInt32();
				break;
			}
		}
	}
}
