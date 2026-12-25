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

	public string Text => ConfigDataUtils._0024Shb(TextStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMountainDialogEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainDialogEventInfo(ConfigDataMountainDialogEventInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Type_ = p1.Type_;
		Weight_ = p1.Weight_;
		Group_ = p1.Group_;
		Dialogs_ = p1.Dialogs_.Clone();
		ModelId_ = p1.ModelId_;
		TextStrKey_ = p1.TextStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainDialogEventInfo Clone()
	{
		return new ConfigDataMountainDialogEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMountainDialogEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMountainDialogEventInfo p1)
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
		if (Type != p1.Type)
		{
			return false;
		}
		if (Weight != p1.Weight)
		{
			return false;
		}
		if (Group != p1.Group)
		{
			return false;
		}
		if (!Dialogs_.Equals(p1.Dialogs_))
		{
			return false;
		}
		if (ModelId != p1.ModelId)
		{
			return false;
		}
		if (TextStrKey != p1.TextStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Type != MountainEventNodeType.MountainEventNodeType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Type);
		}
		if (Weight != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Weight);
		}
		if (Group != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Group);
		}
		Dialogs_.WriteTo(p1, _repeated_Dialogs_codec);
		if (ModelId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(ModelId);
		}
		if (TextStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(TextStrKey);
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
	public void MergeFrom(ConfigDataMountainDialogEventInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Type != MountainEventNodeType.MountainEventNodeType_Unknow)
		{
			Type = p1.Type;
		}
		if (p1.Weight != 0)
		{
			Weight = p1.Weight;
		}
		if (p1.Group != 0)
		{
			Group = p1.Group;
		}
		if (Dialogs_ == CommonFields.DefaultMountainDialogInfos)
		{
			Dialogs_ = CommonFields.TempMountainDialogInfos;
			Dialogs_.Add(p1.Dialogs_);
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
			Dialogs_.Add(p1.Dialogs_);
		}
		if (p1.ModelId != 0)
		{
			ModelId = p1.ModelId;
		}
		if (p1.TextStrKey.Length != 0)
		{
			TextStrKey = p1.TextStrKey;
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
				Type_ = (MountainEventNodeType)p1.ReadEnum();
				break;
			case 32u:
				Weight = p1.ReadInt32();
				break;
			case 40u:
				Group = p1.ReadInt32();
				break;
			case 50u:
				if (Dialogs_ == CommonFields.DefaultMountainDialogInfos)
				{
					Dialogs_ = CommonFields.TempMountainDialogInfos;
					Dialogs_.AddEntriesFrom(p1, _repeated_Dialogs_codec);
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
					Dialogs_.AddEntriesFrom(p1, _repeated_Dialogs_codec);
				}
				break;
			case 56u:
				ModelId = p1.ReadInt32();
				break;
			case 66u:
				TextStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
