using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ComposeSoulAck : IMessage<ComposeSoulAck>, IMessage, IEquatable<ComposeSoulAck>, IDeepCloneable<ComposeSoulAck>
{
	private static readonly MessageParser<ComposeSoulAck> _parser = new MessageParser<ComposeSoulAck>(() => new ComposeSoulAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RarityFieldNumber = 2;

	private int Rarity_;

	public const int CountFieldNumber = 3;

	private int Count_;

	public const int SoulsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Souls_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Souls_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ComposeSoulAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public RepeatedField<ProBagItemInfo> Souls => Souls_;

	[DebuggerNonUserCode]
	public ComposeSoulAck()
	{
	}

	[DebuggerNonUserCode]
	public ComposeSoulAck(ComposeSoulAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Rarity_ = _1.Rarity_;
		Count_ = _1.Count_;
		Souls_ = _1.Souls_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ComposeSoulAck Clone()
	{
		return new ComposeSoulAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ComposeSoulAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ComposeSoulAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		if (Count != _1.Count)
		{
			return false;
		}
		if (!Souls_.Equals(_1.Souls_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (Rarity != 0)
		{
			num ^= Rarity.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		num ^= Souls_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (Rarity != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Rarity);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Count);
		}
		Souls_.WriteTo(_1, _repeated_Souls_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (Rarity != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rarity);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		num += Souls_.CalculateSize(_repeated_Souls_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ComposeSoulAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.Rarity != 0)
			{
				Rarity = _1.Rarity;
			}
			if (_1.Count != 0)
			{
				Count = _1.Count;
			}
			Souls_.Add(_1.Souls_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				Rarity = _1.ReadInt32();
				break;
			case 24u:
				Count = _1.ReadInt32();
				break;
			case 34u:
				Souls_.AddEntriesFrom(_1, _repeated_Souls_codec);
				break;
			}
		}
	}
}
