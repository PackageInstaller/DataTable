using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleReportInfo : IMessage<ProGuildBattleReportInfo>, IMessage, IEquatable<ProGuildBattleReportInfo>, IDeepCloneable<ProGuildBattleReportInfo>
{
	private static readonly MessageParser<ProGuildBattleReportInfo> _parser = new MessageParser<ProGuildBattleReportInfo>(() => new ProGuildBattleReportInfo());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int CreateTimeFieldNumber = 2;

	private long CreateTime_;

	public const int BattleReportVersionFieldNumber = 3;

	private int BattleReportVersion_;

	public const int GuildIdFieldNumber = 4;

	private ulong GuildId_;

	public const int BattleTypeFieldNumber = 5;

	private int BattleType_;

	public const int BattleSceneIdFieldNumber = 6;

	private int BattleSceneId_;

	public const int AttackerInfoFieldNumber = 7;

	private ProGuildBattleReportAttackerInfo AttackerInfo_;

	public const int DefenderNameFieldNumber = 8;

	private string DefenderName_ = "";

	public const int DefenderGuildNameFieldNumber = 9;

	private string DefenderGuildName_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleReportInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(269);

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
	public ulong GuildId
	{
		get
		{
			return GuildId_;
		}
		set
		{
			GuildId_ = value;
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
	public ProGuildBattleReportAttackerInfo AttackerInfo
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
	public string DefenderName
	{
		get
		{
			return DefenderName_;
		}
		set
		{
			DefenderName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DefenderGuildName
	{
		get
		{
			return DefenderGuildName_;
		}
		set
		{
			DefenderGuildName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleReportInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleReportInfo(ProGuildBattleReportInfo p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		CreateTime_ = p1.CreateTime_;
		BattleReportVersion_ = p1.BattleReportVersion_;
		GuildId_ = p1.GuildId_;
		BattleType_ = p1.BattleType_;
		BattleSceneId_ = p1.BattleSceneId_;
		AttackerInfo_ = ((p1.AttackerInfo_ != null) ? p1.AttackerInfo_.Clone() : null);
		DefenderName_ = p1.DefenderName_;
		DefenderGuildName_ = p1.DefenderGuildName_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleReportInfo Clone()
	{
		return new ProGuildBattleReportInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattleReportInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleReportInfo p1)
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
		if (GuildId != p1.GuildId)
		{
			return false;
		}
		if (BattleType != p1.BattleType)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (!object.Equals(AttackerInfo, p1.AttackerInfo))
		{
			return false;
		}
		if (DefenderName != p1.DefenderName)
		{
			return false;
		}
		if (DefenderGuildName != p1.DefenderGuildName)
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
		if (GuildId != 0L)
		{
			num ^= GuildId.GetHashCode();
		}
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (AttackerInfo_ != null)
		{
			num ^= AttackerInfo.GetHashCode();
		}
		if (DefenderName.Length != 0)
		{
			num ^= DefenderName.GetHashCode();
		}
		if (DefenderGuildName.Length != 0)
		{
			num ^= DefenderGuildName.GetHashCode();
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
		if (GuildId != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteUInt64(GuildId);
		}
		if (BattleType != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BattleType);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BattleSceneId);
		}
		if (AttackerInfo_ != null)
		{
			p1.WriteRawTag(58);
			p1.WriteMessage(AttackerInfo);
		}
		if (DefenderName.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(DefenderName);
		}
		if (DefenderGuildName.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(DefenderGuildName);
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
		if (GuildId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GuildId);
		}
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (AttackerInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AttackerInfo);
		}
		if (DefenderName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DefenderName);
		}
		if (DefenderGuildName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DefenderGuildName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleReportInfo p1)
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
		if (p1.GuildId != 0L)
		{
			GuildId = p1.GuildId;
		}
		if (p1.BattleType != 0)
		{
			BattleType = p1.BattleType;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (p1.AttackerInfo_ != null)
		{
			if (AttackerInfo_ == null)
			{
				AttackerInfo_ = new ProGuildBattleReportAttackerInfo();
			}
			AttackerInfo.MergeFrom(p1.AttackerInfo);
		}
		if (p1.DefenderName.Length != 0)
		{
			DefenderName = p1.DefenderName;
		}
		if (p1.DefenderGuildName.Length != 0)
		{
			DefenderGuildName = p1.DefenderGuildName;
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
			case 32u:
				GuildId = p1.ReadUInt64();
				break;
			case 40u:
				BattleType = p1.ReadInt32();
				break;
			case 48u:
				BattleSceneId = p1.ReadInt32();
				break;
			case 58u:
				if (AttackerInfo_ == null)
				{
					AttackerInfo_ = new ProGuildBattleReportAttackerInfo();
				}
				p1.ReadMessage(AttackerInfo_);
				break;
			case 66u:
				DefenderName = p1.ReadString();
				break;
			case 74u:
				DefenderGuildName = p1.ReadString();
				break;
			}
		}
	}
}
