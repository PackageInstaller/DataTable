using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PVPLobbyBattleReportNtf : IMessage<PVPLobbyBattleReportNtf>, IMessage, IEquatable<PVPLobbyBattleReportNtf>, IDeepCloneable<PVPLobbyBattleReportNtf>
{
	private static readonly MessageParser<PVPLobbyBattleReportNtf> _parser = new MessageParser<PVPLobbyBattleReportNtf>(() => new PVPLobbyBattleReportNtf());

	private UnknownFieldSet _unknownFields;

	public const int BattleReportFieldNumber = 1;

	private ProPVPLobbyBattleReportInfo BattleReport_;

	[DebuggerNonUserCode]
	public static MessageParser<PVPLobbyBattleReportNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProPVPLobbyBattleReportInfo BattleReport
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
	public PVPLobbyBattleReportNtf()
	{
	}

	[DebuggerNonUserCode]
	public PVPLobbyBattleReportNtf(PVPLobbyBattleReportNtf _1)
		: this()
	{
		BattleReport_ = ((_1.BattleReport_ != null) ? _1.BattleReport_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyBattleReportNtf Clone()
	{
		return new PVPLobbyBattleReportNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PVPLobbyBattleReportNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyBattleReportNtf _1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PVPLobbyBattleReportNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BattleReport_ != null)
		{
			if (BattleReport_ == null)
			{
				BattleReport_ = new ProPVPLobbyBattleReportInfo();
			}
			BattleReport.MergeFrom(_1.BattleReport);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				continue;
			}
			if (BattleReport_ == null)
			{
				BattleReport_ = new ProPVPLobbyBattleReportInfo();
			}
			_1.ReadMessage(BattleReport_);
		}
	}
}
