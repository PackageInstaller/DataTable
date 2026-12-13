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
	public ConfigDataActivitySceneAction(ConfigDataActivitySceneAction _1)
		: this()
	{
		ID_ = _1.ID_;
		ActionType_ = _1.ActionType_;
		Param1_ = _1.Param1_.Clone();
		Param2_ = _1.Param2_.Clone();
		TimeElapse_ = _1.TimeElapse_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActivitySceneAction Clone()
	{
		return new ConfigDataActivitySceneAction(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataActivitySceneAction);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActivitySceneAction _1)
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
		if (ActionType != _1.ActionType)
		{
			return false;
		}
		if (!Param1_.Equals(_1.Param1_))
		{
			return false;
		}
		if (!Param2_.Equals(_1.Param2_))
		{
			return false;
		}
		if (TimeElapse != _1.TimeElapse)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ActionType != ActivitySceneActionType.ActivitySceneActionType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)ActionType);
		}
		Param1_.WriteTo(_1, _repeated_Param1_codec);
		Param2_.WriteTo(_1, _repeated_Param2_codec);
		if (TimeElapse != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(TimeElapse);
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
	public void MergeFrom(ConfigDataActivitySceneAction _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ActionType != ActivitySceneActionType.ActivitySceneActionType_None)
		{
			ActionType = _1.ActionType;
		}
		if (Param1_ == CommonFields.DefaultInts)
		{
			Param1_ = CommonFields.TempInts;
			Param1_.Add(_1.Param1_);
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
			Param1_.Add(_1.Param1_);
		}
		if (Param2_ == CommonFields.DefaultStrings)
		{
			Param2_ = CommonFields.TempStrings;
			Param2_.Add(_1.Param2_);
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
			Param2_.Add(_1.Param2_);
		}
		if (_1.TimeElapse != 0)
		{
			TimeElapse = _1.TimeElapse;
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
				ActionType_ = (ActivitySceneActionType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (Param1_ == CommonFields.DefaultInts)
				{
					Param1_ = CommonFields.TempInts;
					Param1_.AddEntriesFrom(_1, _repeated_Param1_codec);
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
					Param1_.AddEntriesFrom(_1, _repeated_Param1_codec);
				}
				break;
			case 42u:
				if (Param2_ == CommonFields.DefaultStrings)
				{
					Param2_ = CommonFields.TempStrings;
					Param2_.AddEntriesFrom(_1, _repeated_Param2_codec);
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
					Param2_.AddEntriesFrom(_1, _repeated_Param2_codec);
				}
				break;
			case 48u:
				TimeElapse = _1.ReadInt32();
				break;
			}
		}
	}
}
