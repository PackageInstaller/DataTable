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
	public ProStatisticalData(ProStatisticalData _1)
		: this()
	{
		TypeId_ = _1.TypeId_;
		Nums_ = _1.Nums_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProStatisticalData Clone()
	{
		return new ProStatisticalData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProStatisticalData);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProStatisticalData _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TypeId != _1.TypeId)
		{
			return false;
		}
		if (Nums != _1.Nums)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (TypeId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TypeId);
		}
		if (Nums != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(Nums);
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
	public void MergeFrom(ProStatisticalData _1)
	{
		if (_1 != null)
		{
			if (_1.TypeId != 0)
			{
				TypeId = _1.TypeId;
			}
			if (_1.Nums != 0L)
			{
				Nums = _1.Nums;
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
				TypeId = _1.ReadInt32();
				break;
			case 16u:
				Nums = _1.ReadInt64();
				break;
			}
		}
	}
}
