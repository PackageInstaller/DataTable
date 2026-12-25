using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProArenaBattleReportInfo : IMessage<ProArenaBattleReportInfo>, IMessage, IEquatable<ProArenaBattleReportInfo>, IDeepCloneable<ProArenaBattleReportInfo>
{
	private static readonly MessageParser<ProArenaBattleReportInfo> _parser = new MessageParser<ProArenaBattleReportInfo>(() => new ProArenaBattleReportInfo());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int IsFoughtFieldNumber = 2;

	private bool IsFought_;

	public const int ArenaBattleIdFieldNumber = 3;

	private int ArenaBattleId_;

	public const int IsAutoBattleFieldNumber = 4;

	private bool IsAutoBattle_;

	public const int StatusFieldNumber = 5;

	private int Status_;

	public const int DifficultyFieldNumber = 6;

	private int Difficulty_;

	public const int CreateTimeFieldNumber = 7;

	private long CreateTime_;

	public const int OpponentHeadIconFieldNumber = 8;

	private long OpponentHeadIcon_;

	public const int AttackerInfoFieldNumber = 9;

	private ProArenaReportPlayerSimpleInfo AttackerInfo_;

	public const int DefenderInfoFieldNumber = 10;

	private ProArenaReportPlayerSimpleInfo DefenderInfo_;

	public const int BattleReportVersionFieldNumber = 11;

	private int BattleReportVersion_;

	[DebuggerNonUserCode]
	public static MessageParser<ProArenaBattleReportInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(176);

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
	public bool IsFought
	{
		get
		{
			return IsFought_;
		}
		set
		{
			IsFought_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ArenaBattleId
	{
		get
		{
			return ArenaBattleId_;
		}
		set
		{
			ArenaBattleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsAutoBattle
	{
		get
		{
			return IsAutoBattle_;
		}
		set
		{
			IsAutoBattle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Status
	{
		get
		{
			return Status_;
		}
		set
		{
			Status_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Difficulty
	{
		get
		{
			return Difficulty_;
		}
		set
		{
			Difficulty_ = value;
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
	public long OpponentHeadIcon
	{
		get
		{
			return OpponentHeadIcon_;
		}
		set
		{
			OpponentHeadIcon_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProArenaReportPlayerSimpleInfo AttackerInfo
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
	public ProArenaReportPlayerSimpleInfo DefenderInfo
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
	public ProArenaBattleReportInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProArenaBattleReportInfo(ProArenaBattleReportInfo p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		IsFought_ = p1.IsFought_;
		ArenaBattleId_ = p1.ArenaBattleId_;
		IsAutoBattle_ = p1.IsAutoBattle_;
		Status_ = p1.Status_;
		Difficulty_ = p1.Difficulty_;
		CreateTime_ = p1.CreateTime_;
		OpponentHeadIcon_ = p1.OpponentHeadIcon_;
		AttackerInfo_ = ((p1.AttackerInfo_ != null) ? p1.AttackerInfo_.Clone() : null);
		DefenderInfo_ = ((p1.DefenderInfo_ != null) ? p1.DefenderInfo_.Clone() : null);
		BattleReportVersion_ = p1.BattleReportVersion_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProArenaBattleReportInfo Clone()
	{
		return new ProArenaBattleReportInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProArenaBattleReportInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProArenaBattleReportInfo p1)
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
		if (IsFought != p1.IsFought)
		{
			return false;
		}
		if (ArenaBattleId != p1.ArenaBattleId)
		{
			return false;
		}
		if (IsAutoBattle != p1.IsAutoBattle)
		{
			return false;
		}
		if (Status != p1.Status)
		{
			return false;
		}
		if (Difficulty != p1.Difficulty)
		{
			return false;
		}
		if (CreateTime != p1.CreateTime)
		{
			return false;
		}
		if (OpponentHeadIcon != p1.OpponentHeadIcon)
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
		if (IsFought)
		{
			num ^= IsFought.GetHashCode();
		}
		if (ArenaBattleId != 0)
		{
			num ^= ArenaBattleId.GetHashCode();
		}
		if (IsAutoBattle)
		{
			num ^= IsAutoBattle.GetHashCode();
		}
		if (Status != 0)
		{
			num ^= Status.GetHashCode();
		}
		if (Difficulty != 0)
		{
			num ^= Difficulty.GetHashCode();
		}
		if (CreateTime != 0L)
		{
			num ^= CreateTime.GetHashCode();
		}
		if (OpponentHeadIcon != 0L)
		{
			num ^= OpponentHeadIcon.GetHashCode();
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
		if (IsFought)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsFought);
		}
		if (ArenaBattleId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ArenaBattleId);
		}
		if (IsAutoBattle)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsAutoBattle);
		}
		if (Status != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Status);
		}
		if (Difficulty != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Difficulty);
		}
		if (CreateTime != 0L)
		{
			p1.WriteRawTag(56);
			p1.WriteInt64(CreateTime);
		}
		if (OpponentHeadIcon != 0L)
		{
			p1.WriteRawTag(64);
			p1.WriteInt64(OpponentHeadIcon);
		}
		if (AttackerInfo_ != null)
		{
			p1.WriteRawTag(74);
			p1.WriteMessage(AttackerInfo);
		}
		if (DefenderInfo_ != null)
		{
			p1.WriteRawTag(82);
			p1.WriteMessage(DefenderInfo);
		}
		if (BattleReportVersion != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(BattleReportVersion);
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
		if (IsFought)
		{
			num += 2;
		}
		if (ArenaBattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArenaBattleId);
		}
		if (IsAutoBattle)
		{
			num += 2;
		}
		if (Status != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Status);
		}
		if (Difficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Difficulty);
		}
		if (CreateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CreateTime);
		}
		if (OpponentHeadIcon != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OpponentHeadIcon);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProArenaBattleReportInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.InstanceId != 0L)
		{
			InstanceId = p1.InstanceId;
		}
		if (p1.IsFought)
		{
			IsFought = p1.IsFought;
		}
		if (p1.ArenaBattleId != 0)
		{
			ArenaBattleId = p1.ArenaBattleId;
		}
		if (p1.IsAutoBattle)
		{
			IsAutoBattle = p1.IsAutoBattle;
		}
		if (p1.Status != 0)
		{
			Status = p1.Status;
		}
		if (p1.Difficulty != 0)
		{
			Difficulty = p1.Difficulty;
		}
		if (p1.CreateTime != 0L)
		{
			CreateTime = p1.CreateTime;
		}
		if (p1.OpponentHeadIcon != 0L)
		{
			OpponentHeadIcon = p1.OpponentHeadIcon;
		}
		if (p1.AttackerInfo_ != null)
		{
			if (AttackerInfo_ == null)
			{
				AttackerInfo_ = new ProArenaReportPlayerSimpleInfo();
			}
			AttackerInfo.MergeFrom(p1.AttackerInfo);
		}
		if (p1.DefenderInfo_ != null)
		{
			if (DefenderInfo_ == null)
			{
				DefenderInfo_ = new ProArenaReportPlayerSimpleInfo();
			}
			DefenderInfo.MergeFrom(p1.DefenderInfo);
		}
		if (p1.BattleReportVersion != 0)
		{
			BattleReportVersion = p1.BattleReportVersion;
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
				IsFought = p1.ReadBool();
				break;
			case 24u:
				ArenaBattleId = p1.ReadInt32();
				break;
			case 32u:
				IsAutoBattle = p1.ReadBool();
				break;
			case 40u:
				Status = p1.ReadInt32();
				break;
			case 48u:
				Difficulty = p1.ReadInt32();
				break;
			case 56u:
				CreateTime = p1.ReadInt64();
				break;
			case 64u:
				OpponentHeadIcon = p1.ReadInt64();
				break;
			case 74u:
				if (AttackerInfo_ == null)
				{
					AttackerInfo_ = new ProArenaReportPlayerSimpleInfo();
				}
				p1.ReadMessage(AttackerInfo_);
				break;
			case 82u:
				if (DefenderInfo_ == null)
				{
					DefenderInfo_ = new ProArenaReportPlayerSimpleInfo();
				}
				p1.ReadMessage(DefenderInfo_);
				break;
			case 88u:
				BattleReportVersion = p1.ReadInt32();
				break;
			}
		}
	}
}
