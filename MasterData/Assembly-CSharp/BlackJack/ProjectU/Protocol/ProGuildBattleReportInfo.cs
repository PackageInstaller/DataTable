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
	public ProGuildBattleReportInfo(ProGuildBattleReportInfo _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		CreateTime_ = _1.CreateTime_;
		BattleReportVersion_ = _1.BattleReportVersion_;
		GuildId_ = _1.GuildId_;
		BattleType_ = _1.BattleType_;
		BattleSceneId_ = _1.BattleSceneId_;
		AttackerInfo_ = ((_1.AttackerInfo_ != null) ? _1.AttackerInfo_.Clone() : null);
		DefenderName_ = _1.DefenderName_;
		DefenderGuildName_ = _1.DefenderGuildName_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleReportInfo Clone()
	{
		return new ProGuildBattleReportInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleReportInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleReportInfo _1)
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
		if (GuildId != _1.GuildId)
		{
			return false;
		}
		if (BattleType != _1.BattleType)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (!object.Equals(AttackerInfo, _1.AttackerInfo))
		{
			return false;
		}
		if (DefenderName != _1.DefenderName)
		{
			return false;
		}
		if (DefenderGuildName != _1.DefenderGuildName)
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
		if (GuildId != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteUInt64(GuildId);
		}
		if (BattleType != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BattleType);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BattleSceneId);
		}
		if (AttackerInfo_ != null)
		{
			_1.WriteRawTag(58);
			_1.WriteMessage(AttackerInfo);
		}
		if (DefenderName.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(DefenderName);
		}
		if (DefenderGuildName.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(DefenderGuildName);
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
	public void MergeFrom(ProGuildBattleReportInfo _1)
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
		if (_1.GuildId != 0L)
		{
			GuildId = _1.GuildId;
		}
		if (_1.BattleType != 0)
		{
			BattleType = _1.BattleType;
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (_1.AttackerInfo_ != null)
		{
			if (AttackerInfo_ == null)
			{
				AttackerInfo_ = new ProGuildBattleReportAttackerInfo();
			}
			AttackerInfo.MergeFrom(_1.AttackerInfo);
		}
		if (_1.DefenderName.Length != 0)
		{
			DefenderName = _1.DefenderName;
		}
		if (_1.DefenderGuildName.Length != 0)
		{
			DefenderGuildName = _1.DefenderGuildName;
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
				GuildId = _1.ReadUInt64();
				break;
			case 40u:
				BattleType = _1.ReadInt32();
				break;
			case 48u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 58u:
				if (AttackerInfo_ == null)
				{
					AttackerInfo_ = new ProGuildBattleReportAttackerInfo();
				}
				_1.ReadMessage(AttackerInfo_);
				break;
			case 66u:
				DefenderName = _1.ReadString();
				break;
			case 74u:
				DefenderGuildName = _1.ReadString();
				break;
			}
		}
	}
}
