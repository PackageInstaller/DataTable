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
	public ConfigDataPetInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPetInfo(ConfigDataPetInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Icon_ = p1.Icon_;
		Image_ = p1.Image_;
		Mode_ = p1.Mode_;
		ModelScale_ = p1.ModelScale_;
		Rarity_ = p1.Rarity_;
		Platform_ = p1.Platform_.Clone();
		ModelStagePosPoint_ = p1.ModelStagePosPoint_;
		StageShowShadow_ = p1.StageShowShadow_;
		IsHide_ = p1.IsHide_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPetInfo Clone()
	{
		return new ConfigDataPetInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPetInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPetInfo p1)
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
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (Image != p1.Image)
		{
			return false;
		}
		if (Mode != p1.Mode)
		{
			return false;
		}
		if (ModelScale != p1.ModelScale)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (!Platform_.Equals(p1.Platform_))
		{
			return false;
		}
		if (ModelStagePosPoint != p1.ModelStagePosPoint)
		{
			return false;
		}
		if (StageShowShadow != p1.StageShowShadow)
		{
			return false;
		}
		if (IsHide != p1.IsHide)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Icon);
		}
		if (Image.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Image);
		}
		if (Mode.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(Mode);
		}
		if (ModelScale != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ModelScale);
		}
		if (Rarity != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Rarity);
		}
		Platform_.WriteTo(p1, _repeated_Platform_codec);
		if (ModelStagePosPoint.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(ModelStagePosPoint);
		}
		if (StageShowShadow)
		{
			p1.WriteRawTag(80);
			p1.WriteBool(StageShowShadow);
		}
		if (IsHide)
		{
			p1.WriteRawTag(88);
			p1.WriteBool(IsHide);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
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
	public void MergeFrom(ConfigDataPetInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.Image.Length != 0)
		{
			Image = p1.Image;
		}
		if (p1.Mode.Length != 0)
		{
			Mode = p1.Mode;
		}
		if (p1.ModelScale != 0)
		{
			ModelScale = p1.ModelScale;
		}
		if (p1.Rarity != 0)
		{
			Rarity = p1.Rarity;
		}
		if (Platform_ == CommonFields.DefaultStrings)
		{
			Platform_ = CommonFields.TempStrings;
			Platform_.Add(p1.Platform_);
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
			Platform_.Add(p1.Platform_);
		}
		if (p1.ModelStagePosPoint.Length != 0)
		{
			ModelStagePosPoint = p1.ModelStagePosPoint;
		}
		if (p1.StageShowShadow)
		{
			StageShowShadow = p1.StageShowShadow;
		}
		if (p1.IsHide)
		{
			IsHide = p1.IsHide;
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
				Icon = string.Intern(p1.ReadString());
				break;
			case 34u:
				Image = string.Intern(p1.ReadString());
				break;
			case 42u:
				Mode = string.Intern(p1.ReadString());
				break;
			case 48u:
				ModelScale = p1.ReadInt32();
				break;
			case 56u:
				Rarity = p1.ReadInt32();
				break;
			case 66u:
				if (Platform_ == CommonFields.DefaultStrings)
				{
					Platform_ = CommonFields.TempStrings;
					Platform_.AddEntriesFrom(p1, _repeated_Platform_codec);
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
					Platform_.AddEntriesFrom(p1, _repeated_Platform_codec);
				}
				break;
			case 74u:
				ModelStagePosPoint = string.Intern(p1.ReadString());
				break;
			case 80u:
				StageShowShadow = p1.ReadBool();
				break;
			case 88u:
				IsHide = p1.ReadBool();
				break;
			case 98u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 106u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
