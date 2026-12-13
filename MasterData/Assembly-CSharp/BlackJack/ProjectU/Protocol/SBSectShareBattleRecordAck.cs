using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectShareBattleRecordAck : IMessage<SBSectShareBattleRecordAck>, IMessage, IEquatable<SBSectShareBattleRecordAck>, IDeepCloneable<SBSectShareBattleRecordAck>
{
	private static readonly MessageParser<SBSectShareBattleRecordAck> _parser = new MessageParser<SBSectShareBattleRecordAck>(() => new SBSectShareBattleRecordAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ChallengeReportInsIdFieldNumber = 2;

	private ulong ChallengeReportInsId_;

	public const int BattleReportInsIdFieldNumber = 3;

	private ulong BattleReportInsId_;

	public const int DestinationFieldNumber = 4;

	private int Destination_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectShareBattleRecordAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(77);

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
	public ulong ChallengeReportInsId
	{
		get
		{
			return ChallengeReportInsId_;
		}
		set
		{
			ChallengeReportInsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong BattleReportInsId
	{
		get
		{
			return BattleReportInsId_;
		}
		set
		{
			BattleReportInsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Destination
	{
		get
		{
			return Destination_;
		}
		set
		{
			Destination_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectShareBattleRecordAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectShareBattleRecordAck(SBSectShareBattleRecordAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ChallengeReportInsId_ = _1.ChallengeReportInsId_;
		BattleReportInsId_ = _1.BattleReportInsId_;
		Destination_ = _1.Destination_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectShareBattleRecordAck Clone()
	{
		return new SBSectShareBattleRecordAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectShareBattleRecordAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectShareBattleRecordAck _1)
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
		if (ChallengeReportInsId != _1.ChallengeReportInsId)
		{
			return false;
		}
		if (BattleReportInsId != _1.BattleReportInsId)
		{
			return false;
		}
		if (Destination != _1.Destination)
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
		if (ChallengeReportInsId != 0L)
		{
			num ^= ChallengeReportInsId.GetHashCode();
		}
		if (BattleReportInsId != 0L)
		{
			num ^= BattleReportInsId.GetHashCode();
		}
		if (Destination != 0)
		{
			num ^= Destination.GetHashCode();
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
		if (ChallengeReportInsId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(ChallengeReportInsId);
		}
		if (BattleReportInsId != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteUInt64(BattleReportInsId);
		}
		if (Destination != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Destination);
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
		if (ChallengeReportInsId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ChallengeReportInsId);
		}
		if (BattleReportInsId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BattleReportInsId);
		}
		if (Destination != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Destination);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectShareBattleRecordAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.ChallengeReportInsId != 0L)
			{
				ChallengeReportInsId = _1.ChallengeReportInsId;
			}
			if (_1.BattleReportInsId != 0L)
			{
				BattleReportInsId = _1.BattleReportInsId;
			}
			if (_1.Destination != 0)
			{
				Destination = _1.Destination;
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
				ChallengeReportInsId = _1.ReadUInt64();
				break;
			case 24u:
				BattleReportInsId = _1.ReadUInt64();
				break;
			case 32u:
				Destination = _1.ReadInt32();
				break;
			}
		}
	}
}
