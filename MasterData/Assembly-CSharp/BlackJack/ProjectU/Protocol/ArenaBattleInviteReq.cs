using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaBattleInviteReq : IMessage<ArenaBattleInviteReq>, IMessage, IEquatable<ArenaBattleInviteReq>, IDeepCloneable<ArenaBattleInviteReq>
{
	private static readonly MessageParser<ArenaBattleInviteReq> _parser = new MessageParser<ArenaBattleInviteReq>(() => new ArenaBattleInviteReq());

	private UnknownFieldSet _unknownFields;

	public const int TargetUserIdFieldNumber = 1;

	private string TargetUserId_ = "";

	public const int ModeFieldNumber = 2;

	private int Mode_;

	public const int BattleTypeFieldNumber = 3;

	private int BattleType_;

	public const int BattleModeFieldNumber = 4;

	private int BattleMode_;

	public const int ArenaTypeSceneIdFieldNumber = 5;

	private int ArenaTypeSceneId_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaBattleInviteReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(46);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string TargetUserId
	{
		get
		{
			return TargetUserId_;
		}
		set
		{
			TargetUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Mode
	{
		get
		{
			return Mode_;
		}
		set
		{
			Mode_ = value;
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
	public ArenaBattleInviteReq()
	{
	}

	[DebuggerNonUserCode]
	public ArenaBattleInviteReq(ArenaBattleInviteReq p1)
		: this()
	{
		TargetUserId_ = p1.TargetUserId_;
		Mode_ = p1.Mode_;
		BattleType_ = p1.BattleType_;
		BattleMode_ = p1.BattleMode_;
		ArenaTypeSceneId_ = p1.ArenaTypeSceneId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaBattleInviteReq Clone()
	{
		return new ArenaBattleInviteReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaBattleInviteReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaBattleInviteReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TargetUserId != p1.TargetUserId)
		{
			return false;
		}
		if (Mode != p1.Mode)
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
		if (TargetUserId.Length != 0)
		{
			num ^= TargetUserId.GetHashCode();
		}
		if (Mode != 0)
		{
			num ^= Mode.GetHashCode();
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
		if (TargetUserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(TargetUserId);
		}
		if (Mode != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Mode);
		}
		if (BattleType != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleType);
		}
		if (BattleMode != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BattleMode);
		}
		if (ArenaTypeSceneId != 0)
		{
			p1.WriteRawTag(40);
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
		if (TargetUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TargetUserId);
		}
		if (Mode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Mode);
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
	public void MergeFrom(ArenaBattleInviteReq p1)
	{
		if (p1 != null)
		{
			if (p1.TargetUserId.Length != 0)
			{
				TargetUserId = p1.TargetUserId;
			}
			if (p1.Mode != 0)
			{
				Mode = p1.Mode;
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
				TargetUserId = p1.ReadString();
				break;
			case 16u:
				Mode = p1.ReadInt32();
				break;
			case 24u:
				BattleType = p1.ReadInt32();
				break;
			case 32u:
				BattleMode = p1.ReadInt32();
				break;
			case 40u:
				ArenaTypeSceneId = p1.ReadInt32();
				break;
			}
		}
	}
}
