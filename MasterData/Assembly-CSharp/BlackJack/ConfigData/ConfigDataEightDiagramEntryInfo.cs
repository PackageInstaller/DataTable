using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataEightDiagramEntryInfo : IMessage<ConfigDataEightDiagramEntryInfo>, IMessage, IEquatable<ConfigDataEightDiagramEntryInfo>, IDeepCloneable<ConfigDataEightDiagramEntryInfo>
{
	private static readonly MessageParser<ConfigDataEightDiagramEntryInfo> _parser = new MessageParser<ConfigDataEightDiagramEntryInfo>(() => new ConfigDataEightDiagramEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityIdFieldNumber = 3;

	private int ActivityId_;

	public const int AssistListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_AssistList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> AssistList_ = CommonFields.DefaultInts;

	public const int LevelListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_LevelList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> LevelList_ = CommonFields.DefaultInts;

	public const int AssistLockEffectValueFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_AssistLockEffectValue_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> AssistLockEffectValue_ = CommonFields.DefaultInts;

	public const int HardLevelFieldNumber = 7;

	private int HardLevel_;

	public const int NameStrKeyFieldNumber = 8;

	private string NameStrKey_ = "";

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataEightDiagramEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataEightDiagramEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AssistList => AssistList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> LevelList => LevelList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AssistLockEffectValue => AssistLockEffectValue_;

	[DebuggerNonUserCode]
	public int HardLevel
	{
		get
		{
			return HardLevel_;
		}
		set
		{
			HardLevel_ = value;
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
	public ConfigDataEightDiagramEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataEightDiagramEntryInfo(ConfigDataEightDiagramEntryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActivityId_ = _1.ActivityId_;
		AssistList_ = _1.AssistList_.Clone();
		LevelList_ = _1.LevelList_.Clone();
		AssistLockEffectValue_ = _1.AssistLockEffectValue_.Clone();
		HardLevel_ = _1.HardLevel_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataEightDiagramEntryInfo Clone()
	{
		return new ConfigDataEightDiagramEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataEightDiagramEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataEightDiagramEntryInfo _1)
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
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (!AssistList_.Equals(_1.AssistList_))
		{
			return false;
		}
		if (!LevelList_.Equals(_1.LevelList_))
		{
			return false;
		}
		if (!AssistLockEffectValue_.Equals(_1.AssistLockEffectValue_))
		{
			return false;
		}
		if (HardLevel != _1.HardLevel)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		num ^= AssistList_.GetHashCode();
		num ^= LevelList_.GetHashCode();
		num ^= AssistLockEffectValue_.GetHashCode();
		if (HardLevel != 0)
		{
			num ^= HardLevel.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (ActivityId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActivityId);
		}
		AssistList_.WriteTo(_1, _repeated_AssistList_codec);
		LevelList_.WriteTo(_1, _repeated_LevelList_codec);
		AssistLockEffectValue_.WriteTo(_1, _repeated_AssistLockEffectValue_codec);
		if (HardLevel != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(HardLevel);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(NameStrKey);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += AssistList_.CalculateSize(_repeated_AssistList_codec);
		num += LevelList_.CalculateSize(_repeated_LevelList_codec);
		num += AssistLockEffectValue_.CalculateSize(_repeated_AssistLockEffectValue_codec);
		if (HardLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HardLevel);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataEightDiagramEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ActivityId != 0)
		{
			ActivityId = _1.ActivityId;
		}
		if (AssistList_ == CommonFields.DefaultInts)
		{
			AssistList_ = CommonFields.TempInts;
			AssistList_.Add(_1.AssistList_);
			if (AssistList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AssistList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AssistList_.Add(_1.AssistList_);
		}
		if (LevelList_ == CommonFields.DefaultInts)
		{
			LevelList_ = CommonFields.TempInts;
			LevelList_.Add(_1.LevelList_);
			if (LevelList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelList_.Add(_1.LevelList_);
		}
		if (AssistLockEffectValue_ == CommonFields.DefaultInts)
		{
			AssistLockEffectValue_ = CommonFields.TempInts;
			AssistLockEffectValue_.Add(_1.AssistLockEffectValue_);
			if (AssistLockEffectValue_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AssistLockEffectValue_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AssistLockEffectValue_.Add(_1.AssistLockEffectValue_);
		}
		if (_1.HardLevel != 0)
		{
			HardLevel = _1.HardLevel;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
				ActivityId = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (AssistList_ == CommonFields.DefaultInts)
				{
					AssistList_ = CommonFields.TempInts;
					AssistList_.AddEntriesFrom(_1, _repeated_AssistList_codec);
					if (AssistList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AssistList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AssistList_.AddEntriesFrom(_1, _repeated_AssistList_codec);
				}
				break;
			case 40u:
			case 42u:
				if (LevelList_ == CommonFields.DefaultInts)
				{
					LevelList_ = CommonFields.TempInts;
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
					if (LevelList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelList_.AddEntriesFrom(_1, _repeated_LevelList_codec);
				}
				break;
			case 48u:
			case 50u:
				if (AssistLockEffectValue_ == CommonFields.DefaultInts)
				{
					AssistLockEffectValue_ = CommonFields.TempInts;
					AssistLockEffectValue_.AddEntriesFrom(_1, _repeated_AssistLockEffectValue_codec);
					if (AssistLockEffectValue_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AssistLockEffectValue_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AssistLockEffectValue_.AddEntriesFrom(_1, _repeated_AssistLockEffectValue_codec);
				}
				break;
			case 56u:
				HardLevel = _1.ReadInt32();
				break;
			case 66u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
