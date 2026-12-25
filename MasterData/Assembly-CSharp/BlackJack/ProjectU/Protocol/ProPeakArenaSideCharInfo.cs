using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaSideCharInfo : IMessage<ProPeakArenaSideCharInfo>, IMessage, IEquatable<ProPeakArenaSideCharInfo>, IDeepCloneable<ProPeakArenaSideCharInfo>
{
	private static readonly MessageParser<ProPeakArenaSideCharInfo> _parser = new MessageParser<ProPeakArenaSideCharInfo>(() => new ProPeakArenaSideCharInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int SkinIdFieldNumber = 2;

	private int SkinId_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int StarFieldNumber = 4;

	private int Star_;

	public const int DamageFieldNumber = 5;

	private int Damage_;

	public const int HealFieldNumber = 6;

	private int Heal_;

	public const int DefendDamageFieldNumber = 7;

	private int DefendDamage_;

	public const int KillNumFieldNumber = 8;

	private int KillNum_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaSideCharInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(80);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkinId
	{
		get
		{
			return SkinId_;
		}
		set
		{
			SkinId_ = value;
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
	public int Star
	{
		get
		{
			return Star_;
		}
		set
		{
			Star_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Damage
	{
		get
		{
			return Damage_;
		}
		set
		{
			Damage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Heal
	{
		get
		{
			return Heal_;
		}
		set
		{
			Heal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefendDamage
	{
		get
		{
			return DefendDamage_;
		}
		set
		{
			DefendDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KillNum
	{
		get
		{
			return KillNum_;
		}
		set
		{
			KillNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaSideCharInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaSideCharInfo(ProPeakArenaSideCharInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		SkinId_ = p1.SkinId_;
		Level_ = p1.Level_;
		Star_ = p1.Star_;
		Damage_ = p1.Damage_;
		Heal_ = p1.Heal_;
		DefendDamage_ = p1.DefendDamage_;
		KillNum_ = p1.KillNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaSideCharInfo Clone()
	{
		return new ProPeakArenaSideCharInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaSideCharInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaSideCharInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (SkinId != p1.SkinId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (Star != p1.Star)
		{
			return false;
		}
		if (Damage != p1.Damage)
		{
			return false;
		}
		if (Heal != p1.Heal)
		{
			return false;
		}
		if (DefendDamage != p1.DefendDamage)
		{
			return false;
		}
		if (KillNum != p1.KillNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (SkinId != 0)
		{
			num ^= SkinId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		if (Damage != 0)
		{
			num ^= Damage.GetHashCode();
		}
		if (Heal != 0)
		{
			num ^= Heal.GetHashCode();
		}
		if (DefendDamage != 0)
		{
			num ^= DefendDamage.GetHashCode();
		}
		if (KillNum != 0)
		{
			num ^= KillNum.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (SkinId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SkinId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Level);
		}
		if (Star != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Star);
		}
		if (Damage != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Damage);
		}
		if (Heal != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Heal);
		}
		if (DefendDamage != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(DefendDamage);
		}
		if (KillNum != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(KillNum);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (SkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (Damage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Damage);
		}
		if (Heal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Heal);
		}
		if (DefendDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefendDamage);
		}
		if (KillNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaSideCharInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.SkinId != 0)
			{
				SkinId = p1.SkinId;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.Star != 0)
			{
				Star = p1.Star;
			}
			if (p1.Damage != 0)
			{
				Damage = p1.Damage;
			}
			if (p1.Heal != 0)
			{
				Heal = p1.Heal;
			}
			if (p1.DefendDamage != 0)
			{
				DefendDamage = p1.DefendDamage;
			}
			if (p1.KillNum != 0)
			{
				KillNum = p1.KillNum;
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
				CharId = p1.ReadInt32();
				break;
			case 16u:
				SkinId = p1.ReadInt32();
				break;
			case 24u:
				Level = p1.ReadInt32();
				break;
			case 32u:
				Star = p1.ReadInt32();
				break;
			case 40u:
				Damage = p1.ReadInt32();
				break;
			case 48u:
				Heal = p1.ReadInt32();
				break;
			case 56u:
				DefendDamage = p1.ReadInt32();
				break;
			case 64u:
				KillNum = p1.ReadInt32();
				break;
			}
		}
	}
}
