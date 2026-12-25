using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGameBattleDisplayCharInfo : IMessage<ProBotGameBattleDisplayCharInfo>, IMessage, IEquatable<ProBotGameBattleDisplayCharInfo>, IDeepCloneable<ProBotGameBattleDisplayCharInfo>
{
	private static readonly MessageParser<ProBotGameBattleDisplayCharInfo> _parser = new MessageParser<ProBotGameBattleDisplayCharInfo>(() => new ProBotGameBattleDisplayCharInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int DamageFieldNumber = 2;

	private int Damage_;

	public const int BeDamagedFieldNumber = 3;

	private int BeDamaged_;

	public const int HealFieldNumber = 4;

	private int Heal_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGameBattleDisplayCharInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(50);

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
	public int BeDamaged
	{
		get
		{
			return BeDamaged_;
		}
		set
		{
			BeDamaged_ = value;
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
	public ProBotGameBattleDisplayCharInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGameBattleDisplayCharInfo(ProBotGameBattleDisplayCharInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		Damage_ = p1.Damage_;
		BeDamaged_ = p1.BeDamaged_;
		Heal_ = p1.Heal_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameBattleDisplayCharInfo Clone()
	{
		return new ProBotGameBattleDisplayCharInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBotGameBattleDisplayCharInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameBattleDisplayCharInfo p1)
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
		if (Damage != p1.Damage)
		{
			return false;
		}
		if (BeDamaged != p1.BeDamaged)
		{
			return false;
		}
		if (Heal != p1.Heal)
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
		if (Damage != 0)
		{
			num ^= Damage.GetHashCode();
		}
		if (BeDamaged != 0)
		{
			num ^= BeDamaged.GetHashCode();
		}
		if (Heal != 0)
		{
			num ^= Heal.GetHashCode();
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
		if (Damage != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Damage);
		}
		if (BeDamaged != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BeDamaged);
		}
		if (Heal != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Heal);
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
		if (Damage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Damage);
		}
		if (BeDamaged != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BeDamaged);
		}
		if (Heal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Heal);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGameBattleDisplayCharInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.Damage != 0)
			{
				Damage = p1.Damage;
			}
			if (p1.BeDamaged != 0)
			{
				BeDamaged = p1.BeDamaged;
			}
			if (p1.Heal != 0)
			{
				Heal = p1.Heal;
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
				Damage = p1.ReadInt32();
				break;
			case 24u:
				BeDamaged = p1.ReadInt32();
				break;
			case 32u:
				Heal = p1.ReadInt32();
				break;
			}
		}
	}
}
