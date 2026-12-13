using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataActorSignRestrainedMultInfo : IMessage<ConfigDataActorSignRestrainedMultInfo>, IMessage, IEquatable<ConfigDataActorSignRestrainedMultInfo>, IDeepCloneable<ConfigDataActorSignRestrainedMultInfo>
{
	private static readonly MessageParser<ConfigDataActorSignRestrainedMultInfo> _parser = new MessageParser<ConfigDataActorSignRestrainedMultInfo>(() => new ConfigDataActorSignRestrainedMultInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SrcSignFieldNumber = 3;

	private ActorSign SrcSign_;

	public const int NoneMultFieldNumber = 4;

	private int NoneMult_;

	public const int FireMultFieldNumber = 5;

	private int FireMult_;

	public const int IceMultFieldNumber = 6;

	private int IceMult_;

	public const int ElectricityMultFieldNumber = 7;

	private int ElectricityMult_;

	public const int LightMultFieldNumber = 8;

	private int LightMult_;

	public const int ShadowMultFieldNumber = 9;

	private int ShadowMult_;

	public const int DuskMultFieldNumber = 10;

	private int DuskMult_;

	public const int GodMultFieldNumber = 11;

	private int GodMult_;

	public const int DemonMultFieldNumber = 12;

	private int DemonMult_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataActorSignRestrainedMultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataActorSignRestrainedMultInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActorSign SrcSign
	{
		get
		{
			return SrcSign_;
		}
		set
		{
			SrcSign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NoneMult
	{
		get
		{
			return NoneMult_;
		}
		set
		{
			NoneMult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FireMult
	{
		get
		{
			return FireMult_;
		}
		set
		{
			FireMult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IceMult
	{
		get
		{
			return IceMult_;
		}
		set
		{
			IceMult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ElectricityMult
	{
		get
		{
			return ElectricityMult_;
		}
		set
		{
			ElectricityMult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LightMult
	{
		get
		{
			return LightMult_;
		}
		set
		{
			LightMult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ShadowMult
	{
		get
		{
			return ShadowMult_;
		}
		set
		{
			ShadowMult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DuskMult
	{
		get
		{
			return DuskMult_;
		}
		set
		{
			DuskMult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GodMult
	{
		get
		{
			return GodMult_;
		}
		set
		{
			GodMult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DemonMult
	{
		get
		{
			return DemonMult_;
		}
		set
		{
			DemonMult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataActorSignRestrainedMultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataActorSignRestrainedMultInfo(ConfigDataActorSignRestrainedMultInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SrcSign_ = _1.SrcSign_;
		NoneMult_ = _1.NoneMult_;
		FireMult_ = _1.FireMult_;
		IceMult_ = _1.IceMult_;
		ElectricityMult_ = _1.ElectricityMult_;
		LightMult_ = _1.LightMult_;
		ShadowMult_ = _1.ShadowMult_;
		DuskMult_ = _1.DuskMult_;
		GodMult_ = _1.GodMult_;
		DemonMult_ = _1.DemonMult_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActorSignRestrainedMultInfo Clone()
	{
		return new ConfigDataActorSignRestrainedMultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataActorSignRestrainedMultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActorSignRestrainedMultInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (SrcSign != _1.SrcSign)
		{
			return false;
		}
		if (NoneMult != _1.NoneMult)
		{
			return false;
		}
		if (FireMult != _1.FireMult)
		{
			return false;
		}
		if (IceMult != _1.IceMult)
		{
			return false;
		}
		if (ElectricityMult != _1.ElectricityMult)
		{
			return false;
		}
		if (LightMult != _1.LightMult)
		{
			return false;
		}
		if (ShadowMult != _1.ShadowMult)
		{
			return false;
		}
		if (DuskMult != _1.DuskMult)
		{
			return false;
		}
		if (GodMult != _1.GodMult)
		{
			return false;
		}
		if (DemonMult != _1.DemonMult)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (SrcSign != ActorSign.ActorSign_Unknow)
		{
			num ^= SrcSign.GetHashCode();
		}
		if (NoneMult != 0)
		{
			num ^= NoneMult.GetHashCode();
		}
		if (FireMult != 0)
		{
			num ^= FireMult.GetHashCode();
		}
		if (IceMult != 0)
		{
			num ^= IceMult.GetHashCode();
		}
		if (ElectricityMult != 0)
		{
			num ^= ElectricityMult.GetHashCode();
		}
		if (LightMult != 0)
		{
			num ^= LightMult.GetHashCode();
		}
		if (ShadowMult != 0)
		{
			num ^= ShadowMult.GetHashCode();
		}
		if (DuskMult != 0)
		{
			num ^= DuskMult.GetHashCode();
		}
		if (GodMult != 0)
		{
			num ^= GodMult.GetHashCode();
		}
		if (DemonMult != 0)
		{
			num ^= DemonMult.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SrcSign != ActorSign.ActorSign_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)SrcSign);
		}
		if (NoneMult != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(NoneMult);
		}
		if (FireMult != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(FireMult);
		}
		if (IceMult != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(IceMult);
		}
		if (ElectricityMult != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(ElectricityMult);
		}
		if (LightMult != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(LightMult);
		}
		if (ShadowMult != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(ShadowMult);
		}
		if (DuskMult != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(DuskMult);
		}
		if (GodMult != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(GodMult);
		}
		if (DemonMult != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(DemonMult);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (SrcSign != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SrcSign);
		}
		if (NoneMult != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NoneMult);
		}
		if (FireMult != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FireMult);
		}
		if (IceMult != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IceMult);
		}
		if (ElectricityMult != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ElectricityMult);
		}
		if (LightMult != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LightMult);
		}
		if (ShadowMult != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShadowMult);
		}
		if (DuskMult != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DuskMult);
		}
		if (GodMult != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GodMult);
		}
		if (DemonMult != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DemonMult);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataActorSignRestrainedMultInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.SrcSign != ActorSign.ActorSign_Unknow)
			{
				SrcSign = _1.SrcSign;
			}
			if (_1.NoneMult != 0)
			{
				NoneMult = _1.NoneMult;
			}
			if (_1.FireMult != 0)
			{
				FireMult = _1.FireMult;
			}
			if (_1.IceMult != 0)
			{
				IceMult = _1.IceMult;
			}
			if (_1.ElectricityMult != 0)
			{
				ElectricityMult = _1.ElectricityMult;
			}
			if (_1.LightMult != 0)
			{
				LightMult = _1.LightMult;
			}
			if (_1.ShadowMult != 0)
			{
				ShadowMult = _1.ShadowMult;
			}
			if (_1.DuskMult != 0)
			{
				DuskMult = _1.DuskMult;
			}
			if (_1.GodMult != 0)
			{
				GodMult = _1.GodMult;
			}
			if (_1.DemonMult != 0)
			{
				DemonMult = _1.DemonMult;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				SrcSign_ = (ActorSign)_1.ReadEnum();
				break;
			case 32u:
				NoneMult = _1.ReadInt32();
				break;
			case 40u:
				FireMult = _1.ReadInt32();
				break;
			case 48u:
				IceMult = _1.ReadInt32();
				break;
			case 56u:
				ElectricityMult = _1.ReadInt32();
				break;
			case 64u:
				LightMult = _1.ReadInt32();
				break;
			case 72u:
				ShadowMult = _1.ReadInt32();
				break;
			case 80u:
				DuskMult = _1.ReadInt32();
				break;
			case 88u:
				GodMult = _1.ReadInt32();
				break;
			case 96u:
				DemonMult = _1.ReadInt32();
				break;
			}
		}
	}
}
