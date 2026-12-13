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

	public string NormalUnlockStr => ConfigDataUtils._0024MGb(NormalUnlockStrKey);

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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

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

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataULRBoxCardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataULRBoxCardInfo(ConfigDataULRBoxCardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockConds_ = _1.UnlockConds_.Clone();
		CardAsset_ = _1.CardAsset_;
		CharId_ = _1.CharId_;
		SlotDummyName_ = _1.SlotDummyName_;
		MinRaotate_ = _1.MinRaotate_;
		MaxScale_ = _1.MaxScale_;
		MInScale_ = _1.MInScale_;
		NormalUnlockStrKey_ = _1.NormalUnlockStrKey_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataULRBoxCardInfo Clone()
	{
		return new ConfigDataULRBoxCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataULRBoxCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataULRBoxCardInfo _1)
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
		if (!UnlockConds_.Equals(_1.UnlockConds_))
		{
			return false;
		}
		if (CardAsset != _1.CardAsset)
		{
			return false;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (SlotDummyName != _1.SlotDummyName)
		{
			return false;
		}
		if (MinRaotate != _1.MinRaotate)
		{
			return false;
		}
		if (MaxScale != _1.MaxScale)
		{
			return false;
		}
		if (MInScale != _1.MInScale)
		{
			return false;
		}
		if (NormalUnlockStrKey != _1.NormalUnlockStrKey)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		UnlockConds_.WriteTo(_1, _repeated_UnlockConds_codec);
		if (CardAsset.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(CardAsset);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CharId);
		}
		if (SlotDummyName.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(SlotDummyName);
		}
		if (MinRaotate != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(MinRaotate);
		}
		if (MaxScale != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(MaxScale);
		}
		if (MInScale != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(MInScale);
		}
		if (NormalUnlockStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(NormalUnlockStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(DescStrKey);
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
	public void MergeFrom(ConfigDataULRBoxCardInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (UnlockConds_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConds_ = CommonFields.TempConditionInfos;
			UnlockConds_.Add(_1.UnlockConds_);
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
			UnlockConds_.Add(_1.UnlockConds_);
		}
		if (_1.CardAsset.Length != 0)
		{
			CardAsset = _1.CardAsset;
		}
		if (_1.CharId != 0)
		{
			CharId = _1.CharId;
		}
		if (_1.SlotDummyName.Length != 0)
		{
			SlotDummyName = _1.SlotDummyName;
		}
		if (_1.MinRaotate != 0)
		{
			MinRaotate = _1.MinRaotate;
		}
		if (_1.MaxScale != 0)
		{
			MaxScale = _1.MaxScale;
		}
		if (_1.MInScale != 0)
		{
			MInScale = _1.MInScale;
		}
		if (_1.NormalUnlockStrKey.Length != 0)
		{
			NormalUnlockStrKey = _1.NormalUnlockStrKey;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				if (UnlockConds_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConds_ = CommonFields.TempConditionInfos;
					UnlockConds_.AddEntriesFrom(_1, _repeated_UnlockConds_codec);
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
					UnlockConds_.AddEntriesFrom(_1, _repeated_UnlockConds_codec);
				}
				break;
			case 34u:
				CardAsset = string.Intern(_1.ReadString());
				break;
			case 40u:
				CharId = _1.ReadInt32();
				break;
			case 50u:
				SlotDummyName = string.Intern(_1.ReadString());
				break;
			case 56u:
				MinRaotate = _1.ReadInt32();
				break;
			case 64u:
				MaxScale = _1.ReadInt32();
				break;
			case 72u:
				MInScale = _1.ReadInt32();
				break;
			case 82u:
				NormalUnlockStrKey = string.Intern(_1.ReadString());
				break;
			case 90u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 98u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
