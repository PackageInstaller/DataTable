using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class Count2EnergyVal : IMessage<Count2EnergyVal>, IMessage, IEquatable<Count2EnergyVal>, IDeepCloneable<Count2EnergyVal>
{
	private static readonly MessageParser<Count2EnergyVal> _parser = new MessageParser<Count2EnergyVal>(() => new Count2EnergyVal());

	private UnknownFieldSet _unknownFields;

	public const int CountFieldNumber = 1;

	private int Count_;

	public const int EnergyValFieldNumber = 2;

	private int EnergyVal_;

	[DebuggerNonUserCode]
	public static MessageParser<Count2EnergyVal> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(62);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnergyVal
	{
		get
		{
			return EnergyVal_;
		}
		set
		{
			EnergyVal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Count2EnergyVal()
	{
	}

	[DebuggerNonUserCode]
	public Count2EnergyVal(Count2EnergyVal p1)
		: this()
	{
		Count_ = p1.Count_;
		EnergyVal_ = p1.EnergyVal_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public Count2EnergyVal Clone()
	{
		return new Count2EnergyVal(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as Count2EnergyVal);
	}

	[DebuggerNonUserCode]
	public bool Equals(Count2EnergyVal p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Count != p1.Count)
		{
			return false;
		}
		if (EnergyVal != p1.EnergyVal)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (EnergyVal != 0)
		{
			num ^= EnergyVal.GetHashCode();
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
		if (Count != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Count);
		}
		if (EnergyVal != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EnergyVal);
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
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (EnergyVal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnergyVal);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(Count2EnergyVal p1)
	{
		if (p1 != null)
		{
			if (p1.Count != 0)
			{
				Count = p1.Count;
			}
			if (p1.EnergyVal != 0)
			{
				EnergyVal = p1.EnergyVal;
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
				Count = p1.ReadInt32();
				break;
			case 16u:
				EnergyVal = p1.ReadInt32();
				break;
			}
		}
	}
}
