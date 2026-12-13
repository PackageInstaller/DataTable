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
	public AbyssReappearDamageReward(AbyssReappearDamageReward _1)
		: this()
	{
		EvaluateValue_ = _1.EvaluateValue_;
		DropId_ = _1.DropId_;
		Rarity_ = _1.Rarity_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbyssReappearDamageReward Clone()
	{
		return new AbyssReappearDamageReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AbyssReappearDamageReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbyssReappearDamageReward _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EvaluateValue != _1.EvaluateValue)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (EvaluateValue != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EvaluateValue);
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
	public void MergeFrom(AbyssReappearDamageReward _1)
	{
		if (_1 != null)
		{
			if (_1.EvaluateValue != 0)
			{
				EvaluateValue = _1.EvaluateValue;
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
				EvaluateValue = _1.ReadInt32();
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
