using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserSetting : IMessage<UserSetting>, IMessage, IEquatable<UserSetting>, IDeepCloneable<UserSetting>
{
	private static readonly MessageParser<UserSetting> _parser = new MessageParser<UserSetting>(() => new UserSetting());

	private UnknownFieldSet _unknownFields;

	public const int SettingFieldNumber = 1;

	private static readonly MapField<int, string>.Codec _map_setting_codec = new MapField<int, string>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForString(18u), 10u);

	private readonly MapField<int, string> setting_ = new MapField<int, string>();

	[DebuggerNonUserCode]
	public static MessageParser<UserSetting> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SettingReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, string> Setting => setting_;

	[DebuggerNonUserCode]
	public UserSetting()
	{
	}

	[DebuggerNonUserCode]
	public UserSetting(UserSetting other)
		: this()
	{
		setting_ = other.setting_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserSetting Clone()
	{
		return new UserSetting(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserSetting);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserSetting other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!Setting.Equals(other.Setting))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Setting.GetHashCode();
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
		setting_.WriteTo(output, _map_setting_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += setting_.CalculateSize(_map_setting_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserSetting other)
	{
		if (other != null)
		{
			setting_.Add(other.setting_);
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
				setting_.AddEntriesFrom(input, _map_setting_codec);
			}
		}
	}
}
