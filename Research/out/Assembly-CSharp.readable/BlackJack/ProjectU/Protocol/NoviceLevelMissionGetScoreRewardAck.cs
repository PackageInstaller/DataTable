using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class NoviceLevelMissionGetScoreRewardAck : IMessage<NoviceLevelMissionGetScoreRewardAck>, IMessage, IEquatable<NoviceLevelMissionGetScoreRewardAck>, IDeepCloneable<NoviceLevelMissionGetScoreRewardAck>
{
	private static readonly MessageParser<NoviceLevelMissionGetScoreRewardAck> _parser = new MessageParser<NoviceLevelMissionGetScoreRewardAck>(() => new NoviceLevelMissionGetScoreRewardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ScoreFieldNumber = 2;

	private int Score_;

	public const int IsFreeFieldNumber = 3;

	private bool IsFree_;

	public const int RewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<NoviceLevelMissionGetScoreRewardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(16);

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
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsFree
	{
		get
		{
			return IsFree_;
		}
		set
		{
			IsFree_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public NoviceLevelMissionGetScoreRewardAck()
	{
	}

	[DebuggerNonUserCode]
	public NoviceLevelMissionGetScoreRewardAck(NoviceLevelMissionGetScoreRewardAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Score_ = p1.Score_;
		IsFree_ = p1.IsFree_;
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public NoviceLevelMissionGetScoreRewardAck Clone()
	{
		return new NoviceLevelMissionGetScoreRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as NoviceLevelMissionGetScoreRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(NoviceLevelMissionGetScoreRewardAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (IsFree != p1.IsFree)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (IsFree)
		{
			num ^= IsFree.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Score);
		}
		if (IsFree)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsFree);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (IsFree)
		{
			num += 2;
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NoviceLevelMissionGetScoreRewardAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			if (p1.IsFree)
			{
				IsFree = p1.IsFree;
			}
			Rewards_.Add(p1.Rewards_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				Score = p1.ReadInt32();
				break;
			case 24u:
				IsFree = p1.ReadBool();
				break;
			case 34u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
