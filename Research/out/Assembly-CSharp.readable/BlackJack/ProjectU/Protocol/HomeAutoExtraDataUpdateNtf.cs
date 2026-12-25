using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomeAutoExtraDataUpdateNtf : IMessage<HomeAutoExtraDataUpdateNtf>, IMessage, IEquatable<HomeAutoExtraDataUpdateNtf>, IDeepCloneable<HomeAutoExtraDataUpdateNtf>
{
	private static readonly MessageParser<HomeAutoExtraDataUpdateNtf> _parser = new MessageParser<HomeAutoExtraDataUpdateNtf>(() => new HomeAutoExtraDataUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int CityExpDictFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_CityExpDict_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> CityExpDict_ = new MapField<int, int>();

	public const int CharacterExpDictFieldNumber = 2;

	private static readonly MapField<int, int>.Codec _map_CharacterExpDict_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<int, int> CharacterExpDict_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<HomeAutoExtraDataUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(79);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> CityExpDict => CityExpDict_;

	[DebuggerNonUserCode]
	public MapField<int, int> CharacterExpDict => CharacterExpDict_;

	[DebuggerNonUserCode]
	public HomeAutoExtraDataUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public HomeAutoExtraDataUpdateNtf(HomeAutoExtraDataUpdateNtf p1)
		: this()
	{
		CityExpDict_ = p1.CityExpDict_.Clone();
		CharacterExpDict_ = p1.CharacterExpDict_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeAutoExtraDataUpdateNtf Clone()
	{
		return new HomeAutoExtraDataUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HomeAutoExtraDataUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeAutoExtraDataUpdateNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!CityExpDict.Equals(p1.CityExpDict))
		{
			return false;
		}
		if (!CharacterExpDict.Equals(p1.CharacterExpDict))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CityExpDict.GetHashCode();
		num ^= CharacterExpDict.GetHashCode();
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
		CityExpDict_.WriteTo(p1, _map_CityExpDict_codec);
		CharacterExpDict_.WriteTo(p1, _map_CharacterExpDict_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CityExpDict_.CalculateSize(_map_CityExpDict_codec);
		num += CharacterExpDict_.CalculateSize(_map_CharacterExpDict_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeAutoExtraDataUpdateNtf p1)
	{
		if (p1 != null)
		{
			CityExpDict_.Add(p1.CityExpDict_);
			CharacterExpDict_.Add(p1.CharacterExpDict_);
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
			case 10u:
				CityExpDict_.AddEntriesFrom(p1, _map_CityExpDict_codec);
				break;
			case 18u:
				CharacterExpDict_.AddEntriesFrom(p1, _map_CharacterExpDict_codec);
				break;
			}
		}
	}
}
