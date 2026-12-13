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
	public ProPeakArenaPlayOffBattleInfo(ProPeakArenaPlayOffBattleInfo _1)
		: this()
	{
		PlayerOnLeftReady_ = _1.PlayerOnLeftReady_;
		PlayerOnRightReady_ = _1.PlayerOnRightReady_;
		WinnerId_ = _1.WinnerId_;
		BattleEndTime_ = _1.BattleEndTime_;
		BattleId_ = _1.BattleId_;
		BattleReportId_ = _1.BattleReportId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayOffBattleInfo Clone()
	{
		return new ProPeakArenaPlayOffBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaPlayOffBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaPlayOffBattleInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PlayerOnLeftReady != _1.PlayerOnLeftReady)
		{
			return false;
		}
		if (PlayerOnRightReady != _1.PlayerOnRightReady)
		{
			return false;
		}
		if (WinnerId != _1.WinnerId)
		{
			return false;
		}
		if (BattleEndTime != _1.BattleEndTime)
		{
			return false;
		}
		if (BattleId != _1.BattleId)
		{
			return false;
		}
		if (BattleReportId != _1.BattleReportId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (PlayerOnLeftReady)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(PlayerOnLeftReady);
		}
		if (PlayerOnRightReady)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(PlayerOnRightReady);
		}
		if (WinnerId.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(WinnerId);
		}
		if (BattleEndTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(BattleEndTime);
		}
		if (BattleId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BattleId);
		}
		if (BattleReportId != 0L)
		{
			_1.WriteRawTag(48);
			_1.WriteUInt64(BattleReportId);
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
	public void MergeFrom(ProPeakArenaPlayOffBattleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.PlayerOnLeftReady)
			{
				PlayerOnLeftReady = _1.PlayerOnLeftReady;
			}
			if (_1.PlayerOnRightReady)
			{
				PlayerOnRightReady = _1.PlayerOnRightReady;
			}
			if (_1.WinnerId.Length != 0)
			{
				WinnerId = _1.WinnerId;
			}
			if (_1.BattleEndTime != 0L)
			{
				BattleEndTime = _1.BattleEndTime;
			}
			if (_1.BattleId != 0)
			{
				BattleId = _1.BattleId;
			}
			if (_1.BattleReportId != 0L)
			{
				BattleReportId = _1.BattleReportId;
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
				PlayerOnLeftReady = _1.ReadBool();
				break;
			case 16u:
				PlayerOnRightReady = _1.ReadBool();
				break;
			case 26u:
				WinnerId = _1.ReadString();
				break;
			case 32u:
				BattleEndTime = _1.ReadInt64();
				break;
			case 40u:
				BattleId = _1.ReadInt32();
				break;
			case 48u:
				BattleReportId = _1.ReadUInt64();
				break;
			}
		}
	}
}
