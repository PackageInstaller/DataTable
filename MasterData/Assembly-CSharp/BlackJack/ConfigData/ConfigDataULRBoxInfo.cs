using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataULRBoxInfo : IMessage<ConfigDataULRBoxInfo>, IMessage, IEquatable<ConfigDataULRBoxInfo>, IDeepCloneable<ConfigDataULRBoxInfo>
{
	private static Dictionary<int, ConfigDataULRBoxInfo> s_activity2ULRBox = new Dictionary<int, ConfigDataULRBoxInfo>();

	private static readonly MessageParser<ConfigDataULRBoxInfo> _parser = new MessageParser<ConfigDataULRBoxInfo>(() => new ConfigDataULRBoxInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NormalUnlockCondsFieldNumber = 3;

	private static readonly FieldCodec<ConditionInfo> _repeated_NormalUnlockConds_codec = FieldCodec.ForMessage(26u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> NormalUnlockConds_ = CommonFields.DefaultConditionInfos;

	public const int NormalUnlockItemFieldNumber = 4;

	private int NormalUnlockItem_;

	public const int ULRUnlockItemFieldNumber = 5;

	private int ULRUnlockItem_;

	public const int BoxStoryIdFieldNumber = 6;

	private int BoxStoryId_;

	public const int BoxCardIdFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_BoxCardId_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> BoxCardId_ = CommonFields.DefaultInts;

	public const int CDPackResPathFieldNumber = 8;

	private string CDPackResPath_ = "";

	public const int DiscResPathFieldNumber = 9;

	private string DiscResPath_ = "";

	public const int CDContentsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_CDContents_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> CDContents_ = CommonFields.DefaultInts;

	public const int OtherIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_OtherIds_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> OtherIds_ = CommonFields.DefaultInts;

	public const int PreviewCDIdFieldNumber = 12;

	private int PreviewCDId_;

	public const int ShowUnlockTipFieldNumber = 13;

	private int ShowUnlockTip_;

	public const int NameStrKeyFieldNumber = 14;

	private string NameStrKey_ = "";

	public const int CDTitle1StrKeyFieldNumber = 15;

	private string CDTitle1StrKey_ = "";

	public const int CDTitle2StrKeyFieldNumber = 16;

	private string CDTitle2StrKey_ = "";

	public ConfigDataULRBoxStoryInfo BoxStory { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataULRBoxInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataULRBoxInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ConditionInfo> NormalUnlockConds => NormalUnlockConds_;

	[DebuggerNonUserCode]
	public int NormalUnlockItem
	{
		get
		{
			return NormalUnlockItem_;
		}
		set
		{
			NormalUnlockItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ULRUnlockItem
	{
		get
		{
			return ULRUnlockItem_;
		}
		set
		{
			ULRUnlockItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BoxStoryId
	{
		get
		{
			return BoxStoryId_;
		}
		set
		{
			BoxStoryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BoxCardId => BoxCardId_;

	[DebuggerNonUserCode]
	public string CDPackResPath
	{
		get
		{
			return CDPackResPath_;
		}
		set
		{
			CDPackResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DiscResPath
	{
		get
		{
			return DiscResPath_;
		}
		set
		{
			DiscResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CDContents => CDContents_;

	[DebuggerNonUserCode]
	public RepeatedField<int> OtherIds => OtherIds_;

	[DebuggerNonUserCode]
	public int PreviewCDId
	{
		get
		{
			return PreviewCDId_;
		}
		set
		{
			PreviewCDId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ShowUnlockTip
	{
		get
		{
			return ShowUnlockTip_;
		}
		set
		{
			ShowUnlockTip_ = value;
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
	public string CDTitle1StrKey
	{
		get
		{
			return CDTitle1StrKey_;
		}
		set
		{
			CDTitle1StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CDTitle1 => ConfigDataUtils._0024kGb(CDTitle1StrKey);

	[DebuggerNonUserCode]
	public string CDTitle2StrKey
	{
		get
		{
			return CDTitle2StrKey_;
		}
		set
		{
			CDTitle2StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CDTitle2 => ConfigDataUtils._0024kGb(CDTitle2StrKey);

	public bool NeedListenEvent()
	{
		return NormalUnlockConds.Count > 0;
	}

	public bool CanUseItemUnlockNormalVersion(int _1)
	{
		if (NormalUnlockItem <= 0)
		{
			return false;
		}
		return NormalUnlockItem == _1;
	}

	public bool CanUseItemUnlockULRVersion(int _1)
	{
		if (ULRUnlockItem <= 0)
		{
			return false;
		}
		return ULRUnlockItem == _1;
	}

	public int GetRelatedUnrealSeaSetting()
	{
		if (BoxStory == null)
		{
			return 0;
		}
		return BoxStory.CharStoryId;
	}

	public static void RegistULRBox(int _1, ConfigDataULRBoxInfo _1)
	{
		s_activity2ULRBox.set_Item(_1, _1);
	}

	public static ConfigDataULRBoxInfo GetULRBoxOfActivityId(int _1)
	{
		if (!s_activity2ULRBox.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	[DebuggerNonUserCode]
	public ConfigDataULRBoxInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataULRBoxInfo(ConfigDataULRBoxInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NormalUnlockConds_ = _1.NormalUnlockConds_.Clone();
		NormalUnlockItem_ = _1.NormalUnlockItem_;
		ULRUnlockItem_ = _1.ULRUnlockItem_;
		BoxStoryId_ = _1.BoxStoryId_;
		BoxCardId_ = _1.BoxCardId_.Clone();
		CDPackResPath_ = _1.CDPackResPath_;
		DiscResPath_ = _1.DiscResPath_;
		CDContents_ = _1.CDContents_.Clone();
		OtherIds_ = _1.OtherIds_.Clone();
		PreviewCDId_ = _1.PreviewCDId_;
		ShowUnlockTip_ = _1.ShowUnlockTip_;
		NameStrKey_ = _1.NameStrKey_;
		CDTitle1StrKey_ = _1.CDTitle1StrKey_;
		CDTitle2StrKey_ = _1.CDTitle2StrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataULRBoxInfo Clone()
	{
		return new ConfigDataULRBoxInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataULRBoxInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataULRBoxInfo _1)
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
		if (!NormalUnlockConds_.Equals(_1.NormalUnlockConds_))
		{
			return false;
		}
		if (NormalUnlockItem != _1.NormalUnlockItem)
		{
			return false;
		}
		if (ULRUnlockItem != _1.ULRUnlockItem)
		{
			return false;
		}
		if (BoxStoryId != _1.BoxStoryId)
		{
			return false;
		}
		if (!BoxCardId_.Equals(_1.BoxCardId_))
		{
			return false;
		}
		if (CDPackResPath != _1.CDPackResPath)
		{
			return false;
		}
		if (DiscResPath != _1.DiscResPath)
		{
			return false;
		}
		if (!CDContents_.Equals(_1.CDContents_))
		{
			return false;
		}
		if (!OtherIds_.Equals(_1.OtherIds_))
		{
			return false;
		}
		if (PreviewCDId != _1.PreviewCDId)
		{
			return false;
		}
		if (ShowUnlockTip != _1.ShowUnlockTip)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (CDTitle1StrKey != _1.CDTitle1StrKey)
		{
			return false;
		}
		if (CDTitle2StrKey != _1.CDTitle2StrKey)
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
		num ^= NormalUnlockConds_.GetHashCode();
		if (NormalUnlockItem != 0)
		{
			num ^= NormalUnlockItem.GetHashCode();
		}
		if (ULRUnlockItem != 0)
		{
			num ^= ULRUnlockItem.GetHashCode();
		}
		if (BoxStoryId != 0)
		{
			num ^= BoxStoryId.GetHashCode();
		}
		num ^= BoxCardId_.GetHashCode();
		if (CDPackResPath.Length != 0)
		{
			num ^= CDPackResPath.GetHashCode();
		}
		if (DiscResPath.Length != 0)
		{
			num ^= DiscResPath.GetHashCode();
		}
		num ^= CDContents_.GetHashCode();
		num ^= OtherIds_.GetHashCode();
		if (PreviewCDId != 0)
		{
			num ^= PreviewCDId.GetHashCode();
		}
		if (ShowUnlockTip != 0)
		{
			num ^= ShowUnlockTip.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (CDTitle1StrKey.Length != 0)
		{
			num ^= CDTitle1StrKey.GetHashCode();
		}
		if (CDTitle2StrKey.Length != 0)
		{
			num ^= CDTitle2StrKey.GetHashCode();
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
		NormalUnlockConds_.WriteTo(_1, _repeated_NormalUnlockConds_codec);
		if (NormalUnlockItem != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(NormalUnlockItem);
		}
		if (ULRUnlockItem != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ULRUnlockItem);
		}
		if (BoxStoryId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(BoxStoryId);
		}
		BoxCardId_.WriteTo(_1, _repeated_BoxCardId_codec);
		if (CDPackResPath.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(CDPackResPath);
		}
		if (DiscResPath.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(DiscResPath);
		}
		CDContents_.WriteTo(_1, _repeated_CDContents_codec);
		OtherIds_.WriteTo(_1, _repeated_OtherIds_codec);
		if (PreviewCDId != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(PreviewCDId);
		}
		if (ShowUnlockTip != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(ShowUnlockTip);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(NameStrKey);
		}
		if (CDTitle1StrKey.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(CDTitle1StrKey);
		}
		if (CDTitle2StrKey.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(CDTitle2StrKey);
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
		num += NormalUnlockConds_.CalculateSize(_repeated_NormalUnlockConds_codec);
		if (NormalUnlockItem != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalUnlockItem);
		}
		if (ULRUnlockItem != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ULRUnlockItem);
		}
		if (BoxStoryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BoxStoryId);
		}
		num += BoxCardId_.CalculateSize(_repeated_BoxCardId_codec);
		if (CDPackResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CDPackResPath);
		}
		if (DiscResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DiscResPath);
		}
		num += CDContents_.CalculateSize(_repeated_CDContents_codec);
		num += OtherIds_.CalculateSize(_repeated_OtherIds_codec);
		if (PreviewCDId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreviewCDId);
		}
		if (ShowUnlockTip != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowUnlockTip);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (CDTitle1StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CDTitle1StrKey);
		}
		if (CDTitle2StrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CDTitle2StrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataULRBoxInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (NormalUnlockConds_ == CommonFields.DefaultConditionInfos)
		{
			NormalUnlockConds_ = CommonFields.TempConditionInfos;
			NormalUnlockConds_.Add(_1.NormalUnlockConds_);
			if (NormalUnlockConds_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				NormalUnlockConds_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			NormalUnlockConds_.Add(_1.NormalUnlockConds_);
		}
		if (_1.NormalUnlockItem != 0)
		{
			NormalUnlockItem = _1.NormalUnlockItem;
		}
		if (_1.ULRUnlockItem != 0)
		{
			ULRUnlockItem = _1.ULRUnlockItem;
		}
		if (_1.BoxStoryId != 0)
		{
			BoxStoryId = _1.BoxStoryId;
		}
		if (BoxCardId_ == CommonFields.DefaultInts)
		{
			BoxCardId_ = CommonFields.TempInts;
			BoxCardId_.Add(_1.BoxCardId_);
			if (BoxCardId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BoxCardId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BoxCardId_.Add(_1.BoxCardId_);
		}
		if (_1.CDPackResPath.Length != 0)
		{
			CDPackResPath = _1.CDPackResPath;
		}
		if (_1.DiscResPath.Length != 0)
		{
			DiscResPath = _1.DiscResPath;
		}
		if (CDContents_ == CommonFields.DefaultInts)
		{
			CDContents_ = CommonFields.TempInts;
			CDContents_.Add(_1.CDContents_);
			if (CDContents_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CDContents_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CDContents_.Add(_1.CDContents_);
		}
		if (OtherIds_ == CommonFields.DefaultInts)
		{
			OtherIds_ = CommonFields.TempInts;
			OtherIds_.Add(_1.OtherIds_);
			if (OtherIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OtherIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OtherIds_.Add(_1.OtherIds_);
		}
		if (_1.PreviewCDId != 0)
		{
			PreviewCDId = _1.PreviewCDId;
		}
		if (_1.ShowUnlockTip != 0)
		{
			ShowUnlockTip = _1.ShowUnlockTip;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.CDTitle1StrKey.Length != 0)
		{
			CDTitle1StrKey = _1.CDTitle1StrKey;
		}
		if (_1.CDTitle2StrKey.Length != 0)
		{
			CDTitle2StrKey = _1.CDTitle2StrKey;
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
				if (NormalUnlockConds_ == CommonFields.DefaultConditionInfos)
				{
					NormalUnlockConds_ = CommonFields.TempConditionInfos;
					NormalUnlockConds_.AddEntriesFrom(_1, _repeated_NormalUnlockConds_codec);
					if (NormalUnlockConds_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						NormalUnlockConds_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					NormalUnlockConds_.AddEntriesFrom(_1, _repeated_NormalUnlockConds_codec);
				}
				break;
			case 32u:
				NormalUnlockItem = _1.ReadInt32();
				break;
			case 40u:
				ULRUnlockItem = _1.ReadInt32();
				break;
			case 48u:
				BoxStoryId = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (BoxCardId_ == CommonFields.DefaultInts)
				{
					BoxCardId_ = CommonFields.TempInts;
					BoxCardId_.AddEntriesFrom(_1, _repeated_BoxCardId_codec);
					if (BoxCardId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BoxCardId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BoxCardId_.AddEntriesFrom(_1, _repeated_BoxCardId_codec);
				}
				break;
			case 66u:
				CDPackResPath = string.Intern(_1.ReadString());
				break;
			case 74u:
				DiscResPath = string.Intern(_1.ReadString());
				break;
			case 80u:
			case 82u:
				if (CDContents_ == CommonFields.DefaultInts)
				{
					CDContents_ = CommonFields.TempInts;
					CDContents_.AddEntriesFrom(_1, _repeated_CDContents_codec);
					if (CDContents_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CDContents_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CDContents_.AddEntriesFrom(_1, _repeated_CDContents_codec);
				}
				break;
			case 88u:
			case 90u:
				if (OtherIds_ == CommonFields.DefaultInts)
				{
					OtherIds_ = CommonFields.TempInts;
					OtherIds_.AddEntriesFrom(_1, _repeated_OtherIds_codec);
					if (OtherIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OtherIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OtherIds_.AddEntriesFrom(_1, _repeated_OtherIds_codec);
				}
				break;
			case 96u:
				PreviewCDId = _1.ReadInt32();
				break;
			case 104u:
				ShowUnlockTip = _1.ReadInt32();
				break;
			case 114u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 122u:
				CDTitle1StrKey = string.Intern(_1.ReadString());
				break;
			case 130u:
				CDTitle2StrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
