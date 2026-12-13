using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataLiBaiCharGroup : IMessage<ConfigDataLiBaiCharGroup>, IMessage, IEquatable<ConfigDataLiBaiCharGroup>, IDeepCloneable<ConfigDataLiBaiCharGroup>
{
	private static readonly MessageParser<ConfigDataLiBaiCharGroup> _parser = new MessageParser<ConfigDataLiBaiCharGroup>(() => new ConfigDataLiBaiCharGroup());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharIdFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CharId_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> CharId_ = CommonFields.DefaultInts;

	public const int RadioFieldNumber = 4;

	private string Radio_ = "";

	public const int TimeFieldNumber = 5;

	private int Time_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataLiBaiCharGroup> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataLiBaiCharGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Radio
	{
		get
		{
			return Radio_;
		}
		set
		{
			Radio_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Time
	{
		get
		{
			return Time_;
		}
		set
		{
			Time_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataLiBaiCharGroup()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataLiBaiCharGroup(ConfigDataLiBaiCharGroup _1)
		: this()
	{
		ID_ = _1.ID_;
		CharId_ = _1.CharId_.Clone();
		Radio_ = _1.Radio_;
		Time_ = _1.Time_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataLiBaiCharGroup Clone()
	{
		return new ConfigDataLiBaiCharGroup(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataLiBaiCharGroup);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataLiBaiCharGroup _1)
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
		if (Radio != _1.Radio)
		{
			return false;
		}
		if (Time != _1.Time)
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
		if (Radio.Length != 0)
		{
			num ^= Radio.GetHashCode();
		}
		if (Time != 0)
		{
			num ^= Time.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		CharId_.WriteTo(_1, _repeated_CharId_codec);
		if (Radio.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Radio);
		}
		if (Time != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Time);
		}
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
		if (Radio.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Radio);
		}
		if (Time != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Time);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataLiBaiCharGroup _1)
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
		if (_1.Radio.Length != 0)
		{
			Radio = _1.Radio;
		}
		if (_1.Time != 0)
		{
			Time = _1.Time;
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
			case 34u:
				Radio = string.Intern(_1.ReadString());
				break;
			case 40u:
				Time = _1.ReadInt32();
				break;
			}
		}
	}
}
