using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class AbyssReappearDamageReward : IMessage<AbyssReappearDamageReward>, IMessage, IEquatable<AbyssReappearDamageReward>, IDeepCloneable<AbyssReappearDamageReward>
{
	private static readonly MessageParser<AbyssReappearDamageReward> _parser = new MessageParser<AbyssReappearDamageReward>(() => new AbyssReappearDamageReward());

	private UnknownFieldSet _unknownFields;

	public const int EvaluateValueFieldNumber = 1;

	private int EvaluateValue_;

	public const int DropIdFieldNumber = 2;

	private int DropId_;

	public const int RarityFieldNumber = 3;

	private int Rarity_;

	[DebuggerNonUserCode]
	public static MessageParser<AbyssReappearDamageReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EvaluateValue
	{
		get
		{
			return EvaluateValue_;
		}
		set
		{
			EvaluateValue_ = value;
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
	public AbyssReappearDamageReward()
	{
	}

	[DebuggerNonUserCode]
	public AbyssReappearDamageReward(AbyssReappearDamageReward p1)
		: this()
	{
		EvaluateValue_ = p1.EvaluateValue_;
		DropId_ = p1.DropId_;
		Rarity_ = p1.Rarity_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbyssReappearDamageReward Clone()
	{
		return new AbyssReappearDamageReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AbyssReappearDamageReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbyssReappearDamageReward p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EvaluateValue != p1.EvaluateValue)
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
		if (EvaluateValue != 0)
		{
			num ^= EvaluateValue.GetHashCode();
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
		if (EvaluateValue != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EvaluateValue);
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
		if (EvaluateValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EvaluateValue);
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
	public void MergeFrom(AbyssReappearDamageReward p1)
	{
		if (p1 != null)
		{
			if (p1.EvaluateValue != 0)
			{
				EvaluateValue = p1.EvaluateValue;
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
				EvaluateValue = p1.ReadInt32();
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
