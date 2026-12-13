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
	public ProTeamInviteInfo(ProTeamInviteInfo _1)
		: this()
	{
		Inviter_ = ((_1.Inviter_ != null) ? _1.Inviter_.Clone() : null);
		TeamInstanceId_ = _1.TeamInstanceId_;
		GameFunctionType_ = _1.GameFunctionType_;
		SectionId_ = _1.SectionId_;
		TimeOut_ = _1.TimeOut_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTeamInviteInfo Clone()
	{
		return new ProTeamInviteInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTeamInviteInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTeamInviteInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(Inviter, _1.Inviter))
		{
			return false;
		}
		if (TeamInstanceId != _1.TeamInstanceId)
		{
			return false;
		}
		if (GameFunctionType != _1.GameFunctionType)
		{
			return false;
		}
		if (SectionId != _1.SectionId)
		{
			return false;
		}
		if (TimeOut != _1.TimeOut)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Inviter_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(Inviter);
		}
		if (TeamInstanceId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TeamInstanceId);
		}
		if (GameFunctionType != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GameFunctionType);
		}
		if (SectionId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SectionId);
		}
		if (TimeOut != 0L)
		{
			_1.WriteRawTag(40);
			_1.WriteInt64(TimeOut);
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
	public void MergeFrom(ProTeamInviteInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Inviter_ != null)
		{
			if (Inviter_ == null)
			{
				Inviter_ = new ProTeamMember();
			}
			Inviter.MergeFrom(_1.Inviter);
		}
		if (_1.TeamInstanceId != 0)
		{
			TeamInstanceId = _1.TeamInstanceId;
		}
		if (_1.GameFunctionType != 0)
		{
			GameFunctionType = _1.GameFunctionType;
		}
		if (_1.SectionId != 0)
		{
			SectionId = _1.SectionId;
		}
		if (_1.TimeOut != 0L)
		{
			TimeOut = _1.TimeOut;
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
			case 10u:
				if (Inviter_ == null)
				{
					Inviter_ = new ProTeamMember();
				}
				_1.ReadMessage(Inviter_);
				break;
			case 16u:
				TeamInstanceId = _1.ReadInt32();
				break;
			case 24u:
				GameFunctionType = _1.ReadInt32();
				break;
			case 32u:
				SectionId = _1.ReadInt32();
				break;
			case 40u:
				TimeOut = _1.ReadInt64();
				break;
			}
		}
	}
}
