using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ConfigFileCompareReq : IMessage<ConfigFileCompareReq>, IMessage, IEquatable<ConfigFileCompareReq>, IDeepCloneable<ConfigFileCompareReq>
{
	private static readonly MessageParser<ConfigFileCompareReq> _parser = new MessageParser<ConfigFileCompareReq>(() => new ConfigFileCompareReq());

	private UnknownFieldSet _unknownFields;

	public const int SrcFileName2Md5ListFieldNumber = 1;

	private static readonly MapField<string, string>.Codec _map_SrcFileName2Md5List_codec = new MapField<string, string>.Codec(FieldCodec.ForString(10u), FieldCodec.ForString(18u), 10u);

	private readonly MapField<string, string> SrcFileName2Md5List_ = new MapField<string, string>();

	[DebuggerNonUserCode]
	public static MessageParser<ConfigFileCompareReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MiscReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<string, string> SrcFileName2Md5List => SrcFileName2Md5List_;

	[DebuggerNonUserCode]
	public ConfigFileCompareReq()
	{
	}

	[DebuggerNonUserCode]
	public ConfigFileCompareReq(ConfigFileCompareReq _1)
		: this()
	{
		SrcFileName2Md5List_ = _1.SrcFileName2Md5List_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigFileCompareReq Clone()
	{
		return new ConfigFileCompareReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigFileCompareReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigFileCompareReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!SrcFileName2Md5List.Equals(_1.SrcFileName2Md5List))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= SrcFileName2Md5List.GetHashCode();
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
		SrcFileName2Md5List_.WriteTo(_1, _map_SrcFileName2Md5List_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += SrcFileName2Md5List_.CalculateSize(_map_SrcFileName2Md5List_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigFileCompareReq _1)
	{
		if (_1 != null)
		{
			SrcFileName2Md5List_.Add(_1.SrcFileName2Md5List_);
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
				SrcFileName2Md5List_.AddEntriesFrom(_1, _map_SrcFileName2Md5List_codec);
			}
		}
	}
}
