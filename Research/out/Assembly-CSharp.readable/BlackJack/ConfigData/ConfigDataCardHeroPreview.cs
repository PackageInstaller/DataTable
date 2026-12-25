using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCardHeroPreview : IMessage<ConfigDataCardHeroPreview>, IMessage, IEquatable<ConfigDataCardHeroPreview>, IDeepCloneable<ConfigDataCardHeroPreview>
{
	private static readonly MessageParser<ConfigDataCardHeroPreview> _parser = new MessageParser<ConfigDataCardHeroPreview>(() => new ConfigDataCardHeroPreview());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int HeroIDFieldNumber = 3;

	private int HeroID_;

	public const int AdsImageFieldNumber = 4;

	private string AdsImage_ = "";

	public const int HeroCardVideoFieldNumber = 5;

	private int HeroCardVideo_;

	public const int PreviewSceneFieldNumber = 6;

	private int PreviewScene_;

	public const int MirrorReversalFieldNumber = 7;

	private bool MirrorReversal_;

	public const int CardSpineScaleFieldNumber = 8;

	private int CardSpineScale_;

	public const int CardSpineBiasXFieldNumber = 9;

	private float CardSpineBiasX_;

	public const int CardSpineBiasYFieldNumber = 10;

	private float CardSpineBiasY_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCardHeroPreview> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCardHeroPreviewReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int HeroID
	{
		get
		{
			return HeroID_;
		}
		set
		{
			HeroID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string AdsImage
	{
		get
		{
			return AdsImage_;
		}
		set
		{
			AdsImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int HeroCardVideo
	{
		get
		{
			return HeroCardVideo_;
		}
		set
		{
			HeroCardVideo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PreviewScene
	{
		get
		{
			return PreviewScene_;
		}
		set
		{
			PreviewScene_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool MirrorReversal
	{
		get
		{
			return MirrorReversal_;
		}
		set
		{
			MirrorReversal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CardSpineScale
	{
		get
		{
			return CardSpineScale_;
		}
		set
		{
			CardSpineScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float CardSpineBiasX
	{
		get
		{
			return CardSpineBiasX_;
		}
		set
		{
			CardSpineBiasX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float CardSpineBiasY
	{
		get
		{
			return CardSpineBiasY_;
		}
		set
		{
			CardSpineBiasY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCardHeroPreview()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCardHeroPreview(ConfigDataCardHeroPreview p1)
		: this()
	{
		ID_ = p1.ID_;
		HeroID_ = p1.HeroID_;
		AdsImage_ = p1.AdsImage_;
		HeroCardVideo_ = p1.HeroCardVideo_;
		PreviewScene_ = p1.PreviewScene_;
		MirrorReversal_ = p1.MirrorReversal_;
		CardSpineScale_ = p1.CardSpineScale_;
		CardSpineBiasX_ = p1.CardSpineBiasX_;
		CardSpineBiasY_ = p1.CardSpineBiasY_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCardHeroPreview Clone()
	{
		return new ConfigDataCardHeroPreview(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCardHeroPreview);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCardHeroPreview p1)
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
		if (HeroID != p1.HeroID)
		{
			return false;
		}
		if (AdsImage != p1.AdsImage)
		{
			return false;
		}
		if (HeroCardVideo != p1.HeroCardVideo)
		{
			return false;
		}
		if (PreviewScene != p1.PreviewScene)
		{
			return false;
		}
		if (MirrorReversal != p1.MirrorReversal)
		{
			return false;
		}
		if (CardSpineScale != p1.CardSpineScale)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(CardSpineBiasX, p1.CardSpineBiasX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(CardSpineBiasY, p1.CardSpineBiasY))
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
		if (HeroID != 0)
		{
			num ^= HeroID.GetHashCode();
		}
		if (AdsImage.Length != 0)
		{
			num ^= AdsImage.GetHashCode();
		}
		if (HeroCardVideo != 0)
		{
			num ^= HeroCardVideo.GetHashCode();
		}
		if (PreviewScene != 0)
		{
			num ^= PreviewScene.GetHashCode();
		}
		if (MirrorReversal)
		{
			num ^= MirrorReversal.GetHashCode();
		}
		if (CardSpineScale != 0)
		{
			num ^= CardSpineScale.GetHashCode();
		}
		if (CardSpineBiasX != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(CardSpineBiasX);
		}
		if (CardSpineBiasY != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(CardSpineBiasY);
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
		if (HeroID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(HeroID);
		}
		if (AdsImage.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(AdsImage);
		}
		if (HeroCardVideo != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(HeroCardVideo);
		}
		if (PreviewScene != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(PreviewScene);
		}
		if (MirrorReversal)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(MirrorReversal);
		}
		if (CardSpineScale != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CardSpineScale);
		}
		if (CardSpineBiasX != 0f)
		{
			p1.WriteRawTag(77);
			p1.WriteFloat(CardSpineBiasX);
		}
		if (CardSpineBiasY != 0f)
		{
			p1.WriteRawTag(85);
			p1.WriteFloat(CardSpineBiasY);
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
		if (HeroID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeroID);
		}
		if (AdsImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AdsImage);
		}
		if (HeroCardVideo != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeroCardVideo);
		}
		if (PreviewScene != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreviewScene);
		}
		if (MirrorReversal)
		{
			num += 2;
		}
		if (CardSpineScale != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardSpineScale);
		}
		if (CardSpineBiasX != 0f)
		{
			num += 5;
		}
		if (CardSpineBiasY != 0f)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCardHeroPreview p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.HeroID != 0)
			{
				HeroID = p1.HeroID;
			}
			if (p1.AdsImage.Length != 0)
			{
				AdsImage = p1.AdsImage;
			}
			if (p1.HeroCardVideo != 0)
			{
				HeroCardVideo = p1.HeroCardVideo;
			}
			if (p1.PreviewScene != 0)
			{
				PreviewScene = p1.PreviewScene;
			}
			if (p1.MirrorReversal)
			{
				MirrorReversal = p1.MirrorReversal;
			}
			if (p1.CardSpineScale != 0)
			{
				CardSpineScale = p1.CardSpineScale;
			}
			if (p1.CardSpineBiasX != 0f)
			{
				CardSpineBiasX = p1.CardSpineBiasX;
			}
			if (p1.CardSpineBiasY != 0f)
			{
				CardSpineBiasY = p1.CardSpineBiasY;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				HeroID = p1.ReadInt32();
				break;
			case 34u:
				AdsImage = string.Intern(p1.ReadString());
				break;
			case 40u:
				HeroCardVideo = p1.ReadInt32();
				break;
			case 48u:
				PreviewScene = p1.ReadInt32();
				break;
			case 56u:
				MirrorReversal = p1.ReadBool();
				break;
			case 64u:
				CardSpineScale = p1.ReadInt32();
				break;
			case 77u:
				CardSpineBiasX = p1.ReadFloat();
				break;
			case 85u:
				CardSpineBiasY = p1.ReadFloat();
				break;
			}
		}
	}
}
