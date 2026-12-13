using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCampAnimation : IMessage<ConfigDataCampAnimation>, IMessage, IEquatable<ConfigDataCampAnimation>, IDeepCloneable<ConfigDataCampAnimation>
{
	private static readonly MessageParser<ConfigDataCampAnimation> _parser = new MessageParser<ConfigDataCampAnimation>(() => new ConfigDataCampAnimation());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int PhaseAnimationFieldNumber = 4;

	private static readonly FieldCodec<string> _repeated_PhaseAnimation_codec = FieldCodec.ForString(34u);

	private RepeatedField<string> PhaseAnimation_ = CommonFields.DefaultStrings;

	public const int PhaseAnimationTimeFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_PhaseAnimationTime_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> PhaseAnimationTime_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCampAnimation> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCampAnimationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<string> PhaseAnimation => PhaseAnimation_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PhaseAnimationTime => PhaseAnimationTime_;

	[DebuggerNonUserCode]
	public ConfigDataCampAnimation()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCampAnimation(ConfigDataCampAnimation _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		PhaseAnimation_ = _1.PhaseAnimation_.Clone();
		PhaseAnimationTime_ = _1.PhaseAnimationTime_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCampAnimation Clone()
	{
		return new ConfigDataCampAnimation(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCampAnimation);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCampAnimation _1)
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
		if (!PhaseAnimation_.Equals(_1.PhaseAnimation_))
		{
			return false;
		}
		if (!PhaseAnimationTime_.Equals(_1.PhaseAnimationTime_))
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
		num ^= PhaseAnimation_.GetHashCode();
		num ^= PhaseAnimationTime_.GetHashCode();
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
		PhaseAnimation_.WriteTo(_1, _repeated_PhaseAnimation_codec);
		PhaseAnimationTime_.WriteTo(_1, _repeated_PhaseAnimationTime_codec);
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
		num += PhaseAnimation_.CalculateSize(_repeated_PhaseAnimation_codec);
		num += PhaseAnimationTime_.CalculateSize(_repeated_PhaseAnimationTime_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCampAnimation _1)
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
		if (PhaseAnimation_ == CommonFields.DefaultStrings)
		{
			PhaseAnimation_ = CommonFields.TempStrings;
			PhaseAnimation_.Add(_1.PhaseAnimation_);
			if (PhaseAnimation_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				PhaseAnimation_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			PhaseAnimation_.Add(_1.PhaseAnimation_);
		}
		if (PhaseAnimationTime_ == CommonFields.DefaultInts)
		{
			PhaseAnimationTime_ = CommonFields.TempInts;
			PhaseAnimationTime_.Add(_1.PhaseAnimationTime_);
			if (PhaseAnimationTime_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PhaseAnimationTime_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PhaseAnimationTime_.Add(_1.PhaseAnimationTime_);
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
				if (PhaseAnimation_ == CommonFields.DefaultStrings)
				{
					PhaseAnimation_ = CommonFields.TempStrings;
					PhaseAnimation_.AddEntriesFrom(_1, _repeated_PhaseAnimation_codec);
					if (PhaseAnimation_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						PhaseAnimation_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					PhaseAnimation_.AddEntriesFrom(_1, _repeated_PhaseAnimation_codec);
				}
				break;
			case 40u:
			case 42u:
				if (PhaseAnimationTime_ == CommonFields.DefaultInts)
				{
					PhaseAnimationTime_ = CommonFields.TempInts;
					PhaseAnimationTime_.AddEntriesFrom(_1, _repeated_PhaseAnimationTime_codec);
					if (PhaseAnimationTime_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PhaseAnimationTime_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PhaseAnimationTime_.AddEntriesFrom(_1, _repeated_PhaseAnimationTime_codec);
				}
				break;
			}
		}
	}
}
