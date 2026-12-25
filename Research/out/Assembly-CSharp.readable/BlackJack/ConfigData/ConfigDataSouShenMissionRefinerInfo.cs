using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenMissionRefinerInfo : IMessage<ConfigDataSouShenMissionRefinerInfo>, IMessage, IEquatable<ConfigDataSouShenMissionRefinerInfo>, IDeepCloneable<ConfigDataSouShenMissionRefinerInfo>
{
	private static readonly MessageParser<ConfigDataSouShenMissionRefinerInfo> _parser = new MessageParser<ConfigDataSouShenMissionRefinerInfo>(() => new ConfigDataSouShenMissionRefinerInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NPCCharIdFieldNumber = 3;

	private int NPCCharId_;

	public const int DefaultActionListFieldNumber = 4;

	private static readonly FieldCodec<string> _repeated_DefaultActionList_codec = FieldCodec.ForString(34u);

	private RepeatedField<string> DefaultActionList_ = CommonFields.DefaultStrings;

	public const int UnlockCondsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_UnlockConds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> UnlockConds_ = CommonFields.DefaultInts;

	public const int DialogueIdFieldNumber = 6;

	private int DialogueId_;

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	public const int DescriptionStrKeyFieldNumber = 8;

	private string DescriptionStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenMissionRefinerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenMissionRefinerInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NPCCharId
	{
		get
		{
			return NPCCharId_;
		}
		set
		{
			NPCCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> DefaultActionList => DefaultActionList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockConds => UnlockConds_;

	[DebuggerNonUserCode]
	public int DialogueId
	{
		get
		{
			return DialogueId_;
		}
		set
		{
			DialogueId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024Shb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSouShenMissionRefinerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenMissionRefinerInfo(ConfigDataSouShenMissionRefinerInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NPCCharId_ = p1.NPCCharId_;
		DefaultActionList_ = p1.DefaultActionList_.Clone();
		UnlockConds_ = p1.UnlockConds_.Clone();
		DialogueId_ = p1.DialogueId_;
		NameStrKey_ = p1.NameStrKey_;
		DescriptionStrKey_ = p1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenMissionRefinerInfo Clone()
	{
		return new ConfigDataSouShenMissionRefinerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenMissionRefinerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenMissionRefinerInfo p1)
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
		if (NPCCharId != p1.NPCCharId)
		{
			return false;
		}
		if (!DefaultActionList_.Equals(p1.DefaultActionList_))
		{
			return false;
		}
		if (!UnlockConds_.Equals(p1.UnlockConds_))
		{
			return false;
		}
		if (DialogueId != p1.DialogueId)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescriptionStrKey != p1.DescriptionStrKey)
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
		if (NPCCharId != 0)
		{
			num ^= NPCCharId.GetHashCode();
		}
		num ^= DefaultActionList_.GetHashCode();
		num ^= UnlockConds_.GetHashCode();
		if (DialogueId != 0)
		{
			num ^= DialogueId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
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
		if (NPCCharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NPCCharId);
		}
		DefaultActionList_.WriteTo(p1, _repeated_DefaultActionList_codec);
		UnlockConds_.WriteTo(p1, _repeated_UnlockConds_codec);
		if (DialogueId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DialogueId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(DescriptionStrKey);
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
		if (NPCCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NPCCharId);
		}
		num += DefaultActionList_.CalculateSize(_repeated_DefaultActionList_codec);
		num += UnlockConds_.CalculateSize(_repeated_UnlockConds_codec);
		if (DialogueId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogueId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenMissionRefinerInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.NPCCharId != 0)
		{
			NPCCharId = p1.NPCCharId;
		}
		if (DefaultActionList_ == CommonFields.DefaultStrings)
		{
			DefaultActionList_ = CommonFields.TempStrings;
			DefaultActionList_.Add(p1.DefaultActionList_);
			if (DefaultActionList_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				DefaultActionList_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			DefaultActionList_.Add(p1.DefaultActionList_);
		}
		if (UnlockConds_ == CommonFields.DefaultInts)
		{
			UnlockConds_ = CommonFields.TempInts;
			UnlockConds_.Add(p1.UnlockConds_);
			if (UnlockConds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnlockConds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnlockConds_.Add(p1.UnlockConds_);
		}
		if (p1.DialogueId != 0)
		{
			DialogueId = p1.DialogueId;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = p1.DescriptionStrKey;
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
				NPCCharId = p1.ReadInt32();
				break;
			case 34u:
				if (DefaultActionList_ == CommonFields.DefaultStrings)
				{
					DefaultActionList_ = CommonFields.TempStrings;
					DefaultActionList_.AddEntriesFrom(p1, _repeated_DefaultActionList_codec);
					if (DefaultActionList_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						DefaultActionList_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					DefaultActionList_.AddEntriesFrom(p1, _repeated_DefaultActionList_codec);
				}
				break;
			case 40u:
			case 42u:
				if (UnlockConds_ == CommonFields.DefaultInts)
				{
					UnlockConds_ = CommonFields.TempInts;
					UnlockConds_.AddEntriesFrom(p1, _repeated_UnlockConds_codec);
					if (UnlockConds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnlockConds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnlockConds_.AddEntriesFrom(p1, _repeated_UnlockConds_codec);
				}
				break;
			case 48u:
				DialogueId = p1.ReadInt32();
				break;
			case 58u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				DescriptionStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
