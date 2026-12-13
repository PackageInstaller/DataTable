using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaBattleReportInfo : IMessage<ProPeakArenaBattleReportInfo>, IMessage, IEquatable<ProPeakArenaBattleReportInfo>, IDeepCloneable<ProPeakArenaBattleReportInfo>
{
	private static readonly MessageParser<ProPeakArenaBattleReportInfo> _parser = new MessageParser<ProPeakArenaBattleReportInfo>(() => new ProPeakArenaBattleReportInfo());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int BattleModeFieldNumber = 2;

	private int BattleMode_;

	public const int ReportNameFieldNumber = 3;

	private string ReportName_ = "";

	public const int CreateTimeFieldNumber = 4;

	private long CreateTime_;

	public const int AttackerInfoFieldNumber = 5;

	private ProPeakArenaReportPlayerSimpleInfo AttackerInfo_;

	public const int DefenderInfoFieldNumber = 6;

	private ProPeakArenaReportPlayerSimpleInfo DefenderInfo_;

	public const int BattleReportVersionFieldNumber = 7;

	private int BattleReportVersion_;

	public const int BattleLastMillisecondFieldNumber = 8;

	private int BattleLastMillisecond_;

	public const int WinUserIdFieldNumber = 9;

	private string WinUserId_ = "";

	public const int BattleTypeFieldNumber = 10;

	private int BattleType_;

	public const int BattleIndexFieldNumber = 11;

	private int BattleIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaBattleReportInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(178);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleMode
	{
		get
		{
			return BattleMode_;
		}
		set
		{
			BattleMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ReportName
	{
		get
		{
			return ReportName_;
		}
		set
		{
			ReportName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long CreateTime
	{
		get
		{
			return CreateTime_;
		}
		set
		{
			CreateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaReportPlayerSimpleInfo AttackerInfo
	{
		get
		{
			return AttackerInfo_;
		}
		set
		{
			AttackerInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaReportPlayerSimpleInfo DefenderInfo
	{
		get
		{
			return DefenderInfo_;
		}
		set
		{
			DefenderInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleReportVersion
	{
		get
		{
			return BattleReportVersion_;
		}
		set
		{
			BattleReportVersion_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleLastMillisecond
	{
		get
		{
			return BattleLastMillisecond_;
		}
		set
		{
			BattleLastMillisecond_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string WinUserId
	{
		get
		{
			return WinUserId_;
		}
		set
		{
			WinUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int BattleType
	{
		get
		{
			return BattleType_;
		}
		set
		{
			BattleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleIndex
	{
		get
		{
			return BattleIndex_;
		}
		set
		{
			BattleIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleReportInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleReportInfo(ProPeakArenaBattleReportInfo _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		BattleMode_ = _1.BattleMode_;
		ReportName_ = _1.ReportName_;
		CreateTime_ = _1.CreateTime_;
		AttackerInfo_ = ((_1.AttackerInfo_ != null) ? _1.AttackerInfo_.Clone() : null);
		DefenderInfo_ = ((_1.DefenderInfo_ != null) ? _1.DefenderInfo_.Clone() : null);
		BattleReportVersion_ = _1.BattleReportVersion_;
		BattleLastMillisecond_ = _1.BattleLastMillisecond_;
		WinUserId_ = _1.WinUserId_;
		BattleType_ = _1.BattleType_;
		BattleIndex_ = _1.BattleIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleReportInfo Clone()
	{
		return new ProPeakArenaBattleReportInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaBattleReportInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaBattleReportInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (BattleMode != _1.BattleMode)
		{
			return false;
		}
		if (ReportName != _1.ReportName)
		{
			return false;
		}
		if (CreateTime != _1.CreateTime)
		{
			return false;
		}
		if (!object.Equals(AttackerInfo, _1.AttackerInfo))
		{
			return false;
		}
		if (!object.Equals(DefenderInfo, _1.DefenderInfo))
		{
			return false;
		}
		if (BattleReportVersion != _1.BattleReportVersion)
		{
			return false;
		}
		if (BattleLastMillisecond != _1.BattleLastMillisecond)
		{
			return false;
		}
		if (WinUserId != _1.WinUserId)
		{
			return false;
		}
		if (BattleType != _1.BattleType)
		{
			return false;
		}
		if (BattleIndex != _1.BattleIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (BattleMode != 0)
		{
			num ^= BattleMode.GetHashCode();
		}
		if (ReportName.Length != 0)
		{
			num ^= ReportName.GetHashCode();
		}
		if (CreateTime != 0L)
		{
			num ^= CreateTime.GetHashCode();
		}
		if (AttackerInfo_ != null)
		{
			num ^= AttackerInfo.GetHashCode();
		}
		if (DefenderInfo_ != null)
		{
			num ^= DefenderInfo.GetHashCode();
		}
		if (BattleReportVersion != 0)
		{
			num ^= BattleReportVersion.GetHashCode();
		}
		if (BattleLastMillisecond != 0)
		{
			num ^= BattleLastMillisecond.GetHashCode();
		}
		if (WinUserId.Length != 0)
		{
			num ^= WinUserId.GetHashCode();
		}
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		if (BattleIndex != 0)
		{
			num ^= BattleIndex.GetHashCode();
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
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(InstanceId);
		}
		if (BattleMode != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BattleMode);
		}
		if (ReportName.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(ReportName);
		}
		if (CreateTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(CreateTime);
		}
		if (AttackerInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(AttackerInfo);
		}
		if (DefenderInfo_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(DefenderInfo);
		}
		if (BattleReportVersion != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(BattleReportVersion);
		}
		if (BattleLastMillisecond != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BattleLastMillisecond);
		}
		if (WinUserId.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(WinUserId);
		}
		if (BattleType != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(BattleType);
		}
		if (BattleIndex != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(BattleIndex);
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
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (BattleMode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleMode);
		}
		if (ReportName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ReportName);
		}
		if (CreateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CreateTime);
		}
		if (AttackerInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AttackerInfo);
		}
		if (DefenderInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DefenderInfo);
		}
		if (BattleReportVersion != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleReportVersion);
		}
		if (BattleLastMillisecond != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleLastMillisecond);
		}
		if (WinUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WinUserId);
		}
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (BattleIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaBattleReportInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.InstanceId != 0L)
		{
			InstanceId = _1.InstanceId;
		}
		if (_1.BattleMode != 0)
		{
			BattleMode = _1.BattleMode;
		}
		if (_1.ReportName.Length != 0)
		{
			ReportName = _1.ReportName;
		}
		if (_1.CreateTime != 0L)
		{
			CreateTime = _1.CreateTime;
		}
		if (_1.AttackerInfo_ != null)
		{
			if (AttackerInfo_ == null)
			{
				AttackerInfo_ = new ProPeakArenaReportPlayerSimpleInfo();
			}
			AttackerInfo.MergeFrom(_1.AttackerInfo);
		}
		if (_1.DefenderInfo_ != null)
		{
			if (DefenderInfo_ == null)
			{
				DefenderInfo_ = new ProPeakArenaReportPlayerSimpleInfo();
			}
			DefenderInfo.MergeFrom(_1.DefenderInfo);
		}
		if (_1.BattleReportVersion != 0)
		{
			BattleReportVersion = _1.BattleReportVersion;
		}
		if (_1.BattleLastMillisecond != 0)
		{
			BattleLastMillisecond = _1.BattleLastMillisecond;
		}
		if (_1.WinUserId.Length != 0)
		{
			WinUserId = _1.WinUserId;
		}
		if (_1.BattleType != 0)
		{
			BattleType = _1.BattleType;
		}
		if (_1.BattleIndex != 0)
		{
			BattleIndex = _1.BattleIndex;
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
			case 8u:
				InstanceId = _1.ReadUInt64();
				break;
			case 16u:
				BattleMode = _1.ReadInt32();
				break;
			case 26u:
				ReportName = _1.ReadString();
				break;
			case 32u:
				CreateTime = _1.ReadInt64();
				break;
			case 42u:
				if (AttackerInfo_ == null)
				{
					AttackerInfo_ = new ProPeakArenaReportPlayerSimpleInfo();
				}
				_1.ReadMessage(AttackerInfo_);
				break;
			case 50u:
				if (DefenderInfo_ == null)
				{
					DefenderInfo_ = new ProPeakArenaReportPlayerSimpleInfo();
				}
				_1.ReadMessage(DefenderInfo_);
				break;
			case 56u:
				BattleReportVersion = _1.ReadInt32();
				break;
			case 64u:
				BattleLastMillisecond = _1.ReadInt32();
				break;
			case 74u:
				WinUserId = _1.ReadString();
				break;
			case 80u:
				BattleType = _1.ReadInt32();
				break;
			case 88u:
				BattleIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
