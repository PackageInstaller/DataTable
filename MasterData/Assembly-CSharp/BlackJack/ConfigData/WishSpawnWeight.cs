using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class WishSpawnWeight : IMessage<WishSpawnWeight>, IMessage, IEquatable<WishSpawnWeight>, IDeepCloneable<WishSpawnWeight>
{
	private static readonly MessageParser<WishSpawnWeight> _parser = new MessageParser<WishSpawnWeight>(() => new WishSpawnWeight());

	private UnknownFieldSet _unknownFields;

	public const int WishTypeFieldNumber = 1;

	private HotSpringGameWishType WishType_;

	public const int WeightFieldNumber = 2;

	private int Weight_;

	[DebuggerNonUserCode]
	public static MessageParser<WishSpawnWeight> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(238);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public HotSpringGameWishType WishType
	{
		get
		{
			return WishType_;
		}
		set
		{
			WishType_ = value;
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
	public WishSpawnWeight()
	{
	}

	[DebuggerNonUserCode]
	public WishSpawnWeight(WishSpawnWeight p1)
		: this()
	{
		WishType_ = p1.WishType_;
		Weight_ = p1.Weight_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WishSpawnWeight Clone()
	{
		return new WishSpawnWeight(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as WishSpawnWeight);
	}

	[DebuggerNonUserCode]
	public bool Equals(WishSpawnWeight p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (WishType != p1.WishType)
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
		if (WishType != HotSpringGameWishType.HotSpringGameWishType_Unknow)
		{
			num ^= WishType.GetHashCode();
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
		if (WishType != HotSpringGameWishType.HotSpringGameWishType_Unknow)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)WishType);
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
		if (WishType != HotSpringGameWishType.HotSpringGameWishType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)WishType);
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
	public void MergeFrom(WishSpawnWeight p1)
	{
		if (p1 != null)
		{
			if (p1.WishType != HotSpringGameWishType.HotSpringGameWishType_Unknow)
			{
				WishType = p1.WishType;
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
				WishType_ = (HotSpringGameWishType)p1.ReadEnum();
				break;
			case 16u:
				Weight = p1.ReadInt32();
				break;
			}
		}
	}
}
