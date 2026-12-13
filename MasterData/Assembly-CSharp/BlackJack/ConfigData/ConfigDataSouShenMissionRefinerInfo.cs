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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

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

	public string Description => ConfigDataUtils._0024kGb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSouShenMissionRefinerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenMissionRefinerInfo(ConfigDataSouShenMissionRefinerInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NPCCharId_ = _1.NPCCharId_;
		DefaultActionList_ = _1.DefaultActionList_.Clone();
		UnlockConds_ = _1.UnlockConds_.Clone();
		DialogueId_ = _1.DialogueId_;
		NameStrKey_ = _1.NameStrKey_;
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenMissionRefinerInfo Clone()
	{
		return new ConfigDataSouShenMissionRefinerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenMissionRefinerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenMissionRefinerInfo _1)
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
		if (NPCCharId != _1.NPCCharId)
		{
			return false;
		}
		if (!DefaultActionList_.Equals(_1.DefaultActionList_))
		{
			return false;
		}
		if (!UnlockConds_.Equals(_1.UnlockConds_))
		{
			return false;
		}
		if (DialogueId != _1.DialogueId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescriptionStrKey != _1.DescriptionStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (NPCCharId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(NPCCharId);
		}
		DefaultActionList_.WriteTo(_1, _repeated_DefaultActionList_codec);
		UnlockConds_.WriteTo(_1, _repeated_UnlockConds_codec);
		if (DialogueId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DialogueId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(DescriptionStrKey);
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
	public void MergeFrom(ConfigDataSouShenMissionRefinerInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.NPCCharId != 0)
		{
			NPCCharId = _1.NPCCharId;
		}
		if (DefaultActionList_ == CommonFields.DefaultStrings)
		{
			DefaultActionList_ = CommonFields.TempStrings;
			DefaultActionList_.Add(_1.DefaultActionList_);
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
			DefaultActionList_.Add(_1.DefaultActionList_);
		}
		if (UnlockConds_ == CommonFields.DefaultInts)
		{
			UnlockConds_ = CommonFields.TempInts;
			UnlockConds_.Add(_1.UnlockConds_);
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
			UnlockConds_.Add(_1.UnlockConds_);
		}
		if (_1.DialogueId != 0)
		{
			DialogueId = _1.DialogueId;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = _1.DescriptionStrKey;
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
				NPCCharId = _1.ReadInt32();
				break;
			case 34u:
				if (DefaultActionList_ == CommonFields.DefaultStrings)
				{
					DefaultActionList_ = CommonFields.TempStrings;
					DefaultActionList_.AddEntriesFrom(_1, _repeated_DefaultActionList_codec);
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
					DefaultActionList_.AddEntriesFrom(_1, _repeated_DefaultActionList_codec);
				}
				break;
			case 40u:
			case 42u:
				if (UnlockConds_ == CommonFields.DefaultInts)
				{
					UnlockConds_ = CommonFields.TempInts;
					UnlockConds_.AddEntriesFrom(_1, _repeated_UnlockConds_codec);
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
					UnlockConds_.AddEntriesFrom(_1, _repeated_UnlockConds_codec);
				}
				break;
			case 48u:
				DialogueId = _1.ReadInt32();
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
