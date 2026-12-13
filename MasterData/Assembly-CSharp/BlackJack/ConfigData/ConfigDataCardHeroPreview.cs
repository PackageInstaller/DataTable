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
	public ConfigDataCardHeroPreview(ConfigDataCardHeroPreview _1)
		: this()
	{
		ID_ = _1.ID_;
		HeroID_ = _1.HeroID_;
		AdsImage_ = _1.AdsImage_;
		HeroCardVideo_ = _1.HeroCardVideo_;
		PreviewScene_ = _1.PreviewScene_;
		MirrorReversal_ = _1.MirrorReversal_;
		CardSpineScale_ = _1.CardSpineScale_;
		CardSpineBiasX_ = _1.CardSpineBiasX_;
		CardSpineBiasY_ = _1.CardSpineBiasY_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCardHeroPreview Clone()
	{
		return new ConfigDataCardHeroPreview(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCardHeroPreview);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCardHeroPreview _1)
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
		if (HeroID != _1.HeroID)
		{
			return false;
		}
		if (AdsImage != _1.AdsImage)
		{
			return false;
		}
		if (HeroCardVideo != _1.HeroCardVideo)
		{
			return false;
		}
		if (PreviewScene != _1.PreviewScene)
		{
			return false;
		}
		if (MirrorReversal != _1.MirrorReversal)
		{
			return false;
		}
		if (CardSpineScale != _1.CardSpineScale)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(CardSpineBiasX, _1.CardSpineBiasX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(CardSpineBiasY, _1.CardSpineBiasY))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (HeroID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(HeroID);
		}
		if (AdsImage.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(AdsImage);
		}
		if (HeroCardVideo != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(HeroCardVideo);
		}
		if (PreviewScene != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(PreviewScene);
		}
		if (MirrorReversal)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(MirrorReversal);
		}
		if (CardSpineScale != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(CardSpineScale);
		}
		if (CardSpineBiasX != 0f)
		{
			_1.WriteRawTag(77);
			_1.WriteFloat(CardSpineBiasX);
		}
		if (CardSpineBiasY != 0f)
		{
			_1.WriteRawTag(85);
			_1.WriteFloat(CardSpineBiasY);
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
	public void MergeFrom(ConfigDataCardHeroPreview _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.HeroID != 0)
			{
				HeroID = _1.HeroID;
			}
			if (_1.AdsImage.Length != 0)
			{
				AdsImage = _1.AdsImage;
			}
			if (_1.HeroCardVideo != 0)
			{
				HeroCardVideo = _1.HeroCardVideo;
			}
			if (_1.PreviewScene != 0)
			{
				PreviewScene = _1.PreviewScene;
			}
			if (_1.MirrorReversal)
			{
				MirrorReversal = _1.MirrorReversal;
			}
			if (_1.CardSpineScale != 0)
			{
				CardSpineScale = _1.CardSpineScale;
			}
			if (_1.CardSpineBiasX != 0f)
			{
				CardSpineBiasX = _1.CardSpineBiasX;
			}
			if (_1.CardSpineBiasY != 0f)
			{
				CardSpineBiasY = _1.CardSpineBiasY;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				HeroID = _1.ReadInt32();
				break;
			case 34u:
				AdsImage = string.Intern(_1.ReadString());
				break;
			case 40u:
				HeroCardVideo = _1.ReadInt32();
				break;
			case 48u:
				PreviewScene = _1.ReadInt32();
				break;
			case 56u:
				MirrorReversal = _1.ReadBool();
				break;
			case 64u:
				CardSpineScale = _1.ReadInt32();
				break;
			case 77u:
				CardSpineBiasX = _1.ReadFloat();
				break;
			case 85u:
				CardSpineBiasY = _1.ReadFloat();
				break;
			}
		}
	}
}
