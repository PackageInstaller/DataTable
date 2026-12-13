using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBusinessCardInfoSet : IMessage<ProBusinessCardInfoSet>, IMessage, IEquatable<ProBusinessCardInfoSet>, IDeepCloneable<ProBusinessCardInfoSet>
{
	private static readonly MessageParser<ProBusinessCardInfoSet> _parser = new MessageParser<ProBusinessCardInfoSet>(() => new ProBusinessCardInfoSet());

	private UnknownFieldSet _unknownFields;

	public const int DescFieldNumber = 1;

	private string Desc_ = "";

	public const int Site2DisplayCharacterMapFieldNumber = 2;

	private static readonly MapField<int, int>.Codec _map_Site2DisplayCharacterMap_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<int, int> Site2DisplayCharacterMap_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBusinessCardInfoSet> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(88);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string Desc
	{
		get
		{
			return Desc_;
		}
		set
		{
			Desc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> Site2DisplayCharacterMap => Site2DisplayCharacterMap_;

	[DebuggerNonUserCode]
	public ProBusinessCardInfoSet()
	{
	}

	[DebuggerNonUserCode]
	public ProBusinessCardInfoSet(ProBusinessCardInfoSet _1)
		: this()
	{
		Desc_ = _1.Desc_;
		Site2DisplayCharacterMap_ = _1.Site2DisplayCharacterMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBusinessCardInfoSet Clone()
	{
		return new ProBusinessCardInfoSet(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBusinessCardInfoSet);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBusinessCardInfoSet _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Desc != _1.Desc)
		{
			return false;
		}
		if (!Site2DisplayCharacterMap.Equals(_1.Site2DisplayCharacterMap))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Desc.Length != 0)
		{
			num ^= Desc.GetHashCode();
		}
		num ^= Site2DisplayCharacterMap.GetHashCode();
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
		if (Desc.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(Desc);
		}
		Site2DisplayCharacterMap_.WriteTo(_1, _map_Site2DisplayCharacterMap_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Desc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc);
		}
		num += Site2DisplayCharacterMap_.CalculateSize(_map_Site2DisplayCharacterMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBusinessCardInfoSet _1)
	{
		if (_1 != null)
		{
			if (_1.Desc.Length != 0)
			{
				Desc = _1.Desc;
			}
			Site2DisplayCharacterMap_.Add(_1.Site2DisplayCharacterMap_);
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
				Desc = _1.ReadString();
				break;
			case 18u:
				Site2DisplayCharacterMap_.AddEntriesFrom(_1, _map_Site2DisplayCharacterMap_codec);
				break;
			}
		}
	}
}
