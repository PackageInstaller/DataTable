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
	public ProBotGameBattleDisplayCharInfo(ProBotGameBattleDisplayCharInfo _1)
		: this()
	{
		CharId_ = _1.CharId_;
		Damage_ = _1.Damage_;
		BeDamaged_ = _1.BeDamaged_;
		Heal_ = _1.Heal_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameBattleDisplayCharInfo Clone()
	{
		return new ProBotGameBattleDisplayCharInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBotGameBattleDisplayCharInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameBattleDisplayCharInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (Damage != _1.Damage)
		{
			return false;
		}
		if (BeDamaged != _1.BeDamaged)
		{
			return false;
		}
		if (Heal != _1.Heal)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (Damage != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Damage);
		}
		if (BeDamaged != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BeDamaged);
		}
		if (Heal != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Heal);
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
	public void MergeFrom(ProBotGameBattleDisplayCharInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.Damage != 0)
			{
				Damage = _1.Damage;
			}
			if (_1.BeDamaged != 0)
			{
				BeDamaged = _1.BeDamaged;
			}
			if (_1.Heal != 0)
			{
				Heal = _1.Heal;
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
				CharId = _1.ReadInt32();
				break;
			case 16u:
				Damage = _1.ReadInt32();
				break;
			case 24u:
				BeDamaged = _1.ReadInt32();
				break;
			case 32u:
				Heal = _1.ReadInt32();
				break;
			}
		}
	}
}
