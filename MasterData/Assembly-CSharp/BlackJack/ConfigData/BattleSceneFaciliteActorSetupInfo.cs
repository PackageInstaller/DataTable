using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class BattleSceneFaciliteActorSetupInfo : IMessage<BattleSceneFaciliteActorSetupInfo>, IMessage, IEquatable<BattleSceneFaciliteActorSetupInfo>, IDeepCloneable<BattleSceneFaciliteActorSetupInfo>
{
	private static readonly MessageParser<BattleSceneFaciliteActorSetupInfo> _parser = new MessageParser<BattleSceneFaciliteActorSetupInfo>(() => new BattleSceneFaciliteActorSetupInfo());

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

	public const int TeamIdFieldNumber = 6;

	private int TeamId_;

	public const int FaciliteIdFieldNumber = 7;

	private int FaciliteId_;

	public const int LevelFieldNumber = 8;

	private int Level_;

	public const int HpPercentFieldNumber = 9;

	private int HpPercent_;

	public const int CanChangePoseFieldNumber = 10;

	private int CanChangePose_;

	[DebuggerNonUserCode]
	public static MessageParser<BattleSceneFaciliteActorSetupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(25);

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
	public int FaciliteId
	{
		get
		{
			return FaciliteId_;
		}
		set
		{
			FaciliteId_ = value;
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
	public int CanChangePose
	{
		get
		{
			return CanChangePose_;
		}
		set
		{
			CanChangePose_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattleSceneFaciliteActorSetupInfo()
	{
	}

	[DebuggerNonUserCode]
	public BattleSceneFaciliteActorSetupInfo(BattleSceneFaciliteActorSetupInfo _1)
		: this()
	{
		ActorId_ = _1.ActorId_;
		X_ = _1.X_;
		Y_ = _1.Y_;
		DirX_ = _1.DirX_;
		DirY_ = _1.DirY_;
		TeamId_ = _1.TeamId_;
		FaciliteId_ = _1.FaciliteId_;
		Level_ = _1.Level_;
		HpPercent_ = _1.HpPercent_;
		CanChangePose_ = _1.CanChangePose_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleSceneFaciliteActorSetupInfo Clone()
	{
		return new BattleSceneFaciliteActorSetupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BattleSceneFaciliteActorSetupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleSceneFaciliteActorSetupInfo _1)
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
		if (TeamId != _1.TeamId)
		{
			return false;
		}
		if (FaciliteId != _1.FaciliteId)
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
		if (CanChangePose != _1.CanChangePose)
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
		if (TeamId != 0)
		{
			num ^= TeamId.GetHashCode();
		}
		if (FaciliteId != 0)
		{
			num ^= FaciliteId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (HpPercent != 0)
		{
			num ^= HpPercent.GetHashCode();
		}
		if (CanChangePose != 0)
		{
			num ^= CanChangePose.GetHashCode();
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
		if (TeamId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(TeamId);
		}
		if (FaciliteId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(FaciliteId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(Level);
		}
		if (HpPercent != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(HpPercent);
		}
		if (CanChangePose != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(CanChangePose);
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
		if (TeamId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamId);
		}
		if (FaciliteId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaciliteId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (HpPercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HpPercent);
		}
		if (CanChangePose != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CanChangePose);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattleSceneFaciliteActorSetupInfo _1)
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
			if (_1.TeamId != 0)
			{
				TeamId = _1.TeamId;
			}
			if (_1.FaciliteId != 0)
			{
				FaciliteId = _1.FaciliteId;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.HpPercent != 0)
			{
				HpPercent = _1.HpPercent;
			}
			if (_1.CanChangePose != 0)
			{
				CanChangePose = _1.CanChangePose;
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
				TeamId = _1.ReadInt32();
				break;
			case 56u:
				FaciliteId = _1.ReadInt32();
				break;
			case 64u:
				Level = _1.ReadInt32();
				break;
			case 72u:
				HpPercent = _1.ReadInt32();
				break;
			case 80u:
				CanChangePose = _1.ReadInt32();
				break;
			}
		}
	}
}
