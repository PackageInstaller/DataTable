using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectShareBattleRecordReq : IMessage<SBSectShareBattleRecordReq>, IMessage, IEquatable<SBSectShareBattleRecordReq>, IDeepCloneable<SBSectShareBattleRecordReq>
{
	private static readonly MessageParser<SBSectShareBattleRecordReq> _parser = new MessageParser<SBSectShareBattleRecordReq>(() => new SBSectShareBattleRecordReq());

	private UnknownFieldSet _unknownFields;

	public const int ChallengeReportInsIdFieldNumber = 1;

	private ulong ChallengeReportInsId_;

	public const int BattleReportInsIdFieldNumber = 2;

	private ulong BattleReportInsId_;

	public const int DestinationFieldNumber = 3;

	private int Destination_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectShareBattleRecordReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(76);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SBSectShareBattleRecordReq()
	{
	}

	[DebuggerNonUserCode]
	public SBSectShareBattleRecordReq(SBSectShareBattleRecordReq _1)
		: this()
	{
		ChallengeReportInsId_ = _1.ChallengeReportInsId_;
		BattleReportInsId_ = _1.BattleReportInsId_;
		Destination_ = _1.Destination_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectShareBattleRecordReq Clone()
	{
		return new SBSectShareBattleRecordReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectShareBattleRecordReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectShareBattleRecordReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (ChallengeReportInsId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(ChallengeReportInsId);
		}
		if (BattleReportInsId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(BattleReportInsId);
		}
		if (Destination != 0)
		{
			_1.WriteRawTag(24);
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
	public void MergeFrom(SBSectShareBattleRecordReq _1)
	{
		if (_1 != null)
		{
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
				ChallengeReportInsId = _1.ReadUInt64();
				break;
			case 16u:
				BattleReportInsId = _1.ReadUInt64();
				break;
			case 24u:
				Destination = _1.ReadInt32();
				break;
			}
		}
	}
}
