using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSoundEffect : IMessage<ConfigDataSoundEffect>, IMessage, IEquatable<ConfigDataSoundEffect>, IDeepCloneable<ConfigDataSoundEffect>
{
	private static readonly MessageParser<ConfigDataSoundEffect> _parser = new MessageParser<ConfigDataSoundEffect>(() => new ConfigDataSoundEffect());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UniqueNameFieldNumber = 3;

	private string UniqueName_ = "";

	public const int EventNameFieldNumber = 4;

	private string EventName_ = "";

	public const int StateGroupsFieldNumber = 5;

	private static readonly FieldCodec<string> _repeated_StateGroups_codec = FieldCodec.ForString(42u);

	private RepeatedField<string> StateGroups_ = CommonFields.DefaultStrings;

	public const int StateNamesFieldNumber = 6;

	private static readonly FieldCodec<string> _repeated_StateNames_codec = FieldCodec.ForString(50u);

	private RepeatedField<string> StateNames_ = CommonFields.DefaultStrings;

	public const int SwitchGroupsFieldNumber = 7;

	private static readonly FieldCodec<string> _repeated_SwitchGroups_codec = FieldCodec.ForString(58u);

	private RepeatedField<string> SwitchGroups_ = CommonFields.DefaultStrings;

	public const int SwitchNamesFieldNumber = 8;

	private static readonly FieldCodec<string> _repeated_SwitchNames_codec = FieldCodec.ForString(66u);

	private RepeatedField<string> SwitchNames_ = CommonFields.DefaultStrings;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSoundEffect> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSoundEffectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string UniqueName
	{
		get
		{
			return UniqueName_;
		}
		set
		{
			UniqueName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EventName
	{
		get
		{
			return EventName_;
		}
		set
		{
			EventName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> StateGroups => StateGroups_;

	[DebuggerNonUserCode]
	public RepeatedField<string> StateNames => StateNames_;

	[DebuggerNonUserCode]
	public RepeatedField<string> SwitchGroups => SwitchGroups_;

	[DebuggerNonUserCode]
	public RepeatedField<string> SwitchNames => SwitchNames_;

	[DebuggerNonUserCode]
	public ConfigDataSoundEffect()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoundEffect(ConfigDataSoundEffect _1)
		: this()
	{
		ID_ = _1.ID_;
		UniqueName_ = _1.UniqueName_;
		EventName_ = _1.EventName_;
		StateGroups_ = _1.StateGroups_.Clone();
		StateNames_ = _1.StateNames_.Clone();
		SwitchGroups_ = _1.SwitchGroups_.Clone();
		SwitchNames_ = _1.SwitchNames_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoundEffect Clone()
	{
		return new ConfigDataSoundEffect(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSoundEffect);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoundEffect _1)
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
		if (UniqueName != _1.UniqueName)
		{
			return false;
		}
		if (EventName != _1.EventName)
		{
			return false;
		}
		if (!StateGroups_.Equals(_1.StateGroups_))
		{
			return false;
		}
		if (!StateNames_.Equals(_1.StateNames_))
		{
			return false;
		}
		if (!SwitchGroups_.Equals(_1.SwitchGroups_))
		{
			return false;
		}
		if (!SwitchNames_.Equals(_1.SwitchNames_))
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
		if (UniqueName.Length != 0)
		{
			num ^= UniqueName.GetHashCode();
		}
		if (EventName.Length != 0)
		{
			num ^= EventName.GetHashCode();
		}
		num ^= StateGroups_.GetHashCode();
		num ^= StateNames_.GetHashCode();
		num ^= SwitchGroups_.GetHashCode();
		num ^= SwitchNames_.GetHashCode();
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
		if (UniqueName.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(UniqueName);
		}
		if (EventName.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(EventName);
		}
		StateGroups_.WriteTo(_1, _repeated_StateGroups_codec);
		StateNames_.WriteTo(_1, _repeated_StateNames_codec);
		SwitchGroups_.WriteTo(_1, _repeated_SwitchGroups_codec);
		SwitchNames_.WriteTo(_1, _repeated_SwitchNames_codec);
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
		if (UniqueName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UniqueName);
		}
		if (EventName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EventName);
		}
		num += StateGroups_.CalculateSize(_repeated_StateGroups_codec);
		num += StateNames_.CalculateSize(_repeated_StateNames_codec);
		num += SwitchGroups_.CalculateSize(_repeated_SwitchGroups_codec);
		num += SwitchNames_.CalculateSize(_repeated_SwitchNames_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSoundEffect _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.UniqueName.Length != 0)
		{
			UniqueName = _1.UniqueName;
		}
		if (_1.EventName.Length != 0)
		{
			EventName = _1.EventName;
		}
		if (StateGroups_ == CommonFields.DefaultStrings)
		{
			StateGroups_ = CommonFields.TempStrings;
			StateGroups_.Add(_1.StateGroups_);
			if (StateGroups_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				StateGroups_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			StateGroups_.Add(_1.StateGroups_);
		}
		if (StateNames_ == CommonFields.DefaultStrings)
		{
			StateNames_ = CommonFields.TempStrings;
			StateNames_.Add(_1.StateNames_);
			if (StateNames_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				StateNames_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			StateNames_.Add(_1.StateNames_);
		}
		if (SwitchGroups_ == CommonFields.DefaultStrings)
		{
			SwitchGroups_ = CommonFields.TempStrings;
			SwitchGroups_.Add(_1.SwitchGroups_);
			if (SwitchGroups_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				SwitchGroups_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			SwitchGroups_.Add(_1.SwitchGroups_);
		}
		if (SwitchNames_ == CommonFields.DefaultStrings)
		{
			SwitchNames_ = CommonFields.TempStrings;
			SwitchNames_.Add(_1.SwitchNames_);
			if (SwitchNames_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				SwitchNames_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			SwitchNames_.Add(_1.SwitchNames_);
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
			case 26u:
				UniqueName = string.Intern(_1.ReadString());
				break;
			case 34u:
				EventName = string.Intern(_1.ReadString());
				break;
			case 42u:
				if (StateGroups_ == CommonFields.DefaultStrings)
				{
					StateGroups_ = CommonFields.TempStrings;
					StateGroups_.AddEntriesFrom(_1, _repeated_StateGroups_codec);
					if (StateGroups_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						StateGroups_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					StateGroups_.AddEntriesFrom(_1, _repeated_StateGroups_codec);
				}
				break;
			case 50u:
				if (StateNames_ == CommonFields.DefaultStrings)
				{
					StateNames_ = CommonFields.TempStrings;
					StateNames_.AddEntriesFrom(_1, _repeated_StateNames_codec);
					if (StateNames_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						StateNames_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					StateNames_.AddEntriesFrom(_1, _repeated_StateNames_codec);
				}
				break;
			case 58u:
				if (SwitchGroups_ == CommonFields.DefaultStrings)
				{
					SwitchGroups_ = CommonFields.TempStrings;
					SwitchGroups_.AddEntriesFrom(_1, _repeated_SwitchGroups_codec);
					if (SwitchGroups_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						SwitchGroups_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					SwitchGroups_.AddEntriesFrom(_1, _repeated_SwitchGroups_codec);
				}
				break;
			case 66u:
				if (SwitchNames_ == CommonFields.DefaultStrings)
				{
					SwitchNames_ = CommonFields.TempStrings;
					SwitchNames_.AddEntriesFrom(_1, _repeated_SwitchNames_codec);
					if (SwitchNames_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						SwitchNames_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					SwitchNames_.AddEntriesFrom(_1, _repeated_SwitchNames_codec);
				}
				break;
			}
		}
	}
}
