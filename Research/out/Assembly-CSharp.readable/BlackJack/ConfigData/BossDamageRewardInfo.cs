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
	public BossDamageRewardInfo(BossDamageRewardInfo p1)
		: this()
	{
		Damage_ = p1.Damage_;
		DropId_ = p1.DropId_;
		Rarity_ = p1.Rarity_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BossDamageRewardInfo Clone()
	{
		return new BossDamageRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BossDamageRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(BossDamageRewardInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Damage != p1.Damage)
		{
			return false;
		}
		if (DropId != p1.DropId)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Damage != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Damage);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(DropId);
		}
		if (Rarity != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Rarity);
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
	public void MergeFrom(BossDamageRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Damage != 0)
			{
				Damage = p1.Damage;
			}
			if (p1.DropId != 0)
			{
				DropId = p1.DropId;
			}
			if (p1.Rarity != 0)
			{
				Rarity = p1.Rarity;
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
				Damage = p1.ReadInt32();
				break;
			case 16u:
				DropId = p1.ReadInt32();
				break;
			case 24u:
				Rarity = p1.ReadInt32();
				break;
			}
		}
	}
}
