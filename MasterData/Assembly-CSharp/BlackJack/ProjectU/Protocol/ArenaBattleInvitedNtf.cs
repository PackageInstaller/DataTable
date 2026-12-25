using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaBattleInvitedNtf : IMessage<ArenaBattleInvitedNtf>, IMessage, IEquatable<ArenaBattleInvitedNtf>, IDeepCloneable<ArenaBattleInvitedNtf>
{
	private static readonly MessageParser<ArenaBattleInvitedNtf> _parser = new MessageParser<ArenaBattleInvitedNtf>(() => new ArenaBattleInvitedNtf());

	private UnknownFieldSet _unknownFields;

	public const int InviterUserIdFieldNumber = 1;

	private string InviterUserId_ = "";

	public const int InviterNameFieldNumber = 2;

	private string InviterName_ = "";

	public const int InviterLevelFieldNumber = 3;

	private int InviterLevel_;

	public const int OverdueTimeFieldNumber = 4;

	private int OverdueTime_;

	public const int ResultFieldNumber = 5;

	private int Result_;

	public const int BattleTypeFieldNumber = 6;

	private int BattleType_;

	public const int BattleModeFieldNumber = 7;

	private int BattleMode_;

	public const int ArenaTypeSceneIdFieldNumber = 8;

	private int ArenaTypeSceneId_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaBattleInvitedNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(48);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string InviterUserId
	{
		get
		{
			return InviterUserId_;
		}
		set
		{
			InviterUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string InviterName
	{
		get
		{
			return InviterName_;
		}
		set
		{
			InviterName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int InviterLevel
	{
		get
		{
			return InviterLevel_;
		}
		set
		{
			InviterLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OverdueTime
	{
		get
		{
			return OverdueTime_;
		}
		set
		{
			OverdueTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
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
	public int ArenaTypeSceneId
	{
		get
		{
			return ArenaTypeSceneId_;
		}
		set
		{
			ArenaTypeSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaBattleInvitedNtf()
	{
	}

	[DebuggerNonUserCode]
	public ArenaBattleInvitedNtf(ArenaBattleInvitedNtf p1)
		: this()
	{
		InviterUserId_ = p1.InviterUserId_;
		InviterName_ = p1.InviterName_;
		InviterLevel_ = p1.InviterLevel_;
		OverdueTime_ = p1.OverdueTime_;
		Result_ = p1.Result_;
		BattleType_ = p1.BattleType_;
		BattleMode_ = p1.BattleMode_;
		ArenaTypeSceneId_ = p1.ArenaTypeSceneId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaBattleInvitedNtf Clone()
	{
		return new ArenaBattleInvitedNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaBattleInvitedNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaBattleInvitedNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (InviterUserId != p1.InviterUserId)
		{
			return false;
		}
		if (InviterName != p1.InviterName)
		{
			return false;
		}
		if (InviterLevel != p1.InviterLevel)
		{
			return false;
		}
		if (OverdueTime != p1.OverdueTime)
		{
			return false;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (BattleType != p1.BattleType)
		{
			return false;
		}
		if (BattleMode != p1.BattleMode)
		{
			return false;
		}
		if (ArenaTypeSceneId != p1.ArenaTypeSceneId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InviterUserId.Length != 0)
		{
			num ^= InviterUserId.GetHashCode();
		}
		if (InviterName.Length != 0)
		{
			num ^= InviterName.GetHashCode();
		}
		if (InviterLevel != 0)
		{
			num ^= InviterLevel.GetHashCode();
		}
		if (OverdueTime != 0)
		{
			num ^= OverdueTime.GetHashCode();
		}
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		if (BattleMode != 0)
		{
			num ^= BattleMode.GetHashCode();
		}
		if (ArenaTypeSceneId != 0)
		{
			num ^= ArenaTypeSceneId.GetHashCode();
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
		if (InviterUserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(InviterUserId);
		}
		if (InviterName.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(InviterName);
		}
		if (InviterLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(InviterLevel);
		}
		if (OverdueTime != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(OverdueTime);
		}
		if (Result != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Result);
		}
		if (BattleType != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(BattleType);
		}
		if (BattleMode != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(BattleMode);
		}
		if (ArenaTypeSceneId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(ArenaTypeSceneId);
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
		if (InviterUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(InviterUserId);
		}
		if (InviterName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(InviterName);
		}
		if (InviterLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InviterLevel);
		}
		if (OverdueTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OverdueTime);
		}
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (BattleMode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleMode);
		}
		if (ArenaTypeSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArenaTypeSceneId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaBattleInvitedNtf p1)
	{
		if (p1 != null)
		{
			if (p1.InviterUserId.Length != 0)
			{
				InviterUserId = p1.InviterUserId;
			}
			if (p1.InviterName.Length != 0)
			{
				InviterName = p1.InviterName;
			}
			if (p1.InviterLevel != 0)
			{
				InviterLevel = p1.InviterLevel;
			}
			if (p1.OverdueTime != 0)
			{
				OverdueTime = p1.OverdueTime;
			}
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.BattleType != 0)
			{
				BattleType = p1.BattleType;
			}
			if (p1.BattleMode != 0)
			{
				BattleMode = p1.BattleMode;
			}
			if (p1.ArenaTypeSceneId != 0)
			{
				ArenaTypeSceneId = p1.ArenaTypeSceneId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				InviterUserId = p1.ReadString();
				break;
			case 18u:
				InviterName = p1.ReadString();
				break;
			case 24u:
				InviterLevel = p1.ReadInt32();
				break;
			case 32u:
				OverdueTime = p1.ReadInt32();
				break;
			case 40u:
				Result = p1.ReadInt32();
				break;
			case 48u:
				BattleType = p1.ReadInt32();
				break;
			case 56u:
				BattleMode = p1.ReadInt32();
				break;
			case 64u:
				ArenaTypeSceneId = p1.ReadInt32();
				break;
			}
		}
	}
}
