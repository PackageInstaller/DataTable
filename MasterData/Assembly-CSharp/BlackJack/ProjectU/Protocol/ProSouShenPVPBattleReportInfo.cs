using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSouShenPVPBattleReportInfo : IMessage<ProSouShenPVPBattleReportInfo>, IMessage, IEquatable<ProSouShenPVPBattleReportInfo>, IDeepCloneable<ProSouShenPVPBattleReportInfo>
{
	private static readonly MessageParser<ProSouShenPVPBattleReportInfo> _parser = new MessageParser<ProSouShenPVPBattleReportInfo>(() => new ProSouShenPVPBattleReportInfo());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int CreateTimeFieldNumber = 2;

	private long CreateTime_;

	public const int BattleReportVersionFieldNumber = 3;

	private int BattleReportVersion_;

	public const int BattleTypeFieldNumber = 4;

	private int BattleType_;

	public const int AttackerInfoFieldNumber = 5;

	private ProSouShenPVPPlayerSimpleInfo AttackerInfo_;

	public const int DefenderInfoFieldNumber = 6;

	private ProSouShenPVPPlayerSimpleInfo DefenderInfo_;

	public const int WinUserIdFieldNumber = 7;

	private string WinUserId_ = "";

	public const int BattleSceneIdFieldNumber = 8;

	private int BattleSceneId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSouShenPVPBattleReportInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(357);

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
	public ProSouShenPVPPlayerSimpleInfo AttackerInfo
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
	public ProSouShenPVPPlayerSimpleInfo DefenderInfo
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
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenPVPBattleReportInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSouShenPVPBattleReportInfo(ProSouShenPVPBattleReportInfo _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		CreateTime_ = _1.CreateTime_;
		BattleReportVersion_ = _1.BattleReportVersion_;
		BattleType_ = _1.BattleType_;
		AttackerInfo_ = ((_1.AttackerInfo_ != null) ? _1.AttackerInfo_.Clone() : null);
		DefenderInfo_ = ((_1.DefenderInfo_ != null) ? _1.DefenderInfo_.Clone() : null);
		WinUserId_ = _1.WinUserId_;
		BattleSceneId_ = _1.BattleSceneId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenPVPBattleReportInfo Clone()
	{
		return new ProSouShenPVPBattleReportInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSouShenPVPBattleReportInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenPVPBattleReportInfo _1)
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
		if (BattleType != _1.BattleType)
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
		if (WinUserId != _1.WinUserId)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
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
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		if (AttackerInfo_ != null)
		{
			num ^= AttackerInfo.GetHashCode();
		}
		if (DefenderInfo_ != null)
		{
			num ^= DefenderInfo.GetHashCode();
		}
		if (WinUserId.Length != 0)
		{
			num ^= WinUserId.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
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
		if (BattleType != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BattleType);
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
		if (WinUserId.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(WinUserId);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(BattleSceneId);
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
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (AttackerInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AttackerInfo);
		}
		if (DefenderInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DefenderInfo);
		}
		if (WinUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WinUserId);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSouShenPVPBattleReportInfo _1)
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
		if (_1.BattleType != 0)
		{
			BattleType = _1.BattleType;
		}
		if (_1.AttackerInfo_ != null)
		{
			if (AttackerInfo_ == null)
			{
				AttackerInfo_ = new ProSouShenPVPPlayerSimpleInfo();
			}
			AttackerInfo.MergeFrom(_1.AttackerInfo);
		}
		if (_1.DefenderInfo_ != null)
		{
			if (DefenderInfo_ == null)
			{
				DefenderInfo_ = new ProSouShenPVPPlayerSimpleInfo();
			}
			DefenderInfo.MergeFrom(_1.DefenderInfo);
		}
		if (_1.WinUserId.Length != 0)
		{
			WinUserId = _1.WinUserId;
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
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
			case 32u:
				BattleType = _1.ReadInt32();
				break;
			case 42u:
				if (AttackerInfo_ == null)
				{
					AttackerInfo_ = new ProSouShenPVPPlayerSimpleInfo();
				}
				_1.ReadMessage(AttackerInfo_);
				break;
			case 50u:
				if (DefenderInfo_ == null)
				{
					DefenderInfo_ = new ProSouShenPVPPlayerSimpleInfo();
				}
				_1.ReadMessage(DefenderInfo_);
				break;
			case 58u:
				WinUserId = _1.ReadString();
				break;
			case 64u:
				BattleSceneId = _1.ReadInt32();
				break;
			}
		}
	}
}
