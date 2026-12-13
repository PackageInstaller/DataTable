using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataActivityInteractAction : IMessage<ConfigDataActivityInteractAction>, IMessage, IEquatable<ConfigDataActivityInteractAction>, IDeepCloneable<ConfigDataActivityInteractAction>
{
	private static readonly MessageParser<ConfigDataActivityInteractAction> _parser = new MessageParser<ConfigDataActivityInteractAction>(() => new ConfigDataActivityInteractAction());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int SoundFieldNumber = 4;

	private string Sound_ = "";

	public const int TimeFieldNumber = 5;

	private float Time_;

	public const int ValidStayAnimationFieldNumber = 6;

	private static readonly FieldCodec<string> _repeated_ValidStayAnimation_codec = FieldCodec.ForString(50u);

	private RepeatedField<string> ValidStayAnimation_ = CommonFields.DefaultStrings;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataActivityInteractAction> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataActivityInteractActionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Sound
	{
		get
		{
			return Sound_;
		}
		set
		{
			Sound_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public float Time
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
	public RepeatedField<string> ValidStayAnimation => ValidStayAnimation_;

	[DebuggerNonUserCode]
	public ConfigDataActivityInteractAction()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataActivityInteractAction(ConfigDataActivityInteractAction _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		Sound_ = _1.Sound_;
		Time_ = _1.Time_;
		ValidStayAnimation_ = _1.ValidStayAnimation_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActivityInteractAction Clone()
	{
		return new ConfigDataActivityInteractAction(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataActivityInteractAction);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActivityInteractAction _1)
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
		if (Name != _1.Name)
		{
			return false;
		}
		if (Sound != _1.Sound)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Time, _1.Time))
		{
			return false;
		}
		if (!ValidStayAnimation_.Equals(_1.ValidStayAnimation_))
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Sound.Length != 0)
		{
			num ^= Sound.GetHashCode();
		}
		if (Time != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Time);
		}
		num ^= ValidStayAnimation_.GetHashCode();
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
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		if (Sound.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Sound);
		}
		if (Time != 0f)
		{
			_1.WriteRawTag(45);
			_1.WriteFloat(Time);
		}
		ValidStayAnimation_.WriteTo(_1, _repeated_ValidStayAnimation_codec);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Sound.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Sound);
		}
		if (Time != 0f)
		{
			num += 5;
		}
		num += ValidStayAnimation_.CalculateSize(_repeated_ValidStayAnimation_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataActivityInteractAction _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Name.Length != 0)
		{
			Name = _1.Name;
		}
		if (_1.Sound.Length != 0)
		{
			Sound = _1.Sound;
		}
		if (_1.Time != 0f)
		{
			Time = _1.Time;
		}
		if (ValidStayAnimation_ == CommonFields.DefaultStrings)
		{
			ValidStayAnimation_ = CommonFields.TempStrings;
			ValidStayAnimation_.Add(_1.ValidStayAnimation_);
			if (ValidStayAnimation_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				ValidStayAnimation_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			ValidStayAnimation_.Add(_1.ValidStayAnimation_);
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
				Name = string.Intern(_1.ReadString());
				break;
			case 34u:
				Sound = string.Intern(_1.ReadString());
				break;
			case 45u:
				Time = _1.ReadFloat();
				break;
			case 50u:
				if (ValidStayAnimation_ == CommonFields.DefaultStrings)
				{
					ValidStayAnimation_ = CommonFields.TempStrings;
					ValidStayAnimation_.AddEntriesFrom(_1, _repeated_ValidStayAnimation_codec);
					if (ValidStayAnimation_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						ValidStayAnimation_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					ValidStayAnimation_.AddEntriesFrom(_1, _repeated_ValidStayAnimation_codec);
				}
				break;
			}
		}
	}
}
