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
	public ConfigDataFestiveHotSpringCharGroup(ConfigDataFestiveHotSpringCharGroup p1)
		: this()
	{
		ID_ = p1.ID_;
		CharId_ = p1.CharId_.Clone();
		Radio_ = p1.Radio_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveHotSpringCharGroup Clone()
	{
		return new ConfigDataFestiveHotSpringCharGroup(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFestiveHotSpringCharGroup);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFestiveHotSpringCharGroup p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (!CharId_.Equals(p1.CharId_))
		{
			return false;
		}
		if (!Radio_.Equals(p1.Radio_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		CharId_.WriteTo(p1, _repeated_CharId_codec);
		Radio_.WriteTo(p1, _repeated_Radio_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ConfigDataFestiveHotSpringCharGroup p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (CharId_ == CommonFields.DefaultInts)
		{
			CharId_ = CommonFields.TempInts;
			CharId_.Add(p1.CharId_);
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
			CharId_.Add(p1.CharId_);
		}
		if (Radio_ == CommonFields.DefaultInts)
		{
			Radio_ = CommonFields.TempInts;
			Radio_.Add(p1.Radio_);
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
			Radio_.Add(p1.Radio_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				if (CharId_ == CommonFields.DefaultInts)
				{
					CharId_ = CommonFields.TempInts;
					CharId_.AddEntriesFrom(p1, _repeated_CharId_codec);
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
					CharId_.AddEntriesFrom(p1, _repeated_CharId_codec);
				}
				break;
			case 32u:
			case 34u:
				if (Radio_ == CommonFields.DefaultInts)
				{
					Radio_ = CommonFields.TempInts;
					Radio_.AddEntriesFrom(p1, _repeated_Radio_codec);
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
					Radio_.AddEntriesFrom(p1, _repeated_Radio_codec);
				}
				break;
			}
		}
	}
}
