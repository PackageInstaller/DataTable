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
	public BattleSceneActorSetupInfo(BattleSceneActorSetupInfo _1)
		: this()
	{
		ActorId_ = _1.ActorId_;
		X_ = _1.X_;
		Y_ = _1.Y_;
		DirX_ = _1.DirX_;
		DirY_ = _1.DirY_;
		TeamType_ = _1.TeamType_;
		TeamId_ = _1.TeamId_;
		CharacterId_ = _1.CharacterId_;
		Level_ = _1.Level_;
		HpPercent_ = _1.HpPercent_;
		SetupFlags_ = _1.SetupFlags_;
		BTName_ = _1.BTName_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleSceneActorSetupInfo Clone()
	{
		return new BattleSceneActorSetupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BattleSceneActorSetupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleSceneActorSetupInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ActorId != _1.ActorId)
		{
			return false;
		}
		if (X != _1.X)
		{
			return false;
		}
		if (Y != _1.Y)
		{
			return false;
		}
		if (DirX != _1.DirX)
		{
			return false;
		}
		if (DirY != _1.DirY)
		{
			return false;
		}
		if (TeamType != _1.TeamType)
		{
			return false;
		}
		if (TeamId != _1.TeamId)
		{
			return false;
		}
		if (CharacterId != _1.CharacterId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (HpPercent != _1.HpPercent)
		{
			return false;
		}
		if (SetupFlags != _1.SetupFlags)
		{
			return false;
		}
		if (BTName != _1.BTName)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ActorId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ActorId);
		}
		if (X != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(X);
		}
		if (Y != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Y);
		}
		if (DirX != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DirX);
		}
		if (DirY != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DirY);
		}
		if (TeamType != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(TeamType);
		}
		if (TeamId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(TeamId);
		}
		if (CharacterId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(CharacterId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(Level);
		}
		if (HpPercent != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(HpPercent);
		}
		if (SetupFlags != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(SetupFlags);
		}
		if (BTName != BtName.BtName_Null)
		{
			_1.WriteRawTag(96);
			_1.WriteEnum((int)BTName);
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
	public void MergeFrom(BattleSceneActorSetupInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ActorId != 0)
			{
				ActorId = _1.ActorId;
			}
			if (_1.X != 0)
			{
				X = _1.X;
			}
			if (_1.Y != 0)
			{
				Y = _1.Y;
			}
			if (_1.DirX != 0)
			{
				DirX = _1.DirX;
			}
			if (_1.DirY != 0)
			{
				DirY = _1.DirY;
			}
			if (_1.TeamType != 0)
			{
				TeamType = _1.TeamType;
			}
			if (_1.TeamId != 0)
			{
				TeamId = _1.TeamId;
			}
			if (_1.CharacterId != 0)
			{
				CharacterId = _1.CharacterId;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.HpPercent != 0)
			{
				HpPercent = _1.HpPercent;
			}
			if (_1.SetupFlags != 0)
			{
				SetupFlags = _1.SetupFlags;
			}
			if (_1.BTName != BtName.BtName_Null)
			{
				BTName = _1.BTName;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				ActorId = _1.ReadInt32();
				break;
			case 16u:
				X = _1.ReadInt32();
				break;
			case 24u:
				Y = _1.ReadInt32();
				break;
			case 32u:
				DirX = _1.ReadInt32();
				break;
			case 40u:
				DirY = _1.ReadInt32();
				break;
			case 48u:
				TeamType = _1.ReadInt32();
				break;
			case 56u:
				TeamId = _1.ReadInt32();
				break;
			case 64u:
				CharacterId = _1.ReadInt32();
				break;
			case 72u:
				Level = _1.ReadInt32();
				break;
			case 80u:
				HpPercent = _1.ReadInt32();
				break;
			case 88u:
				SetupFlags = _1.ReadInt32();
				break;
			case 96u:
				BTName_ = (BtName)_1.ReadEnum();
				break;
			}
		}
	}
}
