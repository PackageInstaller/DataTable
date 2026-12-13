using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataYunShanPuzzleInfo : IMessage<ConfigDataYunShanPuzzleInfo>, IMessage, IEquatable<ConfigDataYunShanPuzzleInfo>, IDeepCloneable<ConfigDataYunShanPuzzleInfo>
{
	private static readonly MessageParser<ConfigDataYunShanPuzzleInfo> _parser = new MessageParser<ConfigDataYunShanPuzzleInfo>(() => new ConfigDataYunShanPuzzleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int CharIdFieldNumber = 4;

	private int CharId_;

	public const int PreDialogIdFieldNumber = 5;

	private int PreDialogId_;

	public const int SuccessDialogIdFieldNumber = 6;

	private int SuccessDialogId_;

	public const int FailDialogIdFieldNumber = 7;

	private int FailDialogId_;

	public const int OptionListFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_OptionList_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> OptionList_ = CommonFields.DefaultInts;

	public const int SuccessOptionIdFieldNumber = 9;

	private int SuccessOptionId_;

	public const int PuzzleWordsStrKeyFieldNumber = 10;

	private string PuzzleWordsStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataYunShanPuzzleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataYunShanPuzzleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PreDialogId
	{
		get
		{
			return PreDialogId_;
		}
		set
		{
			PreDialogId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SuccessDialogId
	{
		get
		{
			return SuccessDialogId_;
		}
		set
		{
			SuccessDialogId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FailDialogId
	{
		get
		{
			return FailDialogId_;
		}
		set
		{
			FailDialogId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OptionList => OptionList_;

	[DebuggerNonUserCode]
	public int SuccessOptionId
	{
		get
		{
			return SuccessOptionId_;
		}
		set
		{
			SuccessOptionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PuzzleWordsStrKey
	{
		get
		{
			return PuzzleWordsStrKey_;
		}
		set
		{
			PuzzleWordsStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string PuzzleWords => ConfigDataUtils._0024MGb(PuzzleWordsStrKey);

	[DebuggerNonUserCode]
	public ConfigDataYunShanPuzzleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanPuzzleInfo(ConfigDataYunShanPuzzleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		VersionTag_ = _1.VersionTag_;
		CharId_ = _1.CharId_;
		PreDialogId_ = _1.PreDialogId_;
		SuccessDialogId_ = _1.SuccessDialogId_;
		FailDialogId_ = _1.FailDialogId_;
		OptionList_ = _1.OptionList_.Clone();
		SuccessOptionId_ = _1.SuccessOptionId_;
		PuzzleWordsStrKey_ = _1.PuzzleWordsStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataYunShanPuzzleInfo Clone()
	{
		return new ConfigDataYunShanPuzzleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataYunShanPuzzleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataYunShanPuzzleInfo _1)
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
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (PreDialogId != _1.PreDialogId)
		{
			return false;
		}
		if (SuccessDialogId != _1.SuccessDialogId)
		{
			return false;
		}
		if (FailDialogId != _1.FailDialogId)
		{
			return false;
		}
		if (!OptionList_.Equals(_1.OptionList_))
		{
			return false;
		}
		if (SuccessOptionId != _1.SuccessOptionId)
		{
			return false;
		}
		if (PuzzleWordsStrKey != _1.PuzzleWordsStrKey)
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (PreDialogId != 0)
		{
			num ^= PreDialogId.GetHashCode();
		}
		if (SuccessDialogId != 0)
		{
			num ^= SuccessDialogId.GetHashCode();
		}
		if (FailDialogId != 0)
		{
			num ^= FailDialogId.GetHashCode();
		}
		num ^= OptionList_.GetHashCode();
		if (SuccessOptionId != 0)
		{
			num ^= SuccessOptionId.GetHashCode();
		}
		if (PuzzleWordsStrKey.Length != 0)
		{
			num ^= PuzzleWordsStrKey.GetHashCode();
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
		if (CharId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CharId);
		}
		if (PreDialogId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PreDialogId);
		}
		if (SuccessDialogId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(SuccessDialogId);
		}
		if (FailDialogId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(FailDialogId);
		}
		OptionList_.WriteTo(_1, _repeated_OptionList_codec);
		if (SuccessOptionId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(SuccessOptionId);
		}
		if (PuzzleWordsStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(PuzzleWordsStrKey);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (PreDialogId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreDialogId);
		}
		if (SuccessDialogId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SuccessDialogId);
		}
		if (FailDialogId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FailDialogId);
		}
		num += OptionList_.CalculateSize(_repeated_OptionList_codec);
		if (SuccessOptionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SuccessOptionId);
		}
		if (PuzzleWordsStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PuzzleWordsStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataYunShanPuzzleInfo _1)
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
		if (_1.CharId != 0)
		{
			CharId = _1.CharId;
		}
		if (_1.PreDialogId != 0)
		{
			PreDialogId = _1.PreDialogId;
		}
		if (_1.SuccessDialogId != 0)
		{
			SuccessDialogId = _1.SuccessDialogId;
		}
		if (_1.FailDialogId != 0)
		{
			FailDialogId = _1.FailDialogId;
		}
		if (OptionList_ == CommonFields.DefaultInts)
		{
			OptionList_ = CommonFields.TempInts;
			OptionList_.Add(_1.OptionList_);
			if (OptionList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OptionList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OptionList_.Add(_1.OptionList_);
		}
		if (_1.SuccessOptionId != 0)
		{
			SuccessOptionId = _1.SuccessOptionId;
		}
		if (_1.PuzzleWordsStrKey.Length != 0)
		{
			PuzzleWordsStrKey = _1.PuzzleWordsStrKey;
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
				CharId = _1.ReadInt32();
				break;
			case 40u:
				PreDialogId = _1.ReadInt32();
				break;
			case 48u:
				SuccessDialogId = _1.ReadInt32();
				break;
			case 56u:
				FailDialogId = _1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (OptionList_ == CommonFields.DefaultInts)
				{
					OptionList_ = CommonFields.TempInts;
					OptionList_.AddEntriesFrom(_1, _repeated_OptionList_codec);
					if (OptionList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OptionList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OptionList_.AddEntriesFrom(_1, _repeated_OptionList_codec);
				}
				break;
			case 72u:
				SuccessOptionId = _1.ReadInt32();
				break;
			case 82u:
				PuzzleWordsStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
