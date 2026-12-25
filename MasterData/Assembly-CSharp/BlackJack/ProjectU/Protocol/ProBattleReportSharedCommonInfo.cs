using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleReportSharedCommonInfo : IMessage<ProBattleReportSharedCommonInfo>, IMessage, IEquatable<ProBattleReportSharedCommonInfo>, IDeepCloneable<ProBattleReportSharedCommonInfo>
{
	private static readonly MessageParser<ProBattleReportSharedCommonInfo> _parser = new MessageParser<ProBattleReportSharedCommonInfo>(() => new ProBattleReportSharedCommonInfo());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int CreateTimeFieldNumber = 2;

	private long CreateTime_;

	public const int BattleReportVersionFieldNumber = 3;

	private int BattleReportVersion_;

	public const int AttackerInfoFieldNumber = 4;

	private ProPlayerSimplestInfo AttackerInfo_;

	public const int DefenderInfoFieldNumber = 5;

	private ProPlayerSimplestInfo DefenderInfo_;

	public const int BattleTypeFieldNumber = 6;

	private int BattleType_;

	public const int WinnerUserIdFieldNumber = 7;

	private string WinnerUserId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleReportSharedCommonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(179);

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
	public ProPlayerSimplestInfo AttackerInfo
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
	public ProPlayerSimplestInfo DefenderInfo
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
	public string WinnerUserId
	{
		get
		{
			return WinnerUserId_;
		}
		set
		{
			WinnerUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProBattleReportSharedCommonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleReportSharedCommonInfo(ProBattleReportSharedCommonInfo p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		CreateTime_ = p1.CreateTime_;
		BattleReportVersion_ = p1.BattleReportVersion_;
		AttackerInfo_ = ((p1.AttackerInfo_ != null) ? p1.AttackerInfo_.Clone() : null);
		DefenderInfo_ = ((p1.DefenderInfo_ != null) ? p1.DefenderInfo_.Clone() : null);
		BattleType_ = p1.BattleType_;
		WinnerUserId_ = p1.WinnerUserId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleReportSharedCommonInfo Clone()
	{
		return new ProBattleReportSharedCommonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBattleReportSharedCommonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleReportSharedCommonInfo p1)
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
		if (CreateTime != p1.CreateTime)
		{
			return false;
		}
		if (BattleReportVersion != p1.BattleReportVersion)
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
		if (BattleType != p1.BattleType)
		{
			return false;
		}
		if (WinnerUserId != p1.WinnerUserId)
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
		if (CreateTime != 0L)
		{
			num ^= CreateTime.GetHashCode();
		}
		if (BattleReportVersion != 0)
		{
			num ^= BattleReportVersion.GetHashCode();
		}
		if (AttackerInfo_ != null)
		{
			num ^= AttackerInfo.GetHashCode();
		}
		if (DefenderInfo_ != null)
		{
			num ^= DefenderInfo.GetHashCode();
		}
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		if (WinnerUserId.Length != 0)
		{
			num ^= WinnerUserId.GetHashCode();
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
		if (CreateTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(CreateTime);
		}
		if (BattleReportVersion != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleReportVersion);
		}
		if (AttackerInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(AttackerInfo);
		}
		if (DefenderInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(DefenderInfo);
		}
		if (BattleType != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BattleType);
		}
		if (WinnerUserId.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(WinnerUserId);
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
		if (CreateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CreateTime);
		}
		if (BattleReportVersion != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleReportVersion);
		}
		if (AttackerInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AttackerInfo);
		}
		if (DefenderInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DefenderInfo);
		}
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (WinnerUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WinnerUserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleReportSharedCommonInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.InstanceId != 0L)
		{
			InstanceId = p1.InstanceId;
		}
		if (p1.CreateTime != 0L)
		{
			CreateTime = p1.CreateTime;
		}
		if (p1.BattleReportVersion != 0)
		{
			BattleReportVersion = p1.BattleReportVersion;
		}
		if (p1.AttackerInfo_ != null)
		{
			if (AttackerInfo_ == null)
			{
				AttackerInfo_ = new ProPlayerSimplestInfo();
			}
			AttackerInfo.MergeFrom(p1.AttackerInfo);
		}
		if (p1.DefenderInfo_ != null)
		{
			if (DefenderInfo_ == null)
			{
				DefenderInfo_ = new ProPlayerSimplestInfo();
			}
			DefenderInfo.MergeFrom(p1.DefenderInfo);
		}
		if (p1.BattleType != 0)
		{
			BattleType = p1.BattleType;
		}
		if (p1.WinnerUserId.Length != 0)
		{
			WinnerUserId = p1.WinnerUserId;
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
				CreateTime = p1.ReadInt64();
				break;
			case 24u:
				BattleReportVersion = p1.ReadInt32();
				break;
			case 34u:
				if (AttackerInfo_ == null)
				{
					AttackerInfo_ = new ProPlayerSimplestInfo();
				}
				p1.ReadMessage(AttackerInfo_);
				break;
			case 42u:
				if (DefenderInfo_ == null)
				{
					DefenderInfo_ = new ProPlayerSimplestInfo();
				}
				p1.ReadMessage(DefenderInfo_);
				break;
			case 48u:
				BattleType = p1.ReadInt32();
				break;
			case 58u:
				WinnerUserId = p1.ReadString();
				break;
			}
		}
	}
}
