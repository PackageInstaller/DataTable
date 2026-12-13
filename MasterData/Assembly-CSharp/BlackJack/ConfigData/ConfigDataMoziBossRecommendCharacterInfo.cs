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
	public ConfigDataMoziBossRecommendCharacterInfo(ConfigDataMoziBossRecommendCharacterInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ContentId_ = _1.ContentId_;
		Sort_ = _1.Sort_;
		CharId_ = _1.CharId_;
		ScoreOfReward_ = _1.ScoreOfReward_;
		BufIds_ = _1.BufIds_.Clone();
		IsSpecial_ = _1.IsSpecial_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoziBossRecommendCharacterInfo Clone()
	{
		return new ConfigDataMoziBossRecommendCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMoziBossRecommendCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoziBossRecommendCharacterInfo _1)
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
		if (ContentId != _1.ContentId)
		{
			return false;
		}
		if (Sort != _1.Sort)
		{
			return false;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (ScoreOfReward != _1.ScoreOfReward)
		{
			return false;
		}
		if (!BufIds_.Equals(_1.BufIds_))
		{
			return false;
		}
		if (IsSpecial != _1.IsSpecial)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ContentId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ContentId);
		}
		if (Sort != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Sort);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CharId);
		}
		if (ScoreOfReward != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ScoreOfReward);
		}
		BufIds_.WriteTo(_1, _repeated_BufIds_codec);
		if (IsSpecial)
		{
			_1.WriteRawTag(64);
			_1.WriteBool(IsSpecial);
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
	public void MergeFrom(ConfigDataMoziBossRecommendCharacterInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ContentId != 0)
		{
			ContentId = _1.ContentId;
		}
		if (_1.Sort != 0)
		{
			Sort = _1.Sort;
		}
		if (_1.CharId != 0)
		{
			CharId = _1.CharId;
		}
		if (_1.ScoreOfReward != 0)
		{
			ScoreOfReward = _1.ScoreOfReward;
		}
		if (BufIds_ == CommonFields.DefaultInts)
		{
			BufIds_ = CommonFields.TempInts;
			BufIds_.Add(_1.BufIds_);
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
			BufIds_.Add(_1.BufIds_);
		}
		if (_1.IsSpecial)
		{
			IsSpecial = _1.IsSpecial;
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
				ContentId = _1.ReadInt32();
				break;
			case 32u:
				Sort = _1.ReadInt32();
				break;
			case 40u:
				CharId = _1.ReadInt32();
				break;
			case 48u:
				ScoreOfReward = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (BufIds_ == CommonFields.DefaultInts)
				{
					BufIds_ = CommonFields.TempInts;
					BufIds_.AddEntriesFrom(_1, _repeated_BufIds_codec);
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
					BufIds_.AddEntriesFrom(_1, _repeated_BufIds_codec);
				}
				break;
			case 64u:
				IsSpecial = _1.ReadBool();
				break;
			}
		}
	}
}
