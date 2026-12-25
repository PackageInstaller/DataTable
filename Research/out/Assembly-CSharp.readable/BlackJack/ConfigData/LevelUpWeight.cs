using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class LevelUpWeight : IMessage<LevelUpWeight>, IMessage, IEquatable<LevelUpWeight>, IDeepCloneable<LevelUpWeight>
{
	private static readonly MessageParser<LevelUpWeight> _parser = new MessageParser<LevelUpWeight>(() => new LevelUpWeight());

	private UnknownFieldSet _unknownFields;

	public const int LevelUpValueFieldNumber = 1;

	private int LevelUpValue_;

	public const int WeightFieldNumber = 2;

	private int Weight_;

	[DebuggerNonUserCode]
	public static MessageParser<LevelUpWeight> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(138);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LevelUpValue
	{
		get
		{
			return LevelUpValue_;
		}
		set
		{
			LevelUpValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Weight
	{
		get
		{
			return Weight_;
		}
		set
		{
			Weight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public LevelUpWeight()
	{
	}

	[DebuggerNonUserCode]
	public LevelUpWeight(LevelUpWeight p1)
		: this()
	{
		LevelUpValue_ = p1.LevelUpValue_;
		Weight_ = p1.Weight_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LevelUpWeight Clone()
	{
		return new LevelUpWeight(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as LevelUpWeight);
	}

	[DebuggerNonUserCode]
	public bool Equals(LevelUpWeight p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LevelUpValue != p1.LevelUpValue)
		{
			return false;
		}
		if (Weight != p1.Weight)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelUpValue != 0)
		{
			num ^= LevelUpValue.GetHashCode();
		}
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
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
		if (LevelUpValue != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelUpValue);
		}
		if (Weight != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Weight);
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
		if (LevelUpValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelUpValue);
		}
		if (Weight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LevelUpWeight p1)
	{
		if (p1 != null)
		{
			if (p1.LevelUpValue != 0)
			{
				LevelUpValue = p1.LevelUpValue;
			}
			if (p1.Weight != 0)
			{
				Weight = p1.Weight;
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
				LevelUpValue = p1.ReadInt32();
				break;
			case 16u:
				Weight = p1.ReadInt32();
				break;
			}
		}
	}
}
