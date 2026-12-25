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
	public SBSectShareBattleRecordAck(SBSectShareBattleRecordAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ChallengeReportInsId_ = p1.ChallengeReportInsId_;
		BattleReportInsId_ = p1.BattleReportInsId_;
		Destination_ = p1.Destination_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectShareBattleRecordAck Clone()
	{
		return new SBSectShareBattleRecordAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectShareBattleRecordAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectShareBattleRecordAck p1)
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
		if (ChallengeReportInsId != p1.ChallengeReportInsId)
		{
			return false;
		}
		if (BattleReportInsId != p1.BattleReportInsId)
		{
			return false;
		}
		if (Destination != p1.Destination)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (ChallengeReportInsId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(ChallengeReportInsId);
		}
		if (BattleReportInsId != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteUInt64(BattleReportInsId);
		}
		if (Destination != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Destination);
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
	public void MergeFrom(SBSectShareBattleRecordAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.ChallengeReportInsId != 0L)
			{
				ChallengeReportInsId = p1.ChallengeReportInsId;
			}
			if (p1.BattleReportInsId != 0L)
			{
				BattleReportInsId = p1.BattleReportInsId;
			}
			if (p1.Destination != 0)
			{
				Destination = p1.Destination;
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
				ChallengeReportInsId = p1.ReadUInt64();
				break;
			case 24u:
				BattleReportInsId = p1.ReadUInt64();
				break;
			case 32u:
				Destination = p1.ReadInt32();
				break;
			}
		}
	}
}
