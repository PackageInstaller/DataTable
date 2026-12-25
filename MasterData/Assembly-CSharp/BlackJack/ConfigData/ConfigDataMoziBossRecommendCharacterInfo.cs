using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMoziBossRecommendCharacterInfo : IMessage<ConfigDataMoziBossRecommendCharacterInfo>, IMessage, IEquatable<ConfigDataMoziBossRecommendCharacterInfo>, IDeepCloneable<ConfigDataMoziBossRecommendCharacterInfo>
{
	private static readonly MessageParser<ConfigDataMoziBossRecommendCharacterInfo> _parser = new MessageParser<ConfigDataMoziBossRecommendCharacterInfo>(() => new ConfigDataMoziBossRecommendCharacterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ContentIdFieldNumber = 3;

	private int ContentId_;

	public const int SortFieldNumber = 4;

	private int Sort_;

	public const int CharIdFieldNumber = 5;

	private int CharId_;

	public const int ScoreOfRewardFieldNumber = 6;

	private int ScoreOfReward_;

	public const int BufIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_BufIds_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> BufIds_ = CommonFields.DefaultInts;

	public const int IsSpecialFieldNumber = 8;

	private bool IsSpecial_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMoziBossRecommendCharacterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMoziBossRecommendCharacterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ContentId
	{
		get
		{
			return ContentId_;
		}
		set
		{
			ContentId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Sort
	{
		get
		{
			return Sort_;
		}
		set
		{
			Sort_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ScoreOfReward
	{
		get
		{
			return ScoreOfReward_;
		}
		set
		{
			ScoreOfReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BufIds => BufIds_;

	[DebuggerNonUserCode]
	public bool IsSpecial
	{
		get
		{
			return IsSpecial_;
		}
		set
		{
			IsSpecial_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziBossRecommendCharacterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziBossRecommendCharacterInfo(ConfigDataMoziBossRecommendCharacterInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ContentId_ = p1.ContentId_;
		Sort_ = p1.Sort_;
		CharId_ = p1.CharId_;
		ScoreOfReward_ = p1.ScoreOfReward_;
		BufIds_ = p1.BufIds_.Clone();
		IsSpecial_ = p1.IsSpecial_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziBossRecommendCharacterInfo Clone()
	{
		return new ConfigDataMoziBossRecommendCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMoziBossRecommendCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoziBossRecommendCharacterInfo p1)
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
		if (ContentId != p1.ContentId)
		{
			return false;
		}
		if (Sort != p1.Sort)
		{
			return false;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (ScoreOfReward != p1.ScoreOfReward)
		{
			return false;
		}
		if (!BufIds_.Equals(p1.BufIds_))
		{
			return false;
		}
		if (IsSpecial != p1.IsSpecial)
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
		if (ContentId != 0)
		{
			num ^= ContentId.GetHashCode();
		}
		if (Sort != 0)
		{
			num ^= Sort.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (ScoreOfReward != 0)
		{
			num ^= ScoreOfReward.GetHashCode();
		}
		num ^= BufIds_.GetHashCode();
		if (IsSpecial)
		{
			num ^= IsSpecial.GetHashCode();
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
		if (ContentId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ContentId);
		}
		if (Sort != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Sort);
		}
		if (CharId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CharId);
		}
		if (ScoreOfReward != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ScoreOfReward);
		}
		BufIds_.WriteTo(p1, _repeated_BufIds_codec);
		if (IsSpecial)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(IsSpecial);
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
		if (ContentId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ContentId);
		}
		if (Sort != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Sort);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (ScoreOfReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScoreOfReward);
		}
		num += BufIds_.CalculateSize(_repeated_BufIds_codec);
		if (IsSpecial)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMoziBossRecommendCharacterInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ContentId != 0)
		{
			ContentId = p1.ContentId;
		}
		if (p1.Sort != 0)
		{
			Sort = p1.Sort;
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		if (p1.ScoreOfReward != 0)
		{
			ScoreOfReward = p1.ScoreOfReward;
		}
		if (BufIds_ == CommonFields.DefaultInts)
		{
			BufIds_ = CommonFields.TempInts;
			BufIds_.Add(p1.BufIds_);
			if (BufIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BufIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BufIds_.Add(p1.BufIds_);
		}
		if (p1.IsSpecial)
		{
			IsSpecial = p1.IsSpecial;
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
				ContentId = p1.ReadInt32();
				break;
			case 32u:
				Sort = p1.ReadInt32();
				break;
			case 40u:
				CharId = p1.ReadInt32();
				break;
			case 48u:
				ScoreOfReward = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (BufIds_ == CommonFields.DefaultInts)
				{
					BufIds_ = CommonFields.TempInts;
					BufIds_.AddEntriesFrom(p1, _repeated_BufIds_codec);
					if (BufIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BufIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BufIds_.AddEntriesFrom(p1, _repeated_BufIds_codec);
				}
				break;
			case 64u:
				IsSpecial = p1.ReadBool();
				break;
			}
		}
	}
}
