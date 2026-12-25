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
	public ConfigDataLostExpRetrievalInfo(ConfigDataLostExpRetrievalInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MinLevel_ = p1.MinLevel_;
		MaxLevel_ = p1.MaxLevel_;
		EachLostDayExpRewardDropId_ = p1.EachLostDayExpRewardDropId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataLostExpRetrievalInfo Clone()
	{
		return new ConfigDataLostExpRetrievalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataLostExpRetrievalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataLostExpRetrievalInfo p1)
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
		if (MinLevel != p1.MinLevel)
		{
			return false;
		}
		if (MaxLevel != p1.MaxLevel)
		{
			return false;
		}
		if (!EachLostDayExpRewardDropId_.Equals(p1.EachLostDayExpRewardDropId_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (MinLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MinLevel);
		}
		if (MaxLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MaxLevel);
		}
		EachLostDayExpRewardDropId_.WriteTo(p1, _repeated_EachLostDayExpRewardDropId_codec);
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
	public void MergeFrom(ConfigDataLostExpRetrievalInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.MinLevel != 0)
		{
			MinLevel = p1.MinLevel;
		}
		if (p1.MaxLevel != 0)
		{
			MaxLevel = p1.MaxLevel;
		}
		if (EachLostDayExpRewardDropId_ == CommonFields.DefaultInts)
		{
			EachLostDayExpRewardDropId_ = CommonFields.TempInts;
			EachLostDayExpRewardDropId_.Add(p1.EachLostDayExpRewardDropId_);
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
			EachLostDayExpRewardDropId_.Add(p1.EachLostDayExpRewardDropId_);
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
				MinLevel = p1.ReadInt32();
				break;
			case 32u:
				MaxLevel = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (EachLostDayExpRewardDropId_ == CommonFields.DefaultInts)
				{
					EachLostDayExpRewardDropId_ = CommonFields.TempInts;
					EachLostDayExpRewardDropId_.AddEntriesFrom(p1, _repeated_EachLostDayExpRewardDropId_codec);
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
					EachLostDayExpRewardDropId_.AddEntriesFrom(p1, _repeated_EachLostDayExpRewardDropId_codec);
				}
				break;
			}
		}
	}
}
