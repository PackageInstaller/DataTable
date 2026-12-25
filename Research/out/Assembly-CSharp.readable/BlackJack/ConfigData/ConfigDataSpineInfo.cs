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
	public ConfigDataSpineInfo(ConfigDataSpineInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Spine_ = p1.Spine_;
		Direction_ = p1.Direction_;
		HeroDetailScale_ = p1.HeroDetailScale_;
		HeroDetailYOffset_ = p1.HeroDetailYOffset_;
		HeroFetterYOffset_ = p1.HeroFetterYOffset_;
		HeroConfessionYOffset_ = p1.HeroConfessionYOffset_;
		HeroConfessionEndingYOffset_ = p1.HeroConfessionEndingYOffset_;
		HeroConfessionEndingScaleOffset_ = p1.HeroConfessionEndingScaleOffset_;
		CombatScale_ = p1.CombatScale_;
		CombatYOffset_ = p1.CombatYOffset_;
		BattleDialogScale_ = p1.BattleDialogScale_;
		BattleDialogYOffset_ = p1.BattleDialogYOffset_;
		DialogScale_ = p1.DialogScale_;
		DialogYOffset_ = p1.DialogYOffset_;
		Performances_ = p1.Performances_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSpineInfo Clone()
	{
		return new ConfigDataSpineInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSpineInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSpineInfo p1)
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
		if (Spine != p1.Spine)
		{
			return false;
		}
		if (Direction != p1.Direction)
		{
			return false;
		}
		if (HeroDetailScale != p1.HeroDetailScale)
		{
			return false;
		}
		if (HeroDetailYOffset != p1.HeroDetailYOffset)
		{
			return false;
		}
		if (HeroFetterYOffset != p1.HeroFetterYOffset)
		{
			return false;
		}
		if (HeroConfessionYOffset != p1.HeroConfessionYOffset)
		{
			return false;
		}
		if (HeroConfessionEndingYOffset != p1.HeroConfessionEndingYOffset)
		{
			return false;
		}
		if (HeroConfessionEndingScaleOffset != p1.HeroConfessionEndingScaleOffset)
		{
			return false;
		}
		if (CombatScale != p1.CombatScale)
		{
			return false;
		}
		if (CombatYOffset != p1.CombatYOffset)
		{
			return false;
		}
		if (BattleDialogScale != p1.BattleDialogScale)
		{
			return false;
		}
		if (BattleDialogYOffset != p1.BattleDialogYOffset)
		{
			return false;
		}
		if (DialogScale != p1.DialogScale)
		{
			return false;
		}
		if (DialogYOffset != p1.DialogYOffset)
		{
			return false;
		}
		if (!Performances_.Equals(p1.Performances_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Spine.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Spine);
		}
		if (Direction != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Direction);
		}
		if (HeroDetailScale != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(HeroDetailScale);
		}
		if (HeroDetailYOffset != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(HeroDetailYOffset);
		}
		if (HeroFetterYOffset != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(HeroFetterYOffset);
		}
		if (HeroConfessionYOffset != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(HeroConfessionYOffset);
		}
		if (HeroConfessionEndingYOffset != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(HeroConfessionEndingYOffset);
		}
		if (HeroConfessionEndingScaleOffset != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(HeroConfessionEndingScaleOffset);
		}
		if (CombatScale != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(CombatScale);
		}
		if (CombatYOffset != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(CombatYOffset);
		}
		if (BattleDialogScale != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(BattleDialogScale);
		}
		if (BattleDialogYOffset != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(BattleDialogYOffset);
		}
		if (DialogScale != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(DialogScale);
		}
		if (DialogYOffset != 0)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteInt32(DialogYOffset);
		}
		Performances_.WriteTo(p1, _repeated_Performances_codec);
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
	public void MergeFrom(ConfigDataSpineInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Spine.Length != 0)
		{
			Spine = p1.Spine;
		}
		if (p1.Direction != 0)
		{
			Direction = p1.Direction;
		}
		if (p1.HeroDetailScale != 0)
		{
			HeroDetailScale = p1.HeroDetailScale;
		}
		if (p1.HeroDetailYOffset != 0)
		{
			HeroDetailYOffset = p1.HeroDetailYOffset;
		}
		if (p1.HeroFetterYOffset != 0)
		{
			HeroFetterYOffset = p1.HeroFetterYOffset;
		}
		if (p1.HeroConfessionYOffset != 0)
		{
			HeroConfessionYOffset = p1.HeroConfessionYOffset;
		}
		if (p1.HeroConfessionEndingYOffset != 0)
		{
			HeroConfessionEndingYOffset = p1.HeroConfessionEndingYOffset;
		}
		if (p1.HeroConfessionEndingScaleOffset != 0)
		{
			HeroConfessionEndingScaleOffset = p1.HeroConfessionEndingScaleOffset;
		}
		if (p1.CombatScale != 0)
		{
			CombatScale = p1.CombatScale;
		}
		if (p1.CombatYOffset != 0)
		{
			CombatYOffset = p1.CombatYOffset;
		}
		if (p1.BattleDialogScale != 0)
		{
			BattleDialogScale = p1.BattleDialogScale;
		}
		if (p1.BattleDialogYOffset != 0)
		{
			BattleDialogYOffset = p1.BattleDialogYOffset;
		}
		if (p1.DialogScale != 0)
		{
			DialogScale = p1.DialogScale;
		}
		if (p1.DialogYOffset != 0)
		{
			DialogYOffset = p1.DialogYOffset;
		}
		if (Performances_ == CommonFields.DefaultInts)
		{
			Performances_ = CommonFields.TempInts;
			Performances_.Add(p1.Performances_);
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
			Performances_.Add(p1.Performances_);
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
			case 26u:
				Spine = string.Intern(p1.ReadString());
				break;
			case 32u:
				Direction = p1.ReadInt32();
				break;
			case 40u:
				HeroDetailScale = p1.ReadInt32();
				break;
			case 48u:
				HeroDetailYOffset = p1.ReadInt32();
				break;
			case 56u:
				HeroFetterYOffset = p1.ReadInt32();
				break;
			case 64u:
				HeroConfessionYOffset = p1.ReadInt32();
				break;
			case 72u:
				HeroConfessionEndingYOffset = p1.ReadInt32();
				break;
			case 80u:
				HeroConfessionEndingScaleOffset = p1.ReadInt32();
				break;
			case 88u:
				CombatScale = p1.ReadInt32();
				break;
			case 96u:
				CombatYOffset = p1.ReadInt32();
				break;
			case 104u:
				BattleDialogScale = p1.ReadInt32();
				break;
			case 112u:
				BattleDialogYOffset = p1.ReadInt32();
				break;
			case 120u:
				DialogScale = p1.ReadInt32();
				break;
			case 128u:
				DialogYOffset = p1.ReadInt32();
				break;
			case 136u:
			case 138u:
				if (Performances_ == CommonFields.DefaultInts)
				{
					Performances_ = CommonFields.TempInts;
					Performances_.AddEntriesFrom(p1, _repeated_Performances_codec);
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
					Performances_.AddEntriesFrom(p1, _repeated_Performances_codec);
				}
				break;
			}
		}
	}
}
