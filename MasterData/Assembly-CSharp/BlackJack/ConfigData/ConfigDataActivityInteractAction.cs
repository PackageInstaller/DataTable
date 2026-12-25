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
	public ConfigDataActivityInteractAction(ConfigDataActivityInteractAction p1)
		: this()
	{
		ID_ = p1.ID_;
		Name_ = p1.Name_;
		Sound_ = p1.Sound_;
		Time_ = p1.Time_;
		ValidStayAnimation_ = p1.ValidStayAnimation_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActivityInteractAction Clone()
	{
		return new ConfigDataActivityInteractAction(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataActivityInteractAction);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActivityInteractAction p1)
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
		if (Name != p1.Name)
		{
			return false;
		}
		if (Sound != p1.Sound)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Time, p1.Time))
		{
			return false;
		}
		if (!ValidStayAnimation_.Equals(p1.ValidStayAnimation_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Name.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Name);
		}
		if (Sound.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Sound);
		}
		if (Time != 0f)
		{
			p1.WriteRawTag(45);
			p1.WriteFloat(Time);
		}
		ValidStayAnimation_.WriteTo(p1, _repeated_ValidStayAnimation_codec);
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
	public void MergeFrom(ConfigDataActivityInteractAction p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Name.Length != 0)
		{
			Name = p1.Name;
		}
		if (p1.Sound.Length != 0)
		{
			Sound = p1.Sound;
		}
		if (p1.Time != 0f)
		{
			Time = p1.Time;
		}
		if (ValidStayAnimation_ == CommonFields.DefaultStrings)
		{
			ValidStayAnimation_ = CommonFields.TempStrings;
			ValidStayAnimation_.Add(p1.ValidStayAnimation_);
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
			ValidStayAnimation_.Add(p1.ValidStayAnimation_);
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
			case 26u:
				Name = string.Intern(p1.ReadString());
				break;
			case 34u:
				Sound = string.Intern(p1.ReadString());
				break;
			case 45u:
				Time = p1.ReadFloat();
				break;
			case 50u:
				if (ValidStayAnimation_ == CommonFields.DefaultStrings)
				{
					ValidStayAnimation_ = CommonFields.TempStrings;
					ValidStayAnimation_.AddEntriesFrom(p1, _repeated_ValidStayAnimation_codec);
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
					ValidStayAnimation_.AddEntriesFrom(p1, _repeated_ValidStayAnimation_codec);
				}
				break;
			}
		}
	}
}
