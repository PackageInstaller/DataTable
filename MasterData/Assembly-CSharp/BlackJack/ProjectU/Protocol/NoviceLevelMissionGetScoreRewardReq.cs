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
	public NoviceLevelMissionGetScoreRewardReq(NoviceLevelMissionGetScoreRewardReq p1)
		: this()
	{
		Score_ = p1.Score_;
		IsFree_ = p1.IsFree_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public NoviceLevelMissionGetScoreRewardReq Clone()
	{
		return new NoviceLevelMissionGetScoreRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as NoviceLevelMissionGetScoreRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(NoviceLevelMissionGetScoreRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (IsFree != p1.IsFree)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Score != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Score);
		}
		if (IsFree)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsFree);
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
	public void MergeFrom(NoviceLevelMissionGetScoreRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			if (p1.IsFree)
			{
				IsFree = p1.IsFree;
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
				Score = p1.ReadInt32();
				break;
			case 16u:
				IsFree = p1.ReadBool();
				break;
			}
		}
	}
}
