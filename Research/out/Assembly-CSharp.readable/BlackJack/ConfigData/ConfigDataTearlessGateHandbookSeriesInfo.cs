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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string BackgroundStory => ConfigDataUtils._0024Shb(BackgroundStoryStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateHandbookSeriesInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateHandbookSeriesInfo(ConfigDataTearlessGateHandbookSeriesInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ChapterId_ = p1.ChapterId_;
		ItemIds_ = p1.ItemIds_.Clone();
		Reward_ = p1.Reward_;
		NameStrKey_ = p1.NameStrKey_;
		BackgroundStoryStrKey_ = p1.BackgroundStoryStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateHandbookSeriesInfo Clone()
	{
		return new ConfigDataTearlessGateHandbookSeriesInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateHandbookSeriesInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateHandbookSeriesInfo p1)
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
		if (ChapterId != p1.ChapterId)
		{
			return false;
		}
		if (!ItemIds_.Equals(p1.ItemIds_))
		{
			return false;
		}
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (BackgroundStoryStrKey != p1.BackgroundStoryStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (ChapterId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ChapterId);
		}
		ItemIds_.WriteTo(p1, _repeated_ItemIds_codec);
		if (Reward != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Reward);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(NameStrKey);
		}
		if (BackgroundStoryStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(BackgroundStoryStrKey);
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
	public void MergeFrom(ConfigDataTearlessGateHandbookSeriesInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ChapterId != 0)
		{
			ChapterId = p1.ChapterId;
		}
		if (ItemIds_ == CommonFields.DefaultInts)
		{
			ItemIds_ = CommonFields.TempInts;
			ItemIds_.Add(p1.ItemIds_);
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
			ItemIds_.Add(p1.ItemIds_);
		}
		if (p1.Reward != 0)
		{
			Reward = p1.Reward;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.BackgroundStoryStrKey.Length != 0)
		{
			BackgroundStoryStrKey = p1.BackgroundStoryStrKey;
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
				ChapterId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (ItemIds_ == CommonFields.DefaultInts)
				{
					ItemIds_ = CommonFields.TempInts;
					ItemIds_.AddEntriesFrom(p1, _repeated_ItemIds_codec);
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
					ItemIds_.AddEntriesFrom(p1, _repeated_ItemIds_codec);
				}
				break;
			case 40u:
				Reward = p1.ReadInt32();
				break;
			case 50u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				BackgroundStoryStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
