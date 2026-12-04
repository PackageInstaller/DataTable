using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_SaveSetting : IMessage<CS_SaveSetting>, IMessage, IEquatable<CS_SaveSetting>, IDeepCloneable<CS_SaveSetting>
{
	private static readonly MessageParser<CS_SaveSetting> _parser = new MessageParser<CS_SaveSetting>(() => new CS_SaveSetting());

	private UnknownFieldSet _unknownFields;

	public const int AddSettingFieldNumber = 1;

	private static readonly MapField<int, string>.Codec _map_addSetting_codec = new MapField<int, string>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForString(18u), 10u);

	private readonly MapField<int, string> addSetting_ = new MapField<int, string>();

	[DebuggerNonUserCode]
	public static MessageParser<CS_SaveSetting> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SettingReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, string> AddSetting => addSetting_;

	[DebuggerNonUserCode]
	public CS_SaveSetting()
	{
	}

	[DebuggerNonUserCode]
	public CS_SaveSetting(CS_SaveSetting other)
		: this()
	{
		addSetting_ = other.addSetting_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_SaveSetting Clone()
	{
		return new CS_SaveSetting(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_SaveSetting);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_SaveSetting other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!AddSetting.Equals(other.AddSetting))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AddSetting.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		addSetting_.WriteTo(output, _map_addSetting_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += addSetting_.CalculateSize(_map_addSetting_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_SaveSetting other)
	{
		if (other != null)
		{
			addSetting_.Add(other.addSetting_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				addSetting_.AddEntriesFrom(input, _map_addSetting_codec);
			}
		}
	}
}
