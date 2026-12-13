using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ConfigFileCompareAck : IMessage<ConfigFileCompareAck>, IMessage, IEquatable<ConfigFileCompareAck>, IDeepCloneable<ConfigFileCompareAck>
{
	private static readonly MessageParser<ConfigFileCompareAck> _parser = new MessageParser<ConfigFileCompareAck>(() => new ConfigFileCompareAck());

	private UnknownFieldSet _unknownFields;

	public const int DifferentFileName2Md5ListFieldNumber = 1;

	private static readonly MapField<string, string>.Codec _map_DifferentFileName2Md5List_codec = new MapField<string, string>.Codec(FieldCodec.ForString(10u), FieldCodec.ForString(18u), 10u);

	private readonly MapField<string, string> DifferentFileName2Md5List_ = new MapField<string, string>();

	[DebuggerNonUserCode]
	public static MessageParser<ConfigFileCompareAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MiscReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<string, string> DifferentFileName2Md5List => DifferentFileName2Md5List_;

	[DebuggerNonUserCode]
	public ConfigFileCompareAck()
	{
	}

	[DebuggerNonUserCode]
	public ConfigFileCompareAck(ConfigFileCompareAck _1)
		: this()
	{
		DifferentFileName2Md5List_ = _1.DifferentFileName2Md5List_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigFileCompareAck Clone()
	{
		return new ConfigFileCompareAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigFileCompareAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigFileCompareAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!DifferentFileName2Md5List.Equals(_1.DifferentFileName2Md5List))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DifferentFileName2Md5List.GetHashCode();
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
		DifferentFileName2Md5List_.WriteTo(_1, _map_DifferentFileName2Md5List_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += DifferentFileName2Md5List_.CalculateSize(_map_DifferentFileName2Md5List_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigFileCompareAck _1)
	{
		if (_1 != null)
		{
			DifferentFileName2Md5List_.Add(_1.DifferentFileName2Md5List_);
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
				DifferentFileName2Md5List_.AddEntriesFrom(_1, _map_DifferentFileName2Md5List_codec);
			}
		}
	}
}
