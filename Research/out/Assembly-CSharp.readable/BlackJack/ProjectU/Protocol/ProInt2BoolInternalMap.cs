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
	public ProInt2BoolInternalMap(ProInt2BoolInternalMap p1)
		: this()
	{
		Values_ = p1.Values_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProInt2BoolInternalMap Clone()
	{
		return new ProInt2BoolInternalMap(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProInt2BoolInternalMap);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProInt2BoolInternalMap p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!Values.Equals(p1.Values))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		Values_.WriteTo(p1, _map_Values_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProInt2BoolInternalMap p1)
	{
		if (p1 != null)
		{
			Values_.Add(p1.Values_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Values_.AddEntriesFrom(p1, _map_Values_codec);
			}
		}
	}
}
