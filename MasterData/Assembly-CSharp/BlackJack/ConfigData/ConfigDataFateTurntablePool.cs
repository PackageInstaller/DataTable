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
	public ConfigDataFateTurntablePool(ConfigDataFateTurntablePool _1)
		: this()
	{
		ID_ = _1.ID_;
		LotteryTime_ = _1.LotteryTime_;
		PoolConf_ = _1.PoolConf_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFateTurntablePool Clone()
	{
		return new ConfigDataFateTurntablePool(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFateTurntablePool);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFateTurntablePool _1)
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
		if (LotteryTime != _1.LotteryTime)
		{
			return false;
		}
		if (!PoolConf_.Equals(_1.PoolConf_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (LotteryTime != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LotteryTime);
		}
		PoolConf_.WriteTo(_1, _repeated_PoolConf_codec);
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
	public void MergeFrom(ConfigDataFateTurntablePool _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.LotteryTime != 0)
		{
			LotteryTime = _1.LotteryTime;
		}
		if (PoolConf_ == CommonFields.DefaultInts)
		{
			PoolConf_ = CommonFields.TempInts;
			PoolConf_.Add(_1.PoolConf_);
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
			PoolConf_.Add(_1.PoolConf_);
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
				LotteryTime = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (PoolConf_ == CommonFields.DefaultInts)
				{
					PoolConf_ = CommonFields.TempInts;
					PoolConf_.AddEntriesFrom(_1, _repeated_PoolConf_codec);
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
					PoolConf_.AddEntriesFrom(_1, _repeated_PoolConf_codec);
				}
				break;
			}
		}
	}
}
