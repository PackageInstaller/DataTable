using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_SettingLoginData : IMessage<SC_SettingLoginData>, IMessage, IEquatable<SC_SettingLoginData>, IDeepCloneable<SC_SettingLoginData>
{
	private static readonly MessageParser<SC_SettingLoginData> _parser = new MessageParser<SC_SettingLoginData>(() => new SC_SettingLoginData());

	private UnknownFieldSet _unknownFields;

	public const int AllSettingFieldNumber = 1;

	private static readonly MapField<int, string>.Codec _map_allSetting_codec = new MapField<int, string>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForString(18u), 10u);

	private readonly MapField<int, string> allSetting_ = new MapField<int, string>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_SettingLoginData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SettingReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, string> AllSetting => allSetting_;

	[DebuggerNonUserCode]
	public SC_SettingLoginData()
	{
	}

	[DebuggerNonUserCode]
	public SC_SettingLoginData(SC_SettingLoginData other)
		: this()
	{
		allSetting_ = other.allSetting_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_SettingLoginData Clone()
	{
		return new SC_SettingLoginData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_SettingLoginData);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_SettingLoginData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!AllSetting.Equals(other.AllSetting))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AllSetting.GetHashCode();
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
		allSetting_.WriteTo(output, _map_allSetting_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += allSetting_.CalculateSize(_map_allSetting_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_SettingLoginData other)
	{
		if (other != null)
		{
			allSetting_.Add(other.allSetting_);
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
				allSetting_.AddEntriesFrom(input, _map_allSetting_codec);
			}
		}
	}
}
