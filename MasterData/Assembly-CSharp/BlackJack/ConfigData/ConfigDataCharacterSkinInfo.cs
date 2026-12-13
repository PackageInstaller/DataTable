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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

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

	public string Source => ConfigDataUtils._0024kGb(SourceStrKey);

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

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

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

	public string HeadSignName => ConfigDataUtils._0024kGb(HeadSignNameStrKey);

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

	public string StoreLabelName => ConfigDataUtils._0024kGb(StoreLabelNameStrKey);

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

	public string PeakLabelDesc => ConfigDataUtils._0024kGb(PeakLabelDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCharacterSkinInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterSkinInfo(ConfigDataCharacterSkinInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		IsForceShow_ = _1.IsForceShow_;
		ForceShowCond_ = _1.ForceShowCond_.Clone();
		IsAssetReplace_ = _1.IsAssetReplace_;
		Icon_ = _1.Icon_;
		IconNHX_ = _1.IconNHX_;
		OpenGMT_ = _1.OpenGMT_;
		HeadResPath_ = _1.HeadResPath_;
		Frame_ = _1.Frame_;
		HeadSignResPath_ = _1.HeadSignResPath_;
		HeadSignState_ = _1.HeadSignState_;
		SmallIcon_ = _1.SmallIcon_;
		MissionId_ = _1.MissionId_;
		PeakLabelImage_ = _1.PeakLabelImage_;
		IsSwim_ = _1.IsSwim_;
		PutInIdentityTag_ = _1.PutInIdentityTag_;
		UnlockItemId_ = _1.UnlockItemId_;
		SubTabIndex_ = _1.SubTabIndex_;
		VideoId_ = _1.VideoId_;
		NameStrKey_ = _1.NameStrKey_;
		SourceStrKey_ = _1.SourceStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		HeadSignNameStrKey_ = _1.HeadSignNameStrKey_;
		StoreLabelNameStrKey_ = _1.StoreLabelNameStrKey_;
		PeakLabelDescStrKey_ = _1.PeakLabelDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterSkinInfo Clone()
	{
		return new ConfigDataCharacterSkinInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterSkinInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterSkinInfo _1)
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
		if (IsForceShow != _1.IsForceShow)
		{
			return false;
		}
		if (!ForceShowCond_.Equals(_1.ForceShowCond_))
		{
			return false;
		}
		if (IsAssetReplace != _1.IsAssetReplace)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (IconNHX != _1.IconNHX)
		{
			return false;
		}
		if (OpenGMT != _1.OpenGMT)
		{
			return false;
		}
		if (HeadResPath != _1.HeadResPath)
		{
			return false;
		}
		if (Frame != _1.Frame)
		{
			return false;
		}
		if (HeadSignResPath != _1.HeadSignResPath)
		{
			return false;
		}
		if (HeadSignState != _1.HeadSignState)
		{
			return false;
		}
		if (SmallIcon != _1.SmallIcon)
		{
			return false;
		}
		if (MissionId != _1.MissionId)
		{
			return false;
		}
		if (PeakLabelImage != _1.PeakLabelImage)
		{
			return false;
		}
		if (IsSwim != _1.IsSwim)
		{
			return false;
		}
		if (PutInIdentityTag != _1.PutInIdentityTag)
		{
			return false;
		}
		if (UnlockItemId != _1.UnlockItemId)
		{
			return false;
		}
		if (SubTabIndex != _1.SubTabIndex)
		{
			return false;
		}
		if (VideoId != _1.VideoId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (SourceStrKey != _1.SourceStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		if (HeadSignNameStrKey != _1.HeadSignNameStrKey)
		{
			return false;
		}
		if (StoreLabelNameStrKey != _1.StoreLabelNameStrKey)
		{
			return false;
		}
		if (PeakLabelDescStrKey != _1.PeakLabelDescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (IsForceShow)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsForceShow);
		}
		ForceShowCond_.WriteTo(_1, _repeated_ForceShowCond_codec);
		if (IsAssetReplace)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsAssetReplace);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Icon);
		}
		if (IconNHX.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(IconNHX);
		}
		if (OpenGMT.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(OpenGMT);
		}
		if (HeadResPath.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(HeadResPath);
		}
		if (Frame != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(Frame);
		}
		if (HeadSignResPath.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(HeadSignResPath);
		}
		if (HeadSignState.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(HeadSignState);
		}
		if (SmallIcon.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(SmallIcon);
		}
		if (MissionId != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(MissionId);
		}
		if (PeakLabelImage.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(PeakLabelImage);
		}
		if (IsSwim)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteBool(IsSwim);
		}
		if (PutInIdentityTag != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(PutInIdentityTag);
		}
		if (UnlockItemId != 0)
		{
			_1.WriteRawTag(144, 1);
			_1.WriteInt32(UnlockItemId);
		}
		if (SubTabIndex != 0)
		{
			_1.WriteRawTag(152, 1);
			_1.WriteInt32(SubTabIndex);
		}
		if (VideoId != 0)
		{
			_1.WriteRawTag(160, 1);
			_1.WriteInt32(VideoId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(170, 1);
			_1.WriteString(NameStrKey);
		}
		if (SourceStrKey.Length != 0)
		{
			_1.WriteRawTag(178, 1);
			_1.WriteString(SourceStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(186, 1);
			_1.WriteString(DescStrKey);
		}
		if (HeadSignNameStrKey.Length != 0)
		{
			_1.WriteRawTag(194, 1);
			_1.WriteString(HeadSignNameStrKey);
		}
		if (StoreLabelNameStrKey.Length != 0)
		{
			_1.WriteRawTag(202, 1);
			_1.WriteString(StoreLabelNameStrKey);
		}
		if (PeakLabelDescStrKey.Length != 0)
		{
			_1.WriteRawTag(210, 1);
			_1.WriteString(PeakLabelDescStrKey);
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
	public void MergeFrom(ConfigDataCharacterSkinInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.IsForceShow)
		{
			IsForceShow = _1.IsForceShow;
		}
		if (ForceShowCond_ == CommonFields.DefaultConditionInfos)
		{
			ForceShowCond_ = CommonFields.TempConditionInfos;
			ForceShowCond_.Add(_1.ForceShowCond_);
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
			ForceShowCond_.Add(_1.ForceShowCond_);
		}
		if (_1.IsAssetReplace)
		{
			IsAssetReplace = _1.IsAssetReplace;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.IconNHX.Length != 0)
		{
			IconNHX = _1.IconNHX;
		}
		if (_1.OpenGMT.Length != 0)
		{
			OpenGMT = _1.OpenGMT;
		}
		if (_1.HeadResPath.Length != 0)
		{
			HeadResPath = _1.HeadResPath;
		}
		if (_1.Frame != 0)
		{
			Frame = _1.Frame;
		}
		if (_1.HeadSignResPath.Length != 0)
		{
			HeadSignResPath = _1.HeadSignResPath;
		}
		if (_1.HeadSignState.Length != 0)
		{
			HeadSignState = _1.HeadSignState;
		}
		if (_1.SmallIcon.Length != 0)
		{
			SmallIcon = _1.SmallIcon;
		}
		if (_1.MissionId != 0)
		{
			MissionId = _1.MissionId;
		}
		if (_1.PeakLabelImage.Length != 0)
		{
			PeakLabelImage = _1.PeakLabelImage;
		}
		if (_1.IsSwim)
		{
			IsSwim = _1.IsSwim;
		}
		if (_1.PutInIdentityTag != 0)
		{
			PutInIdentityTag = _1.PutInIdentityTag;
		}
		if (_1.UnlockItemId != 0)
		{
			UnlockItemId = _1.UnlockItemId;
		}
		if (_1.SubTabIndex != 0)
		{
			SubTabIndex = _1.SubTabIndex;
		}
		if (_1.VideoId != 0)
		{
			VideoId = _1.VideoId;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.SourceStrKey.Length != 0)
		{
			SourceStrKey = _1.SourceStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
		}
		if (_1.HeadSignNameStrKey.Length != 0)
		{
			HeadSignNameStrKey = _1.HeadSignNameStrKey;
		}
		if (_1.StoreLabelNameStrKey.Length != 0)
		{
			StoreLabelNameStrKey = _1.StoreLabelNameStrKey;
		}
		if (_1.PeakLabelDescStrKey.Length != 0)
		{
			PeakLabelDescStrKey = _1.PeakLabelDescStrKey;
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
			case 24u:
				IsForceShow = _1.ReadBool();
				break;
			case 34u:
				if (ForceShowCond_ == CommonFields.DefaultConditionInfos)
				{
					ForceShowCond_ = CommonFields.TempConditionInfos;
					ForceShowCond_.AddEntriesFrom(_1, _repeated_ForceShowCond_codec);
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
					ForceShowCond_.AddEntriesFrom(_1, _repeated_ForceShowCond_codec);
				}
				break;
			case 40u:
				IsAssetReplace = _1.ReadBool();
				break;
			case 50u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 58u:
				IconNHX = string.Intern(_1.ReadString());
				break;
			case 66u:
				OpenGMT = string.Intern(_1.ReadString());
				break;
			case 74u:
				HeadResPath = string.Intern(_1.ReadString());
				break;
			case 80u:
				Frame = _1.ReadInt32();
				break;
			case 90u:
				HeadSignResPath = string.Intern(_1.ReadString());
				break;
			case 98u:
				HeadSignState = string.Intern(_1.ReadString());
				break;
			case 106u:
				SmallIcon = string.Intern(_1.ReadString());
				break;
			case 112u:
				MissionId = _1.ReadInt32();
				break;
			case 122u:
				PeakLabelImage = string.Intern(_1.ReadString());
				break;
			case 128u:
				IsSwim = _1.ReadBool();
				break;
			case 136u:
				PutInIdentityTag = _1.ReadInt32();
				break;
			case 144u:
				UnlockItemId = _1.ReadInt32();
				break;
			case 152u:
				SubTabIndex = _1.ReadInt32();
				break;
			case 160u:
				VideoId = _1.ReadInt32();
				break;
			case 170u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 178u:
				SourceStrKey = string.Intern(_1.ReadString());
				break;
			case 186u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 194u:
				HeadSignNameStrKey = string.Intern(_1.ReadString());
				break;
			case 202u:
				StoreLabelNameStrKey = string.Intern(_1.ReadString());
				break;
			case 210u:
				PeakLabelDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
