using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterStargazingLevelRewardInfo : IMessage<ConfigDataCharacterStargazingLevelRewardInfo>, IMessage, IEquatable<ConfigDataCharacterStargazingLevelRewardInfo>, IDeepCloneable<ConfigDataCharacterStargazingLevelRewardInfo>
{
	private static readonly MessageParser<ConfigDataCharacterStargazingLevelRewardInfo> _parser = new MessageParser<ConfigDataCharacterStargazingLevelRewardInfo>(() => new ConfigDataCharacterStargazingLevelRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RewardInfoFieldNumber = 3;

	private static readonly FieldCodec<StargazingLevelRewardInfo> _repeated_RewardInfo_codec = FieldCodec.ForMessage(26u, StargazingLevelRewardInfo.Parser);

	private RepeatedField<StargazingLevelRewardInfo> RewardInfo_ = CommonFields.DefaultStargazingLevelRewardInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterStargazingLevelRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterStargazingLevelRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<StargazingLevelRewardInfo> RewardInfo => RewardInfo_;

	public int GetLevelRewardDropId(int p1)
	{
		foreach (StargazingLevelRewardInfo item in RewardInfo)
		{
			if (item.TotalLevel == p1)
			{
				return item.RewardDropId;
			}
		}
		return 0;
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterStargazingLevelRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterStargazingLevelRewardInfo(ConfigDataCharacterStargazingLevelRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RewardInfo_ = p1.RewardInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterStargazingLevelRewardInfo Clone()
	{
		return new ConfigDataCharacterStargazingLevelRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterStargazingLevelRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterStargazingLevelRewardInfo p1)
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
		if (!RewardInfo_.Equals(p1.RewardInfo_))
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
		num ^= RewardInfo_.GetHashCode();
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
		RewardInfo_.WriteTo(p1, _repeated_RewardInfo_codec);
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
		num += RewardInfo_.CalculateSize(_repeated_RewardInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterStargazingLevelRewardInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (RewardInfo_ == CommonFields.DefaultStargazingLevelRewardInfos)
		{
			RewardInfo_ = CommonFields.TempStargazingLevelRewardInfos;
			RewardInfo_.Add(p1.RewardInfo_);
			if (RewardInfo_.Count != 0)
			{
				CommonFields.TempStargazingLevelRewardInfos = new RepeatedField<StargazingLevelRewardInfo>();
			}
			else
			{
				RewardInfo_ = CommonFields.DefaultStargazingLevelRewardInfos;
			}
		}
		else
		{
			RewardInfo_.Add(p1.RewardInfo_);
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
				if (RewardInfo_ == CommonFields.DefaultStargazingLevelRewardInfos)
				{
					RewardInfo_ = CommonFields.TempStargazingLevelRewardInfos;
					RewardInfo_.AddEntriesFrom(p1, _repeated_RewardInfo_codec);
					if (RewardInfo_.Count != 0)
					{
						CommonFields.TempStargazingLevelRewardInfos = new RepeatedField<StargazingLevelRewardInfo>();
					}
					else
					{
						RewardInfo_ = CommonFields.DefaultStargazingLevelRewardInfos;
					}
				}
				else
				{
					RewardInfo_.AddEntriesFrom(p1, _repeated_RewardInfo_codec);
				}
				break;
			}
		}
	}
}
