using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateStatDictionary : IMessage<ProTearlessGateStatDictionary>, IMessage, IEquatable<ProTearlessGateStatDictionary>, IDeepCloneable<ProTearlessGateStatDictionary>
{
	private static readonly MessageParser<ProTearlessGateStatDictionary> _parser = new MessageParser<ProTearlessGateStatDictionary>(() => new ProTearlessGateStatDictionary());

	private UnknownFieldSet _unknownFields;

	public const int KeyValuePairFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_KeyValuePair_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> KeyValuePair_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateStatDictionary> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> KeyValuePair => KeyValuePair_;

	[DebuggerNonUserCode]
	public ProTearlessGateStatDictionary()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateStatDictionary(ProTearlessGateStatDictionary p1)
		: this()
	{
		KeyValuePair_ = p1.KeyValuePair_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateStatDictionary Clone()
	{
		return new ProTearlessGateStatDictionary(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateStatDictionary);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateStatDictionary p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!KeyValuePair.Equals(p1.KeyValuePair))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= KeyValuePair.GetHashCode();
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
		KeyValuePair_.WriteTo(p1, _map_KeyValuePair_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += KeyValuePair_.CalculateSize(_map_KeyValuePair_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateStatDictionary p1)
	{
		if (p1 != null)
		{
			KeyValuePair_.Add(p1.KeyValuePair_);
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
				KeyValuePair_.AddEntriesFrom(p1, _map_KeyValuePair_codec);
			}
		}
	}
}
