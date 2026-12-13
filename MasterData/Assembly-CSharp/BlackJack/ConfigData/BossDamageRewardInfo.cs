using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class BossDamageRewardInfo : IMessage<BossDamageRewardInfo>, IMessage, IEquatable<BossDamageRewardInfo>, IDeepCloneable<BossDamageRewardInfo>
{
	private static readonly MessageParser<BossDamageRewardInfo> _parser = new MessageParser<BossDamageRewardInfo>(() => new BossDamageRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int DamageFieldNumber = 1;

	private int Damage_;

	public const int DropIdFieldNumber = 2;

	private int DropId_;

	public const int RarityFieldNumber = 3;

	private int Rarity_;

	[DebuggerNonUserCode]
	public static MessageParser<BossDamageRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BossDamageRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public BossDamageRewardInfo(BossDamageRewardInfo _1)
		: this()
	{
		Damage_ = _1.Damage_;
		DropId_ = _1.DropId_;
		Rarity_ = _1.Rarity_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BossDamageRewardInfo Clone()
	{
		return new BossDamageRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BossDamageRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(BossDamageRewardInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Damage != _1.Damage)
		{
			return false;
		}
		if (DropId != _1.DropId)
		{
			return false;
		}
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Damage != 0)
		{
			num ^= Damage.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		if (Rarity != 0)
		{
			num ^= Rarity.GetHashCode();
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
		if (Damage != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Damage);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(DropId);
		}
		if (Rarity != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Rarity);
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
		if (Damage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Damage);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (Rarity != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rarity);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BossDamageRewardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Damage != 0)
			{
				Damage = _1.Damage;
			}
			if (_1.DropId != 0)
			{
				DropId = _1.DropId;
			}
			if (_1.Rarity != 0)
			{
				Rarity = _1.Rarity;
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
				Damage = _1.ReadInt32();
				break;
			case 16u:
				DropId = _1.ReadInt32();
				break;
			case 24u:
				Rarity = _1.ReadInt32();
				break;
			}
		}
	}
}
