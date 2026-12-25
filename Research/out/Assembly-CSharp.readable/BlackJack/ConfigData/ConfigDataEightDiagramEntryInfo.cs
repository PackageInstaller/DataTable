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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataEightDiagramEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataEightDiagramEntryInfo(ConfigDataEightDiagramEntryInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActivityId_ = p1.ActivityId_;
		AssistList_ = p1.AssistList_.Clone();
		LevelList_ = p1.LevelList_.Clone();
		AssistLockEffectValue_ = p1.AssistLockEffectValue_.Clone();
		HardLevel_ = p1.HardLevel_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataEightDiagramEntryInfo Clone()
	{
		return new ConfigDataEightDiagramEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataEightDiagramEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataEightDiagramEntryInfo p1)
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
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (!AssistList_.Equals(p1.AssistList_))
		{
			return false;
		}
		if (!LevelList_.Equals(p1.LevelList_))
		{
			return false;
		}
		if (!AssistLockEffectValue_.Equals(p1.AssistLockEffectValue_))
		{
			return false;
		}
		if (HardLevel != p1.HardLevel)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (ActivityId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ActivityId);
		}
		AssistList_.WriteTo(p1, _repeated_AssistList_codec);
		LevelList_.WriteTo(p1, _repeated_LevelList_codec);
		AssistLockEffectValue_.WriteTo(p1, _repeated_AssistLockEffectValue_codec);
		if (HardLevel != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(HardLevel);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataEightDiagramEntryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ActivityId != 0)
		{
			ActivityId = p1.ActivityId;
		}
		if (AssistList_ == CommonFields.DefaultInts)
		{
			AssistList_ = CommonFields.TempInts;
			AssistList_.Add(p1.AssistList_);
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
			AssistList_.Add(p1.AssistList_);
		}
		if (LevelList_ == CommonFields.DefaultInts)
		{
			LevelList_ = CommonFields.TempInts;
			LevelList_.Add(p1.LevelList_);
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
			LevelList_.Add(p1.LevelList_);
		}
		if (AssistLockEffectValue_ == CommonFields.DefaultInts)
		{
			AssistLockEffectValue_ = CommonFields.TempInts;
			AssistLockEffectValue_.Add(p1.AssistLockEffectValue_);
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
			AssistLockEffectValue_.Add(p1.AssistLockEffectValue_);
		}
		if (p1.HardLevel != 0)
		{
			HardLevel = p1.HardLevel;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				ActivityId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (AssistList_ == CommonFields.DefaultInts)
				{
					AssistList_ = CommonFields.TempInts;
					AssistList_.AddEntriesFrom(p1, _repeated_AssistList_codec);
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
					AssistList_.AddEntriesFrom(p1, _repeated_AssistList_codec);
				}
				break;
			case 40u:
			case 42u:
				if (LevelList_ == CommonFields.DefaultInts)
				{
					LevelList_ = CommonFields.TempInts;
					LevelList_.AddEntriesFrom(p1, _repeated_LevelList_codec);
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
					LevelList_.AddEntriesFrom(p1, _repeated_LevelList_codec);
				}
				break;
			case 48u:
			case 50u:
				if (AssistLockEffectValue_ == CommonFields.DefaultInts)
				{
					AssistLockEffectValue_ = CommonFields.TempInts;
					AssistLockEffectValue_.AddEntriesFrom(p1, _repeated_AssistLockEffectValue_codec);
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
					AssistLockEffectValue_.AddEntriesFrom(p1, _repeated_AssistLockEffectValue_codec);
				}
				break;
			case 56u:
				HardLevel = p1.ReadInt32();
				break;
			case 66u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
