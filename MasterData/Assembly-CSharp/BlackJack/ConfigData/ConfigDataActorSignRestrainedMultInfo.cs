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
	public ConfigDataActorSignRestrainedMultInfo(ConfigDataActorSignRestrainedMultInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SrcSign_ = p1.SrcSign_;
		NoneMult_ = p1.NoneMult_;
		FireMult_ = p1.FireMult_;
		IceMult_ = p1.IceMult_;
		ElectricityMult_ = p1.ElectricityMult_;
		LightMult_ = p1.LightMult_;
		ShadowMult_ = p1.ShadowMult_;
		DuskMult_ = p1.DuskMult_;
		GodMult_ = p1.GodMult_;
		DemonMult_ = p1.DemonMult_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActorSignRestrainedMultInfo Clone()
	{
		return new ConfigDataActorSignRestrainedMultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataActorSignRestrainedMultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActorSignRestrainedMultInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (SrcSign != p1.SrcSign)
		{
			return false;
		}
		if (NoneMult != p1.NoneMult)
		{
			return false;
		}
		if (FireMult != p1.FireMult)
		{
			return false;
		}
		if (IceMult != p1.IceMult)
		{
			return false;
		}
		if (ElectricityMult != p1.ElectricityMult)
		{
			return false;
		}
		if (LightMult != p1.LightMult)
		{
			return false;
		}
		if (ShadowMult != p1.ShadowMult)
		{
			return false;
		}
		if (DuskMult != p1.DuskMult)
		{
			return false;
		}
		if (GodMult != p1.GodMult)
		{
			return false;
		}
		if (DemonMult != p1.DemonMult)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (SrcSign != ActorSign.ActorSign_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)SrcSign);
		}
		if (NoneMult != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(NoneMult);
		}
		if (FireMult != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FireMult);
		}
		if (IceMult != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(IceMult);
		}
		if (ElectricityMult != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(ElectricityMult);
		}
		if (LightMult != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(LightMult);
		}
		if (ShadowMult != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(ShadowMult);
		}
		if (DuskMult != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(DuskMult);
		}
		if (GodMult != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(GodMult);
		}
		if (DemonMult != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(DemonMult);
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
	public void MergeFrom(ConfigDataActorSignRestrainedMultInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SrcSign != ActorSign.ActorSign_Unknow)
			{
				SrcSign = p1.SrcSign;
			}
			if (p1.NoneMult != 0)
			{
				NoneMult = p1.NoneMult;
			}
			if (p1.FireMult != 0)
			{
				FireMult = p1.FireMult;
			}
			if (p1.IceMult != 0)
			{
				IceMult = p1.IceMult;
			}
			if (p1.ElectricityMult != 0)
			{
				ElectricityMult = p1.ElectricityMult;
			}
			if (p1.LightMult != 0)
			{
				LightMult = p1.LightMult;
			}
			if (p1.ShadowMult != 0)
			{
				ShadowMult = p1.ShadowMult;
			}
			if (p1.DuskMult != 0)
			{
				DuskMult = p1.DuskMult;
			}
			if (p1.GodMult != 0)
			{
				GodMult = p1.GodMult;
			}
			if (p1.DemonMult != 0)
			{
				DemonMult = p1.DemonMult;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				SrcSign_ = (ActorSign)p1.ReadEnum();
				break;
			case 32u:
				NoneMult = p1.ReadInt32();
				break;
			case 40u:
				FireMult = p1.ReadInt32();
				break;
			case 48u:
				IceMult = p1.ReadInt32();
				break;
			case 56u:
				ElectricityMult = p1.ReadInt32();
				break;
			case 64u:
				LightMult = p1.ReadInt32();
				break;
			case 72u:
				ShadowMult = p1.ReadInt32();
				break;
			case 80u:
				DuskMult = p1.ReadInt32();
				break;
			case 88u:
				GodMult = p1.ReadInt32();
				break;
			case 96u:
				DemonMult = p1.ReadInt32();
				break;
			}
		}
	}
}
