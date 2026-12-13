using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFestiveHotSpringCharGroup : IMessage<ConfigDataFestiveHotSpringCharGroup>, IMessage, IEquatable<ConfigDataFestiveHotSpringCharGroup>, IDeepCloneable<ConfigDataFestiveHotSpringCharGroup>
{
	private static readonly MessageParser<ConfigDataFestiveHotSpringCharGroup> _parser = new MessageParser<ConfigDataFestiveHotSpringCharGroup>(() => new ConfigDataFestiveHotSpringCharGroup());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharIdFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CharId_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> CharId_ = CommonFields.DefaultInts;

	public const int RadioFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_Radio_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> Radio_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFestiveHotSpringCharGroup> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFestiveHotSpringCharGroupReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CharId => CharId_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Radio => Radio_;

	[DebuggerNonUserCode]
	public ConfigDataFestiveHotSpringCharGroup()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveHotSpringCharGroup(ConfigDataFestiveHotSpringCharGroup _1)
		: this()
	{
		ID_ = _1.ID_;
		CharId_ = _1.CharId_.Clone();
		Radio_ = _1.Radio_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveHotSpringCharGroup Clone()
	{
		return new ConfigDataFestiveHotSpringCharGroup(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFestiveHotSpringCharGroup);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFestiveHotSpringCharGroup _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (!CharId_.Equals(_1.CharId_))
		{
			return false;
		}
		if (!Radio_.Equals(_1.Radio_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		num ^= CharId_.GetHashCode();
		num ^= Radio_.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		CharId_.WriteTo(_1, _repeated_CharId_codec);
		Radio_.WriteTo(_1, _repeated_Radio_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		num += CharId_.CalculateSize(_repeated_CharId_codec);
		num += Radio_.CalculateSize(_repeated_Radio_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFestiveHotSpringCharGroup _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (CharId_ == CommonFields.DefaultInts)
		{
			CharId_ = CommonFields.TempInts;
			CharId_.Add(_1.CharId_);
			if (CharId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CharId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CharId_.Add(_1.CharId_);
		}
		if (Radio_ == CommonFields.DefaultInts)
		{
			Radio_ = CommonFields.TempInts;
			Radio_.Add(_1.Radio_);
			if (Radio_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Radio_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Radio_.Add(_1.Radio_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				if (CharId_ == CommonFields.DefaultInts)
				{
					CharId_ = CommonFields.TempInts;
					CharId_.AddEntriesFrom(_1, _repeated_CharId_codec);
					if (CharId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CharId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CharId_.AddEntriesFrom(_1, _repeated_CharId_codec);
				}
				break;
			case 32u:
			case 34u:
				if (Radio_ == CommonFields.DefaultInts)
				{
					Radio_ = CommonFields.TempInts;
					Radio_.AddEntriesFrom(_1, _repeated_Radio_codec);
					if (Radio_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Radio_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Radio_.AddEntriesFrom(_1, _repeated_Radio_codec);
				}
				break;
			}
		}
	}
}
