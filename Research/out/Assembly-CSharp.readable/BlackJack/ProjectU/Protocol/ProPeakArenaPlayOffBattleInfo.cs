using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaPlayOffBattleInfo : IMessage<ProPeakArenaPlayOffBattleInfo>, IMessage, IEquatable<ProPeakArenaPlayOffBattleInfo>, IDeepCloneable<ProPeakArenaPlayOffBattleInfo>
{
	private static readonly MessageParser<ProPeakArenaPlayOffBattleInfo> _parser = new MessageParser<ProPeakArenaPlayOffBattleInfo>(() => new ProPeakArenaPlayOffBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int PlayerOnLeftReadyFieldNumber = 1;

	private bool PlayerOnLeftReady_;

	public const int PlayerOnRightReadyFieldNumber = 2;

	private bool PlayerOnRightReady_;

	public const int WinnerIdFieldNumber = 3;

	private string WinnerId_ = "";

	public const int BattleEndTimeFieldNumber = 4;

	private long BattleEndTime_;

	public const int BattleIdFieldNumber = 5;

	private int BattleId_;

	public const int BattleReportIdFieldNumber = 6;

	private ulong BattleReportId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaPlayOffBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(236);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool PlayerOnLeftReady
	{
		get
		{
			return PlayerOnLeftReady_;
		}
		set
		{
			PlayerOnLeftReady_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PlayerOnRightReady
	{
		get
		{
			return PlayerOnRightReady_;
		}
		set
		{
			PlayerOnRightReady_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string WinnerId
	{
		get
		{
			return WinnerId_;
		}
		set
		{
			WinnerId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long BattleEndTime
	{
		get
		{
			return BattleEndTime_;
		}
		set
		{
			BattleEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleId
	{
		get
		{
			return BattleId_;
		}
		set
		{
			BattleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong BattleReportId
	{
		get
		{
			return BattleReportId_;
		}
		set
		{
			BattleReportId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayOffBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayOffBattleInfo(ProPeakArenaPlayOffBattleInfo p1)
		: this()
	{
		PlayerOnLeftReady_ = p1.PlayerOnLeftReady_;
		PlayerOnRightReady_ = p1.PlayerOnRightReady_;
		WinnerId_ = p1.WinnerId_;
		BattleEndTime_ = p1.BattleEndTime_;
		BattleId_ = p1.BattleId_;
		BattleReportId_ = p1.BattleReportId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayOffBattleInfo Clone()
	{
		return new ProPeakArenaPlayOffBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaPlayOffBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaPlayOffBattleInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PlayerOnLeftReady != p1.PlayerOnLeftReady)
		{
			return false;
		}
		if (PlayerOnRightReady != p1.PlayerOnRightReady)
		{
			return false;
		}
		if (WinnerId != p1.WinnerId)
		{
			return false;
		}
		if (BattleEndTime != p1.BattleEndTime)
		{
			return false;
		}
		if (BattleId != p1.BattleId)
		{
			return false;
		}
		if (BattleReportId != p1.BattleReportId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PlayerOnLeftReady)
		{
			num ^= PlayerOnLeftReady.GetHashCode();
		}
		if (PlayerOnRightReady)
		{
			num ^= PlayerOnRightReady.GetHashCode();
		}
		if (WinnerId.Length != 0)
		{
			num ^= WinnerId.GetHashCode();
		}
		if (BattleEndTime != 0L)
		{
			num ^= BattleEndTime.GetHashCode();
		}
		if (BattleId != 0)
		{
			num ^= BattleId.GetHashCode();
		}
		if (BattleReportId != 0L)
		{
			num ^= BattleReportId.GetHashCode();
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
		if (PlayerOnLeftReady)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(PlayerOnLeftReady);
		}
		if (PlayerOnRightReady)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(PlayerOnRightReady);
		}
		if (WinnerId.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(WinnerId);
		}
		if (BattleEndTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(BattleEndTime);
		}
		if (BattleId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BattleId);
		}
		if (BattleReportId != 0L)
		{
			p1.WriteRawTag(48);
			p1.WriteUInt64(BattleReportId);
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
		if (PlayerOnLeftReady)
		{
			num += 2;
		}
		if (PlayerOnRightReady)
		{
			num += 2;
		}
		if (WinnerId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WinnerId);
		}
		if (BattleEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BattleEndTime);
		}
		if (BattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleId);
		}
		if (BattleReportId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BattleReportId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaPlayOffBattleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.PlayerOnLeftReady)
			{
				PlayerOnLeftReady = p1.PlayerOnLeftReady;
			}
			if (p1.PlayerOnRightReady)
			{
				PlayerOnRightReady = p1.PlayerOnRightReady;
			}
			if (p1.WinnerId.Length != 0)
			{
				WinnerId = p1.WinnerId;
			}
			if (p1.BattleEndTime != 0L)
			{
				BattleEndTime = p1.BattleEndTime;
			}
			if (p1.BattleId != 0)
			{
				BattleId = p1.BattleId;
			}
			if (p1.BattleReportId != 0L)
			{
				BattleReportId = p1.BattleReportId;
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
				PlayerOnLeftReady = p1.ReadBool();
				break;
			case 16u:
				PlayerOnRightReady = p1.ReadBool();
				break;
			case 26u:
				WinnerId = p1.ReadString();
				break;
			case 32u:
				BattleEndTime = p1.ReadInt64();
				break;
			case 40u:
				BattleId = p1.ReadInt32();
				break;
			case 48u:
				BattleReportId = p1.ReadUInt64();
				break;
			}
		}
	}
}
