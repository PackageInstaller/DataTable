using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTeam : IMessage<ProTeam>, IMessage, IEquatable<ProTeam>, IDeepCloneable<ProTeam>
{
	private static readonly MessageParser<ProTeam> _parser = new MessageParser<ProTeam>(() => new ProTeam());

	private UnknownFieldSet _unknownFields;

	public const int TeamInstanceIdFieldNumber = 1;

	private int TeamInstanceId_;

	public const int LeaderUserIdFieldNumber = 2;

	private string LeaderUserId_ = "";

	public const int MembersFieldNumber = 3;

	private static readonly FieldCodec<ProTeamMember> _repeated_Members_codec = FieldCodec.ForMessage(26u, ProTeamMember.Parser);

	private readonly RepeatedField<ProTeamMember> Members_ = new RepeatedField<ProTeamMember>();

	public const int LeaderKickOutTimeFieldNumber = 4;

	private long LeaderKickOutTime_;

	public const int SettingFieldNumber = 5;

	private ProTeamSetting Setting_;

	public const int GameFunctionTypeFieldNumber = 6;

	private int GameFunctionType_;

	public const int SectionIdFieldNumber = 7;

	private int SectionId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTeam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(120);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TeamInstanceId
	{
		get
		{
			return TeamInstanceId_;
		}
		set
		{
			TeamInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string LeaderUserId
	{
		get
		{
			return LeaderUserId_;
		}
		set
		{
			LeaderUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProTeamMember> Members => Members_;

	[DebuggerNonUserCode]
	public long LeaderKickOutTime
	{
		get
		{
			return LeaderKickOutTime_;
		}
		set
		{
			LeaderKickOutTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTeamSetting Setting
	{
		get
		{
			return Setting_;
		}
		set
		{
			Setting_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GameFunctionType
	{
		get
		{
			return GameFunctionType_;
		}
		set
		{
			GameFunctionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SectionId
	{
		get
		{
			return SectionId_;
		}
		set
		{
			SectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTeam()
	{
	}

	[DebuggerNonUserCode]
	public ProTeam(ProTeam p1)
		: this()
	{
		TeamInstanceId_ = p1.TeamInstanceId_;
		LeaderUserId_ = p1.LeaderUserId_;
		Members_ = p1.Members_.Clone();
		LeaderKickOutTime_ = p1.LeaderKickOutTime_;
		Setting_ = ((p1.Setting_ != null) ? p1.Setting_.Clone() : null);
		GameFunctionType_ = p1.GameFunctionType_;
		SectionId_ = p1.SectionId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTeam Clone()
	{
		return new ProTeam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTeam);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTeam p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TeamInstanceId != p1.TeamInstanceId)
		{
			return false;
		}
		if (LeaderUserId != p1.LeaderUserId)
		{
			return false;
		}
		if (!Members_.Equals(p1.Members_))
		{
			return false;
		}
		if (LeaderKickOutTime != p1.LeaderKickOutTime)
		{
			return false;
		}
		if (!object.Equals(Setting, p1.Setting))
		{
			return false;
		}
		if (GameFunctionType != p1.GameFunctionType)
		{
			return false;
		}
		if (SectionId != p1.SectionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TeamInstanceId != 0)
		{
			num ^= TeamInstanceId.GetHashCode();
		}
		if (LeaderUserId.Length != 0)
		{
			num ^= LeaderUserId.GetHashCode();
		}
		num ^= Members_.GetHashCode();
		if (LeaderKickOutTime != 0L)
		{
			num ^= LeaderKickOutTime.GetHashCode();
		}
		if (Setting_ != null)
		{
			num ^= Setting.GetHashCode();
		}
		if (GameFunctionType != 0)
		{
			num ^= GameFunctionType.GetHashCode();
		}
		if (SectionId != 0)
		{
			num ^= SectionId.GetHashCode();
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
		if (TeamInstanceId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TeamInstanceId);
		}
		if (LeaderUserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(LeaderUserId);
		}
		Members_.WriteTo(p1, _repeated_Members_codec);
		if (LeaderKickOutTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(LeaderKickOutTime);
		}
		if (Setting_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(Setting);
		}
		if (GameFunctionType != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(GameFunctionType);
		}
		if (SectionId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(SectionId);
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
		if (TeamInstanceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamInstanceId);
		}
		if (LeaderUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LeaderUserId);
		}
		num += Members_.CalculateSize(_repeated_Members_codec);
		if (LeaderKickOutTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LeaderKickOutTime);
		}
		if (Setting_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Setting);
		}
		if (GameFunctionType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameFunctionType);
		}
		if (SectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTeam p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.TeamInstanceId != 0)
		{
			TeamInstanceId = p1.TeamInstanceId;
		}
		if (p1.LeaderUserId.Length != 0)
		{
			LeaderUserId = p1.LeaderUserId;
		}
		Members_.Add(p1.Members_);
		if (p1.LeaderKickOutTime != 0L)
		{
			LeaderKickOutTime = p1.LeaderKickOutTime;
		}
		if (p1.Setting_ != null)
		{
			if (Setting_ == null)
			{
				Setting_ = new ProTeamSetting();
			}
			Setting.MergeFrom(p1.Setting);
		}
		if (p1.GameFunctionType != 0)
		{
			GameFunctionType = p1.GameFunctionType;
		}
		if (p1.SectionId != 0)
		{
			SectionId = p1.SectionId;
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
				TeamInstanceId = p1.ReadInt32();
				break;
			case 18u:
				LeaderUserId = p1.ReadString();
				break;
			case 26u:
				Members_.AddEntriesFrom(p1, _repeated_Members_codec);
				break;
			case 32u:
				LeaderKickOutTime = p1.ReadInt64();
				break;
			case 42u:
				if (Setting_ == null)
				{
					Setting_ = new ProTeamSetting();
				}
				p1.ReadMessage(Setting_);
				break;
			case 48u:
				GameFunctionType = p1.ReadInt32();
				break;
			case 56u:
				SectionId = p1.ReadInt32();
				break;
			}
		}
	}
}
