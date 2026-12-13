using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaBattleReportNtf : IMessage<ArenaBattleReportNtf>, IMessage, IEquatable<ArenaBattleReportNtf>, IDeepCloneable<ArenaBattleReportNtf>
{
	private static readonly MessageParser<ArenaBattleReportNtf> _parser = new MessageParser<ArenaBattleReportNtf>(() => new ArenaBattleReportNtf());

	private UnknownFieldSet _unknownFields;

	public const int BattleReportFieldNumber = 1;

	private ProArenaBattleReportInfo BattleReport_;

	public const int ArenaLevelIdFieldNumber = 2;

	private int ArenaLevelId_;

	public const int ArenaPointsFieldNumber = 3;

	private int ArenaPoints_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaBattleReportNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProArenaBattleReportInfo BattleReport
	{
		get
		{
			return BattleReport_;
		}
		set
		{
			BattleReport_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ArenaLevelId
	{
		get
		{
			return ArenaLevelId_;
		}
		set
		{
			ArenaLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ArenaPoints
	{
		get
		{
			return ArenaPoints_;
		}
		set
		{
			ArenaPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaBattleReportNtf()
	{
	}

	[DebuggerNonUserCode]
	public ArenaBattleReportNtf(ArenaBattleReportNtf _1)
		: this()
	{
		BattleReport_ = ((_1.BattleReport_ != null) ? _1.BattleReport_.Clone() : null);
		ArenaLevelId_ = _1.ArenaLevelId_;
		ArenaPoints_ = _1.ArenaPoints_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaBattleReportNtf Clone()
	{
		return new ArenaBattleReportNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaBattleReportNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaBattleReportNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(BattleReport, _1.BattleReport))
		{
			return false;
		}
		if (ArenaLevelId != _1.ArenaLevelId)
		{
			return false;
		}
		if (ArenaPoints != _1.ArenaPoints)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BattleReport_ != null)
		{
			num ^= BattleReport.GetHashCode();
		}
		if (ArenaLevelId != 0)
		{
			num ^= ArenaLevelId.GetHashCode();
		}
		if (ArenaPoints != 0)
		{
			num ^= ArenaPoints.GetHashCode();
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
		if (BattleReport_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(BattleReport);
		}
		if (ArenaLevelId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ArenaLevelId);
		}
		if (ArenaPoints != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ArenaPoints);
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
		if (BattleReport_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleReport);
		}
		if (ArenaLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArenaLevelId);
		}
		if (ArenaPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArenaPoints);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaBattleReportNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BattleReport_ != null)
		{
			if (BattleReport_ == null)
			{
				BattleReport_ = new ProArenaBattleReportInfo();
			}
			BattleReport.MergeFrom(_1.BattleReport);
		}
		if (_1.ArenaLevelId != 0)
		{
			ArenaLevelId = _1.ArenaLevelId;
		}
		if (_1.ArenaPoints != 0)
		{
			ArenaPoints = _1.ArenaPoints;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 10u:
				if (BattleReport_ == null)
				{
					BattleReport_ = new ProArenaBattleReportInfo();
				}
				_1.ReadMessage(BattleReport_);
				break;
			case 16u:
				ArenaLevelId = _1.ReadInt32();
				break;
			case 24u:
				ArenaPoints = _1.ReadInt32();
				break;
			}
		}
	}
}
