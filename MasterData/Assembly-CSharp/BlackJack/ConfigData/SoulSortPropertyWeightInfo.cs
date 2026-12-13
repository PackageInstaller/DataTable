using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class SoulSortPropertyWeightInfo : IMessage<SoulSortPropertyWeightInfo>, IMessage, IEquatable<SoulSortPropertyWeightInfo>, IDeepCloneable<SoulSortPropertyWeightInfo>
{
	private static readonly MessageParser<SoulSortPropertyWeightInfo> _parser = new MessageParser<SoulSortPropertyWeightInfo>(() => new SoulSortPropertyWeightInfo());

	private UnknownFieldSet _unknownFields;

	public const int PropertyIdFieldNumber = 1;

	private PropertiesId PropertyId_;

	public const int WeightFieldNumber = 2;

	private int Weight_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulSortPropertyWeightInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(192);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public PropertiesId PropertyId
	{
		get
		{
			return PropertyId_;
		}
		set
		{
			PropertyId_ = value;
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
	public SoulSortPropertyWeightInfo()
	{
	}

	[DebuggerNonUserCode]
	public SoulSortPropertyWeightInfo(SoulSortPropertyWeightInfo _1)
		: this()
	{
		PropertyId_ = _1.PropertyId_;
		Weight_ = _1.Weight_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulSortPropertyWeightInfo Clone()
	{
		return new SoulSortPropertyWeightInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulSortPropertyWeightInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulSortPropertyWeightInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PropertyId != _1.PropertyId)
		{
			return false;
		}
		if (Weight != _1.Weight)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PropertyId != PropertiesId.PropertiesId_Level)
		{
			num ^= PropertyId.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (PropertyId != PropertiesId.PropertiesId_Level)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)PropertyId);
		}
		if (Weight != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Weight);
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
		if (PropertyId != PropertiesId.PropertiesId_Level)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PropertyId);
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
	public void MergeFrom(SoulSortPropertyWeightInfo _1)
	{
		if (_1 != null)
		{
			if (_1.PropertyId != PropertiesId.PropertiesId_Level)
			{
				PropertyId = _1.PropertyId;
			}
			if (_1.Weight != 0)
			{
				Weight = _1.Weight;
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
				PropertyId_ = (PropertiesId)_1.ReadEnum();
				break;
			case 16u:
				Weight = _1.ReadInt32();
				break;
			}
		}
	}
}
