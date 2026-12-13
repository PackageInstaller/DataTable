using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ShilipoGameCompleteAck : IMessage<ShilipoGameCompleteAck>, IMessage, IEquatable<ShilipoGameCompleteAck>, IDeepCloneable<ShilipoGameCompleteAck>
{
	private static readonly MessageParser<ShilipoGameCompleteAck> _parser = new MessageParser<ShilipoGameCompleteAck>(() => new ShilipoGameCompleteAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int Enemy2CountMapFieldNumber = 2;

	private static readonly MapField<int, int>.Codec _map_Enemy2CountMap_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<int, int> Enemy2CountMap_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<ShilipoGameCompleteAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShilipoGameReflection.Descriptor.MessageTypes.get_Item(1);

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
	public MapField<int, int> Enemy2CountMap => Enemy2CountMap_;

	[DebuggerNonUserCode]
	public ShilipoGameCompleteAck()
	{
	}

	[DebuggerNonUserCode]
	public ShilipoGameCompleteAck(ShilipoGameCompleteAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Enemy2CountMap_ = _1.Enemy2CountMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ShilipoGameCompleteAck Clone()
	{
		return new ShilipoGameCompleteAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ShilipoGameCompleteAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ShilipoGameCompleteAck _1)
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
		if (!Enemy2CountMap.Equals(_1.Enemy2CountMap))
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
		num ^= Enemy2CountMap.GetHashCode();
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
		Enemy2CountMap_.WriteTo(_1, _map_Enemy2CountMap_codec);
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
		num += Enemy2CountMap_.CalculateSize(_map_Enemy2CountMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ShilipoGameCompleteAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			Enemy2CountMap_.Add(_1.Enemy2CountMap_);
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
			case 18u:
				Enemy2CountMap_.AddEntriesFrom(_1, _map_Enemy2CountMap_codec);
				break;
			}
		}
	}
}
