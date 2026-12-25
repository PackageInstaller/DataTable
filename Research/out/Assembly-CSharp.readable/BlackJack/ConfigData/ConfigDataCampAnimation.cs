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
	public ConfigDataCampAnimation(ConfigDataCampAnimation p1)
		: this()
	{
		ID_ = p1.ID_;
		Name_ = p1.Name_;
		PhaseAnimation_ = p1.PhaseAnimation_.Clone();
		PhaseAnimationTime_ = p1.PhaseAnimationTime_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCampAnimation Clone()
	{
		return new ConfigDataCampAnimation(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCampAnimation);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCampAnimation p1)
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
		if (!PhaseAnimation_.Equals(p1.PhaseAnimation_))
		{
			return false;
		}
		if (!PhaseAnimationTime_.Equals(p1.PhaseAnimationTime_))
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
		PhaseAnimation_.WriteTo(p1, _repeated_PhaseAnimation_codec);
		PhaseAnimationTime_.WriteTo(p1, _repeated_PhaseAnimationTime_codec);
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
		num += PhaseAnimation_.CalculateSize(_repeated_PhaseAnimation_codec);
		num += PhaseAnimationTime_.CalculateSize(_repeated_PhaseAnimationTime_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCampAnimation p1)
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
		if (PhaseAnimation_ == CommonFields.DefaultStrings)
		{
			PhaseAnimation_ = CommonFields.TempStrings;
			PhaseAnimation_.Add(p1.PhaseAnimation_);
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
			PhaseAnimation_.Add(p1.PhaseAnimation_);
		}
		if (PhaseAnimationTime_ == CommonFields.DefaultInts)
		{
			PhaseAnimationTime_ = CommonFields.TempInts;
			PhaseAnimationTime_.Add(p1.PhaseAnimationTime_);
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
			PhaseAnimationTime_.Add(p1.PhaseAnimationTime_);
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
				if (PhaseAnimation_ == CommonFields.DefaultStrings)
				{
					PhaseAnimation_ = CommonFields.TempStrings;
					PhaseAnimation_.AddEntriesFrom(p1, _repeated_PhaseAnimation_codec);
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
					PhaseAnimation_.AddEntriesFrom(p1, _repeated_PhaseAnimation_codec);
				}
				break;
			case 40u:
			case 42u:
				if (PhaseAnimationTime_ == CommonFields.DefaultInts)
				{
					PhaseAnimationTime_ = CommonFields.TempInts;
					PhaseAnimationTime_.AddEntriesFrom(p1, _repeated_PhaseAnimationTime_codec);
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
					PhaseAnimationTime_.AddEntriesFrom(p1, _repeated_PhaseAnimationTime_codec);
				}
				break;
			}
		}
	}
}
