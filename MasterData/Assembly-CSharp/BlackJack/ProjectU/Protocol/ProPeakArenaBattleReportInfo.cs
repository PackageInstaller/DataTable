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
	public ProPeakArenaBattleReportInfo(ProPeakArenaBattleReportInfo p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		BattleMode_ = p1.BattleMode_;
		ReportName_ = p1.ReportName_;
		CreateTime_ = p1.CreateTime_;
		AttackerInfo_ = ((p1.AttackerInfo_ != null) ? p1.AttackerInfo_.Clone() : null);
		DefenderInfo_ = ((p1.DefenderInfo_ != null) ? p1.DefenderInfo_.Clone() : null);
		BattleReportVersion_ = p1.BattleReportVersion_;
		BattleLastMillisecond_ = p1.BattleLastMillisecond_;
		WinUserId_ = p1.WinUserId_;
		BattleType_ = p1.BattleType_;
		BattleIndex_ = p1.BattleIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleReportInfo Clone()
	{
		return new ProPeakArenaBattleReportInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaBattleReportInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaBattleReportInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (BattleMode != p1.BattleMode)
		{
			return false;
		}
		if (ReportName != p1.ReportName)
		{
			return false;
		}
		if (CreateTime != p1.CreateTime)
		{
			return false;
		}
		if (!object.Equals(AttackerInfo, p1.AttackerInfo))
		{
			return false;
		}
		if (!object.Equals(DefenderInfo, p1.DefenderInfo))
		{
			return false;
		}
		if (BattleReportVersion != p1.BattleReportVersion)
		{
			return false;
		}
		if (BattleLastMillisecond != p1.BattleLastMillisecond)
		{
			return false;
		}
		if (WinUserId != p1.WinUserId)
		{
			return false;
		}
		if (BattleType != p1.BattleType)
		{
			return false;
		}
		if (BattleIndex != p1.BattleIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(InstanceId);
		}
		if (BattleMode != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattleMode);
		}
		if (ReportName.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(ReportName);
		}
		if (CreateTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(CreateTime);
		}
		if (AttackerInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(AttackerInfo);
		}
		if (DefenderInfo_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(DefenderInfo);
		}
		if (BattleReportVersion != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(BattleReportVersion);
		}
		if (BattleLastMillisecond != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BattleLastMillisecond);
		}
		if (WinUserId.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(WinUserId);
		}
		if (BattleType != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(BattleType);
		}
		if (BattleIndex != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(BattleIndex);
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
	public void MergeFrom(ProPeakArenaBattleReportInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.InstanceId != 0L)
		{
			InstanceId = p1.InstanceId;
		}
		if (p1.BattleMode != 0)
		{
			BattleMode = p1.BattleMode;
		}
		if (p1.ReportName.Length != 0)
		{
			ReportName = p1.ReportName;
		}
		if (p1.CreateTime != 0L)
		{
			CreateTime = p1.CreateTime;
		}
		if (p1.AttackerInfo_ != null)
		{
			if (AttackerInfo_ == null)
			{
				AttackerInfo_ = new ProPeakArenaReportPlayerSimpleInfo();
			}
			AttackerInfo.MergeFrom(p1.AttackerInfo);
		}
		if (p1.DefenderInfo_ != null)
		{
			if (DefenderInfo_ == null)
			{
				DefenderInfo_ = new ProPeakArenaReportPlayerSimpleInfo();
			}
			DefenderInfo.MergeFrom(p1.DefenderInfo);
		}
		if (p1.BattleReportVersion != 0)
		{
			BattleReportVersion = p1.BattleReportVersion;
		}
		if (p1.BattleLastMillisecond != 0)
		{
			BattleLastMillisecond = p1.BattleLastMillisecond;
		}
		if (p1.WinUserId.Length != 0)
		{
			WinUserId = p1.WinUserId;
		}
		if (p1.BattleType != 0)
		{
			BattleType = p1.BattleType;
		}
		if (p1.BattleIndex != 0)
		{
			BattleIndex = p1.BattleIndex;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				InstanceId = p1.ReadUInt64();
				break;
			case 16u:
				BattleMode = p1.ReadInt32();
				break;
			case 26u:
				ReportName = p1.ReadString();
				break;
			case 32u:
				CreateTime = p1.ReadInt64();
				break;
			case 42u:
				if (AttackerInfo_ == null)
				{
					AttackerInfo_ = new ProPeakArenaReportPlayerSimpleInfo();
				}
				p1.ReadMessage(AttackerInfo_);
				break;
			case 50u:
				if (DefenderInfo_ == null)
				{
					DefenderInfo_ = new ProPeakArenaReportPlayerSimpleInfo();
				}
				p1.ReadMessage(DefenderInfo_);
				break;
			case 56u:
				BattleReportVersion = p1.ReadInt32();
				break;
			case 64u:
				BattleLastMillisecond = p1.ReadInt32();
				break;
			case 74u:
				WinUserId = p1.ReadString();
				break;
			case 80u:
				BattleType = p1.ReadInt32();
				break;
			case 88u:
				BattleIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
