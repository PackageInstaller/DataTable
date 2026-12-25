using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class DonationData : IMessage<DonationData>, IMessage, IEquatable<DonationData>, IDeepCloneable<DonationData>
{
	private static readonly MessageParser<DonationData> _parser = new MessageParser<DonationData>(() => new DonationData());

	private UnknownFieldSet _unknownFields;

	public const int ItemIDFieldNumber = 1;

	private int ItemID_;

	public const int ConsumeFieldNumber = 2;

	private int Consume_;

	public const int ExperienceFieldNumber = 3;

	private int Experience_;

	[DebuggerNonUserCode]
	public static MessageParser<DonationData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(82);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ItemID
	{
		get
		{
			return ItemID_;
		}
		set
		{
			ItemID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Consume
	{
		get
		{
			return Consume_;
		}
		set
		{
			Consume_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Experience
	{
		get
		{
			return Experience_;
		}
		set
		{
			Experience_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DonationData()
	{
	}

	[DebuggerNonUserCode]
	public DonationData(DonationData p1)
		: this()
	{
		ItemID_ = p1.ItemID_;
		Consume_ = p1.Consume_;
		Experience_ = p1.Experience_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DonationData Clone()
	{
		return new DonationData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DonationData);
	}

	[DebuggerNonUserCode]
	public bool Equals(DonationData p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ItemID != p1.ItemID)
		{
			return false;
		}
		if (Consume != p1.Consume)
		{
			return false;
		}
		if (Experience != p1.Experience)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ItemID != 0)
		{
			num ^= ItemID.GetHashCode();
		}
		if (Consume != 0)
		{
			num ^= Consume.GetHashCode();
		}
		if (Experience != 0)
		{
			num ^= Experience.GetHashCode();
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
		if (ItemID != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ItemID);
		}
		if (Consume != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Consume);
		}
		if (Experience != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Experience);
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
		if (ItemID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemID);
		}
		if (Consume != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Consume);
		}
		if (Experience != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Experience);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DonationData p1)
	{
		if (p1 != null)
		{
			if (p1.ItemID != 0)
			{
				ItemID = p1.ItemID;
			}
			if (p1.Consume != 0)
			{
				Consume = p1.Consume;
			}
			if (p1.Experience != 0)
			{
				Experience = p1.Experience;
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
				ItemID = p1.ReadInt32();
				break;
			case 16u:
				Consume = p1.ReadInt32();
				break;
			case 24u:
				Experience = p1.ReadInt32();
				break;
			}
		}
	}
}
