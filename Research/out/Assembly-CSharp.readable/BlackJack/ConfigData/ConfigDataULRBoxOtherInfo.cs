using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataULRBoxOtherInfo : IMessage<ConfigDataULRBoxOtherInfo>, IMessage, IEquatable<ConfigDataULRBoxOtherInfo>, IDeepCloneable<ConfigDataULRBoxOtherInfo>
{
	private static readonly MessageParser<ConfigDataULRBoxOtherInfo> _parser = new MessageParser<ConfigDataULRBoxOtherInfo>(() => new ConfigDataULRBoxOtherInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BoxAssetFieldNumber = 3;

	private string BoxAsset_ = "";

	public const int SetOfSetupAssetFieldNumber = 4;

	private string SetOfSetupAsset_ = "";

	public const int HangPaintAssetFieldNumber = 5;

	private string HangPaintAsset_ = "";

	public const int ULRClayAssetFieldNumber = 6;

	private string ULRClayAsset_ = "";

	public const int HeroCardAssetFieldNumber = 7;

	private string HeroCardAsset_ = "";

	public const int CdAssetFieldNumber = 8;

	private string CdAsset_ = "";

	public const int ULRBadgeAsetFieldNumber = 9;

	private string ULRBadgeAset_ = "";

	public const int UnlockHeadFrameFieldNumber = 10;

	private int UnlockHeadFrame_;

	public const int HeroDisplayAssetFieldNumber = 11;

	private string HeroDisplayAsset_ = "";

	public const int EntryBoxAssetFieldNumber = 12;

	private string EntryBoxAsset_ = "";

	public const int TimeLineAssetFieldNumber = 13;

	private string TimeLineAsset_ = "";

	public const int StartTimeLineAssetFieldNumber = 14;

	private string StartTimeLineAsset_ = "";

	public const int SetOfSetupImageFieldNumber = 15;

	private string SetOfSetupImage_ = "";

	public const int HangPaintImageLeftFieldNumber = 16;

	private string HangPaintImageLeft_ = "";

	public const int HangPaintImageRightFieldNumber = 17;

	private string HangPaintImageRight_ = "";

	public const int MinRaotateFieldNumber = 18;

	private int MinRaotate_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataULRBoxOtherInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataULRBoxOtherInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BoxAsset
	{
		get
		{
			return BoxAsset_;
		}
		set
		{
			BoxAsset_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SetOfSetupAsset
	{
		get
		{
			return SetOfSetupAsset_;
		}
		set
		{
			SetOfSetupAsset_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HangPaintAsset
	{
		get
		{
			return HangPaintAsset_;
		}
		set
		{
			HangPaintAsset_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ULRClayAsset
	{
		get
		{
			return ULRClayAsset_;
		}
		set
		{
			ULRClayAsset_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HeroCardAsset
	{
		get
		{
			return HeroCardAsset_;
		}
		set
		{
			HeroCardAsset_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CdAsset
	{
		get
		{
			return CdAsset_;
		}
		set
		{
			CdAsset_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ULRBadgeAset
	{
		get
		{
			return ULRBadgeAset_;
		}
		set
		{
			ULRBadgeAset_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int UnlockHeadFrame
	{
		get
		{
			return UnlockHeadFrame_;
		}
		set
		{
			UnlockHeadFrame_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string HeroDisplayAsset
	{
		get
		{
			return HeroDisplayAsset_;
		}
		set
		{
			HeroDisplayAsset_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EntryBoxAsset
	{
		get
		{
			return EntryBoxAsset_;
		}
		set
		{
			EntryBoxAsset_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string TimeLineAsset
	{
		get
		{
			return TimeLineAsset_;
		}
		set
		{
			TimeLineAsset_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string StartTimeLineAsset
	{
		get
		{
			return StartTimeLineAsset_;
		}
		set
		{
			StartTimeLineAsset_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SetOfSetupImage
	{
		get
		{
			return SetOfSetupImage_;
		}
		set
		{
			SetOfSetupImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HangPaintImageLeft
	{
		get
		{
			return HangPaintImageLeft_;
		}
		set
		{
			HangPaintImageLeft_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HangPaintImageRight
	{
		get
		{
			return HangPaintImageRight_;
		}
		set
		{
			HangPaintImageRight_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public ConfigDataULRBoxOtherInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataULRBoxOtherInfo(ConfigDataULRBoxOtherInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BoxAsset_ = p1.BoxAsset_;
		SetOfSetupAsset_ = p1.SetOfSetupAsset_;
		HangPaintAsset_ = p1.HangPaintAsset_;
		ULRClayAsset_ = p1.ULRClayAsset_;
		HeroCardAsset_ = p1.HeroCardAsset_;
		CdAsset_ = p1.CdAsset_;
		ULRBadgeAset_ = p1.ULRBadgeAset_;
		UnlockHeadFrame_ = p1.UnlockHeadFrame_;
		HeroDisplayAsset_ = p1.HeroDisplayAsset_;
		EntryBoxAsset_ = p1.EntryBoxAsset_;
		TimeLineAsset_ = p1.TimeLineAsset_;
		StartTimeLineAsset_ = p1.StartTimeLineAsset_;
		SetOfSetupImage_ = p1.SetOfSetupImage_;
		HangPaintImageLeft_ = p1.HangPaintImageLeft_;
		HangPaintImageRight_ = p1.HangPaintImageRight_;
		MinRaotate_ = p1.MinRaotate_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataULRBoxOtherInfo Clone()
	{
		return new ConfigDataULRBoxOtherInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataULRBoxOtherInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataULRBoxOtherInfo p1)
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
		if (BoxAsset != p1.BoxAsset)
		{
			return false;
		}
		if (SetOfSetupAsset != p1.SetOfSetupAsset)
		{
			return false;
		}
		if (HangPaintAsset != p1.HangPaintAsset)
		{
			return false;
		}
		if (ULRClayAsset != p1.ULRClayAsset)
		{
			return false;
		}
		if (HeroCardAsset != p1.HeroCardAsset)
		{
			return false;
		}
		if (CdAsset != p1.CdAsset)
		{
			return false;
		}
		if (ULRBadgeAset != p1.ULRBadgeAset)
		{
			return false;
		}
		if (UnlockHeadFrame != p1.UnlockHeadFrame)
		{
			return false;
		}
		if (HeroDisplayAsset != p1.HeroDisplayAsset)
		{
			return false;
		}
		if (EntryBoxAsset != p1.EntryBoxAsset)
		{
			return false;
		}
		if (TimeLineAsset != p1.TimeLineAsset)
		{
			return false;
		}
		if (StartTimeLineAsset != p1.StartTimeLineAsset)
		{
			return false;
		}
		if (SetOfSetupImage != p1.SetOfSetupImage)
		{
			return false;
		}
		if (HangPaintImageLeft != p1.HangPaintImageLeft)
		{
			return false;
		}
		if (HangPaintImageRight != p1.HangPaintImageRight)
		{
			return false;
		}
		if (MinRaotate != p1.MinRaotate)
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
		if (BoxAsset.Length != 0)
		{
			num ^= BoxAsset.GetHashCode();
		}
		if (SetOfSetupAsset.Length != 0)
		{
			num ^= SetOfSetupAsset.GetHashCode();
		}
		if (HangPaintAsset.Length != 0)
		{
			num ^= HangPaintAsset.GetHashCode();
		}
		if (ULRClayAsset.Length != 0)
		{
			num ^= ULRClayAsset.GetHashCode();
		}
		if (HeroCardAsset.Length != 0)
		{
			num ^= HeroCardAsset.GetHashCode();
		}
		if (CdAsset.Length != 0)
		{
			num ^= CdAsset.GetHashCode();
		}
		if (ULRBadgeAset.Length != 0)
		{
			num ^= ULRBadgeAset.GetHashCode();
		}
		if (UnlockHeadFrame != 0)
		{
			num ^= UnlockHeadFrame.GetHashCode();
		}
		if (HeroDisplayAsset.Length != 0)
		{
			num ^= HeroDisplayAsset.GetHashCode();
		}
		if (EntryBoxAsset.Length != 0)
		{
			num ^= EntryBoxAsset.GetHashCode();
		}
		if (TimeLineAsset.Length != 0)
		{
			num ^= TimeLineAsset.GetHashCode();
		}
		if (StartTimeLineAsset.Length != 0)
		{
			num ^= StartTimeLineAsset.GetHashCode();
		}
		if (SetOfSetupImage.Length != 0)
		{
			num ^= SetOfSetupImage.GetHashCode();
		}
		if (HangPaintImageLeft.Length != 0)
		{
			num ^= HangPaintImageLeft.GetHashCode();
		}
		if (HangPaintImageRight.Length != 0)
		{
			num ^= HangPaintImageRight.GetHashCode();
		}
		if (MinRaotate != 0)
		{
			num ^= MinRaotate.GetHashCode();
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
		if (BoxAsset.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(BoxAsset);
		}
		if (SetOfSetupAsset.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(SetOfSetupAsset);
		}
		if (HangPaintAsset.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(HangPaintAsset);
		}
		if (ULRClayAsset.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(ULRClayAsset);
		}
		if (HeroCardAsset.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(HeroCardAsset);
		}
		if (CdAsset.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(CdAsset);
		}
		if (ULRBadgeAset.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(ULRBadgeAset);
		}
		if (UnlockHeadFrame != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(UnlockHeadFrame);
		}
		if (HeroDisplayAsset.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(HeroDisplayAsset);
		}
		if (EntryBoxAsset.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(EntryBoxAsset);
		}
		if (TimeLineAsset.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(TimeLineAsset);
		}
		if (StartTimeLineAsset.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(StartTimeLineAsset);
		}
		if (SetOfSetupImage.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(SetOfSetupImage);
		}
		if (HangPaintImageLeft.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(HangPaintImageLeft);
		}
		if (HangPaintImageRight.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(HangPaintImageRight);
		}
		if (MinRaotate != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(MinRaotate);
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
		if (BoxAsset.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BoxAsset);
		}
		if (SetOfSetupAsset.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SetOfSetupAsset);
		}
		if (HangPaintAsset.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HangPaintAsset);
		}
		if (ULRClayAsset.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ULRClayAsset);
		}
		if (HeroCardAsset.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HeroCardAsset);
		}
		if (CdAsset.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CdAsset);
		}
		if (ULRBadgeAset.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ULRBadgeAset);
		}
		if (UnlockHeadFrame != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockHeadFrame);
		}
		if (HeroDisplayAsset.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HeroDisplayAsset);
		}
		if (EntryBoxAsset.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EntryBoxAsset);
		}
		if (TimeLineAsset.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TimeLineAsset);
		}
		if (StartTimeLineAsset.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartTimeLineAsset);
		}
		if (SetOfSetupImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SetOfSetupImage);
		}
		if (HangPaintImageLeft.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(HangPaintImageLeft);
		}
		if (HangPaintImageRight.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(HangPaintImageRight);
		}
		if (MinRaotate != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MinRaotate);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataULRBoxOtherInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BoxAsset.Length != 0)
			{
				BoxAsset = p1.BoxAsset;
			}
			if (p1.SetOfSetupAsset.Length != 0)
			{
				SetOfSetupAsset = p1.SetOfSetupAsset;
			}
			if (p1.HangPaintAsset.Length != 0)
			{
				HangPaintAsset = p1.HangPaintAsset;
			}
			if (p1.ULRClayAsset.Length != 0)
			{
				ULRClayAsset = p1.ULRClayAsset;
			}
			if (p1.HeroCardAsset.Length != 0)
			{
				HeroCardAsset = p1.HeroCardAsset;
			}
			if (p1.CdAsset.Length != 0)
			{
				CdAsset = p1.CdAsset;
			}
			if (p1.ULRBadgeAset.Length != 0)
			{
				ULRBadgeAset = p1.ULRBadgeAset;
			}
			if (p1.UnlockHeadFrame != 0)
			{
				UnlockHeadFrame = p1.UnlockHeadFrame;
			}
			if (p1.HeroDisplayAsset.Length != 0)
			{
				HeroDisplayAsset = p1.HeroDisplayAsset;
			}
			if (p1.EntryBoxAsset.Length != 0)
			{
				EntryBoxAsset = p1.EntryBoxAsset;
			}
			if (p1.TimeLineAsset.Length != 0)
			{
				TimeLineAsset = p1.TimeLineAsset;
			}
			if (p1.StartTimeLineAsset.Length != 0)
			{
				StartTimeLineAsset = p1.StartTimeLineAsset;
			}
			if (p1.SetOfSetupImage.Length != 0)
			{
				SetOfSetupImage = p1.SetOfSetupImage;
			}
			if (p1.HangPaintImageLeft.Length != 0)
			{
				HangPaintImageLeft = p1.HangPaintImageLeft;
			}
			if (p1.HangPaintImageRight.Length != 0)
			{
				HangPaintImageRight = p1.HangPaintImageRight;
			}
			if (p1.MinRaotate != 0)
			{
				MinRaotate = p1.MinRaotate;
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
			case 26u:
				BoxAsset = string.Intern(p1.ReadString());
				break;
			case 34u:
				SetOfSetupAsset = string.Intern(p1.ReadString());
				break;
			case 42u:
				HangPaintAsset = string.Intern(p1.ReadString());
				break;
			case 50u:
				ULRClayAsset = string.Intern(p1.ReadString());
				break;
			case 58u:
				HeroCardAsset = string.Intern(p1.ReadString());
				break;
			case 66u:
				CdAsset = string.Intern(p1.ReadString());
				break;
			case 74u:
				ULRBadgeAset = string.Intern(p1.ReadString());
				break;
			case 80u:
				UnlockHeadFrame = p1.ReadInt32();
				break;
			case 90u:
				HeroDisplayAsset = string.Intern(p1.ReadString());
				break;
			case 98u:
				EntryBoxAsset = string.Intern(p1.ReadString());
				break;
			case 106u:
				TimeLineAsset = string.Intern(p1.ReadString());
				break;
			case 114u:
				StartTimeLineAsset = string.Intern(p1.ReadString());
				break;
			case 122u:
				SetOfSetupImage = string.Intern(p1.ReadString());
				break;
			case 130u:
				HangPaintImageLeft = string.Intern(p1.ReadString());
				break;
			case 138u:
				HangPaintImageRight = string.Intern(p1.ReadString());
				break;
			case 144u:
				MinRaotate = p1.ReadInt32();
				break;
			}
		}
	}
}
