using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProStatisticalData : IMessage<ProStatisticalData>, IMessage, IEquatable<ProStatisticalData>, IDeepCloneable<ProStatisticalData>
{
	private static readonly MessageParser<ProStatisticalData> _parser = new MessageParser<ProStatisticalData>(() => new ProStatisticalData());

	private UnknownFieldSet _unknownFields;

	public const int TypeIdFieldNumber = 1;

	private int TypeId_;

	public const int NumsFieldNumber = 2;

	private long Nums_;

	[DebuggerNonUserCode]
	public static MessageParser<ProStatisticalData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(102);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TypeId
	{
		get
		{
			return TypeId_;
		}
		set
		{
			TypeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long Nums
	{
		get
		{
			return Nums_;
		}
		set
		{
			Nums_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProStatisticalData()
	{
	}

	[DebuggerNonUserCode]
	public ProStatisticalData(ProStatisticalData p1)
		: this()
	{
		TypeId_ = p1.TypeId_;
		Nums_ = p1.Nums_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProStatisticalData Clone()
	{
		return new ProStatisticalData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProStatisticalData);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProStatisticalData p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TypeId != p1.TypeId)
		{
			return false;
		}
		if (Nums != p1.Nums)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TypeId != 0)
		{
			num ^= TypeId.GetHashCode();
		}
		if (Nums != 0L)
		{
			num ^= Nums.GetHashCode();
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
		if (TypeId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TypeId);
		}
		if (Nums != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(Nums);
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
		if (TypeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TypeId);
		}
		if (Nums != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Nums);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProStatisticalData p1)
	{
		if (p1 != null)
		{
			if (p1.TypeId != 0)
			{
				TypeId = p1.TypeId;
			}
			if (p1.Nums != 0L)
			{
				Nums = p1.Nums;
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
				TypeId = p1.ReadInt32();
				break;
			case 16u:
				Nums = p1.ReadInt64();
				break;
			}
		}
	}
}
