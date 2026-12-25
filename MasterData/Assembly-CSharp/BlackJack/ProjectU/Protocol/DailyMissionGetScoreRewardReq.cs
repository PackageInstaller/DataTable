using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DailyMissionGetScoreRewardReq : IMessage<DailyMissionGetScoreRewardReq>, IMessage, IEquatable<DailyMissionGetScoreRewardReq>, IDeepCloneable<DailyMissionGetScoreRewardReq>
{
	private static readonly MessageParser<DailyMissionGetScoreRewardReq> _parser = new MessageParser<DailyMissionGetScoreRewardReq>(() => new DailyMissionGetScoreRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int ScoreFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_Score_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> Score_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<DailyMissionGetScoreRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> Score => Score_;

	[DebuggerNonUserCode]
	public DailyMissionGetScoreRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public DailyMissionGetScoreRewardReq(DailyMissionGetScoreRewardReq p1)
		: this()
	{
		Score_ = p1.Score_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DailyMissionGetScoreRewardReq Clone()
	{
		return new DailyMissionGetScoreRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DailyMissionGetScoreRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(DailyMissionGetScoreRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!Score_.Equals(p1.Score_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Score_.GetHashCode();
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
		Score_.WriteTo(p1, _repeated_Score_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += Score_.CalculateSize(_repeated_Score_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DailyMissionGetScoreRewardReq p1)
	{
		if (p1 != null)
		{
			Score_.Add(p1.Score_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Score_.AddEntriesFrom(p1, _repeated_Score_codec);
			}
		}
	}
}
