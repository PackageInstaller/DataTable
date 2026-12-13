using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeSceneCustsomizeObjectInfo : IMessage<ConfigDataHomeSceneCustsomizeObjectInfo>, IMessage, IEquatable<ConfigDataHomeSceneCustsomizeObjectInfo>, IDeepCloneable<ConfigDataHomeSceneCustsomizeObjectInfo>
{
	private static readonly MessageParser<ConfigDataHomeSceneCustsomizeObjectInfo> _parser = new MessageParser<ConfigDataHomeSceneCustsomizeObjectInfo>(() => new ConfigDataHomeSceneCustsomizeObjectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ObjectTypeFieldNumber = 3;

	private HomeSceneCustsomizeObjectType ObjectType_;

	public const int ObjectModelFieldNumber = 4;

	private string ObjectModel_ = "";

	public const int ActionListFieldNumber = 5;

	private static readonly FieldCodec<string> _repeated_ActionList_codec = FieldCodec.ForString(42u);

	private RepeatedField<string> ActionList_ = CommonFields.DefaultStrings;

	public const int InteractActionListFieldNumber = 6;

	private static readonly FieldCodec<string> _repeated_InteractActionList_codec = FieldCodec.ForString(50u);

	private RepeatedField<string> InteractActionList_ = CommonFields.DefaultStrings;

	public const int ClickSoundFieldNumber = 7;

	private string ClickSound_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeSceneCustsomizeObjectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeSceneCustsomizeObjectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public HomeSceneCustsomizeObjectType ObjectType
	{
		get
		{
			return ObjectType_;
		}
		set
		{
			ObjectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ObjectModel
	{
		get
		{
			return ObjectModel_;
		}
		set
		{
			ObjectModel_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> ActionList => ActionList_;

	[DebuggerNonUserCode]
	public RepeatedField<string> InteractActionList => InteractActionList_;

	[DebuggerNonUserCode]
	public string ClickSound
	{
		get
		{
			return ClickSound_;
		}
		set
		{
			ClickSound_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeSceneCustsomizeObjectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeSceneCustsomizeObjectInfo(ConfigDataHomeSceneCustsomizeObjectInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ObjectType_ = _1.ObjectType_;
		ObjectModel_ = _1.ObjectModel_;
		ActionList_ = _1.ActionList_.Clone();
		InteractActionList_ = _1.InteractActionList_.Clone();
		ClickSound_ = _1.ClickSound_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeSceneCustsomizeObjectInfo Clone()
	{
		return new ConfigDataHomeSceneCustsomizeObjectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeSceneCustsomizeObjectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeSceneCustsomizeObjectInfo _1)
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
		if (ObjectType != _1.ObjectType)
		{
			return false;
		}
		if (ObjectModel != _1.ObjectModel)
		{
			return false;
		}
		if (!ActionList_.Equals(_1.ActionList_))
		{
			return false;
		}
		if (!InteractActionList_.Equals(_1.InteractActionList_))
		{
			return false;
		}
		if (ClickSound != _1.ClickSound)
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
		if (ObjectType != HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_None)
		{
			num ^= ObjectType.GetHashCode();
		}
		if (ObjectModel.Length != 0)
		{
			num ^= ObjectModel.GetHashCode();
		}
		num ^= ActionList_.GetHashCode();
		num ^= InteractActionList_.GetHashCode();
		if (ClickSound.Length != 0)
		{
			num ^= ClickSound.GetHashCode();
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
		if (ObjectType != HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)ObjectType);
		}
		if (ObjectModel.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(ObjectModel);
		}
		ActionList_.WriteTo(_1, _repeated_ActionList_codec);
		InteractActionList_.WriteTo(_1, _repeated_InteractActionList_codec);
		if (ClickSound.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(ClickSound);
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
		if (ObjectType != HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ObjectType);
		}
		if (ObjectModel.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ObjectModel);
		}
		num += ActionList_.CalculateSize(_repeated_ActionList_codec);
		num += InteractActionList_.CalculateSize(_repeated_InteractActionList_codec);
		if (ClickSound.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ClickSound);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeSceneCustsomizeObjectInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ObjectType != HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_None)
		{
			ObjectType = _1.ObjectType;
		}
		if (_1.ObjectModel.Length != 0)
		{
			ObjectModel = _1.ObjectModel;
		}
		if (ActionList_ == CommonFields.DefaultStrings)
		{
			ActionList_ = CommonFields.TempStrings;
			ActionList_.Add(_1.ActionList_);
			if (ActionList_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				ActionList_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			ActionList_.Add(_1.ActionList_);
		}
		if (InteractActionList_ == CommonFields.DefaultStrings)
		{
			InteractActionList_ = CommonFields.TempStrings;
			InteractActionList_.Add(_1.InteractActionList_);
			if (InteractActionList_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				InteractActionList_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			InteractActionList_.Add(_1.InteractActionList_);
		}
		if (_1.ClickSound.Length != 0)
		{
			ClickSound = _1.ClickSound;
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
				ObjectType_ = (HomeSceneCustsomizeObjectType)_1.ReadEnum();
				break;
			case 34u:
				ObjectModel = string.Intern(_1.ReadString());
				break;
			case 42u:
				if (ActionList_ == CommonFields.DefaultStrings)
				{
					ActionList_ = CommonFields.TempStrings;
					ActionList_.AddEntriesFrom(_1, _repeated_ActionList_codec);
					if (ActionList_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						ActionList_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					ActionList_.AddEntriesFrom(_1, _repeated_ActionList_codec);
				}
				break;
			case 50u:
				if (InteractActionList_ == CommonFields.DefaultStrings)
				{
					InteractActionList_ = CommonFields.TempStrings;
					InteractActionList_.AddEntriesFrom(_1, _repeated_InteractActionList_codec);
					if (InteractActionList_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						InteractActionList_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					InteractActionList_.AddEntriesFrom(_1, _repeated_InteractActionList_codec);
				}
				break;
			case 58u:
				ClickSound = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
