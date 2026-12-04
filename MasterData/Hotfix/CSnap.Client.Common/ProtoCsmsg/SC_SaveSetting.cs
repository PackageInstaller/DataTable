using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_SaveSetting : IMessage<SC_SaveSetting>, IMessage, IEquatable<SC_SaveSetting>, IDeepCloneable<SC_SaveSetting>
{
	private static readonly MessageParser<SC_SaveSetting> _parser = new MessageParser<SC_SaveSetting>(() => new SC_SaveSetting());

	private UnknownFieldSet _unknownFields;

	public const int AddSettingFieldNumber = 1;

	private static readonly MapField<int, string>.Codec _map_addSetting_codec = new MapField<int, string>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForString(18u), 10u);

	private readonly MapField<int, string> addSetting_ = new MapField<int, string>();

	public const int ErrorCodeFieldNumber = 2;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_SaveSetting> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SettingReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, string> AddSetting => addSetting_;

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_SaveSetting()
	{
	}

	[DebuggerNonUserCode]
	public SC_SaveSetting(SC_SaveSetting other)
		: this()
	{
		addSetting_ = other.addSetting_.Clone();
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_SaveSetting Clone()
	{
		return new SC_SaveSetting(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_SaveSetting);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_SaveSetting other)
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
		if (ErrorCode != other.ErrorCode)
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
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		addSetting_.WriteTo(output, _map_addSetting_codec);
		if (ErrorCode != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ErrorCode);
		}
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_SaveSetting other)
	{
		if (other != null)
		{
			addSetting_.Add(other.addSetting_);
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 10u:
				addSetting_.AddEntriesFrom(input, _map_addSetting_codec);
				break;
			case 16u:
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
