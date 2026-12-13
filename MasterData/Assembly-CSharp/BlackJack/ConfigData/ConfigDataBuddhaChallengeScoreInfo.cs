using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBuddhaChallengeScoreInfo : IMessage<ConfigDataBuddhaChallengeScoreInfo>, IMessage, IEquatable<ConfigDataBuddhaChallengeScoreInfo>, IDeepCloneable<ConfigDataBuddhaChallengeScoreInfo>
{
	private static readonly MessageParser<ConfigDataBuddhaChallengeScoreInfo> _parser = new MessageParser<ConfigDataBuddhaChallengeScoreInfo>(() => new ConfigDataBuddhaChallengeScoreInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Level_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> Level_ = CommonFields.DefaultInts;

	public const int ScoreFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_Score_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> Score_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBuddhaChallengeScoreInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBuddhaChallengeScoreInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> Level => Level_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Score => Score_;

	[DebuggerNonUserCode]
	public ConfigDataBuddhaChallengeScoreInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaChallengeScoreInfo(ConfigDataBuddhaChallengeScoreInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Level_ = _1.Level_.Clone();
		Score_ = _1.Score_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaChallengeScoreInfo Clone()
	{
		return new ConfigDataBuddhaChallengeScoreInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBuddhaChallengeScoreInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBuddhaChallengeScoreInfo _1)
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
		if (!Level_.Equals(_1.Level_))
		{
			return false;
		}
		if (!Score_.Equals(_1.Score_))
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
		num ^= Level_.GetHashCode();
		num ^= Score_.GetHashCode();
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
		Level_.WriteTo(_1, _repeated_Level_codec);
		Score_.WriteTo(_1, _repeated_Score_codec);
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
		num += Level_.CalculateSize(_repeated_Level_codec);
		num += Score_.CalculateSize(_repeated_Score_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBuddhaChallengeScoreInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (Level_ == CommonFields.DefaultInts)
		{
			Level_ = CommonFields.TempInts;
			Level_.Add(_1.Level_);
			if (Level_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Level_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Level_.Add(_1.Level_);
		}
		if (Score_ == CommonFields.DefaultInts)
		{
			Score_ = CommonFields.TempInts;
			Score_.Add(_1.Score_);
			if (Score_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Score_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Score_.Add(_1.Score_);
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
			case 26u:
				if (Level_ == CommonFields.DefaultInts)
				{
					Level_ = CommonFields.TempInts;
					Level_.AddEntriesFrom(_1, _repeated_Level_codec);
					if (Level_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Level_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Level_.AddEntriesFrom(_1, _repeated_Level_codec);
				}
				break;
			case 32u:
			case 34u:
				if (Score_ == CommonFields.DefaultInts)
				{
					Score_ = CommonFields.TempInts;
					Score_.AddEntriesFrom(_1, _repeated_Score_codec);
					if (Score_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Score_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Score_.AddEntriesFrom(_1, _repeated_Score_codec);
				}
				break;
			}
		}
	}
}
