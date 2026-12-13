using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSpineInfo : IMessage<ConfigDataSpineInfo>, IMessage, IEquatable<ConfigDataSpineInfo>, IDeepCloneable<ConfigDataSpineInfo>
{
	private static readonly MessageParser<ConfigDataSpineInfo> _parser = new MessageParser<ConfigDataSpineInfo>(() => new ConfigDataSpineInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SpineFieldNumber = 3;

	private string Spine_ = "";

	public const int DirectionFieldNumber = 4;

	private int Direction_;

	public const int HeroDetailScaleFieldNumber = 5;

	private int HeroDetailScale_;

	public const int HeroDetailYOffsetFieldNumber = 6;

	private int HeroDetailYOffset_;

	public const int HeroFetterYOffsetFieldNumber = 7;

	private int HeroFetterYOffset_;

	public const int HeroConfessionYOffsetFieldNumber = 8;

	private int HeroConfessionYOffset_;

	public const int HeroConfessionEndingYOffsetFieldNumber = 9;

	private int HeroConfessionEndingYOffset_;

	public const int HeroConfessionEndingScaleOffsetFieldNumber = 10;

	private int HeroConfessionEndingScaleOffset_;

	public const int CombatScaleFieldNumber = 11;

	private int CombatScale_;

	public const int CombatYOffsetFieldNumber = 12;

	private int CombatYOffset_;

	public const int BattleDialogScaleFieldNumber = 13;

	private int BattleDialogScale_;

	public const int BattleDialogYOffsetFieldNumber = 14;

	private int BattleDialogYOffset_;

	public const int DialogScaleFieldNumber = 15;

	private int DialogScale_;

	public const int DialogYOffsetFieldNumber = 16;

	private int DialogYOffset_;

	public const int PerformancesFieldNumber = 17;

	private static readonly FieldCodec<int> _repeated_Performances_codec = FieldCodec.ForInt32(138u);

	private RepeatedField<int> Performances_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSpineInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSpineInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Spine
	{
		get
		{
			return Spine_;
		}
		set
		{
			Spine_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Direction
	{
		get
		{
			return Direction_;
		}
		set
		{
			Direction_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HeroDetailScale
	{
		get
		{
			return HeroDetailScale_;
		}
		set
		{
			HeroDetailScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HeroDetailYOffset
	{
		get
		{
			return HeroDetailYOffset_;
		}
		set
		{
			HeroDetailYOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HeroFetterYOffset
	{
		get
		{
			return HeroFetterYOffset_;
		}
		set
		{
			HeroFetterYOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HeroConfessionYOffset
	{
		get
		{
			return HeroConfessionYOffset_;
		}
		set
		{
			HeroConfessionYOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HeroConfessionEndingYOffset
	{
		get
		{
			return HeroConfessionEndingYOffset_;
		}
		set
		{
			HeroConfessionEndingYOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HeroConfessionEndingScaleOffset
	{
		get
		{
			return HeroConfessionEndingScaleOffset_;
		}
		set
		{
			HeroConfessionEndingScaleOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CombatScale
	{
		get
		{
			return CombatScale_;
		}
		set
		{
			CombatScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CombatYOffset
	{
		get
		{
			return CombatYOffset_;
		}
		set
		{
			CombatYOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleDialogScale
	{
		get
		{
			return BattleDialogScale_;
		}
		set
		{
			BattleDialogScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleDialogYOffset
	{
		get
		{
			return BattleDialogYOffset_;
		}
		set
		{
			BattleDialogYOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogScale
	{
		get
		{
			return DialogScale_;
		}
		set
		{
			DialogScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogYOffset
	{
		get
		{
			return DialogYOffset_;
		}
		set
		{
			DialogYOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Performances => Performances_;

	[DebuggerNonUserCode]
	public ConfigDataSpineInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSpineInfo(ConfigDataSpineInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Spine_ = _1.Spine_;
		Direction_ = _1.Direction_;
		HeroDetailScale_ = _1.HeroDetailScale_;
		HeroDetailYOffset_ = _1.HeroDetailYOffset_;
		HeroFetterYOffset_ = _1.HeroFetterYOffset_;
		HeroConfessionYOffset_ = _1.HeroConfessionYOffset_;
		HeroConfessionEndingYOffset_ = _1.HeroConfessionEndingYOffset_;
		HeroConfessionEndingScaleOffset_ = _1.HeroConfessionEndingScaleOffset_;
		CombatScale_ = _1.CombatScale_;
		CombatYOffset_ = _1.CombatYOffset_;
		BattleDialogScale_ = _1.BattleDialogScale_;
		BattleDialogYOffset_ = _1.BattleDialogYOffset_;
		DialogScale_ = _1.DialogScale_;
		DialogYOffset_ = _1.DialogYOffset_;
		Performances_ = _1.Performances_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSpineInfo Clone()
	{
		return new ConfigDataSpineInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSpineInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSpineInfo _1)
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
		if (Spine != _1.Spine)
		{
			return false;
		}
		if (Direction != _1.Direction)
		{
			return false;
		}
		if (HeroDetailScale != _1.HeroDetailScale)
		{
			return false;
		}
		if (HeroDetailYOffset != _1.HeroDetailYOffset)
		{
			return false;
		}
		if (HeroFetterYOffset != _1.HeroFetterYOffset)
		{
			return false;
		}
		if (HeroConfessionYOffset != _1.HeroConfessionYOffset)
		{
			return false;
		}
		if (HeroConfessionEndingYOffset != _1.HeroConfessionEndingYOffset)
		{
			return false;
		}
		if (HeroConfessionEndingScaleOffset != _1.HeroConfessionEndingScaleOffset)
		{
			return false;
		}
		if (CombatScale != _1.CombatScale)
		{
			return false;
		}
		if (CombatYOffset != _1.CombatYOffset)
		{
			return false;
		}
		if (BattleDialogScale != _1.BattleDialogScale)
		{
			return false;
		}
		if (BattleDialogYOffset != _1.BattleDialogYOffset)
		{
			return false;
		}
		if (DialogScale != _1.DialogScale)
		{
			return false;
		}
		if (DialogYOffset != _1.DialogYOffset)
		{
			return false;
		}
		if (!Performances_.Equals(_1.Performances_))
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
		if (Spine.Length != 0)
		{
			num ^= Spine.GetHashCode();
		}
		if (Direction != 0)
		{
			num ^= Direction.GetHashCode();
		}
		if (HeroDetailScale != 0)
		{
			num ^= HeroDetailScale.GetHashCode();
		}
		if (HeroDetailYOffset != 0)
		{
			num ^= HeroDetailYOffset.GetHashCode();
		}
		if (HeroFetterYOffset != 0)
		{
			num ^= HeroFetterYOffset.GetHashCode();
		}
		if (HeroConfessionYOffset != 0)
		{
			num ^= HeroConfessionYOffset.GetHashCode();
		}
		if (HeroConfessionEndingYOffset != 0)
		{
			num ^= HeroConfessionEndingYOffset.GetHashCode();
		}
		if (HeroConfessionEndingScaleOffset != 0)
		{
			num ^= HeroConfessionEndingScaleOffset.GetHashCode();
		}
		if (CombatScale != 0)
		{
			num ^= CombatScale.GetHashCode();
		}
		if (CombatYOffset != 0)
		{
			num ^= CombatYOffset.GetHashCode();
		}
		if (BattleDialogScale != 0)
		{
			num ^= BattleDialogScale.GetHashCode();
		}
		if (BattleDialogYOffset != 0)
		{
			num ^= BattleDialogYOffset.GetHashCode();
		}
		if (DialogScale != 0)
		{
			num ^= DialogScale.GetHashCode();
		}
		if (DialogYOffset != 0)
		{
			num ^= DialogYOffset.GetHashCode();
		}
		num ^= Performances_.GetHashCode();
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
		if (Spine.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Spine);
		}
		if (Direction != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Direction);
		}
		if (HeroDetailScale != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(HeroDetailScale);
		}
		if (HeroDetailYOffset != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(HeroDetailYOffset);
		}
		if (HeroFetterYOffset != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(HeroFetterYOffset);
		}
		if (HeroConfessionYOffset != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(HeroConfessionYOffset);
		}
		if (HeroConfessionEndingYOffset != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(HeroConfessionEndingYOffset);
		}
		if (HeroConfessionEndingScaleOffset != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(HeroConfessionEndingScaleOffset);
		}
		if (CombatScale != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(CombatScale);
		}
		if (CombatYOffset != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(CombatYOffset);
		}
		if (BattleDialogScale != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(BattleDialogScale);
		}
		if (BattleDialogYOffset != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(BattleDialogYOffset);
		}
		if (DialogScale != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(DialogScale);
		}
		if (DialogYOffset != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(DialogYOffset);
		}
		Performances_.WriteTo(_1, _repeated_Performances_codec);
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
		if (Spine.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Spine);
		}
		if (Direction != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Direction);
		}
		if (HeroDetailScale != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeroDetailScale);
		}
		if (HeroDetailYOffset != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeroDetailYOffset);
		}
		if (HeroFetterYOffset != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeroFetterYOffset);
		}
		if (HeroConfessionYOffset != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeroConfessionYOffset);
		}
		if (HeroConfessionEndingYOffset != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeroConfessionEndingYOffset);
		}
		if (HeroConfessionEndingScaleOffset != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeroConfessionEndingScaleOffset);
		}
		if (CombatScale != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CombatScale);
		}
		if (CombatYOffset != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CombatYOffset);
		}
		if (BattleDialogScale != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleDialogScale);
		}
		if (BattleDialogYOffset != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleDialogYOffset);
		}
		if (DialogScale != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogScale);
		}
		if (DialogYOffset != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DialogYOffset);
		}
		num += Performances_.CalculateSize(_repeated_Performances_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSpineInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Spine.Length != 0)
		{
			Spine = _1.Spine;
		}
		if (_1.Direction != 0)
		{
			Direction = _1.Direction;
		}
		if (_1.HeroDetailScale != 0)
		{
			HeroDetailScale = _1.HeroDetailScale;
		}
		if (_1.HeroDetailYOffset != 0)
		{
			HeroDetailYOffset = _1.HeroDetailYOffset;
		}
		if (_1.HeroFetterYOffset != 0)
		{
			HeroFetterYOffset = _1.HeroFetterYOffset;
		}
		if (_1.HeroConfessionYOffset != 0)
		{
			HeroConfessionYOffset = _1.HeroConfessionYOffset;
		}
		if (_1.HeroConfessionEndingYOffset != 0)
		{
			HeroConfessionEndingYOffset = _1.HeroConfessionEndingYOffset;
		}
		if (_1.HeroConfessionEndingScaleOffset != 0)
		{
			HeroConfessionEndingScaleOffset = _1.HeroConfessionEndingScaleOffset;
		}
		if (_1.CombatScale != 0)
		{
			CombatScale = _1.CombatScale;
		}
		if (_1.CombatYOffset != 0)
		{
			CombatYOffset = _1.CombatYOffset;
		}
		if (_1.BattleDialogScale != 0)
		{
			BattleDialogScale = _1.BattleDialogScale;
		}
		if (_1.BattleDialogYOffset != 0)
		{
			BattleDialogYOffset = _1.BattleDialogYOffset;
		}
		if (_1.DialogScale != 0)
		{
			DialogScale = _1.DialogScale;
		}
		if (_1.DialogYOffset != 0)
		{
			DialogYOffset = _1.DialogYOffset;
		}
		if (Performances_ == CommonFields.DefaultInts)
		{
			Performances_ = CommonFields.TempInts;
			Performances_.Add(_1.Performances_);
			if (Performances_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Performances_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Performances_.Add(_1.Performances_);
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
			case 26u:
				Spine = string.Intern(_1.ReadString());
				break;
			case 32u:
				Direction = _1.ReadInt32();
				break;
			case 40u:
				HeroDetailScale = _1.ReadInt32();
				break;
			case 48u:
				HeroDetailYOffset = _1.ReadInt32();
				break;
			case 56u:
				HeroFetterYOffset = _1.ReadInt32();
				break;
			case 64u:
				HeroConfessionYOffset = _1.ReadInt32();
				break;
			case 72u:
				HeroConfessionEndingYOffset = _1.ReadInt32();
				break;
			case 80u:
				HeroConfessionEndingScaleOffset = _1.ReadInt32();
				break;
			case 88u:
				CombatScale = _1.ReadInt32();
				break;
			case 96u:
				CombatYOffset = _1.ReadInt32();
				break;
			case 104u:
				BattleDialogScale = _1.ReadInt32();
				break;
			case 112u:
				BattleDialogYOffset = _1.ReadInt32();
				break;
			case 120u:
				DialogScale = _1.ReadInt32();
				break;
			case 128u:
				DialogYOffset = _1.ReadInt32();
				break;
			case 136u:
			case 138u:
				if (Performances_ == CommonFields.DefaultInts)
				{
					Performances_ = CommonFields.TempInts;
					Performances_.AddEntriesFrom(_1, _repeated_Performances_codec);
					if (Performances_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Performances_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Performances_.AddEntriesFrom(_1, _repeated_Performances_codec);
				}
				break;
			}
		}
	}
}
