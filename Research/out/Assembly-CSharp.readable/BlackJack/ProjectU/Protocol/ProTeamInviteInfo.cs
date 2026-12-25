using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTeamInviteInfo : IMessage<ProTeamInviteInfo>, IMessage, IEquatable<ProTeamInviteInfo>, IDeepCloneable<ProTeamInviteInfo>
{
	private static readonly MessageParser<ProTeamInviteInfo> _parser = new MessageParser<ProTeamInviteInfo>(() => new ProTeamInviteInfo());

	private UnknownFieldSet _unknownFields;

	public const int InviterFieldNumber = 1;

	private ProTeamMember Inviter_;

	public const int TeamInstanceIdFieldNumber = 2;

	private int TeamInstanceId_;

	public const int GameFunctionTypeFieldNumber = 3;

	private int GameFunctionType_;

	public const int SectionIdFieldNumber = 4;

	private int SectionId_;

	public const int TimeOutFieldNumber = 5;

	private long TimeOut_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTeamInviteInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(121);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProTeamMember Inviter
	{
		get
		{
			return Inviter_;
		}
		set
		{
			Inviter_ = value;
		}
	}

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
	public long TimeOut
	{
		get
		{
			return TimeOut_;
		}
		set
		{
			TimeOut_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTeamInviteInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTeamInviteInfo(ProTeamInviteInfo p1)
		: this()
	{
		Inviter_ = ((p1.Inviter_ != null) ? p1.Inviter_.Clone() : null);
		TeamInstanceId_ = p1.TeamInstanceId_;
		GameFunctionType_ = p1.GameFunctionType_;
		SectionId_ = p1.SectionId_;
		TimeOut_ = p1.TimeOut_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTeamInviteInfo Clone()
	{
		return new ProTeamInviteInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTeamInviteInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTeamInviteInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(Inviter, p1.Inviter))
		{
			return false;
		}
		if (TeamInstanceId != p1.TeamInstanceId)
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
		if (TimeOut != p1.TimeOut)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Inviter_ != null)
		{
			num ^= Inviter.GetHashCode();
		}
		if (TeamInstanceId != 0)
		{
			num ^= TeamInstanceId.GetHashCode();
		}
		if (GameFunctionType != 0)
		{
			num ^= GameFunctionType.GetHashCode();
		}
		if (SectionId != 0)
		{
			num ^= SectionId.GetHashCode();
		}
		if (TimeOut != 0L)
		{
			num ^= TimeOut.GetHashCode();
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
		if (Inviter_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(Inviter);
		}
		if (TeamInstanceId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TeamInstanceId);
		}
		if (GameFunctionType != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GameFunctionType);
		}
		if (SectionId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SectionId);
		}
		if (TimeOut != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteInt64(TimeOut);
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
		if (Inviter_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Inviter);
		}
		if (TeamInstanceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamInstanceId);
		}
		if (GameFunctionType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameFunctionType);
		}
		if (SectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectionId);
		}
		if (TimeOut != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TimeOut);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTeamInviteInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Inviter_ != null)
		{
			if (Inviter_ == null)
			{
				Inviter_ = new ProTeamMember();
			}
			Inviter.MergeFrom(p1.Inviter);
		}
		if (p1.TeamInstanceId != 0)
		{
			TeamInstanceId = p1.TeamInstanceId;
		}
		if (p1.GameFunctionType != 0)
		{
			GameFunctionType = p1.GameFunctionType;
		}
		if (p1.SectionId != 0)
		{
			SectionId = p1.SectionId;
		}
		if (p1.TimeOut != 0L)
		{
			TimeOut = p1.TimeOut;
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
			case 10u:
				if (Inviter_ == null)
				{
					Inviter_ = new ProTeamMember();
				}
				p1.ReadMessage(Inviter_);
				break;
			case 16u:
				TeamInstanceId = p1.ReadInt32();
				break;
			case 24u:
				GameFunctionType = p1.ReadInt32();
				break;
			case 32u:
				SectionId = p1.ReadInt32();
				break;
			case 40u:
				TimeOut = p1.ReadInt64();
				break;
			}
		}
	}
}
