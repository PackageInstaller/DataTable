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
	public PeakArenaBetAck(PeakArenaBetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		MatchupId_ = _1.MatchupId_;
		UserId_ = _1.UserId_;
		JettonNums_ = _1.JettonNums_;
		SeasonId_ = _1.SeasonId_;
		TotalJettonNums_ = _1.TotalJettonNums_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaBetAck Clone()
	{
		return new PeakArenaBetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaBetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaBetAck _1)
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
		if (MatchupId != _1.MatchupId)
		{
			return false;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (JettonNums != _1.JettonNums)
		{
			return false;
		}
		if (SeasonId != _1.SeasonId)
		{
			return false;
		}
		if (TotalJettonNums != _1.TotalJettonNums)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (MatchupId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MatchupId);
		}
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(UserId);
		}
		if (JettonNums != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(JettonNums);
		}
		if (SeasonId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SeasonId);
		}
		if (TotalJettonNums != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(TotalJettonNums);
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
	public void MergeFrom(PeakArenaBetAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.MatchupId != 0)
			{
				MatchupId = _1.MatchupId;
			}
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.JettonNums != 0)
			{
				JettonNums = _1.JettonNums;
			}
			if (_1.SeasonId != 0)
			{
				SeasonId = _1.SeasonId;
			}
			if (_1.TotalJettonNums != 0)
			{
				TotalJettonNums = _1.TotalJettonNums;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				MatchupId = _1.ReadInt32();
				break;
			case 26u:
				UserId = _1.ReadString();
				break;
			case 32u:
				JettonNums = _1.ReadInt32();
				break;
			case 40u:
				SeasonId = _1.ReadInt32();
				break;
			case 48u:
				TotalJettonNums = _1.ReadInt32();
				break;
			}
		}
	}
}
