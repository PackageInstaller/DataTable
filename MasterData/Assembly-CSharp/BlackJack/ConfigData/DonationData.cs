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
	public DonationData(DonationData _1)
		: this()
	{
		ItemID_ = _1.ItemID_;
		Consume_ = _1.Consume_;
		Experience_ = _1.Experience_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DonationData Clone()
	{
		return new DonationData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as DonationData);
	}

	[DebuggerNonUserCode]
	public bool Equals(DonationData _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ItemID != _1.ItemID)
		{
			return false;
		}
		if (Consume != _1.Consume)
		{
			return false;
		}
		if (Experience != _1.Experience)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ItemID != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ItemID);
		}
		if (Consume != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Consume);
		}
		if (Experience != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Experience);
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
	public void MergeFrom(DonationData _1)
	{
		if (_1 != null)
		{
			if (_1.ItemID != 0)
			{
				ItemID = _1.ItemID;
			}
			if (_1.Consume != 0)
			{
				Consume = _1.Consume;
			}
			if (_1.Experience != 0)
			{
				Experience = _1.Experience;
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
				ItemID = _1.ReadInt32();
				break;
			case 16u:
				Consume = _1.ReadInt32();
				break;
			case 24u:
				Experience = _1.ReadInt32();
				break;
			}
		}
	}
}
