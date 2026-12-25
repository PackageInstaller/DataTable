using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataActivitySceneAction : IMessage<ConfigDataActivitySceneAction>, IMessage, IEquatable<ConfigDataActivitySceneAction>, IDeepCloneable<ConfigDataActivitySceneAction>
{
	private static readonly MessageParser<ConfigDataActivitySceneAction> _parser = new MessageParser<ConfigDataActivitySceneAction>(() => new ConfigDataActivitySceneAction());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActionTypeFieldNumber = 3;

	private ActivitySceneActionType ActionType_;

	public const int Param1FieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_Param1_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> Param1_ = CommonFields.DefaultInts;

	public const int Param2FieldNumber = 5;

	private static readonly FieldCodec<string> _repeated_Param2_codec = FieldCodec.ForString(42u);

	private RepeatedField<string> Param2_ = CommonFields.DefaultStrings;

	public const int TimeElapseFieldNumber = 6;

	private int TimeElapse_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataActivitySceneAction> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataActivitySceneActionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public ActivitySceneActionType ActionType
	{
		get
		{
			return ActionType_;
		}
		set
		{
			ActionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Param1 => Param1_;

	[DebuggerNonUserCode]
	public RepeatedField<string> Param2 => Param2_;

	[DebuggerNonUserCode]
	public int TimeElapse
	{
		get
		{
			return TimeElapse_;
		}
		set
		{
			TimeElapse_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataActivitySceneAction()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataActivitySceneAction(ConfigDataActivitySceneAction p1)
		: this()
	{
		ID_ = p1.ID_;
		ActionType_ = p1.ActionType_;
		Param1_ = p1.Param1_.Clone();
		Param2_ = p1.Param2_.Clone();
		TimeElapse_ = p1.TimeElapse_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActivitySceneAction Clone()
	{
		return new ConfigDataActivitySceneAction(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataActivitySceneAction);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActivitySceneAction p1)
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
		if (ActionType != p1.ActionType)
		{
			return false;
		}
		if (!Param1_.Equals(p1.Param1_))
		{
			return false;
		}
		if (!Param2_.Equals(p1.Param2_))
		{
			return false;
		}
		if (TimeElapse != p1.TimeElapse)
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
		if (ActionType != ActivitySceneActionType.ActivitySceneActionType_None)
		{
			num ^= ActionType.GetHashCode();
		}
		num ^= Param1_.GetHashCode();
		num ^= Param2_.GetHashCode();
		if (TimeElapse != 0)
		{
			num ^= TimeElapse.GetHashCode();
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
		if (ActionType != ActivitySceneActionType.ActivitySceneActionType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ActionType);
		}
		Param1_.WriteTo(p1, _repeated_Param1_codec);
		Param2_.WriteTo(p1, _repeated_Param2_codec);
		if (TimeElapse != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(TimeElapse);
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
		if (ActionType != ActivitySceneActionType.ActivitySceneActionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActionType);
		}
		num += Param1_.CalculateSize(_repeated_Param1_codec);
		num += Param2_.CalculateSize(_repeated_Param2_codec);
		if (TimeElapse != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimeElapse);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataActivitySceneAction p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ActionType != ActivitySceneActionType.ActivitySceneActionType_None)
		{
			ActionType = p1.ActionType;
		}
		if (Param1_ == CommonFields.DefaultInts)
		{
			Param1_ = CommonFields.TempInts;
			Param1_.Add(p1.Param1_);
			if (Param1_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Param1_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Param1_.Add(p1.Param1_);
		}
		if (Param2_ == CommonFields.DefaultStrings)
		{
			Param2_ = CommonFields.TempStrings;
			Param2_.Add(p1.Param2_);
			if (Param2_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				Param2_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			Param2_.Add(p1.Param2_);
		}
		if (p1.TimeElapse != 0)
		{
			TimeElapse = p1.TimeElapse;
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
				ActionType_ = (ActivitySceneActionType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (Param1_ == CommonFields.DefaultInts)
				{
					Param1_ = CommonFields.TempInts;
					Param1_.AddEntriesFrom(p1, _repeated_Param1_codec);
					if (Param1_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Param1_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Param1_.AddEntriesFrom(p1, _repeated_Param1_codec);
				}
				break;
			case 42u:
				if (Param2_ == CommonFields.DefaultStrings)
				{
					Param2_ = CommonFields.TempStrings;
					Param2_.AddEntriesFrom(p1, _repeated_Param2_codec);
					if (Param2_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						Param2_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					Param2_.AddEntriesFrom(p1, _repeated_Param2_codec);
				}
				break;
			case 48u:
				TimeElapse = p1.ReadInt32();
				break;
			}
		}
	}
}
