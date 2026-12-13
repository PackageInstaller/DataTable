using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateHandbookChapterProgressRewardReceiveAck : IMessage<TearlessGateHandbookChapterProgressRewardReceiveAck>, IMessage, IEquatable<TearlessGateHandbookChapterProgressRewardReceiveAck>, IDeepCloneable<TearlessGateHandbookChapterProgressRewardReceiveAck>
{
	private static readonly MessageParser<TearlessGateHandbookChapterProgressRewardReceiveAck> _parser = new MessageParser<TearlessGateHandbookChapterProgressRewardReceiveAck>(() => new TearlessGateHandbookChapterProgressRewardReceiveAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ChapterIdFieldNumber = 2;

	private int ChapterId_;

	public const int ProgressFieldNumber = 3;

	private int Progress_;

	public const int RewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateHandbookChapterProgressRewardReceiveAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(67);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public TearlessGateHandbookChapterProgressRewardReceiveAck()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateHandbookChapterProgressRewardReceiveAck(TearlessGateHandbookChapterProgressRewardReceiveAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ChapterId_ = _1.ChapterId_;
		Progress_ = _1.Progress_;
		Rewards_ = _1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateHandbookChapterProgressRewardReceiveAck Clone()
	{
		return new TearlessGateHandbookChapterProgressRewardReceiveAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TearlessGateHandbookChapterProgressRewardReceiveAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateHandbookChapterProgressRewardReceiveAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (ChapterId != _1.ChapterId)
		{
			return false;
		}
		if (Progress != _1.Progress)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (ChapterId != 0)
		{
			num ^= ChapterId.GetHashCode();
		}
		if (Progress != 0)
		{
			num ^= Progress.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (ChapterId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ChapterId);
		}
		if (Progress != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Progress);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (ChapterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChapterId);
		}
		if (Progress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Progress);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TearlessGateHandbookChapterProgressRewardReceiveAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.ChapterId != 0)
			{
				ChapterId = _1.ChapterId;
			}
			if (_1.Progress != 0)
			{
				Progress = _1.Progress;
			}
			Rewards_.Add(_1.Rewards_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				ChapterId = _1.ReadInt32();
				break;
			case 24u:
				Progress = _1.ReadInt32();
				break;
			case 34u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
