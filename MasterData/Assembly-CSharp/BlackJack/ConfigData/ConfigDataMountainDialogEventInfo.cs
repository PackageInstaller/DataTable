using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMountainDialogEventInfo : IMessage<ConfigDataMountainDialogEventInfo>, IMessage, IEquatable<ConfigDataMountainDialogEventInfo>, IDeepCloneable<ConfigDataMountainDialogEventInfo>
{
	private static readonly MessageParser<ConfigDataMountainDialogEventInfo> _parser = new MessageParser<ConfigDataMountainDialogEventInfo>(() => new ConfigDataMountainDialogEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private MountainEventNodeType Type_;

	public const int WeightFieldNumber = 4;

	private int Weight_;

	public const int GroupFieldNumber = 5;

	private int Group_;

	public const int DialogsFieldNumber = 6;

	private static readonly FieldCodec<MountainDialogInfo> _repeated_Dialogs_codec = FieldCodec.ForMessage(50u, MountainDialogInfo.Parser);

	private RepeatedField<MountainDialogInfo> Dialogs_ = CommonFields.DefaultMountainDialogInfos;

	public const int ModelIdFieldNumber = 7;

	private int ModelId_;

	public const int TextStrKeyFieldNumber = 8;

	private string TextStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMountainDialogEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMountainDialogEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MountainEventNodeType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Weight
	{
		get
		{
			return Weight_;
		}
		set
		{
			Weight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Group
	{
		get
		{
			return Group_;
		}
		set
		{
			Group_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<MountainDialogInfo> Dialogs => Dialogs_;

	[DebuggerNonUserCode]
	public int ModelId
	{
		get
		{
			return ModelId_;
		}
		set
		{
			ModelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string TextStrKey
	{
		get
		{
			return TextStrKey_;
		}
		set
		{
			TextStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Text => ConfigDataUtils._0024kGb(TextStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMountainDialogEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainDialogEventInfo(ConfigDataMountainDialogEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Type_ = _1.Type_;
		Weight_ = _1.Weight_;
		Group_ = _1.Group_;
		Dialogs_ = _1.Dialogs_.Clone();
		ModelId_ = _1.ModelId_;
		TextStrKey_ = _1.TextStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainDialogEventInfo Clone()
	{
		return new ConfigDataMountainDialogEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMountainDialogEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMountainDialogEventInfo _1)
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
		if (Type != _1.Type)
		{
			return false;
		}
		if (Weight != _1.Weight)
		{
			return false;
		}
		if (Group != _1.Group)
		{
			return false;
		}
		if (!Dialogs_.Equals(_1.Dialogs_))
		{
			return false;
		}
		if (ModelId != _1.ModelId)
		{
			return false;
		}
		if (TextStrKey != _1.TextStrKey)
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
		if (Type != MountainEventNodeType.MountainEventNodeType_Unknow)
		{
			num ^= Type.GetHashCode();
		}
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
		}
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
		}
		num ^= Dialogs_.GetHashCode();
		if (ModelId != 0)
		{
			num ^= ModelId.GetHashCode();
		}
		if (TextStrKey.Length != 0)
		{
			num ^= TextStrKey.GetHashCode();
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
		if (Type != MountainEventNodeType.MountainEventNodeType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Type);
		}
		if (Weight != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Weight);
		}
		if (Group != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Group);
		}
		Dialogs_.WriteTo(_1, _repeated_Dialogs_codec);
		if (ModelId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(ModelId);
		}
		if (TextStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(TextStrKey);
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
		if (Type != MountainEventNodeType.MountainEventNodeType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Weight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		num += Dialogs_.CalculateSize(_repeated_Dialogs_codec);
		if (ModelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModelId);
		}
		if (TextStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TextStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMountainDialogEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Type != MountainEventNodeType.MountainEventNodeType_Unknow)
		{
			Type = _1.Type;
		}
		if (_1.Weight != 0)
		{
			Weight = _1.Weight;
		}
		if (_1.Group != 0)
		{
			Group = _1.Group;
		}
		if (Dialogs_ == CommonFields.DefaultMountainDialogInfos)
		{
			Dialogs_ = CommonFields.TempMountainDialogInfos;
			Dialogs_.Add(_1.Dialogs_);
			if (Dialogs_.Count != 0)
			{
				CommonFields.TempMountainDialogInfos = new RepeatedField<MountainDialogInfo>();
			}
			else
			{
				Dialogs_ = CommonFields.DefaultMountainDialogInfos;
			}
		}
		else
		{
			Dialogs_.Add(_1.Dialogs_);
		}
		if (_1.ModelId != 0)
		{
			ModelId = _1.ModelId;
		}
		if (_1.TextStrKey.Length != 0)
		{
			TextStrKey = _1.TextStrKey;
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
				Type_ = (MountainEventNodeType)_1.ReadEnum();
				break;
			case 32u:
				Weight = _1.ReadInt32();
				break;
			case 40u:
				Group = _1.ReadInt32();
				break;
			case 50u:
				if (Dialogs_ == CommonFields.DefaultMountainDialogInfos)
				{
					Dialogs_ = CommonFields.TempMountainDialogInfos;
					Dialogs_.AddEntriesFrom(_1, _repeated_Dialogs_codec);
					if (Dialogs_.Count != 0)
					{
						CommonFields.TempMountainDialogInfos = new RepeatedField<MountainDialogInfo>();
					}
					else
					{
						Dialogs_ = CommonFields.DefaultMountainDialogInfos;
					}
				}
				else
				{
					Dialogs_.AddEntriesFrom(_1, _repeated_Dialogs_codec);
				}
				break;
			case 56u:
				ModelId = _1.ReadInt32();
				break;
			case 66u:
				TextStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
