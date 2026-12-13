using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ShilipoGameCompleteReq : IMessage<ShilipoGameCompleteReq>, IMessage, IEquatable<ShilipoGameCompleteReq>, IDeepCloneable<ShilipoGameCompleteReq>
{
	private static readonly MessageParser<ShilipoGameCompleteReq> _parser = new MessageParser<ShilipoGameCompleteReq>(() => new ShilipoGameCompleteReq());

	private UnknownFieldSet _unknownFields;

	public const int Enemy2CountMapFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_Enemy2CountMap_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> Enemy2CountMap_ = new MapField<int, int>();

	public const int InstanceIdFieldNumber = 2;

	private long InstanceId_;

	[DebuggerNonUserCode]
	public static MessageParser<ShilipoGameCompleteReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShilipoGameReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> Enemy2CountMap => Enemy2CountMap_;

	[DebuggerNonUserCode]
	public long InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ShilipoGameCompleteReq()
	{
	}

	[DebuggerNonUserCode]
	public ShilipoGameCompleteReq(ShilipoGameCompleteReq _1)
		: this()
	{
		Enemy2CountMap_ = _1.Enemy2CountMap_.Clone();
		InstanceId_ = _1.InstanceId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ShilipoGameCompleteReq Clone()
	{
		return new ShilipoGameCompleteReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ShilipoGameCompleteReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ShilipoGameCompleteReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!Enemy2CountMap.Equals(_1.Enemy2CountMap))
		{
			return false;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Enemy2CountMap.GetHashCode();
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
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
		Enemy2CountMap_.WriteTo(_1, _map_Enemy2CountMap_codec);
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(InstanceId);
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
		num += Enemy2CountMap_.CalculateSize(_map_Enemy2CountMap_codec);
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InstanceId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ShilipoGameCompleteReq _1)
	{
		if (_1 != null)
		{
			Enemy2CountMap_.Add(_1.Enemy2CountMap_);
			if (_1.InstanceId != 0L)
			{
				InstanceId = _1.InstanceId;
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
			case 10u:
				Enemy2CountMap_.AddEntriesFrom(_1, _map_Enemy2CountMap_codec);
				break;
			case 16u:
				InstanceId = _1.ReadInt64();
				break;
			}
		}
	}
}
