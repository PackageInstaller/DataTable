using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPVPLobbyBattleReportInfo : IMessage<ProPVPLobbyBattleReportInfo>, IMessage, IEquatable<ProPVPLobbyBattleReportInfo>, IDeepCloneable<ProPVPLobbyBattleReportInfo>
{
	private static readonly MessageParser<ProPVPLobbyBattleReportInfo> _parser = new MessageParser<ProPVPLobbyBattleReportInfo>(() => new ProPVPLobbyBattleReportInfo());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int CreateTimeFieldNumber = 2;

	private long CreateTime_;

	public const int BattleReportVersionFieldNumber = 3;

	private int BattleReportVersion_;

	public const int ReportNameFieldNumber = 4;

	private string ReportName_ = "";

	public const int AttackerInfoFieldNumber = 5;

	private ProPVPLobbyPlayerSimpleInfo AttackerInfo_;

	public const int DefenderInfoFieldNumber = 6;

	private ProPVPLobbyPlayerSimpleInfo DefenderInfo_;

	public const int BattleLastMillisecondFieldNumber = 7;

	private int BattleLastMillisecond_;

	public const int WinUserIdFieldNumber = 8;

	private string WinUserId_ = "";

	public const int BattleModeFieldNumber = 9;

	private int BattleMode_;

	public const int BattleParamExtsFieldNumber = 10;

	private static readonly MapField<int, int>.Codec _map_BattleParamExts_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 82u);

	private readonly MapField<int, int> BattleParamExts_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProPVPLobbyBattleReportInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(32);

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
	public ProPVPLobbyPlayerSimpleInfo AttackerInfo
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
	public ProPVPLobbyPlayerSimpleInfo DefenderInfo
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
	public MapField<int, int> BattleParamExts => BattleParamExts_;

	[DebuggerNonUserCode]
	public ProPVPLobbyBattleReportInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPVPLobbyBattleReportInfo(ProPVPLobbyBattleReportInfo _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		CreateTime_ = _1.CreateTime_;
		BattleReportVersion_ = _1.BattleReportVersion_;
		ReportName_ = _1.ReportName_;
		AttackerInfo_ = ((_1.AttackerInfo_ != null) ? _1.AttackerInfo_.Clone() : null);
		DefenderInfo_ = ((_1.DefenderInfo_ != null) ? _1.DefenderInfo_.Clone() : null);
		BattleLastMillisecond_ = _1.BattleLastMillisecond_;
		WinUserId_ = _1.WinUserId_;
		BattleMode_ = _1.BattleMode_;
		BattleParamExts_ = _1.BattleParamExts_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPVPLobbyBattleReportInfo Clone()
	{
		return new ProPVPLobbyBattleReportInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPVPLobbyBattleReportInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPVPLobbyBattleReportInfo _1)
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
		if (ReportName != _1.ReportName)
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
		if (BattleLastMillisecond != _1.BattleLastMillisecond)
		{
			return false;
		}
		if (WinUserId != _1.WinUserId)
		{
			return false;
		}
		if (BattleMode != _1.BattleMode)
		{
			return false;
		}
		if (!BattleParamExts.Equals(_1.BattleParamExts))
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
		if (ReportName.Length != 0)
		{
			num ^= ReportName.GetHashCode();
		}
		if (AttackerInfo_ != null)
		{
			num ^= AttackerInfo.GetHashCode();
		}
		if (DefenderInfo_ != null)
		{
			num ^= DefenderInfo.GetHashCode();
		}
		if (BattleLastMillisecond != 0)
		{
			num ^= BattleLastMillisecond.GetHashCode();
		}
		if (WinUserId.Length != 0)
		{
			num ^= WinUserId.GetHashCode();
		}
		if (BattleMode != 0)
		{
			num ^= BattleMode.GetHashCode();
		}
		num ^= BattleParamExts.GetHashCode();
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
		if (ReportName.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(ReportName);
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
		if (BattleLastMillisecond != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(BattleLastMillisecond);
		}
		if (WinUserId.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(WinUserId);
		}
		if (BattleMode != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(BattleMode);
		}
		BattleParamExts_.WriteTo(_1, _map_BattleParamExts_codec);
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
		if (ReportName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ReportName);
		}
		if (AttackerInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AttackerInfo);
		}
		if (DefenderInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DefenderInfo);
		}
		if (BattleLastMillisecond != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleLastMillisecond);
		}
		if (WinUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WinUserId);
		}
		if (BattleMode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleMode);
		}
		num += BattleParamExts_.CalculateSize(_map_BattleParamExts_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPVPLobbyBattleReportInfo _1)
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
		if (_1.ReportName.Length != 0)
		{
			ReportName = _1.ReportName;
		}
		if (_1.AttackerInfo_ != null)
		{
			if (AttackerInfo_ == null)
			{
				AttackerInfo_ = new ProPVPLobbyPlayerSimpleInfo();
			}
			AttackerInfo.MergeFrom(_1.AttackerInfo);
		}
		if (_1.DefenderInfo_ != null)
		{
			if (DefenderInfo_ == null)
			{
				DefenderInfo_ = new ProPVPLobbyPlayerSimpleInfo();
			}
			DefenderInfo.MergeFrom(_1.DefenderInfo);
		}
		if (_1.BattleLastMillisecond != 0)
		{
			BattleLastMillisecond = _1.BattleLastMillisecond;
		}
		if (_1.WinUserId.Length != 0)
		{
			WinUserId = _1.WinUserId;
		}
		if (_1.BattleMode != 0)
		{
			BattleMode = _1.BattleMode;
		}
		BattleParamExts_.Add(_1.BattleParamExts_);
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
				ReportName = _1.ReadString();
				break;
			case 42u:
				if (AttackerInfo_ == null)
				{
					AttackerInfo_ = new ProPVPLobbyPlayerSimpleInfo();
				}
				_1.ReadMessage(AttackerInfo_);
				break;
			case 50u:
				if (DefenderInfo_ == null)
				{
					DefenderInfo_ = new ProPVPLobbyPlayerSimpleInfo();
				}
				_1.ReadMessage(DefenderInfo_);
				break;
			case 56u:
				BattleLastMillisecond = _1.ReadInt32();
				break;
			case 66u:
				WinUserId = _1.ReadString();
				break;
			case 72u:
				BattleMode = _1.ReadInt32();
				break;
			case 82u:
				BattleParamExts_.AddEntriesFrom(_1, _map_BattleParamExts_codec);
				break;
			}
		}
	}
}
