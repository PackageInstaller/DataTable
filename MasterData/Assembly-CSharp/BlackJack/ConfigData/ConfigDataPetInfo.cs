using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPetInfo : IMessage<ConfigDataPetInfo>, IMessage, IEquatable<ConfigDataPetInfo>, IDeepCloneable<ConfigDataPetInfo>
{
	private static readonly MessageParser<ConfigDataPetInfo> _parser = new MessageParser<ConfigDataPetInfo>(() => new ConfigDataPetInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IconFieldNumber = 3;

	private string Icon_ = "";

	public const int ImageFieldNumber = 4;

	private string Image_ = "";

	public const int ModeFieldNumber = 5;

	private string Mode_ = "";

	public const int ModelScaleFieldNumber = 6;

	private int ModelScale_;

	public const int RarityFieldNumber = 7;

	private int Rarity_;

	public const int PlatformFieldNumber = 8;

	private static readonly FieldCodec<string> _repeated_Platform_codec = FieldCodec.ForString(66u);

	private RepeatedField<string> Platform_ = CommonFields.DefaultStrings;

	public const int ModelStagePosPointFieldNumber = 9;

	private string ModelStagePosPoint_ = "";

	public const int StageShowShadowFieldNumber = 10;

	private bool StageShowShadow_;

	public const int IsHideFieldNumber = 11;

	private bool IsHide_;

	public const int NameStrKeyFieldNumber = 12;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 13;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPetInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPetInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Image
	{
		get
		{
			return Image_;
		}
		set
		{
			Image_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Mode
	{
		get
		{
			return Mode_;
		}
		set
		{
			Mode_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ModelScale
	{
		get
		{
			return ModelScale_;
		}
		set
		{
			ModelScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> Platform => Platform_;

	[DebuggerNonUserCode]
	public string ModelStagePosPoint
	{
		get
		{
			return ModelStagePosPoint_;
		}
		set
		{
			ModelStagePosPoint_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool StageShowShadow
	{
		get
		{
			return StageShowShadow_;
		}
		set
		{
			StageShowShadow_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsHide
	{
		get
		{
			return IsHide_;
		}
		set
		{
			IsHide_ = value;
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
	public ConfigDataPetInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPetInfo(ConfigDataPetInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Icon_ = _1.Icon_;
		Image_ = _1.Image_;
		Mode_ = _1.Mode_;
		ModelScale_ = _1.ModelScale_;
		Rarity_ = _1.Rarity_;
		Platform_ = _1.Platform_.Clone();
		ModelStagePosPoint_ = _1.ModelStagePosPoint_;
		StageShowShadow_ = _1.StageShowShadow_;
		IsHide_ = _1.IsHide_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPetInfo Clone()
	{
		return new ConfigDataPetInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPetInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPetInfo _1)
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
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (Image != _1.Image)
		{
			return false;
		}
		if (Mode != _1.Mode)
		{
			return false;
		}
		if (ModelScale != _1.ModelScale)
		{
			return false;
		}
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		if (!Platform_.Equals(_1.Platform_))
		{
			return false;
		}
		if (ModelStagePosPoint != _1.ModelStagePosPoint)
		{
			return false;
		}
		if (StageShowShadow != _1.StageShowShadow)
		{
			return false;
		}
		if (IsHide != _1.IsHide)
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
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (Image.Length != 0)
		{
			num ^= Image.GetHashCode();
		}
		if (Mode.Length != 0)
		{
			num ^= Mode.GetHashCode();
		}
		if (ModelScale != 0)
		{
			num ^= ModelScale.GetHashCode();
		}
		if (Rarity != 0)
		{
			num ^= Rarity.GetHashCode();
		}
		num ^= Platform_.GetHashCode();
		if (ModelStagePosPoint.Length != 0)
		{
			num ^= ModelStagePosPoint.GetHashCode();
		}
		if (StageShowShadow)
		{
			num ^= StageShowShadow.GetHashCode();
		}
		if (IsHide)
		{
			num ^= IsHide.GetHashCode();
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
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Icon);
		}
		if (Image.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Image);
		}
		if (Mode.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Mode);
		}
		if (ModelScale != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ModelScale);
		}
		if (Rarity != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Rarity);
		}
		Platform_.WriteTo(_1, _repeated_Platform_codec);
		if (ModelStagePosPoint.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(ModelStagePosPoint);
		}
		if (StageShowShadow)
		{
			_1.WriteRawTag(80);
			_1.WriteBool(StageShowShadow);
		}
		if (IsHide)
		{
			_1.WriteRawTag(88);
			_1.WriteBool(IsHide);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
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
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (Image.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Image);
		}
		if (Mode.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Mode);
		}
		if (ModelScale != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModelScale);
		}
		if (Rarity != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rarity);
		}
		num += Platform_.CalculateSize(_repeated_Platform_codec);
		if (ModelStagePosPoint.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ModelStagePosPoint);
		}
		if (StageShowShadow)
		{
			num += 2;
		}
		if (IsHide)
		{
			num += 2;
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
	public void MergeFrom(ConfigDataPetInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.Image.Length != 0)
		{
			Image = _1.Image;
		}
		if (_1.Mode.Length != 0)
		{
			Mode = _1.Mode;
		}
		if (_1.ModelScale != 0)
		{
			ModelScale = _1.ModelScale;
		}
		if (_1.Rarity != 0)
		{
			Rarity = _1.Rarity;
		}
		if (Platform_ == CommonFields.DefaultStrings)
		{
			Platform_ = CommonFields.TempStrings;
			Platform_.Add(_1.Platform_);
			if (Platform_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				Platform_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			Platform_.Add(_1.Platform_);
		}
		if (_1.ModelStagePosPoint.Length != 0)
		{
			ModelStagePosPoint = _1.ModelStagePosPoint;
		}
		if (_1.StageShowShadow)
		{
			StageShowShadow = _1.StageShowShadow;
		}
		if (_1.IsHide)
		{
			IsHide = _1.IsHide;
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
				Icon = string.Intern(_1.ReadString());
				break;
			case 34u:
				Image = string.Intern(_1.ReadString());
				break;
			case 42u:
				Mode = string.Intern(_1.ReadString());
				break;
			case 48u:
				ModelScale = _1.ReadInt32();
				break;
			case 56u:
				Rarity = _1.ReadInt32();
				break;
			case 66u:
				if (Platform_ == CommonFields.DefaultStrings)
				{
					Platform_ = CommonFields.TempStrings;
					Platform_.AddEntriesFrom(_1, _repeated_Platform_codec);
					if (Platform_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						Platform_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					Platform_.AddEntriesFrom(_1, _repeated_Platform_codec);
				}
				break;
			case 74u:
				ModelStagePosPoint = string.Intern(_1.ReadString());
				break;
			case 80u:
				StageShowShadow = _1.ReadBool();
				break;
			case 88u:
				IsHide = _1.ReadBool();
				break;
			case 98u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 106u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
