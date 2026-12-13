using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterInCamp : IMessage<ConfigDataCharacterInCamp>, IMessage, IEquatable<ConfigDataCharacterInCamp>, IDeepCloneable<ConfigDataCharacterInCamp>
{
	private static readonly MessageParser<ConfigDataCharacterInCamp> _parser = new MessageParser<ConfigDataCharacterInCamp>(() => new ConfigDataCharacterInCamp());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int CharacterIDFieldNumber = 4;

	private int CharacterID_;

	public const int OperationIDsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_OperationIDs_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> OperationIDs_ = CommonFields.DefaultInts;

	public const int DefRandomDialogueIDFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_DefRandomDialogueID_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> DefRandomDialogueID_ = CommonFields.DefaultInts;

	public const int InteractActionFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_InteractAction_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> InteractAction_ = CommonFields.DefaultInts;

	public const int DialogueQuitTitleFieldNumber = 8;

	private string DialogueQuitTitle_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterInCamp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterInCampReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharacterID
	{
		get
		{
			return CharacterID_;
		}
		set
		{
			CharacterID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OperationIDs => OperationIDs_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DefRandomDialogueID => DefRandomDialogueID_;

	[DebuggerNonUserCode]
	public RepeatedField<int> InteractAction => InteractAction_;

	[DebuggerNonUserCode]
	public string DialogueQuitTitle
	{
		get
		{
			return DialogueQuitTitle_;
		}
		set
		{
			DialogueQuitTitle_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterInCamp()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterInCamp(ConfigDataCharacterInCamp _1)
		: this()
	{
		ID_ = _1.ID_;
		VersionTag_ = _1.VersionTag_;
		CharacterID_ = _1.CharacterID_;
		OperationIDs_ = _1.OperationIDs_.Clone();
		DefRandomDialogueID_ = _1.DefRandomDialogueID_.Clone();
		InteractAction_ = _1.InteractAction_.Clone();
		DialogueQuitTitle_ = _1.DialogueQuitTitle_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterInCamp Clone()
	{
		return new ConfigDataCharacterInCamp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterInCamp);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterInCamp _1)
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
		if (VersionTag != _1.VersionTag)
		{
			return false;
		}
		if (CharacterID != _1.CharacterID)
		{
			return false;
		}
		if (!OperationIDs_.Equals(_1.OperationIDs_))
		{
			return false;
		}
		if (!DefRandomDialogueID_.Equals(_1.DefRandomDialogueID_))
		{
			return false;
		}
		if (!InteractAction_.Equals(_1.InteractAction_))
		{
			return false;
		}
		if (DialogueQuitTitle != _1.DialogueQuitTitle)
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (CharacterID != 0)
		{
			num ^= CharacterID.GetHashCode();
		}
		num ^= OperationIDs_.GetHashCode();
		num ^= DefRandomDialogueID_.GetHashCode();
		num ^= InteractAction_.GetHashCode();
		if (DialogueQuitTitle.Length != 0)
		{
			num ^= DialogueQuitTitle.GetHashCode();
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
		if (VersionTag != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(VersionTag);
		}
		if (CharacterID != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CharacterID);
		}
		OperationIDs_.WriteTo(_1, _repeated_OperationIDs_codec);
		DefRandomDialogueID_.WriteTo(_1, _repeated_DefRandomDialogueID_codec);
		InteractAction_.WriteTo(_1, _repeated_InteractAction_codec);
		if (DialogueQuitTitle.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(DialogueQuitTitle);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (CharacterID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterID);
		}
		num += OperationIDs_.CalculateSize(_repeated_OperationIDs_codec);
		num += DefRandomDialogueID_.CalculateSize(_repeated_DefRandomDialogueID_codec);
		num += InteractAction_.CalculateSize(_repeated_InteractAction_codec);
		if (DialogueQuitTitle.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DialogueQuitTitle);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterInCamp _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.VersionTag != 0)
		{
			VersionTag = _1.VersionTag;
		}
		if (_1.CharacterID != 0)
		{
			CharacterID = _1.CharacterID;
		}
		if (OperationIDs_ == CommonFields.DefaultInts)
		{
			OperationIDs_ = CommonFields.TempInts;
			OperationIDs_.Add(_1.OperationIDs_);
			if (OperationIDs_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OperationIDs_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OperationIDs_.Add(_1.OperationIDs_);
		}
		if (DefRandomDialogueID_ == CommonFields.DefaultInts)
		{
			DefRandomDialogueID_ = CommonFields.TempInts;
			DefRandomDialogueID_.Add(_1.DefRandomDialogueID_);
			if (DefRandomDialogueID_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DefRandomDialogueID_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DefRandomDialogueID_.Add(_1.DefRandomDialogueID_);
		}
		if (InteractAction_ == CommonFields.DefaultInts)
		{
			InteractAction_ = CommonFields.TempInts;
			InteractAction_.Add(_1.InteractAction_);
			if (InteractAction_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InteractAction_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InteractAction_.Add(_1.InteractAction_);
		}
		if (_1.DialogueQuitTitle.Length != 0)
		{
			DialogueQuitTitle = _1.DialogueQuitTitle;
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
				VersionTag = _1.ReadInt32();
				break;
			case 32u:
				CharacterID = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (OperationIDs_ == CommonFields.DefaultInts)
				{
					OperationIDs_ = CommonFields.TempInts;
					OperationIDs_.AddEntriesFrom(_1, _repeated_OperationIDs_codec);
					if (OperationIDs_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OperationIDs_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OperationIDs_.AddEntriesFrom(_1, _repeated_OperationIDs_codec);
				}
				break;
			case 48u:
			case 50u:
				if (DefRandomDialogueID_ == CommonFields.DefaultInts)
				{
					DefRandomDialogueID_ = CommonFields.TempInts;
					DefRandomDialogueID_.AddEntriesFrom(_1, _repeated_DefRandomDialogueID_codec);
					if (DefRandomDialogueID_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DefRandomDialogueID_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DefRandomDialogueID_.AddEntriesFrom(_1, _repeated_DefRandomDialogueID_codec);
				}
				break;
			case 56u:
			case 58u:
				if (InteractAction_ == CommonFields.DefaultInts)
				{
					InteractAction_ = CommonFields.TempInts;
					InteractAction_.AddEntriesFrom(_1, _repeated_InteractAction_codec);
					if (InteractAction_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InteractAction_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InteractAction_.AddEntriesFrom(_1, _repeated_InteractAction_codec);
				}
				break;
			case 66u:
				DialogueQuitTitle = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
