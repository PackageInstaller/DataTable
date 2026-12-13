using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProInt2BoolInternalMap : IMessage<ProInt2BoolInternalMap>, IMessage, IEquatable<ProInt2BoolInternalMap>, IDeepCloneable<ProInt2BoolInternalMap>
{
	private static readonly MessageParser<ProInt2BoolInternalMap> _parser = new MessageParser<ProInt2BoolInternalMap>(() => new ProInt2BoolInternalMap());

	private UnknownFieldSet _unknownFields;

	public const int ValuesFieldNumber = 1;

	private static readonly MapField<int, bool>.Codec _map_Values_codec = new MapField<int, bool>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForBool(16u), 10u);

	private readonly MapField<int, bool> Values_ = new MapField<int, bool>();

	[DebuggerNonUserCode]
	public static MessageParser<ProInt2BoolInternalMap> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, bool> Values => Values_;

	[DebuggerNonUserCode]
	public ProInt2BoolInternalMap()
	{
	}

	[DebuggerNonUserCode]
	public ProInt2BoolInternalMap(ProInt2BoolInternalMap _1)
		: this()
	{
		Values_ = _1.Values_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProInt2BoolInternalMap Clone()
	{
		return new ProInt2BoolInternalMap(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProInt2BoolInternalMap);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProInt2BoolInternalMap _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!Values.Equals(_1.Values))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Values.GetHashCode();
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
		Values_.WriteTo(_1, _map_Values_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += Values_.CalculateSize(_map_Values_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProInt2BoolInternalMap _1)
	{
		if (_1 != null)
		{
			Values_.Add(_1.Values_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				Values_.AddEntriesFrom(_1, _map_Values_codec);
			}
		}
	}
}
