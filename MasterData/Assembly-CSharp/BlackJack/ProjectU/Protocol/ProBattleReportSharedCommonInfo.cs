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
	public ProBattleReportSharedCommonInfo(ProBattleReportSharedCommonInfo _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		CreateTime_ = _1.CreateTime_;
		BattleReportVersion_ = _1.BattleReportVersion_;
		AttackerInfo_ = ((_1.AttackerInfo_ != null) ? _1.AttackerInfo_.Clone() : null);
		DefenderInfo_ = ((_1.DefenderInfo_ != null) ? _1.DefenderInfo_.Clone() : null);
		BattleType_ = _1.BattleType_;
		WinnerUserId_ = _1.WinnerUserId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleReportSharedCommonInfo Clone()
	{
		return new ProBattleReportSharedCommonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBattleReportSharedCommonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleReportSharedCommonInfo _1)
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
		if (CreateTime != _1.CreateTime)
		{
			return false;
		}
		if (BattleReportVersion != _1.BattleReportVersion)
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
		if (BattleType != _1.BattleType)
		{
			return false;
		}
		if (WinnerUserId != _1.WinnerUserId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(InstanceId);
		}
		if (CreateTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(CreateTime);
		}
		if (BattleReportVersion != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleReportVersion);
		}
		if (AttackerInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(AttackerInfo);
		}
		if (DefenderInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(DefenderInfo);
		}
		if (BattleType != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BattleType);
		}
		if (WinnerUserId.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(WinnerUserId);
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
	public void MergeFrom(ProBattleReportSharedCommonInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.InstanceId != 0L)
		{
			InstanceId = _1.InstanceId;
		}
		if (_1.CreateTime != 0L)
		{
			CreateTime = _1.CreateTime;
		}
		if (_1.BattleReportVersion != 0)
		{
			BattleReportVersion = _1.BattleReportVersion;
		}
		if (_1.AttackerInfo_ != null)
		{
			if (AttackerInfo_ == null)
			{
				AttackerInfo_ = new ProPlayerSimplestInfo();
			}
			AttackerInfo.MergeFrom(_1.AttackerInfo);
		}
		if (_1.DefenderInfo_ != null)
		{
			if (DefenderInfo_ == null)
			{
				DefenderInfo_ = new ProPlayerSimplestInfo();
			}
			DefenderInfo.MergeFrom(_1.DefenderInfo);
		}
		if (_1.BattleType != 0)
		{
			BattleType = _1.BattleType;
		}
		if (_1.WinnerUserId.Length != 0)
		{
			WinnerUserId = _1.WinnerUserId;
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
				CreateTime = _1.ReadInt64();
				break;
			case 24u:
				BattleReportVersion = _1.ReadInt32();
				break;
			case 34u:
				if (AttackerInfo_ == null)
				{
					AttackerInfo_ = new ProPlayerSimplestInfo();
				}
				_1.ReadMessage(AttackerInfo_);
				break;
			case 42u:
				if (DefenderInfo_ == null)
				{
					DefenderInfo_ = new ProPlayerSimplestInfo();
				}
				_1.ReadMessage(DefenderInfo_);
				break;
			case 48u:
				BattleType = _1.ReadInt32();
				break;
			case 58u:
				WinnerUserId = _1.ReadString();
				break;
			}
		}
	}
}
