using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDialogueShowTypeGroup : IMessage<ConfigDataDialogueShowTypeGroup>, IMessage, IEquatable<ConfigDataDialogueShowTypeGroup>, IDeepCloneable<ConfigDataDialogueShowTypeGroup>
{
	private static readonly MessageParser<ConfigDataDialogueShowTypeGroup> _parser = new MessageParser<ConfigDataDialogueShowTypeGroup>(() => new ConfigDataDialogueShowTypeGroup());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ContainTypesFieldNumber = 3;

	private static readonly FieldCodec<DialogueShowTypeEnum> _repeated_ContainTypes_codec = FieldCodec.ForEnum(26u, (DialogueShowTypeEnum result) => (int)result, (int result) => (DialogueShowTypeEnum)result);

	private RepeatedField<DialogueShowTypeEnum> ContainTypes_ = CommonFields.DefaultDialogueShowTypeEnums;

	public const int TalkHideFieldNumber = 4;

	private bool TalkHide_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDialogueShowTypeGroup> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDialogueShowTypeGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<DialogueShowTypeEnum> ContainTypes => ContainTypes_;

	[DebuggerNonUserCode]
	public bool TalkHide
	{
		get
		{
			return TalkHide_;
		}
		set
		{
			TalkHide_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogueShowTypeGroup()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogueShowTypeGroup(ConfigDataDialogueShowTypeGroup _1)
		: this()
	{
		ID_ = _1.ID_;
		ContainTypes_ = _1.ContainTypes_.Clone();
		TalkHide_ = _1.TalkHide_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDialogueShowTypeGroup Clone()
	{
		return new ConfigDataDialogueShowTypeGroup(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDialogueShowTypeGroup);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDialogueShowTypeGroup _1)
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
		if (!ContainTypes_.Equals(_1.ContainTypes_))
		{
			return false;
		}
		if (TalkHide != _1.TalkHide)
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
		num ^= ContainTypes_.GetHashCode();
		if (TalkHide)
		{
			num ^= TalkHide.GetHashCode();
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
		ContainTypes_.WriteTo(_1, _repeated_ContainTypes_codec);
		if (TalkHide)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(TalkHide);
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
		num += ContainTypes_.CalculateSize(_repeated_ContainTypes_codec);
		if (TalkHide)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDialogueShowTypeGroup _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (ContainTypes_ == CommonFields.DefaultDialogueShowTypeEnums)
		{
			ContainTypes_ = CommonFields.TempDialogueShowTypeEnums;
			ContainTypes_.Add(_1.ContainTypes_);
			if (ContainTypes_.Count != 0)
			{
				CommonFields.TempDialogueShowTypeEnums = new RepeatedField<DialogueShowTypeEnum>();
			}
			else
			{
				ContainTypes_ = CommonFields.DefaultDialogueShowTypeEnums;
			}
		}
		else
		{
			ContainTypes_.Add(_1.ContainTypes_);
		}
		if (_1.TalkHide)
		{
			TalkHide = _1.TalkHide;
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
			case 26u:
				if (ContainTypes_ == CommonFields.DefaultDialogueShowTypeEnums)
				{
					ContainTypes_ = CommonFields.TempDialogueShowTypeEnums;
					ContainTypes_.AddEntriesFrom(_1, _repeated_ContainTypes_codec);
					if (ContainTypes_.Count != 0)
					{
						CommonFields.TempDialogueShowTypeEnums = new RepeatedField<DialogueShowTypeEnum>();
					}
					else
					{
						ContainTypes_ = CommonFields.DefaultDialogueShowTypeEnums;
					}
				}
				else
				{
					ContainTypes_.AddEntriesFrom(_1, _repeated_ContainTypes_codec);
				}
				break;
			case 32u:
				TalkHide = _1.ReadBool();
				break;
			}
		}
	}
}
