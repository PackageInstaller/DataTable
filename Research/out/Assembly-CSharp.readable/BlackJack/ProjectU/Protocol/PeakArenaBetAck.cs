using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaBetAck : IMessage<PeakArenaBetAck>, IMessage, IEquatable<PeakArenaBetAck>, IDeepCloneable<PeakArenaBetAck>
{
	private static readonly MessageParser<PeakArenaBetAck> _parser = new MessageParser<PeakArenaBetAck>(() => new PeakArenaBetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int MatchupIdFieldNumber = 2;

	private int MatchupId_;

	public const int UserIdFieldNumber = 3;

	private string UserId_ = "";

	public const int JettonNumsFieldNumber = 4;

	private int JettonNums_;

	public const int SeasonIdFieldNumber = 5;

	private int SeasonId_;

	public const int TotalJettonNumsFieldNumber = 6;

	private int TotalJettonNums_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaBetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(66);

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
	public int MatchupId
	{
		get
		{
			return MatchupId_;
		}
		set
		{
			MatchupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int JettonNums
	{
		get
		{
			return JettonNums_;
		}
		set
		{
			JettonNums_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalJettonNums
	{
		get
		{
			return TotalJettonNums_;
		}
		set
		{
			TotalJettonNums_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaBetAck()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaBetAck(PeakArenaBetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		MatchupId_ = p1.MatchupId_;
		UserId_ = p1.UserId_;
		JettonNums_ = p1.JettonNums_;
		SeasonId_ = p1.SeasonId_;
		TotalJettonNums_ = p1.TotalJettonNums_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaBetAck Clone()
	{
		return new PeakArenaBetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaBetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaBetAck p1)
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
		if (MatchupId != p1.MatchupId)
		{
			return false;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (JettonNums != p1.JettonNums)
		{
			return false;
		}
		if (SeasonId != p1.SeasonId)
		{
			return false;
		}
		if (TotalJettonNums != p1.TotalJettonNums)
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
		if (MatchupId != 0)
		{
			num ^= MatchupId.GetHashCode();
		}
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (JettonNums != 0)
		{
			num ^= JettonNums.GetHashCode();
		}
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (TotalJettonNums != 0)
		{
			num ^= TotalJettonNums.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (MatchupId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MatchupId);
		}
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(UserId);
		}
		if (JettonNums != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(JettonNums);
		}
		if (SeasonId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SeasonId);
		}
		if (TotalJettonNums != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(TotalJettonNums);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (MatchupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchupId);
		}
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (JettonNums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JettonNums);
		}
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (TotalJettonNums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalJettonNums);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaBetAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.MatchupId != 0)
			{
				MatchupId = p1.MatchupId;
			}
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
			if (p1.JettonNums != 0)
			{
				JettonNums = p1.JettonNums;
			}
			if (p1.SeasonId != 0)
			{
				SeasonId = p1.SeasonId;
			}
			if (p1.TotalJettonNums != 0)
			{
				TotalJettonNums = p1.TotalJettonNums;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				MatchupId = p1.ReadInt32();
				break;
			case 26u:
				UserId = p1.ReadString();
				break;
			case 32u:
				JettonNums = p1.ReadInt32();
				break;
			case 40u:
				SeasonId = p1.ReadInt32();
				break;
			case 48u:
				TotalJettonNums = p1.ReadInt32();
				break;
			}
		}
	}
}
