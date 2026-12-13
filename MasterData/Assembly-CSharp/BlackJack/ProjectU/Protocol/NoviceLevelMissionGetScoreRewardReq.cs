using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class NoviceLevelMissionGetScoreRewardReq : IMessage<NoviceLevelMissionGetScoreRewardReq>, IMessage, IEquatable<NoviceLevelMissionGetScoreRewardReq>, IDeepCloneable<NoviceLevelMissionGetScoreRewardReq>
{
	private static readonly MessageParser<NoviceLevelMissionGetScoreRewardReq> _parser = new MessageParser<NoviceLevelMissionGetScoreRewardReq>(() => new NoviceLevelMissionGetScoreRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int ScoreFieldNumber = 1;

	private int Score_;

	public const int IsFreeFieldNumber = 2;

	private bool IsFree_;

	[DebuggerNonUserCode]
	public static MessageParser<NoviceLevelMissionGetScoreRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public NoviceLevelMissionGetScoreRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public NoviceLevelMissionGetScoreRewardReq(NoviceLevelMissionGetScoreRewardReq _1)
		: this()
	{
		Score_ = _1.Score_;
		IsFree_ = _1.IsFree_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public NoviceLevelMissionGetScoreRewardReq Clone()
	{
		return new NoviceLevelMissionGetScoreRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as NoviceLevelMissionGetScoreRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(NoviceLevelMissionGetScoreRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (IsFree != _1.IsFree)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (IsFree)
		{
			num ^= IsFree.GetHashCode();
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
		if (Score != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Score);
		}
		if (IsFree)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsFree);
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
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (IsFree)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NoviceLevelMissionGetScoreRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.Score != 0)
			{
				Score = _1.Score;
			}
			if (_1.IsFree)
			{
				IsFree = _1.IsFree;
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
				Score = _1.ReadInt32();
				break;
			case 16u:
				IsFree = _1.ReadBool();
				break;
			}
		}
	}
}
