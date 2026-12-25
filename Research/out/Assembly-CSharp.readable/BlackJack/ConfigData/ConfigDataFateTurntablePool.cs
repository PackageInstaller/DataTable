using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFateTurntablePool : IMessage<ConfigDataFateTurntablePool>, IMessage, IEquatable<ConfigDataFateTurntablePool>, IDeepCloneable<ConfigDataFateTurntablePool>
{
	private static readonly MessageParser<ConfigDataFateTurntablePool> _parser = new MessageParser<ConfigDataFateTurntablePool>(() => new ConfigDataFateTurntablePool());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LotteryTimeFieldNumber = 3;

	private int LotteryTime_;

	public const int PoolConfFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_PoolConf_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> PoolConf_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFateTurntablePool> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFateTurntablePoolReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int LotteryTime
	{
		get
		{
			return LotteryTime_;
		}
		set
		{
			LotteryTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PoolConf => PoolConf_;

	[DebuggerNonUserCode]
	public ConfigDataFateTurntablePool()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFateTurntablePool(ConfigDataFateTurntablePool p1)
		: this()
	{
		ID_ = p1.ID_;
		LotteryTime_ = p1.LotteryTime_;
		PoolConf_ = p1.PoolConf_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFateTurntablePool Clone()
	{
		return new ConfigDataFateTurntablePool(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFateTurntablePool);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFateTurntablePool p1)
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
		if (LotteryTime != p1.LotteryTime)
		{
			return false;
		}
		if (!PoolConf_.Equals(p1.PoolConf_))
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
		if (LotteryTime != 0)
		{
			num ^= LotteryTime.GetHashCode();
		}
		num ^= PoolConf_.GetHashCode();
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
		if (LotteryTime != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LotteryTime);
		}
		PoolConf_.WriteTo(p1, _repeated_PoolConf_codec);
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
		if (LotteryTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LotteryTime);
		}
		num += PoolConf_.CalculateSize(_repeated_PoolConf_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFateTurntablePool p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.LotteryTime != 0)
		{
			LotteryTime = p1.LotteryTime;
		}
		if (PoolConf_ == CommonFields.DefaultInts)
		{
			PoolConf_ = CommonFields.TempInts;
			PoolConf_.Add(p1.PoolConf_);
			if (PoolConf_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PoolConf_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PoolConf_.Add(p1.PoolConf_);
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
				LotteryTime = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (PoolConf_ == CommonFields.DefaultInts)
				{
					PoolConf_ = CommonFields.TempInts;
					PoolConf_.AddEntriesFrom(p1, _repeated_PoolConf_codec);
					if (PoolConf_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PoolConf_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PoolConf_.AddEntriesFrom(p1, _repeated_PoolConf_codec);
				}
				break;
			}
		}
	}
}
