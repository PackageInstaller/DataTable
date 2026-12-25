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
	public ConfigDataHomeSceneCustsomizeObjectInfo(ConfigDataHomeSceneCustsomizeObjectInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ObjectType_ = p1.ObjectType_;
		ObjectModel_ = p1.ObjectModel_;
		ActionList_ = p1.ActionList_.Clone();
		InteractActionList_ = p1.InteractActionList_.Clone();
		ClickSound_ = p1.ClickSound_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeSceneCustsomizeObjectInfo Clone()
	{
		return new ConfigDataHomeSceneCustsomizeObjectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeSceneCustsomizeObjectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeSceneCustsomizeObjectInfo p1)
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
		if (ObjectType != p1.ObjectType)
		{
			return false;
		}
		if (ObjectModel != p1.ObjectModel)
		{
			return false;
		}
		if (!ActionList_.Equals(p1.ActionList_))
		{
			return false;
		}
		if (!InteractActionList_.Equals(p1.InteractActionList_))
		{
			return false;
		}
		if (ClickSound != p1.ClickSound)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (ObjectType != HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)ObjectType);
		}
		if (ObjectModel.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(ObjectModel);
		}
		ActionList_.WriteTo(p1, _repeated_ActionList_codec);
		InteractActionList_.WriteTo(p1, _repeated_InteractActionList_codec);
		if (ClickSound.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(ClickSound);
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
	public void MergeFrom(ConfigDataHomeSceneCustsomizeObjectInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ObjectType != HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_None)
		{
			ObjectType = p1.ObjectType;
		}
		if (p1.ObjectModel.Length != 0)
		{
			ObjectModel = p1.ObjectModel;
		}
		if (ActionList_ == CommonFields.DefaultStrings)
		{
			ActionList_ = CommonFields.TempStrings;
			ActionList_.Add(p1.ActionList_);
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
			ActionList_.Add(p1.ActionList_);
		}
		if (InteractActionList_ == CommonFields.DefaultStrings)
		{
			InteractActionList_ = CommonFields.TempStrings;
			InteractActionList_.Add(p1.InteractActionList_);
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
			InteractActionList_.Add(p1.InteractActionList_);
		}
		if (p1.ClickSound.Length != 0)
		{
			ClickSound = p1.ClickSound;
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
				ObjectType_ = (HomeSceneCustsomizeObjectType)p1.ReadEnum();
				break;
			case 34u:
				ObjectModel = string.Intern(p1.ReadString());
				break;
			case 42u:
				if (ActionList_ == CommonFields.DefaultStrings)
				{
					ActionList_ = CommonFields.TempStrings;
					ActionList_.AddEntriesFrom(p1, _repeated_ActionList_codec);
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
					ActionList_.AddEntriesFrom(p1, _repeated_ActionList_codec);
				}
				break;
			case 50u:
				if (InteractActionList_ == CommonFields.DefaultStrings)
				{
					InteractActionList_ = CommonFields.TempStrings;
					InteractActionList_.AddEntriesFrom(p1, _repeated_InteractActionList_codec);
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
					InteractActionList_.AddEntriesFrom(p1, _repeated_InteractActionList_codec);
				}
				break;
			case 58u:
				ClickSound = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
