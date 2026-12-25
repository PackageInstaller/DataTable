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
	public ConfigDataLiBaiCharGroup(ConfigDataLiBaiCharGroup p1)
		: this()
	{
		ID_ = p1.ID_;
		CharId_ = p1.CharId_.Clone();
		Radio_ = p1.Radio_;
		Time_ = p1.Time_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataLiBaiCharGroup Clone()
	{
		return new ConfigDataLiBaiCharGroup(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataLiBaiCharGroup);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataLiBaiCharGroup p1)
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
		if (Radio != p1.Radio)
		{
			return false;
		}
		if (Time != p1.Time)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		CharId_.WriteTo(p1, _repeated_CharId_codec);
		if (Radio.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Radio);
		}
		if (Time != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Time);
		}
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
	public void MergeFrom(ConfigDataLiBaiCharGroup p1)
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
		if (p1.Radio.Length != 0)
		{
			Radio = p1.Radio;
		}
		if (p1.Time != 0)
		{
			Time = p1.Time;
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
			case 34u:
				Radio = string.Intern(p1.ReadString());
				break;
			case 40u:
				Time = p1.ReadInt32();
				break;
			}
		}
	}
}
