using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ComposeSoulReq : IMessage<ComposeSoulReq>, IMessage, IEquatable<ComposeSoulReq>, IDeepCloneable<ComposeSoulReq>
{
	private static readonly MessageParser<ComposeSoulReq> _parser = new MessageParser<ComposeSoulReq>(() => new ComposeSoulReq());

	private UnknownFieldSet _unknownFields;

	public const int RarityFieldNumber = 1;

	private int Rarity_;

	public const int CountFieldNumber = 2;

	private int Count_;

	[DebuggerNonUserCode]
	public static MessageParser<ComposeSoulReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public ComposeSoulReq()
	{
	}

	[DebuggerNonUserCode]
	public ComposeSoulReq(ComposeSoulReq _1)
		: this()
	{
		Rarity_ = _1.Rarity_;
		Count_ = _1.Count_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ComposeSoulReq Clone()
	{
		return new ComposeSoulReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ComposeSoulReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ComposeSoulReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		if (Count != _1.Count)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Rarity != 0)
		{
			num ^= Rarity.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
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
		if (Rarity != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Rarity);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Count);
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
		if (Rarity != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rarity);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ComposeSoulReq _1)
	{
		if (_1 != null)
		{
			if (_1.Rarity != 0)
			{
				Rarity = _1.Rarity;
			}
			if (_1.Count != 0)
			{
				Count = _1.Count;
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
				Rarity = _1.ReadInt32();
				break;
			case 16u:
				Count = _1.ReadInt32();
				break;
			}
		}
	}
}
