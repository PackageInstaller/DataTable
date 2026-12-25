using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class BattleSceneTriggerActorSetupInfo : IMessage<BattleSceneTriggerActorSetupInfo>, IMessage, IEquatable<BattleSceneTriggerActorSetupInfo>, IDeepCloneable<BattleSceneTriggerActorSetupInfo>
{
	private static readonly MessageParser<BattleSceneTriggerActorSetupInfo> _parser = new MessageParser<BattleSceneTriggerActorSetupInfo>(() => new BattleSceneTriggerActorSetupInfo());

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

	public const int TriggerTypeFieldNumber = 6;

	private int TriggerType_;

	[DebuggerNonUserCode]
	public static MessageParser<BattleSceneTriggerActorSetupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(28);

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
	public int TriggerType
	{
		get
		{
			return TriggerType_;
		}
		set
		{
			TriggerType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattleSceneTriggerActorSetupInfo()
	{
	}

	[DebuggerNonUserCode]
	public BattleSceneTriggerActorSetupInfo(BattleSceneTriggerActorSetupInfo p1)
		: this()
	{
		ActorId_ = p1.ActorId_;
		X_ = p1.X_;
		Y_ = p1.Y_;
		DirX_ = p1.DirX_;
		DirY_ = p1.DirY_;
		TriggerType_ = p1.TriggerType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleSceneTriggerActorSetupInfo Clone()
	{
		return new BattleSceneTriggerActorSetupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BattleSceneTriggerActorSetupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleSceneTriggerActorSetupInfo p1)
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
		if (TriggerType != p1.TriggerType)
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
		if (TriggerType != 0)
		{
			num ^= TriggerType.GetHashCode();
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
		if (TriggerType != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(TriggerType);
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
		if (TriggerType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TriggerType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattleSceneTriggerActorSetupInfo p1)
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
			if (p1.TriggerType != 0)
			{
				TriggerType = p1.TriggerType;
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
				TriggerType = p1.ReadInt32();
				break;
			}
		}
	}
}
