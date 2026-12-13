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

	public string Content => ConfigDataUtils._0024MGb(ContentStrKey);

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaXiYouShow()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaXiYouShow(ConfigDataUnrealSeaXiYouShow _1)
		: this()
	{
		ID_ = _1.ID_;
		SectionShow_ = _1.SectionShow_.Clone();
		ShowItems_ = _1.ShowItems_.Clone();
		ShowSpineAsset_ = _1.ShowSpineAsset_;
		ShowAsset_ = _1.ShowAsset_;
		ContentSound_ = _1.ContentSound_;
		BGState_ = _1.BGState_;
		ContentStrKey_ = _1.ContentStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaXiYouShow Clone()
	{
		return new ConfigDataUnrealSeaXiYouShow(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataUnrealSeaXiYouShow);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaXiYouShow _1)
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
		if (!SectionShow_.Equals(_1.SectionShow_))
		{
			return false;
		}
		if (!ShowItems_.Equals(_1.ShowItems_))
		{
			return false;
		}
		if (ShowSpineAsset != _1.ShowSpineAsset)
		{
			return false;
		}
		if (ShowAsset != _1.ShowAsset)
		{
			return false;
		}
		if (ContentSound != _1.ContentSound)
		{
			return false;
		}
		if (BGState != _1.BGState)
		{
			return false;
		}
		if (ContentStrKey != _1.ContentStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		SectionShow_.WriteTo(_1, _repeated_SectionShow_codec);
		ShowItems_.WriteTo(_1, _repeated_ShowItems_codec);
		if (ShowSpineAsset.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(ShowSpineAsset);
		}
		if (ShowAsset.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(ShowAsset);
		}
		if (ContentSound.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(ContentSound);
		}
		if (BGState.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(BGState);
		}
		if (ContentStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(ContentStrKey);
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
	public void MergeFrom(ConfigDataUnrealSeaXiYouShow _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (SectionShow_ == CommonFields.DefaultSectionShows)
		{
			SectionShow_ = CommonFields.TempSectionShows;
			SectionShow_.Add(_1.SectionShow_);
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
			SectionShow_.Add(_1.SectionShow_);
		}
		if (ShowItems_ == CommonFields.DefaultInts)
		{
			ShowItems_ = CommonFields.TempInts;
			ShowItems_.Add(_1.ShowItems_);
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
			ShowItems_.Add(_1.ShowItems_);
		}
		if (_1.ShowSpineAsset.Length != 0)
		{
			ShowSpineAsset = _1.ShowSpineAsset;
		}
		if (_1.ShowAsset.Length != 0)
		{
			ShowAsset = _1.ShowAsset;
		}
		if (_1.ContentSound.Length != 0)
		{
			ContentSound = _1.ContentSound;
		}
		if (_1.BGState.Length != 0)
		{
			BGState = _1.BGState;
		}
		if (_1.ContentStrKey.Length != 0)
		{
			ContentStrKey = _1.ContentStrKey;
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
				if (SectionShow_ == CommonFields.DefaultSectionShows)
				{
					SectionShow_ = CommonFields.TempSectionShows;
					SectionShow_.AddEntriesFrom(_1, _repeated_SectionShow_codec);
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
					SectionShow_.AddEntriesFrom(_1, _repeated_SectionShow_codec);
				}
				break;
			case 32u:
			case 34u:
				if (ShowItems_ == CommonFields.DefaultInts)
				{
					ShowItems_ = CommonFields.TempInts;
					ShowItems_.AddEntriesFrom(_1, _repeated_ShowItems_codec);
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
					ShowItems_.AddEntriesFrom(_1, _repeated_ShowItems_codec);
				}
				break;
			case 42u:
				ShowSpineAsset = string.Intern(_1.ReadString());
				break;
			case 50u:
				ShowAsset = string.Intern(_1.ReadString());
				break;
			case 58u:
				ContentSound = string.Intern(_1.ReadString());
				break;
			case 66u:
				BGState = string.Intern(_1.ReadString());
				break;
			case 74u:
				ContentStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
