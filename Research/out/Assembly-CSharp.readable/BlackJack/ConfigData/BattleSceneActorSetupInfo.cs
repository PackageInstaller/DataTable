using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class BattleSceneActorSetupInfo : IMessage<BattleSceneActorSetupInfo>, IMessage, IEquatable<BattleSceneActorSetupInfo>, IDeepCloneable<BattleSceneActorSetupInfo>
{
	private static readonly MessageParser<BattleSceneActorSetupInfo> _parser = new MessageParser<BattleSceneActorSetupInfo>(() => new BattleSceneActorSetupInfo());

	private UnknownFieldSet _unknownFields;

	public const int ActorIdFieldNumber = 1;

	private int ActorId_;

	public const int XFieldNumber = 2;

	private int X_;

	public const int YFieldNumber = 3;

	private int Y_;

	public const int DirXFieldNumber = 4;

	private int DirX_;

	public const int DirYFieldNumber = 5;

	private int DirY_;

	public const int TeamTypeFieldNumber = 6;

	private int TeamType_;

	public const int TeamIdFieldNumber = 7;

	private int TeamId_;

	public const int CharacterIdFieldNumber = 8;

	private int CharacterId_;

	public const int LevelFieldNumber = 9;

	private int Level_;

	public const int HpPercentFieldNumber = 10;

	private int HpPercent_;

	public const int SetupFlagsFieldNumber = 11;

	private int SetupFlags_;

	public const int BTNameFieldNumber = 12;

	private BtName BTName_;

	public bool CanRemove => (SetupFlags & 4) == 0;

	public bool CanChangePose => (SetupFlags & 2) == 0;

	public bool UseCharConfInstanceData => (SetupFlags & 1) != 0;

	[DebuggerNonUserCode]
	public static MessageParser<BattleSceneActorSetupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActorId
	{
		get
		{
			return ActorId_;
		}
		set
		{
			ActorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int X
	{
		get
		{
			return X_;
		}
		set
		{
			X_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Y
	{
		get
		{
			return Y_;
		}
		set
		{
			Y_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DirX
	{
		get
		{
			return DirX_;
		}
		set
		{
			DirX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DirY
	{
		get
		{
			return DirY_;
		}
		set
		{
			DirY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamType
	{
		get
		{
			return TeamType_;
		}
		set
		{
			TeamType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamId
	{
		get
		{
			return TeamId_;
		}
		set
		{
			TeamId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HpPercent
	{
		get
		{
			return HpPercent_;
		}
		set
		{
			HpPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SetupFlags
	{
		get
		{
			return SetupFlags_;
		}
		set
		{
			SetupFlags_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BtName BTName
	{
		get
		{
			return BTName_;
		}
		set
		{
			BTName_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattleSceneActorSetupInfo()
	{
	}

	[DebuggerNonUserCode]
	public BattleSceneActorSetupInfo(BattleSceneActorSetupInfo p1)
		: this()
	{
		ActorId_ = p1.ActorId_;
		X_ = p1.X_;
		Y_ = p1.Y_;
		DirX_ = p1.DirX_;
		DirY_ = p1.DirY_;
		TeamType_ = p1.TeamType_;
		TeamId_ = p1.TeamId_;
		CharacterId_ = p1.CharacterId_;
		Level_ = p1.Level_;
		HpPercent_ = p1.HpPercent_;
		SetupFlags_ = p1.SetupFlags_;
		BTName_ = p1.BTName_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleSceneActorSetupInfo Clone()
	{
		return new BattleSceneActorSetupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BattleSceneActorSetupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleSceneActorSetupInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActorId != p1.ActorId)
		{
			return false;
		}
		if (X != p1.X)
		{
			return false;
		}
		if (Y != p1.Y)
		{
			return false;
		}
		if (DirX != p1.DirX)
		{
			return false;
		}
		if (DirY != p1.DirY)
		{
			return false;
		}
		if (TeamType != p1.TeamType)
		{
			return false;
		}
		if (TeamId != p1.TeamId)
		{
			return false;
		}
		if (CharacterId != p1.CharacterId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (HpPercent != p1.HpPercent)
		{
			return false;
		}
		if (SetupFlags != p1.SetupFlags)
		{
			return false;
		}
		if (BTName != p1.BTName)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActorId != 0)
		{
			num ^= ActorId.GetHashCode();
		}
		if (X != 0)
		{
			num ^= X.GetHashCode();
		}
		if (Y != 0)
		{
			num ^= Y.GetHashCode();
		}
		if (DirX != 0)
		{
			num ^= DirX.GetHashCode();
		}
		if (DirY != 0)
		{
			num ^= DirY.GetHashCode();
		}
		if (TeamType != 0)
		{
			num ^= TeamType.GetHashCode();
		}
		if (TeamId != 0)
		{
			num ^= TeamId.GetHashCode();
		}
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (HpPercent != 0)
		{
			num ^= HpPercent.GetHashCode();
		}
		if (SetupFlags != 0)
		{
			num ^= SetupFlags.GetHashCode();
		}
		if (BTName != BtName.BtName_Null)
		{
			num ^= BTName.GetHashCode();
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
		if (ActorId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ActorId);
		}
		if (X != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(X);
		}
		if (Y != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Y);
		}
		if (DirX != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DirX);
		}
		if (DirY != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DirY);
		}
		if (TeamType != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(TeamType);
		}
		if (TeamId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(TeamId);
		}
		if (CharacterId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CharacterId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(Level);
		}
		if (HpPercent != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(HpPercent);
		}
		if (SetupFlags != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(SetupFlags);
		}
		if (BTName != BtName.BtName_Null)
		{
			p1.WriteRawTag(96);
			p1.WriteEnum((int)BTName);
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
		if (ActorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorId);
		}
		if (X != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(X);
		}
		if (Y != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Y);
		}
		if (DirX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DirX);
		}
		if (DirY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DirY);
		}
		if (TeamType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamType);
		}
		if (TeamId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamId);
		}
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (HpPercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HpPercent);
		}
		if (SetupFlags != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SetupFlags);
		}
		if (BTName != BtName.BtName_Null)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BTName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattleSceneActorSetupInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ActorId != 0)
			{
				ActorId = p1.ActorId;
			}
			if (p1.X != 0)
			{
				X = p1.X;
			}
			if (p1.Y != 0)
			{
				Y = p1.Y;
			}
			if (p1.DirX != 0)
			{
				DirX = p1.DirX;
			}
			if (p1.DirY != 0)
			{
				DirY = p1.DirY;
			}
			if (p1.TeamType != 0)
			{
				TeamType = p1.TeamType;
			}
			if (p1.TeamId != 0)
			{
				TeamId = p1.TeamId;
			}
			if (p1.CharacterId != 0)
			{
				CharacterId = p1.CharacterId;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.HpPercent != 0)
			{
				HpPercent = p1.HpPercent;
			}
			if (p1.SetupFlags != 0)
			{
				SetupFlags = p1.SetupFlags;
			}
			if (p1.BTName != BtName.BtName_Null)
			{
				BTName = p1.BTName;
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
			case 8u:
				ActorId = p1.ReadInt32();
				break;
			case 16u:
				X = p1.ReadInt32();
				break;
			case 24u:
				Y = p1.ReadInt32();
				break;
			case 32u:
				DirX = p1.ReadInt32();
				break;
			case 40u:
				DirY = p1.ReadInt32();
				break;
			case 48u:
				TeamType = p1.ReadInt32();
				break;
			case 56u:
				TeamId = p1.ReadInt32();
				break;
			case 64u:
				CharacterId = p1.ReadInt32();
				break;
			case 72u:
				Level = p1.ReadInt32();
				break;
			case 80u:
				HpPercent = p1.ReadInt32();
				break;
			case 88u:
				SetupFlags = p1.ReadInt32();
				break;
			case 96u:
				BTName_ = (BtName)p1.ReadEnum();
				break;
			}
		}
	}
}
