using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataStorySumItemInfo : IMessage<ConfigDataStorySumItemInfo>, IMessage, IEquatable<ConfigDataStorySumItemInfo>, IDeepCloneable<ConfigDataStorySumItemInfo>
{
	private static readonly MessageParser<ConfigDataStorySumItemInfo> _parser = new MessageParser<ConfigDataStorySumItemInfo>(() => new ConfigDataStorySumItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GameFunTypeFieldNumber = 3;

	private GameFunctionType GameFunType_;

	public const int JumpGameFunTypeFieldNumber = 4;

	private static readonly FieldCodec<StoryJumpInfo> _repeated_JumpGameFunType_codec = FieldCodec.ForMessage(34u, StoryJumpInfo.Parser);

	private RepeatedField<StoryJumpInfo> JumpGameFunType_ = CommonFields.DefaultStoryJumpInfos;

	public const int OpenConditionFieldNumber = 5;

	private static readonly FieldCodec<ConditionInfo> _repeated_OpenCondition_codec = FieldCodec.ForMessage(42u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> OpenCondition_ = CommonFields.DefaultConditionInfos;

	public const int FunParamFieldNumber = 6;

	private static readonly FieldCodec<SSItemParam> _repeated_FunParam_codec = FieldCodec.ForMessage(50u, SSItemParam.Parser);

	private RepeatedField<SSItemParam> FunParam_ = CommonFields.DefaultSSItemParams;

	public const int ExcludeProcessIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_ExcludeProcessIds_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> ExcludeProcessIds_ = CommonFields.DefaultInts;

	public const int ExcludeDropIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_ExcludeDropIds_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> ExcludeDropIds_ = CommonFields.DefaultInts;

	public const int ItemIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_ItemIds_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> ItemIds_ = CommonFields.DefaultInts;

	public const int BGImageFieldNumber = 10;

	private string BGImage_ = "";

	public const int SubSmallBGImageFieldNumber = 11;

	private string SubSmallBGImage_ = "";

	public const int IconFieldNumber = 12;

	private string Icon_ = "";

	public const int SubBorderTagFieldNumber = 13;

	private string SubBorderTag_ = "";

	public const int AdjustPosFieldNumber = 14;

	private static readonly FieldCodec<OffsetScale> _repeated_AdjustPos_codec = FieldCodec.ForMessage(114u, OffsetScale.Parser);

	private RepeatedField<OffsetScale> AdjustPos_ = CommonFields.DefaultOffsetScales;

	public const int TitleStrKeyFieldNumber = 15;

	private string TitleStrKey_ = "";

	public const int TitleTagStrKeyFieldNumber = 16;

	private string TitleTagStrKey_ = "";

	public const int SubTitleStrKeyFieldNumber = 17;

	private string SubTitleStrKey_ = "";

	public const int DescStrKeyFieldNumber = 18;

	private string DescStrKey_ = "";

	public const int SubBottomTagStrKeyFieldNumber = 19;

	private string SubBottomTagStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataStorySumItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataStorySumItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public GameFunctionType GameFunType
	{
		get
		{
			return GameFunType_;
		}
		set
		{
			GameFunType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<StoryJumpInfo> JumpGameFunType => JumpGameFunType_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> OpenCondition => OpenCondition_;

	[DebuggerNonUserCode]
	public RepeatedField<SSItemParam> FunParam => FunParam_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ExcludeProcessIds => ExcludeProcessIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ExcludeDropIds => ExcludeDropIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ItemIds => ItemIds_;

	[DebuggerNonUserCode]
	public string BGImage
	{
		get
		{
			return BGImage_;
		}
		set
		{
			BGImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string SubSmallBGImage
	{
		get
		{
			return SubSmallBGImage_;
		}
		set
		{
			SubSmallBGImage_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string SubBorderTag
	{
		get
		{
			return SubBorderTag_;
		}
		set
		{
			SubBorderTag_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<OffsetScale> AdjustPos => AdjustPos_;

	[DebuggerNonUserCode]
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024kGb(TitleStrKey);

	[DebuggerNonUserCode]
	public string TitleTagStrKey
	{
		get
		{
			return TitleTagStrKey_;
		}
		set
		{
			TitleTagStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TitleTag => ConfigDataUtils._0024kGb(TitleTagStrKey);

	[DebuggerNonUserCode]
	public string SubTitleStrKey
	{
		get
		{
			return SubTitleStrKey_;
		}
		set
		{
			SubTitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SubTitle => ConfigDataUtils._0024kGb(SubTitleStrKey);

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
	public string SubBottomTagStrKey
	{
		get
		{
			return SubBottomTagStrKey_;
		}
		set
		{
			SubBottomTagStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SubBottomTag => ConfigDataUtils._0024kGb(SubBottomTagStrKey);

	[DebuggerNonUserCode]
	public ConfigDataStorySumItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataStorySumItemInfo(ConfigDataStorySumItemInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GameFunType_ = _1.GameFunType_;
		JumpGameFunType_ = _1.JumpGameFunType_.Clone();
		OpenCondition_ = _1.OpenCondition_.Clone();
		FunParam_ = _1.FunParam_.Clone();
		ExcludeProcessIds_ = _1.ExcludeProcessIds_.Clone();
		ExcludeDropIds_ = _1.ExcludeDropIds_.Clone();
		ItemIds_ = _1.ItemIds_.Clone();
		BGImage_ = _1.BGImage_;
		SubSmallBGImage_ = _1.SubSmallBGImage_;
		Icon_ = _1.Icon_;
		SubBorderTag_ = _1.SubBorderTag_;
		AdjustPos_ = _1.AdjustPos_.Clone();
		TitleStrKey_ = _1.TitleStrKey_;
		TitleTagStrKey_ = _1.TitleTagStrKey_;
		SubTitleStrKey_ = _1.SubTitleStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		SubBottomTagStrKey_ = _1.SubBottomTagStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStorySumItemInfo Clone()
	{
		return new ConfigDataStorySumItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataStorySumItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStorySumItemInfo _1)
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
		if (GameFunType != _1.GameFunType)
		{
			return false;
		}
		if (!JumpGameFunType_.Equals(_1.JumpGameFunType_))
		{
			return false;
		}
		if (!OpenCondition_.Equals(_1.OpenCondition_))
		{
			return false;
		}
		if (!FunParam_.Equals(_1.FunParam_))
		{
			return false;
		}
		if (!ExcludeProcessIds_.Equals(_1.ExcludeProcessIds_))
		{
			return false;
		}
		if (!ExcludeDropIds_.Equals(_1.ExcludeDropIds_))
		{
			return false;
		}
		if (!ItemIds_.Equals(_1.ItemIds_))
		{
			return false;
		}
		if (BGImage != _1.BGImage)
		{
			return false;
		}
		if (SubSmallBGImage != _1.SubSmallBGImage)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (SubBorderTag != _1.SubBorderTag)
		{
			return false;
		}
		if (!AdjustPos_.Equals(_1.AdjustPos_))
		{
			return false;
		}
		if (TitleStrKey != _1.TitleStrKey)
		{
			return false;
		}
		if (TitleTagStrKey != _1.TitleTagStrKey)
		{
			return false;
		}
		if (SubTitleStrKey != _1.SubTitleStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		if (SubBottomTagStrKey != _1.SubBottomTagStrKey)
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
		if (GameFunType != GameFunctionType.GameFunctionType_None)
		{
			num ^= GameFunType.GetHashCode();
		}
		num ^= JumpGameFunType_.GetHashCode();
		num ^= OpenCondition_.GetHashCode();
		num ^= FunParam_.GetHashCode();
		num ^= ExcludeProcessIds_.GetHashCode();
		num ^= ExcludeDropIds_.GetHashCode();
		num ^= ItemIds_.GetHashCode();
		if (BGImage.Length != 0)
		{
			num ^= BGImage.GetHashCode();
		}
		if (SubSmallBGImage.Length != 0)
		{
			num ^= SubSmallBGImage.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (SubBorderTag.Length != 0)
		{
			num ^= SubBorderTag.GetHashCode();
		}
		num ^= AdjustPos_.GetHashCode();
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
		}
		if (TitleTagStrKey.Length != 0)
		{
			num ^= TitleTagStrKey.GetHashCode();
		}
		if (SubTitleStrKey.Length != 0)
		{
			num ^= SubTitleStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (SubBottomTagStrKey.Length != 0)
		{
			num ^= SubBottomTagStrKey.GetHashCode();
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
		if (GameFunType != GameFunctionType.GameFunctionType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)GameFunType);
		}
		JumpGameFunType_.WriteTo(_1, _repeated_JumpGameFunType_codec);
		OpenCondition_.WriteTo(_1, _repeated_OpenCondition_codec);
		FunParam_.WriteTo(_1, _repeated_FunParam_codec);
		ExcludeProcessIds_.WriteTo(_1, _repeated_ExcludeProcessIds_codec);
		ExcludeDropIds_.WriteTo(_1, _repeated_ExcludeDropIds_codec);
		ItemIds_.WriteTo(_1, _repeated_ItemIds_codec);
		if (BGImage.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(BGImage);
		}
		if (SubSmallBGImage.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(SubSmallBGImage);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(Icon);
		}
		if (SubBorderTag.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(SubBorderTag);
		}
		AdjustPos_.WriteTo(_1, _repeated_AdjustPos_codec);
		if (TitleStrKey.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(TitleStrKey);
		}
		if (TitleTagStrKey.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(TitleTagStrKey);
		}
		if (SubTitleStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(SubTitleStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteString(DescStrKey);
		}
		if (SubBottomTagStrKey.Length != 0)
		{
			_1.WriteRawTag(154, 1);
			_1.WriteString(SubBottomTagStrKey);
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
		if (GameFunType != GameFunctionType.GameFunctionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GameFunType);
		}
		num += JumpGameFunType_.CalculateSize(_repeated_JumpGameFunType_codec);
		num += OpenCondition_.CalculateSize(_repeated_OpenCondition_codec);
		num += FunParam_.CalculateSize(_repeated_FunParam_codec);
		num += ExcludeProcessIds_.CalculateSize(_repeated_ExcludeProcessIds_codec);
		num += ExcludeDropIds_.CalculateSize(_repeated_ExcludeDropIds_codec);
		num += ItemIds_.CalculateSize(_repeated_ItemIds_codec);
		if (BGImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BGImage);
		}
		if (SubSmallBGImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SubSmallBGImage);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (SubBorderTag.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SubBorderTag);
		}
		num += AdjustPos_.CalculateSize(_repeated_AdjustPos_codec);
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (TitleTagStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(TitleTagStrKey);
		}
		if (SubTitleStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SubTitleStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (SubBottomTagStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SubBottomTagStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataStorySumItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.GameFunType != GameFunctionType.GameFunctionType_None)
		{
			GameFunType = _1.GameFunType;
		}
		if (JumpGameFunType_ == CommonFields.DefaultStoryJumpInfos)
		{
			JumpGameFunType_ = CommonFields.TempStoryJumpInfos;
			JumpGameFunType_.Add(_1.JumpGameFunType_);
			if (JumpGameFunType_.Count != 0)
			{
				CommonFields.TempStoryJumpInfos = new RepeatedField<StoryJumpInfo>();
			}
			else
			{
				JumpGameFunType_ = CommonFields.DefaultStoryJumpInfos;
			}
		}
		else
		{
			JumpGameFunType_.Add(_1.JumpGameFunType_);
		}
		if (OpenCondition_ == CommonFields.DefaultConditionInfos)
		{
			OpenCondition_ = CommonFields.TempConditionInfos;
			OpenCondition_.Add(_1.OpenCondition_);
			if (OpenCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				OpenCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			OpenCondition_.Add(_1.OpenCondition_);
		}
		if (FunParam_ == CommonFields.DefaultSSItemParams)
		{
			FunParam_ = CommonFields.TempSSItemParams;
			FunParam_.Add(_1.FunParam_);
			if (FunParam_.Count != 0)
			{
				CommonFields.TempSSItemParams = new RepeatedField<SSItemParam>();
			}
			else
			{
				FunParam_ = CommonFields.DefaultSSItemParams;
			}
		}
		else
		{
			FunParam_.Add(_1.FunParam_);
		}
		if (ExcludeProcessIds_ == CommonFields.DefaultInts)
		{
			ExcludeProcessIds_ = CommonFields.TempInts;
			ExcludeProcessIds_.Add(_1.ExcludeProcessIds_);
			if (ExcludeProcessIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ExcludeProcessIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ExcludeProcessIds_.Add(_1.ExcludeProcessIds_);
		}
		if (ExcludeDropIds_ == CommonFields.DefaultInts)
		{
			ExcludeDropIds_ = CommonFields.TempInts;
			ExcludeDropIds_.Add(_1.ExcludeDropIds_);
			if (ExcludeDropIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ExcludeDropIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ExcludeDropIds_.Add(_1.ExcludeDropIds_);
		}
		if (ItemIds_ == CommonFields.DefaultInts)
		{
			ItemIds_ = CommonFields.TempInts;
			ItemIds_.Add(_1.ItemIds_);
			if (ItemIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ItemIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ItemIds_.Add(_1.ItemIds_);
		}
		if (_1.BGImage.Length != 0)
		{
			BGImage = _1.BGImage;
		}
		if (_1.SubSmallBGImage.Length != 0)
		{
			SubSmallBGImage = _1.SubSmallBGImage;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.SubBorderTag.Length != 0)
		{
			SubBorderTag = _1.SubBorderTag;
		}
		if (AdjustPos_ == CommonFields.DefaultOffsetScales)
		{
			AdjustPos_ = CommonFields.TempOffsetScales;
			AdjustPos_.Add(_1.AdjustPos_);
			if (AdjustPos_.Count != 0)
			{
				CommonFields.TempOffsetScales = new RepeatedField<OffsetScale>();
			}
			else
			{
				AdjustPos_ = CommonFields.DefaultOffsetScales;
			}
		}
		else
		{
			AdjustPos_.Add(_1.AdjustPos_);
		}
		if (_1.TitleStrKey.Length != 0)
		{
			TitleStrKey = _1.TitleStrKey;
		}
		if (_1.TitleTagStrKey.Length != 0)
		{
			TitleTagStrKey = _1.TitleTagStrKey;
		}
		if (_1.SubTitleStrKey.Length != 0)
		{
			SubTitleStrKey = _1.SubTitleStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
		}
		if (_1.SubBottomTagStrKey.Length != 0)
		{
			SubBottomTagStrKey = _1.SubBottomTagStrKey;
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
				GameFunType_ = (GameFunctionType)_1.ReadEnum();
				break;
			case 34u:
				if (JumpGameFunType_ == CommonFields.DefaultStoryJumpInfos)
				{
					JumpGameFunType_ = CommonFields.TempStoryJumpInfos;
					JumpGameFunType_.AddEntriesFrom(_1, _repeated_JumpGameFunType_codec);
					if (JumpGameFunType_.Count != 0)
					{
						CommonFields.TempStoryJumpInfos = new RepeatedField<StoryJumpInfo>();
					}
					else
					{
						JumpGameFunType_ = CommonFields.DefaultStoryJumpInfos;
					}
				}
				else
				{
					JumpGameFunType_.AddEntriesFrom(_1, _repeated_JumpGameFunType_codec);
				}
				break;
			case 42u:
				if (OpenCondition_ == CommonFields.DefaultConditionInfos)
				{
					OpenCondition_ = CommonFields.TempConditionInfos;
					OpenCondition_.AddEntriesFrom(_1, _repeated_OpenCondition_codec);
					if (OpenCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						OpenCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					OpenCondition_.AddEntriesFrom(_1, _repeated_OpenCondition_codec);
				}
				break;
			case 50u:
				if (FunParam_ == CommonFields.DefaultSSItemParams)
				{
					FunParam_ = CommonFields.TempSSItemParams;
					FunParam_.AddEntriesFrom(_1, _repeated_FunParam_codec);
					if (FunParam_.Count != 0)
					{
						CommonFields.TempSSItemParams = new RepeatedField<SSItemParam>();
					}
					else
					{
						FunParam_ = CommonFields.DefaultSSItemParams;
					}
				}
				else
				{
					FunParam_.AddEntriesFrom(_1, _repeated_FunParam_codec);
				}
				break;
			case 56u:
			case 58u:
				if (ExcludeProcessIds_ == CommonFields.DefaultInts)
				{
					ExcludeProcessIds_ = CommonFields.TempInts;
					ExcludeProcessIds_.AddEntriesFrom(_1, _repeated_ExcludeProcessIds_codec);
					if (ExcludeProcessIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ExcludeProcessIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ExcludeProcessIds_.AddEntriesFrom(_1, _repeated_ExcludeProcessIds_codec);
				}
				break;
			case 64u:
			case 66u:
				if (ExcludeDropIds_ == CommonFields.DefaultInts)
				{
					ExcludeDropIds_ = CommonFields.TempInts;
					ExcludeDropIds_.AddEntriesFrom(_1, _repeated_ExcludeDropIds_codec);
					if (ExcludeDropIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ExcludeDropIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ExcludeDropIds_.AddEntriesFrom(_1, _repeated_ExcludeDropIds_codec);
				}
				break;
			case 72u:
			case 74u:
				if (ItemIds_ == CommonFields.DefaultInts)
				{
					ItemIds_ = CommonFields.TempInts;
					ItemIds_.AddEntriesFrom(_1, _repeated_ItemIds_codec);
					if (ItemIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ItemIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ItemIds_.AddEntriesFrom(_1, _repeated_ItemIds_codec);
				}
				break;
			case 82u:
				BGImage = string.Intern(_1.ReadString());
				break;
			case 90u:
				SubSmallBGImage = string.Intern(_1.ReadString());
				break;
			case 98u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 106u:
				SubBorderTag = string.Intern(_1.ReadString());
				break;
			case 114u:
				if (AdjustPos_ == CommonFields.DefaultOffsetScales)
				{
					AdjustPos_ = CommonFields.TempOffsetScales;
					AdjustPos_.AddEntriesFrom(_1, _repeated_AdjustPos_codec);
					if (AdjustPos_.Count != 0)
					{
						CommonFields.TempOffsetScales = new RepeatedField<OffsetScale>();
					}
					else
					{
						AdjustPos_ = CommonFields.DefaultOffsetScales;
					}
				}
				else
				{
					AdjustPos_.AddEntriesFrom(_1, _repeated_AdjustPos_codec);
				}
				break;
			case 122u:
				TitleStrKey = string.Intern(_1.ReadString());
				break;
			case 130u:
				TitleTagStrKey = string.Intern(_1.ReadString());
				break;
			case 138u:
				SubTitleStrKey = string.Intern(_1.ReadString());
				break;
			case 146u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 154u:
				SubBottomTagStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
