using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_ReportReq : IMessage<CS_ReportReq>, IMessage, IEquatable<CS_ReportReq>, IDeepCloneable<CS_ReportReq>
{
	private static readonly MessageParser<CS_ReportReq> _parser = new MessageParser<CS_ReportReq>(() => new CS_ReportReq());

	private UnknownFieldSet _unknownFields;

	public const int TargetUidFieldNumber = 1;

	private uint targetUid_;

	public const int TargetNameFieldNumber = 2;

	private string targetName_ = "";

	public const int ReportReasonFieldNumber = 3;

	private uint reportReason_;

	public const int ReportContentFieldNumber = 4;

	private string reportContent_ = "";

	public const int IsPvpFieldNumber = 5;

	private bool isPvp_;

	public const int IsAIFieldNumber = 6;

	private bool isAI_;

	public const int ModelIdFieldNumber = 7;

	private uint modelId_;

	public const int BattleIdFieldNumber = 8;

	private uint battleId_;

	public const int TeamIdFieldNumber = 9;

	private uint teamId_;

	public const int TargetTeamIdFieldNumber = 10;

	private uint targetTeamId_;

	public const int RoleInfoFieldNumber = 11;

	private ReportRoleInfo roleInfo_;

	public const int TargetRoleInfoFieldNumber = 12;

	private ReportRoleInfo targetRoleInfo_;

	public const int SceneIdFieldNumber = 13;

	private uint sceneId_;

	public const int SourceFieldNumber = 15;

	private int source_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_ReportReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ReportReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint TargetUid
	{
		get
		{
			return targetUid_;
		}
		set
		{
			targetUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string TargetName
	{
		get
		{
			return targetName_;
		}
		set
		{
			targetName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ReportReason
	{
		get
		{
			return reportReason_;
		}
		set
		{
			reportReason_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ReportContent
	{
		get
		{
			return reportContent_;
		}
		set
		{
			reportContent_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsPvp
	{
		get
		{
			return isPvp_;
		}
		set
		{
			isPvp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsAI
	{
		get
		{
			return isAI_;
		}
		set
		{
			isAI_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ModelId
	{
		get
		{
			return modelId_;
		}
		set
		{
			modelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BattleId
	{
		get
		{
			return battleId_;
		}
		set
		{
			battleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint TeamId
	{
		get
		{
			return teamId_;
		}
		set
		{
			teamId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint TargetTeamId
	{
		get
		{
			return targetTeamId_;
		}
		set
		{
			targetTeamId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ReportRoleInfo RoleInfo
	{
		get
		{
			return roleInfo_;
		}
		set
		{
			roleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ReportRoleInfo TargetRoleInfo
	{
		get
		{
			return targetRoleInfo_;
		}
		set
		{
			targetRoleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint SceneId
	{
		get
		{
			return sceneId_;
		}
		set
		{
			sceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Source
	{
		get
		{
			return source_;
		}
		set
		{
			source_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_ReportReq()
	{
	}

	[DebuggerNonUserCode]
	public CS_ReportReq(CS_ReportReq other)
		: this()
	{
		targetUid_ = other.targetUid_;
		targetName_ = other.targetName_;
		reportReason_ = other.reportReason_;
		reportContent_ = other.reportContent_;
		isPvp_ = other.isPvp_;
		isAI_ = other.isAI_;
		modelId_ = other.modelId_;
		battleId_ = other.battleId_;
		teamId_ = other.teamId_;
		targetTeamId_ = other.targetTeamId_;
		roleInfo_ = ((other.roleInfo_ != null) ? other.roleInfo_.Clone() : null);
		targetRoleInfo_ = ((other.targetRoleInfo_ != null) ? other.targetRoleInfo_.Clone() : null);
		sceneId_ = other.sceneId_;
		source_ = other.source_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_ReportReq Clone()
	{
		return new CS_ReportReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_ReportReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_ReportReq other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetUid != other.TargetUid)
		{
			return false;
		}
		if (TargetName != other.TargetName)
		{
			return false;
		}
		if (ReportReason != other.ReportReason)
		{
			return false;
		}
		if (ReportContent != other.ReportContent)
		{
			return false;
		}
		if (IsPvp != other.IsPvp)
		{
			return false;
		}
		if (IsAI != other.IsAI)
		{
			return false;
		}
		if (ModelId != other.ModelId)
		{
			return false;
		}
		if (BattleId != other.BattleId)
		{
			return false;
		}
		if (TeamId != other.TeamId)
		{
			return false;
		}
		if (TargetTeamId != other.TargetTeamId)
		{
			return false;
		}
		if (!object.Equals(RoleInfo, other.RoleInfo))
		{
			return false;
		}
		if (!object.Equals(TargetRoleInfo, other.TargetRoleInfo))
		{
			return false;
		}
		if (SceneId != other.SceneId)
		{
			return false;
		}
		if (Source != other.Source)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TargetUid != 0)
		{
			num ^= TargetUid.GetHashCode();
		}
		if (TargetName.Length != 0)
		{
			num ^= TargetName.GetHashCode();
		}
		if (ReportReason != 0)
		{
			num ^= ReportReason.GetHashCode();
		}
		if (ReportContent.Length != 0)
		{
			num ^= ReportContent.GetHashCode();
		}
		if (IsPvp)
		{
			num ^= IsPvp.GetHashCode();
		}
		if (IsAI)
		{
			num ^= IsAI.GetHashCode();
		}
		if (ModelId != 0)
		{
			num ^= ModelId.GetHashCode();
		}
		if (BattleId != 0)
		{
			num ^= BattleId.GetHashCode();
		}
		if (TeamId != 0)
		{
			num ^= TeamId.GetHashCode();
		}
		if (TargetTeamId != 0)
		{
			num ^= TargetTeamId.GetHashCode();
		}
		if (roleInfo_ != null)
		{
			num ^= RoleInfo.GetHashCode();
		}
		if (targetRoleInfo_ != null)
		{
			num ^= TargetRoleInfo.GetHashCode();
		}
		if (SceneId != 0)
		{
			num ^= SceneId.GetHashCode();
		}
		if (Source != 0)
		{
			num ^= Source.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (TargetUid != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(TargetUid);
		}
		if (TargetName.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(TargetName);
		}
		if (ReportReason != 0)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(ReportReason);
		}
		if (ReportContent.Length != 0)
		{
			output.WriteRawTag(34);
			output.WriteString(ReportContent);
		}
		if (IsPvp)
		{
			output.WriteRawTag(40);
			output.WriteBool(IsPvp);
		}
		if (IsAI)
		{
			output.WriteRawTag(48);
			output.WriteBool(IsAI);
		}
		if (ModelId != 0)
		{
			output.WriteRawTag(56);
			output.WriteUInt32(ModelId);
		}
		if (BattleId != 0)
		{
			output.WriteRawTag(64);
			output.WriteUInt32(BattleId);
		}
		if (TeamId != 0)
		{
			output.WriteRawTag(72);
			output.WriteUInt32(TeamId);
		}
		if (TargetTeamId != 0)
		{
			output.WriteRawTag(80);
			output.WriteUInt32(TargetTeamId);
		}
		if (roleInfo_ != null)
		{
			output.WriteRawTag(90);
			output.WriteMessage(RoleInfo);
		}
		if (targetRoleInfo_ != null)
		{
			output.WriteRawTag(98);
			output.WriteMessage(TargetRoleInfo);
		}
		if (SceneId != 0)
		{
			output.WriteRawTag(104);
			output.WriteUInt32(SceneId);
		}
		if (Source != 0)
		{
			output.WriteRawTag(120);
			output.WriteInt32(Source);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (TargetUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(TargetUid);
		}
		if (TargetName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TargetName);
		}
		if (ReportReason != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ReportReason);
		}
		if (ReportContent.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ReportContent);
		}
		if (IsPvp)
		{
			num += 2;
		}
		if (IsAI)
		{
			num += 2;
		}
		if (ModelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ModelId);
		}
		if (BattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BattleId);
		}
		if (TeamId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(TeamId);
		}
		if (TargetTeamId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(TargetTeamId);
		}
		if (roleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RoleInfo);
		}
		if (targetRoleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TargetRoleInfo);
		}
		if (SceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(SceneId);
		}
		if (Source != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Source);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_ReportReq other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TargetUid != 0)
		{
			TargetUid = other.TargetUid;
		}
		if (other.TargetName.Length != 0)
		{
			TargetName = other.TargetName;
		}
		if (other.ReportReason != 0)
		{
			ReportReason = other.ReportReason;
		}
		if (other.ReportContent.Length != 0)
		{
			ReportContent = other.ReportContent;
		}
		if (other.IsPvp)
		{
			IsPvp = other.IsPvp;
		}
		if (other.IsAI)
		{
			IsAI = other.IsAI;
		}
		if (other.ModelId != 0)
		{
			ModelId = other.ModelId;
		}
		if (other.BattleId != 0)
		{
			BattleId = other.BattleId;
		}
		if (other.TeamId != 0)
		{
			TeamId = other.TeamId;
		}
		if (other.TargetTeamId != 0)
		{
			TargetTeamId = other.TargetTeamId;
		}
		if (other.roleInfo_ != null)
		{
			if (roleInfo_ == null)
			{
				RoleInfo = new ReportRoleInfo();
			}
			RoleInfo.MergeFrom(other.RoleInfo);
		}
		if (other.targetRoleInfo_ != null)
		{
			if (targetRoleInfo_ == null)
			{
				TargetRoleInfo = new ReportRoleInfo();
			}
			TargetRoleInfo.MergeFrom(other.TargetRoleInfo);
		}
		if (other.SceneId != 0)
		{
			SceneId = other.SceneId;
		}
		if (other.Source != 0)
		{
			Source = other.Source;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				TargetUid = input.ReadUInt32();
				break;
			case 18u:
				TargetName = input.ReadString();
				break;
			case 24u:
				ReportReason = input.ReadUInt32();
				break;
			case 34u:
				ReportContent = input.ReadString();
				break;
			case 40u:
				IsPvp = input.ReadBool();
				break;
			case 48u:
				IsAI = input.ReadBool();
				break;
			case 56u:
				ModelId = input.ReadUInt32();
				break;
			case 64u:
				BattleId = input.ReadUInt32();
				break;
			case 72u:
				TeamId = input.ReadUInt32();
				break;
			case 80u:
				TargetTeamId = input.ReadUInt32();
				break;
			case 90u:
				if (roleInfo_ == null)
				{
					RoleInfo = new ReportRoleInfo();
				}
				input.ReadMessage(RoleInfo);
				break;
			case 98u:
				if (targetRoleInfo_ == null)
				{
					TargetRoleInfo = new ReportRoleInfo();
				}
				input.ReadMessage(TargetRoleInfo);
				break;
			case 104u:
				SceneId = input.ReadUInt32();
				break;
			case 120u:
				Source = input.ReadInt32();
				break;
			}
		}
	}
}
