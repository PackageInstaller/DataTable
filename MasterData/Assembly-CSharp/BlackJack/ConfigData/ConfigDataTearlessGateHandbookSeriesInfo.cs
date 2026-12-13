using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateHandbookSeriesInfo : IMessage<ConfigDataTearlessGateHandbookSeriesInfo>, IMessage, IEquatable<ConfigDataTearlessGateHandbookSeriesInfo>, IDeepCloneable<ConfigDataTearlessGateHandbookSeriesInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateHandbookSeriesInfo> _parser = new MessageParser<ConfigDataTearlessGateHandbookSeriesInfo>(() => new ConfigDataTearlessGateHandbookSeriesInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ChapterIdFieldNumber = 3;

	private int ChapterId_;

	public const int ItemIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ItemIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> ItemIds_ = CommonFields.DefaultInts;

	public const int RewardFieldNumber = 5;

	private int Reward_;

	public const int NameStrKeyFieldNumber = 6;

	private string NameStrKey_ = "";

	public const int BackgroundStoryStrKeyFieldNumber = 7;

	private string BackgroundStoryStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateHandbookSeriesInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateHandbookSeriesInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ChapterId
	{
		get
		{
			return ChapterId_;
		}
		set
		{
			ChapterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ItemIds => ItemIds_;

	[DebuggerNonUserCode]
	public int Reward
	{
		get
		{
			return Reward_;
		}
		set
		{
			Reward_ = value;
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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string BackgroundStoryStrKey
	{
		get
		{
			return BackgroundStoryStrKey_;
		}
		set
		{
			BackgroundStoryStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BackgroundStory => ConfigDataUtils._0024MGb(BackgroundStoryStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateHandbookSeriesInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateHandbookSeriesInfo(ConfigDataTearlessGateHandbookSeriesInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ChapterId_ = _1.ChapterId_;
		ItemIds_ = _1.ItemIds_.Clone();
		Reward_ = _1.Reward_;
		NameStrKey_ = _1.NameStrKey_;
		BackgroundStoryStrKey_ = _1.BackgroundStoryStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateHandbookSeriesInfo Clone()
	{
		return new ConfigDataTearlessGateHandbookSeriesInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateHandbookSeriesInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateHandbookSeriesInfo _1)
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
		if (ChapterId != _1.ChapterId)
		{
			return false;
		}
		if (!ItemIds_.Equals(_1.ItemIds_))
		{
			return false;
		}
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (BackgroundStoryStrKey != _1.BackgroundStoryStrKey)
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
		if (ChapterId != 0)
		{
			num ^= ChapterId.GetHashCode();
		}
		num ^= ItemIds_.GetHashCode();
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (BackgroundStoryStrKey.Length != 0)
		{
			num ^= BackgroundStoryStrKey.GetHashCode();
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
		if (ChapterId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ChapterId);
		}
		ItemIds_.WriteTo(_1, _repeated_ItemIds_codec);
		if (Reward != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Reward);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(NameStrKey);
		}
		if (BackgroundStoryStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(BackgroundStoryStrKey);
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
		if (ChapterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChapterId);
		}
		num += ItemIds_.CalculateSize(_repeated_ItemIds_codec);
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (BackgroundStoryStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BackgroundStoryStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateHandbookSeriesInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ChapterId != 0)
		{
			ChapterId = _1.ChapterId;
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
		if (_1.Reward != 0)
		{
			Reward = _1.Reward;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.BackgroundStoryStrKey.Length != 0)
		{
			BackgroundStoryStrKey = _1.BackgroundStoryStrKey;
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
				ChapterId = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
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
			case 40u:
				Reward = _1.ReadInt32();
				break;
			case 50u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				BackgroundStoryStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
