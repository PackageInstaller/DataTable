using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaXiYouShow : IMessage<ConfigDataUnrealSeaXiYouShow>, IMessage, IEquatable<ConfigDataUnrealSeaXiYouShow>, IDeepCloneable<ConfigDataUnrealSeaXiYouShow>
{
	private static readonly MessageParser<ConfigDataUnrealSeaXiYouShow> _parser = new MessageParser<ConfigDataUnrealSeaXiYouShow>(() => new ConfigDataUnrealSeaXiYouShow());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SectionShowFieldNumber = 3;

	private static readonly FieldCodec<SectionShow> _repeated_SectionShow_codec = FieldCodec.ForMessage(26u, BlackJack.ConfigData.SectionShow.Parser);

	private RepeatedField<SectionShow> SectionShow_ = CommonFields.DefaultSectionShows;

	public const int ShowItemsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ShowItems_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> ShowItems_ = CommonFields.DefaultInts;

	public const int ShowSpineAssetFieldNumber = 5;

	private string ShowSpineAsset_ = "";

	public const int ShowAssetFieldNumber = 6;

	private string ShowAsset_ = "";

	public const int ContentSoundFieldNumber = 7;

	private string ContentSound_ = "";

	public const int BGStateFieldNumber = 8;

	private string BGState_ = "";

	public const int ContentStrKeyFieldNumber = 9;

	private string ContentStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaXiYouShow> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaXiYouShowReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<SectionShow> SectionShow => SectionShow_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ShowItems => ShowItems_;

	[DebuggerNonUserCode]
	public string ShowSpineAsset
	{
		get
		{
			return ShowSpineAsset_;
		}
		set
		{
			ShowSpineAsset_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ShowAsset
	{
		get
		{
			return ShowAsset_;
		}
		set
		{
			ShowAsset_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ContentSound
	{
		get
		{
			return ContentSound_;
		}
		set
		{
			ContentSound_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BGState
	{
		get
		{
			return BGState_;
		}
		set
		{
			BGState_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ContentStrKey
	{
		get
		{
			return ContentStrKey_;
		}
		set
		{
			ContentStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Content => ConfigDataUtils._0024Shb(ContentStrKey);

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaXiYouShow()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaXiYouShow(ConfigDataUnrealSeaXiYouShow p1)
		: this()
	{
		ID_ = p1.ID_;
		SectionShow_ = p1.SectionShow_.Clone();
		ShowItems_ = p1.ShowItems_.Clone();
		ShowSpineAsset_ = p1.ShowSpineAsset_;
		ShowAsset_ = p1.ShowAsset_;
		ContentSound_ = p1.ContentSound_;
		BGState_ = p1.BGState_;
		ContentStrKey_ = p1.ContentStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaXiYouShow Clone()
	{
		return new ConfigDataUnrealSeaXiYouShow(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUnrealSeaXiYouShow);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaXiYouShow p1)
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
		if (!SectionShow_.Equals(p1.SectionShow_))
		{
			return false;
		}
		if (!ShowItems_.Equals(p1.ShowItems_))
		{
			return false;
		}
		if (ShowSpineAsset != p1.ShowSpineAsset)
		{
			return false;
		}
		if (ShowAsset != p1.ShowAsset)
		{
			return false;
		}
		if (ContentSound != p1.ContentSound)
		{
			return false;
		}
		if (BGState != p1.BGState)
		{
			return false;
		}
		if (ContentStrKey != p1.ContentStrKey)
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
		num ^= SectionShow_.GetHashCode();
		num ^= ShowItems_.GetHashCode();
		if (ShowSpineAsset.Length != 0)
		{
			num ^= ShowSpineAsset.GetHashCode();
		}
		if (ShowAsset.Length != 0)
		{
			num ^= ShowAsset.GetHashCode();
		}
		if (ContentSound.Length != 0)
		{
			num ^= ContentSound.GetHashCode();
		}
		if (BGState.Length != 0)
		{
			num ^= BGState.GetHashCode();
		}
		if (ContentStrKey.Length != 0)
		{
			num ^= ContentStrKey.GetHashCode();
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
		SectionShow_.WriteTo(p1, _repeated_SectionShow_codec);
		ShowItems_.WriteTo(p1, _repeated_ShowItems_codec);
		if (ShowSpineAsset.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(ShowSpineAsset);
		}
		if (ShowAsset.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(ShowAsset);
		}
		if (ContentSound.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(ContentSound);
		}
		if (BGState.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(BGState);
		}
		if (ContentStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(ContentStrKey);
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
		num += SectionShow_.CalculateSize(_repeated_SectionShow_codec);
		num += ShowItems_.CalculateSize(_repeated_ShowItems_codec);
		if (ShowSpineAsset.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ShowSpineAsset);
		}
		if (ShowAsset.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ShowAsset);
		}
		if (ContentSound.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ContentSound);
		}
		if (BGState.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BGState);
		}
		if (ContentStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ContentStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnrealSeaXiYouShow p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (SectionShow_ == CommonFields.DefaultSectionShows)
		{
			SectionShow_ = CommonFields.TempSectionShows;
			SectionShow_.Add(p1.SectionShow_);
			if (SectionShow_.Count != 0)
			{
				CommonFields.TempSectionShows = new RepeatedField<SectionShow>();
			}
			else
			{
				SectionShow_ = CommonFields.DefaultSectionShows;
			}
		}
		else
		{
			SectionShow_.Add(p1.SectionShow_);
		}
		if (ShowItems_ == CommonFields.DefaultInts)
		{
			ShowItems_ = CommonFields.TempInts;
			ShowItems_.Add(p1.ShowItems_);
			if (ShowItems_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ShowItems_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ShowItems_.Add(p1.ShowItems_);
		}
		if (p1.ShowSpineAsset.Length != 0)
		{
			ShowSpineAsset = p1.ShowSpineAsset;
		}
		if (p1.ShowAsset.Length != 0)
		{
			ShowAsset = p1.ShowAsset;
		}
		if (p1.ContentSound.Length != 0)
		{
			ContentSound = p1.ContentSound;
		}
		if (p1.BGState.Length != 0)
		{
			BGState = p1.BGState;
		}
		if (p1.ContentStrKey.Length != 0)
		{
			ContentStrKey = p1.ContentStrKey;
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
				if (SectionShow_ == CommonFields.DefaultSectionShows)
				{
					SectionShow_ = CommonFields.TempSectionShows;
					SectionShow_.AddEntriesFrom(p1, _repeated_SectionShow_codec);
					if (SectionShow_.Count != 0)
					{
						CommonFields.TempSectionShows = new RepeatedField<SectionShow>();
					}
					else
					{
						SectionShow_ = CommonFields.DefaultSectionShows;
					}
				}
				else
				{
					SectionShow_.AddEntriesFrom(p1, _repeated_SectionShow_codec);
				}
				break;
			case 32u:
			case 34u:
				if (ShowItems_ == CommonFields.DefaultInts)
				{
					ShowItems_ = CommonFields.TempInts;
					ShowItems_.AddEntriesFrom(p1, _repeated_ShowItems_codec);
					if (ShowItems_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ShowItems_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ShowItems_.AddEntriesFrom(p1, _repeated_ShowItems_codec);
				}
				break;
			case 42u:
				ShowSpineAsset = string.Intern(p1.ReadString());
				break;
			case 50u:
				ShowAsset = string.Intern(p1.ReadString());
				break;
			case 58u:
				ContentSound = string.Intern(p1.ReadString());
				break;
			case 66u:
				BGState = string.Intern(p1.ReadString());
				break;
			case 74u:
				ContentStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
