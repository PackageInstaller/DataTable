using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataULRBoxCardInfo : IMessage<ConfigDataULRBoxCardInfo>, IMessage, IEquatable<ConfigDataULRBoxCardInfo>, IDeepCloneable<ConfigDataULRBoxCardInfo>
{
	private static readonly MessageParser<ConfigDataULRBoxCardInfo> _parser = new MessageParser<ConfigDataULRBoxCardInfo>(() => new ConfigDataULRBoxCardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockCondsFieldNumber = 3;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockConds_codec = FieldCodec.ForMessage(26u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockConds_ = CommonFields.DefaultConditionInfos;

	public const int CardAssetFieldNumber = 4;

	private string CardAsset_ = "";

	public const int CharIdFieldNumber = 5;

	private int CharId_;

	public const int SlotDummyNameFieldNumber = 6;

	private string SlotDummyName_ = "";

	public const int MinRaotateFieldNumber = 7;

	private int MinRaotate_;

	public const int MaxScaleFieldNumber = 8;

	private int MaxScale_;

	public const int MInScaleFieldNumber = 9;

	private int MInScale_;

	public const int NormalUnlockStrKeyFieldNumber = 10;

	private string NormalUnlockStrKey_ = "";

	public const int NameStrKeyFieldNumber = 11;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 12;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataULRBoxCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataULRBoxCardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ConditionInfo> UnlockConds => UnlockConds_;

	[DebuggerNonUserCode]
	public string CardAsset
	{
		get
		{
			return CardAsset_;
		}
		set
		{
			CardAsset_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string SlotDummyName
	{
		get
		{
			return SlotDummyName_;
		}
		set
		{
			SlotDummyName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int MinRaotate
	{
		get
		{
			return MinRaotate_;
		}
		set
		{
			MinRaotate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxScale
	{
		get
		{
			return MaxScale_;
		}
		set
		{
			MaxScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MInScale
	{
		get
		{
			return MInScale_;
		}
		set
		{
			MInScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NormalUnlockStrKey
	{
		get
		{
			return NormalUnlockStrKey_;
		}
		set
		{
			NormalUnlockStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string NormalUnlockStr => ConfigDataUtils._0024Shb(NormalUnlockStrKey);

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
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataULRBoxCardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataULRBoxCardInfo(ConfigDataULRBoxCardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockConds_ = p1.UnlockConds_.Clone();
		CardAsset_ = p1.CardAsset_;
		CharId_ = p1.CharId_;
		SlotDummyName_ = p1.SlotDummyName_;
		MinRaotate_ = p1.MinRaotate_;
		MaxScale_ = p1.MaxScale_;
		MInScale_ = p1.MInScale_;
		NormalUnlockStrKey_ = p1.NormalUnlockStrKey_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataULRBoxCardInfo Clone()
	{
		return new ConfigDataULRBoxCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataULRBoxCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataULRBoxCardInfo p1)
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
		if (!UnlockConds_.Equals(p1.UnlockConds_))
		{
			return false;
		}
		if (CardAsset != p1.CardAsset)
		{
			return false;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (SlotDummyName != p1.SlotDummyName)
		{
			return false;
		}
		if (MinRaotate != p1.MinRaotate)
		{
			return false;
		}
		if (MaxScale != p1.MaxScale)
		{
			return false;
		}
		if (MInScale != p1.MInScale)
		{
			return false;
		}
		if (NormalUnlockStrKey != p1.NormalUnlockStrKey)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		num ^= UnlockConds_.GetHashCode();
		if (CardAsset.Length != 0)
		{
			num ^= CardAsset.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (SlotDummyName.Length != 0)
		{
			num ^= SlotDummyName.GetHashCode();
		}
		if (MinRaotate != 0)
		{
			num ^= MinRaotate.GetHashCode();
		}
		if (MaxScale != 0)
		{
			num ^= MaxScale.GetHashCode();
		}
		if (MInScale != 0)
		{
			num ^= MInScale.GetHashCode();
		}
		if (NormalUnlockStrKey.Length != 0)
		{
			num ^= NormalUnlockStrKey.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		UnlockConds_.WriteTo(p1, _repeated_UnlockConds_codec);
		if (CardAsset.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(CardAsset);
		}
		if (CharId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CharId);
		}
		if (SlotDummyName.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(SlotDummyName);
		}
		if (MinRaotate != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(MinRaotate);
		}
		if (MaxScale != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(MaxScale);
		}
		if (MInScale != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(MInScale);
		}
		if (NormalUnlockStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(NormalUnlockStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(DescStrKey);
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
		num += UnlockConds_.CalculateSize(_repeated_UnlockConds_codec);
		if (CardAsset.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CardAsset);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (SlotDummyName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SlotDummyName);
		}
		if (MinRaotate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinRaotate);
		}
		if (MaxScale != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxScale);
		}
		if (MInScale != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MInScale);
		}
		if (NormalUnlockStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NormalUnlockStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataULRBoxCardInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (UnlockConds_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConds_ = CommonFields.TempConditionInfos;
			UnlockConds_.Add(p1.UnlockConds_);
			if (UnlockConds_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockConds_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockConds_.Add(p1.UnlockConds_);
		}
		if (p1.CardAsset.Length != 0)
		{
			CardAsset = p1.CardAsset;
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		if (p1.SlotDummyName.Length != 0)
		{
			SlotDummyName = p1.SlotDummyName;
		}
		if (p1.MinRaotate != 0)
		{
			MinRaotate = p1.MinRaotate;
		}
		if (p1.MaxScale != 0)
		{
			MaxScale = p1.MaxScale;
		}
		if (p1.MInScale != 0)
		{
			MInScale = p1.MInScale;
		}
		if (p1.NormalUnlockStrKey.Length != 0)
		{
			NormalUnlockStrKey = p1.NormalUnlockStrKey;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				if (UnlockConds_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConds_ = CommonFields.TempConditionInfos;
					UnlockConds_.AddEntriesFrom(p1, _repeated_UnlockConds_codec);
					if (UnlockConds_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockConds_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockConds_.AddEntriesFrom(p1, _repeated_UnlockConds_codec);
				}
				break;
			case 34u:
				CardAsset = string.Intern(p1.ReadString());
				break;
			case 40u:
				CharId = p1.ReadInt32();
				break;
			case 50u:
				SlotDummyName = string.Intern(p1.ReadString());
				break;
			case 56u:
				MinRaotate = p1.ReadInt32();
				break;
			case 64u:
				MaxScale = p1.ReadInt32();
				break;
			case 72u:
				MInScale = p1.ReadInt32();
				break;
			case 82u:
				NormalUnlockStrKey = string.Intern(p1.ReadString());
				break;
			case 90u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 98u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
