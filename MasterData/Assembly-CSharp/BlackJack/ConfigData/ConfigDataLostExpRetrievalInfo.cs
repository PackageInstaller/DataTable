using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataLostExpRetrievalInfo : IMessage<ConfigDataLostExpRetrievalInfo>, IMessage, IEquatable<ConfigDataLostExpRetrievalInfo>, IDeepCloneable<ConfigDataLostExpRetrievalInfo>
{
	private static readonly MessageParser<ConfigDataLostExpRetrievalInfo> _parser = new MessageParser<ConfigDataLostExpRetrievalInfo>(() => new ConfigDataLostExpRetrievalInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MinLevelFieldNumber = 3;

	private int MinLevel_;

	public const int MaxLevelFieldNumber = 4;

	private int MaxLevel_;

	public const int EachLostDayExpRewardDropIdFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_EachLostDayExpRewardDropId_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> EachLostDayExpRewardDropId_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataLostExpRetrievalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataLostExpRetrievalInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MinLevel
	{
		get
		{
			return MinLevel_;
		}
		set
		{
			MinLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxLevel
	{
		get
		{
			return MaxLevel_;
		}
		set
		{
			MaxLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EachLostDayExpRewardDropId => EachLostDayExpRewardDropId_;

	[DebuggerNonUserCode]
	public ConfigDataLostExpRetrievalInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataLostExpRetrievalInfo(ConfigDataLostExpRetrievalInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MinLevel_ = _1.MinLevel_;
		MaxLevel_ = _1.MaxLevel_;
		EachLostDayExpRewardDropId_ = _1.EachLostDayExpRewardDropId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataLostExpRetrievalInfo Clone()
	{
		return new ConfigDataLostExpRetrievalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataLostExpRetrievalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataLostExpRetrievalInfo _1)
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
		if (MinLevel != _1.MinLevel)
		{
			return false;
		}
		if (MaxLevel != _1.MaxLevel)
		{
			return false;
		}
		if (!EachLostDayExpRewardDropId_.Equals(_1.EachLostDayExpRewardDropId_))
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
		if (MinLevel != 0)
		{
			num ^= MinLevel.GetHashCode();
		}
		if (MaxLevel != 0)
		{
			num ^= MaxLevel.GetHashCode();
		}
		num ^= EachLostDayExpRewardDropId_.GetHashCode();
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
		if (MinLevel != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MinLevel);
		}
		if (MaxLevel != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MaxLevel);
		}
		EachLostDayExpRewardDropId_.WriteTo(_1, _repeated_EachLostDayExpRewardDropId_codec);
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
		if (MinLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinLevel);
		}
		if (MaxLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxLevel);
		}
		num += EachLostDayExpRewardDropId_.CalculateSize(_repeated_EachLostDayExpRewardDropId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataLostExpRetrievalInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.MinLevel != 0)
		{
			MinLevel = _1.MinLevel;
		}
		if (_1.MaxLevel != 0)
		{
			MaxLevel = _1.MaxLevel;
		}
		if (EachLostDayExpRewardDropId_ == CommonFields.DefaultInts)
		{
			EachLostDayExpRewardDropId_ = CommonFields.TempInts;
			EachLostDayExpRewardDropId_.Add(_1.EachLostDayExpRewardDropId_);
			if (EachLostDayExpRewardDropId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EachLostDayExpRewardDropId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EachLostDayExpRewardDropId_.Add(_1.EachLostDayExpRewardDropId_);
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
				MinLevel = _1.ReadInt32();
				break;
			case 32u:
				MaxLevel = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (EachLostDayExpRewardDropId_ == CommonFields.DefaultInts)
				{
					EachLostDayExpRewardDropId_ = CommonFields.TempInts;
					EachLostDayExpRewardDropId_.AddEntriesFrom(_1, _repeated_EachLostDayExpRewardDropId_codec);
					if (EachLostDayExpRewardDropId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EachLostDayExpRewardDropId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EachLostDayExpRewardDropId_.AddEntriesFrom(_1, _repeated_EachLostDayExpRewardDropId_codec);
				}
				break;
			}
		}
	}
}
