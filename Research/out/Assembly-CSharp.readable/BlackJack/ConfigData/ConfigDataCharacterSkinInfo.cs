using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterSkinInfo : IMessage<ConfigDataCharacterSkinInfo>, IMessage, IEquatable<ConfigDataCharacterSkinInfo>, IDeepCloneable<ConfigDataCharacterSkinInfo>
{
	public ConfigDataCharacterGroupSkinInfo SkinGroupConf;

	private static readonly MessageParser<ConfigDataCharacterSkinInfo> _parser = new MessageParser<ConfigDataCharacterSkinInfo>(() => new ConfigDataCharacterSkinInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IsForceShowFieldNumber = 3;

	private bool IsForceShow_;

	public const int ForceShowCondFieldNumber = 4;

	private static readonly FieldCodec<ConditionInfo> _repeated_ForceShowCond_codec = FieldCodec.ForMessage(34u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> ForceShowCond_ = CommonFields.DefaultConditionInfos;

	public const int IsAssetReplaceFieldNumber = 5;

	private bool IsAssetReplace_;

	public const int IconFieldNumber = 6;

	private string Icon_ = "";

	public const int IconNHXFieldNumber = 7;

	private string IconNHX_ = "";

	public const int OpenGMTFieldNumber = 8;

	private string OpenGMT_ = "";

	public const int HeadResPathFieldNumber = 9;

	private string HeadResPath_ = "";

	public const int FrameFieldNumber = 10;

	private int Frame_;

	public const int HeadSignResPathFieldNumber = 11;

	private string HeadSignResPath_ = "";

	public const int HeadSignStateFieldNumber = 12;

	private string HeadSignState_ = "";

	public const int SmallIconFieldNumber = 13;

	private string SmallIcon_ = "";

	public const int MissionIdFieldNumber = 14;

	private int MissionId_;

	public const int PeakLabelImageFieldNumber = 15;

	private string PeakLabelImage_ = "";

	public const int IsSwimFieldNumber = 16;

	private bool IsSwim_;

	public const int PutInIdentityTagFieldNumber = 17;

	private int PutInIdentityTag_;

	public const int UnlockItemIdFieldNumber = 18;

	private int UnlockItemId_;

	public const int SubTabIndexFieldNumber = 19;

	private int SubTabIndex_;

	public const int VideoIdFieldNumber = 20;

	private int VideoId_;

	public const int NameStrKeyFieldNumber = 21;

	private string NameStrKey_ = "";

	public const int SourceStrKeyFieldNumber = 22;

	private string SourceStrKey_ = "";

	public const int DescStrKeyFieldNumber = 23;

	private string DescStrKey_ = "";

	public const int HeadSignNameStrKeyFieldNumber = 24;

	private string HeadSignNameStrKey_ = "";

	public const int StoreLabelNameStrKeyFieldNumber = 25;

	private string StoreLabelNameStrKey_ = "";

	public const int PeakLabelDescStrKeyFieldNumber = 26;

	private string PeakLabelDescStrKey_ = "";

	public ConfigDataCharacterShowInfo OwnCharShowInfo => ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(ID);

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterSkinInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterSkinInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool IsForceShow
	{
		get
		{
			return IsForceShow_;
		}
		set
		{
			IsForceShow_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> ForceShowCond => ForceShowCond_;

	[DebuggerNonUserCode]
	public bool IsAssetReplace
	{
		get
		{
			return IsAssetReplace_;
		}
		set
		{
			IsAssetReplace_ = value;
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
	public string IconNHX
	{
		get
		{
			return IconNHX_;
		}
		set
		{
			IconNHX_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OpenGMT
	{
		get
		{
			return OpenGMT_;
		}
		set
		{
			OpenGMT_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HeadResPath
	{
		get
		{
			return HeadResPath_;
		}
		set
		{
			HeadResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Frame
	{
		get
		{
			return Frame_;
		}
		set
		{
			Frame_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string HeadSignResPath
	{
		get
		{
			return HeadSignResPath_;
		}
		set
		{
			HeadSignResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HeadSignState
	{
		get
		{
			return HeadSignState_;
		}
		set
		{
			HeadSignState_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SmallIcon
	{
		get
		{
			return SmallIcon_;
		}
		set
		{
			SmallIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int MissionId
	{
		get
		{
			return MissionId_;
		}
		set
		{
			MissionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PeakLabelImage
	{
		get
		{
			return PeakLabelImage_;
		}
		set
		{
			PeakLabelImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsSwim
	{
		get
		{
			return IsSwim_;
		}
		set
		{
			IsSwim_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PutInIdentityTag
	{
		get
		{
			return PutInIdentityTag_;
		}
		set
		{
			PutInIdentityTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockItemId
	{
		get
		{
			return UnlockItemId_;
		}
		set
		{
			UnlockItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SubTabIndex
	{
		get
		{
			return SubTabIndex_;
		}
		set
		{
			SubTabIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int VideoId
	{
		get
		{
			return VideoId_;
		}
		set
		{
			VideoId_ = value;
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
	public string SourceStrKey
	{
		get
		{
			return SourceStrKey_;
		}
		set
		{
			SourceStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Source => ConfigDataUtils._0024Shb(SourceStrKey);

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
	public string HeadSignNameStrKey
	{
		get
		{
			return HeadSignNameStrKey_;
		}
		set
		{
			HeadSignNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string HeadSignName => ConfigDataUtils._0024Shb(HeadSignNameStrKey);

	[DebuggerNonUserCode]
	public string StoreLabelNameStrKey
	{
		get
		{
			return StoreLabelNameStrKey_;
		}
		set
		{
			StoreLabelNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string StoreLabelName => ConfigDataUtils._0024Shb(StoreLabelNameStrKey);

	[DebuggerNonUserCode]
	public string PeakLabelDescStrKey
	{
		get
		{
			return PeakLabelDescStrKey_;
		}
		set
		{
			PeakLabelDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string PeakLabelDesc => ConfigDataUtils._0024Shb(PeakLabelDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCharacterSkinInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterSkinInfo(ConfigDataCharacterSkinInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		IsForceShow_ = p1.IsForceShow_;
		ForceShowCond_ = p1.ForceShowCond_.Clone();
		IsAssetReplace_ = p1.IsAssetReplace_;
		Icon_ = p1.Icon_;
		IconNHX_ = p1.IconNHX_;
		OpenGMT_ = p1.OpenGMT_;
		HeadResPath_ = p1.HeadResPath_;
		Frame_ = p1.Frame_;
		HeadSignResPath_ = p1.HeadSignResPath_;
		HeadSignState_ = p1.HeadSignState_;
		SmallIcon_ = p1.SmallIcon_;
		MissionId_ = p1.MissionId_;
		PeakLabelImage_ = p1.PeakLabelImage_;
		IsSwim_ = p1.IsSwim_;
		PutInIdentityTag_ = p1.PutInIdentityTag_;
		UnlockItemId_ = p1.UnlockItemId_;
		SubTabIndex_ = p1.SubTabIndex_;
		VideoId_ = p1.VideoId_;
		NameStrKey_ = p1.NameStrKey_;
		SourceStrKey_ = p1.SourceStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		HeadSignNameStrKey_ = p1.HeadSignNameStrKey_;
		StoreLabelNameStrKey_ = p1.StoreLabelNameStrKey_;
		PeakLabelDescStrKey_ = p1.PeakLabelDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterSkinInfo Clone()
	{
		return new ConfigDataCharacterSkinInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterSkinInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterSkinInfo p1)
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
		if (IsForceShow != p1.IsForceShow)
		{
			return false;
		}
		if (!ForceShowCond_.Equals(p1.ForceShowCond_))
		{
			return false;
		}
		if (IsAssetReplace != p1.IsAssetReplace)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (IconNHX != p1.IconNHX)
		{
			return false;
		}
		if (OpenGMT != p1.OpenGMT)
		{
			return false;
		}
		if (HeadResPath != p1.HeadResPath)
		{
			return false;
		}
		if (Frame != p1.Frame)
		{
			return false;
		}
		if (HeadSignResPath != p1.HeadSignResPath)
		{
			return false;
		}
		if (HeadSignState != p1.HeadSignState)
		{
			return false;
		}
		if (SmallIcon != p1.SmallIcon)
		{
			return false;
		}
		if (MissionId != p1.MissionId)
		{
			return false;
		}
		if (PeakLabelImage != p1.PeakLabelImage)
		{
			return false;
		}
		if (IsSwim != p1.IsSwim)
		{
			return false;
		}
		if (PutInIdentityTag != p1.PutInIdentityTag)
		{
			return false;
		}
		if (UnlockItemId != p1.UnlockItemId)
		{
			return false;
		}
		if (SubTabIndex != p1.SubTabIndex)
		{
			return false;
		}
		if (VideoId != p1.VideoId)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (SourceStrKey != p1.SourceStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		if (HeadSignNameStrKey != p1.HeadSignNameStrKey)
		{
			return false;
		}
		if (StoreLabelNameStrKey != p1.StoreLabelNameStrKey)
		{
			return false;
		}
		if (PeakLabelDescStrKey != p1.PeakLabelDescStrKey)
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
		if (IsForceShow)
		{
			num ^= IsForceShow.GetHashCode();
		}
		num ^= ForceShowCond_.GetHashCode();
		if (IsAssetReplace)
		{
			num ^= IsAssetReplace.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (IconNHX.Length != 0)
		{
			num ^= IconNHX.GetHashCode();
		}
		if (OpenGMT.Length != 0)
		{
			num ^= OpenGMT.GetHashCode();
		}
		if (HeadResPath.Length != 0)
		{
			num ^= HeadResPath.GetHashCode();
		}
		if (Frame != 0)
		{
			num ^= Frame.GetHashCode();
		}
		if (HeadSignResPath.Length != 0)
		{
			num ^= HeadSignResPath.GetHashCode();
		}
		if (HeadSignState.Length != 0)
		{
			num ^= HeadSignState.GetHashCode();
		}
		if (SmallIcon.Length != 0)
		{
			num ^= SmallIcon.GetHashCode();
		}
		if (MissionId != 0)
		{
			num ^= MissionId.GetHashCode();
		}
		if (PeakLabelImage.Length != 0)
		{
			num ^= PeakLabelImage.GetHashCode();
		}
		if (IsSwim)
		{
			num ^= IsSwim.GetHashCode();
		}
		if (PutInIdentityTag != 0)
		{
			num ^= PutInIdentityTag.GetHashCode();
		}
		if (UnlockItemId != 0)
		{
			num ^= UnlockItemId.GetHashCode();
		}
		if (SubTabIndex != 0)
		{
			num ^= SubTabIndex.GetHashCode();
		}
		if (VideoId != 0)
		{
			num ^= VideoId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (SourceStrKey.Length != 0)
		{
			num ^= SourceStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (HeadSignNameStrKey.Length != 0)
		{
			num ^= HeadSignNameStrKey.GetHashCode();
		}
		if (StoreLabelNameStrKey.Length != 0)
		{
			num ^= StoreLabelNameStrKey.GetHashCode();
		}
		if (PeakLabelDescStrKey.Length != 0)
		{
			num ^= PeakLabelDescStrKey.GetHashCode();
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
		if (IsForceShow)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsForceShow);
		}
		ForceShowCond_.WriteTo(p1, _repeated_ForceShowCond_codec);
		if (IsAssetReplace)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsAssetReplace);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(Icon);
		}
		if (IconNHX.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(IconNHX);
		}
		if (OpenGMT.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(OpenGMT);
		}
		if (HeadResPath.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(HeadResPath);
		}
		if (Frame != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(Frame);
		}
		if (HeadSignResPath.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(HeadSignResPath);
		}
		if (HeadSignState.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(HeadSignState);
		}
		if (SmallIcon.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(SmallIcon);
		}
		if (MissionId != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(MissionId);
		}
		if (PeakLabelImage.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(PeakLabelImage);
		}
		if (IsSwim)
		{
			p1.WriteRawTag(128, 1);
			p1.WriteBool(IsSwim);
		}
		if (PutInIdentityTag != 0)
		{
			p1.WriteRawTag(136, 1);
			p1.WriteInt32(PutInIdentityTag);
		}
		if (UnlockItemId != 0)
		{
			p1.WriteRawTag(144, 1);
			p1.WriteInt32(UnlockItemId);
		}
		if (SubTabIndex != 0)
		{
			p1.WriteRawTag(152, 1);
			p1.WriteInt32(SubTabIndex);
		}
		if (VideoId != 0)
		{
			p1.WriteRawTag(160, 1);
			p1.WriteInt32(VideoId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(170, 1);
			p1.WriteString(NameStrKey);
		}
		if (SourceStrKey.Length != 0)
		{
			p1.WriteRawTag(178, 1);
			p1.WriteString(SourceStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(186, 1);
			p1.WriteString(DescStrKey);
		}
		if (HeadSignNameStrKey.Length != 0)
		{
			p1.WriteRawTag(194, 1);
			p1.WriteString(HeadSignNameStrKey);
		}
		if (StoreLabelNameStrKey.Length != 0)
		{
			p1.WriteRawTag(202, 1);
			p1.WriteString(StoreLabelNameStrKey);
		}
		if (PeakLabelDescStrKey.Length != 0)
		{
			p1.WriteRawTag(210, 1);
			p1.WriteString(PeakLabelDescStrKey);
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
		if (IsForceShow)
		{
			num += 2;
		}
		num += ForceShowCond_.CalculateSize(_repeated_ForceShowCond_codec);
		if (IsAssetReplace)
		{
			num += 2;
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (IconNHX.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IconNHX);
		}
		if (OpenGMT.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OpenGMT);
		}
		if (HeadResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HeadResPath);
		}
		if (Frame != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Frame);
		}
		if (HeadSignResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HeadSignResPath);
		}
		if (HeadSignState.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HeadSignState);
		}
		if (SmallIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SmallIcon);
		}
		if (MissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionId);
		}
		if (PeakLabelImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PeakLabelImage);
		}
		if (IsSwim)
		{
			num += 3;
		}
		if (PutInIdentityTag != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PutInIdentityTag);
		}
		if (UnlockItemId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(UnlockItemId);
		}
		if (SubTabIndex != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SubTabIndex);
		}
		if (VideoId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(VideoId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (SourceStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SourceStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (HeadSignNameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(HeadSignNameStrKey);
		}
		if (StoreLabelNameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(StoreLabelNameStrKey);
		}
		if (PeakLabelDescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PeakLabelDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterSkinInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.IsForceShow)
		{
			IsForceShow = p1.IsForceShow;
		}
		if (ForceShowCond_ == CommonFields.DefaultConditionInfos)
		{
			ForceShowCond_ = CommonFields.TempConditionInfos;
			ForceShowCond_.Add(p1.ForceShowCond_);
			if (ForceShowCond_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				ForceShowCond_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			ForceShowCond_.Add(p1.ForceShowCond_);
		}
		if (p1.IsAssetReplace)
		{
			IsAssetReplace = p1.IsAssetReplace;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.IconNHX.Length != 0)
		{
			IconNHX = p1.IconNHX;
		}
		if (p1.OpenGMT.Length != 0)
		{
			OpenGMT = p1.OpenGMT;
		}
		if (p1.HeadResPath.Length != 0)
		{
			HeadResPath = p1.HeadResPath;
		}
		if (p1.Frame != 0)
		{
			Frame = p1.Frame;
		}
		if (p1.HeadSignResPath.Length != 0)
		{
			HeadSignResPath = p1.HeadSignResPath;
		}
		if (p1.HeadSignState.Length != 0)
		{
			HeadSignState = p1.HeadSignState;
		}
		if (p1.SmallIcon.Length != 0)
		{
			SmallIcon = p1.SmallIcon;
		}
		if (p1.MissionId != 0)
		{
			MissionId = p1.MissionId;
		}
		if (p1.PeakLabelImage.Length != 0)
		{
			PeakLabelImage = p1.PeakLabelImage;
		}
		if (p1.IsSwim)
		{
			IsSwim = p1.IsSwim;
		}
		if (p1.PutInIdentityTag != 0)
		{
			PutInIdentityTag = p1.PutInIdentityTag;
		}
		if (p1.UnlockItemId != 0)
		{
			UnlockItemId = p1.UnlockItemId;
		}
		if (p1.SubTabIndex != 0)
		{
			SubTabIndex = p1.SubTabIndex;
		}
		if (p1.VideoId != 0)
		{
			VideoId = p1.VideoId;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.SourceStrKey.Length != 0)
		{
			SourceStrKey = p1.SourceStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
		}
		if (p1.HeadSignNameStrKey.Length != 0)
		{
			HeadSignNameStrKey = p1.HeadSignNameStrKey;
		}
		if (p1.StoreLabelNameStrKey.Length != 0)
		{
			StoreLabelNameStrKey = p1.StoreLabelNameStrKey;
		}
		if (p1.PeakLabelDescStrKey.Length != 0)
		{
			PeakLabelDescStrKey = p1.PeakLabelDescStrKey;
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
				IsForceShow = p1.ReadBool();
				break;
			case 34u:
				if (ForceShowCond_ == CommonFields.DefaultConditionInfos)
				{
					ForceShowCond_ = CommonFields.TempConditionInfos;
					ForceShowCond_.AddEntriesFrom(p1, _repeated_ForceShowCond_codec);
					if (ForceShowCond_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						ForceShowCond_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					ForceShowCond_.AddEntriesFrom(p1, _repeated_ForceShowCond_codec);
				}
				break;
			case 40u:
				IsAssetReplace = p1.ReadBool();
				break;
			case 50u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 58u:
				IconNHX = string.Intern(p1.ReadString());
				break;
			case 66u:
				OpenGMT = string.Intern(p1.ReadString());
				break;
			case 74u:
				HeadResPath = string.Intern(p1.ReadString());
				break;
			case 80u:
				Frame = p1.ReadInt32();
				break;
			case 90u:
				HeadSignResPath = string.Intern(p1.ReadString());
				break;
			case 98u:
				HeadSignState = string.Intern(p1.ReadString());
				break;
			case 106u:
				SmallIcon = string.Intern(p1.ReadString());
				break;
			case 112u:
				MissionId = p1.ReadInt32();
				break;
			case 122u:
				PeakLabelImage = string.Intern(p1.ReadString());
				break;
			case 128u:
				IsSwim = p1.ReadBool();
				break;
			case 136u:
				PutInIdentityTag = p1.ReadInt32();
				break;
			case 144u:
				UnlockItemId = p1.ReadInt32();
				break;
			case 152u:
				SubTabIndex = p1.ReadInt32();
				break;
			case 160u:
				VideoId = p1.ReadInt32();
				break;
			case 170u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 178u:
				SourceStrKey = string.Intern(p1.ReadString());
				break;
			case 186u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 194u:
				HeadSignNameStrKey = string.Intern(p1.ReadString());
				break;
			case 202u:
				StoreLabelNameStrKey = string.Intern(p1.ReadString());
				break;
			case 210u:
				PeakLabelDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
