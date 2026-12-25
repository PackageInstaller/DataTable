using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class StarCrystalWeight : IMessage<StarCrystalWeight>, IMessage, IEquatable<StarCrystalWeight>, IDeepCloneable<StarCrystalWeight>
{
	private static readonly MessageParser<StarCrystalWeight> _parser = new MessageParser<StarCrystalWeight>(() => new StarCrystalWeight());

	private UnknownFieldSet _unknownFields;

	public const int StarCrystalIDFieldNumber = 1;

	private int StarCrystalID_;

	public const int WeightFieldNumber = 2;

	private int Weight_;

	[DebuggerNonUserCode]
	public static MessageParser<StarCrystalWeight> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(206);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int StarCrystalID
	{
		get
		{
			return StarCrystalID_;
		}
		set
		{
			StarCrystalID_ = value;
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
	public StarCrystalWeight()
	{
	}

	[DebuggerNonUserCode]
	public StarCrystalWeight(StarCrystalWeight p1)
		: this()
	{
		StarCrystalID_ = p1.StarCrystalID_;
		Weight_ = p1.Weight_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public StarCrystalWeight Clone()
	{
		return new StarCrystalWeight(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as StarCrystalWeight);
	}

	[DebuggerNonUserCode]
	public bool Equals(StarCrystalWeight p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (StarCrystalID != p1.StarCrystalID)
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
		if (StarCrystalID != 0)
		{
			num ^= StarCrystalID.GetHashCode();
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
		if (StarCrystalID != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(StarCrystalID);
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
		if (StarCrystalID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarCrystalID);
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
	public void MergeFrom(StarCrystalWeight p1)
	{
		if (p1 != null)
		{
			if (p1.StarCrystalID != 0)
			{
				StarCrystalID = p1.StarCrystalID;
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
				StarCrystalID = p1.ReadInt32();
				break;
			case 16u:
				Weight = p1.ReadInt32();
				break;
			}
		}
	}
}
