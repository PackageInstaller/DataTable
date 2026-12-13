using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataStaticActorPoolInfo : IMessage<ConfigDataStaticActorPoolInfo>, IMessage, IEquatable<ConfigDataStaticActorPoolInfo>, IDeepCloneable<ConfigDataStaticActorPoolInfo>
{
	private static readonly MessageParser<ConfigDataStaticActorPoolInfo> _parser = new MessageParser<ConfigDataStaticActorPoolInfo>(() => new ConfigDataStaticActorPoolInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PoolTypeFieldNumber = 3;

	private StaticActorPoolType PoolType_;

	public const int Param1FieldNumber = 4;

	private int Param1_;

	public const int FilterTypeFieldNumber = 5;

	private StaticActorPoolFilterType FilterType_;

	public const int FilterParamsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_FilterParams_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> FilterParams_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataStaticActorPoolInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataStaticActorPoolInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public StaticActorPoolType PoolType
	{
		get
		{
			return PoolType_;
		}
		set
		{
			PoolType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param1
	{
		get
		{
			return Param1_;
		}
		set
		{
			Param1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public StaticActorPoolFilterType FilterType
	{
		get
		{
			return FilterType_;
		}
		set
		{
			FilterType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FilterParams => FilterParams_;

	[DebuggerNonUserCode]
	public ConfigDataStaticActorPoolInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataStaticActorPoolInfo(ConfigDataStaticActorPoolInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PoolType_ = _1.PoolType_;
		Param1_ = _1.Param1_;
		FilterType_ = _1.FilterType_;
		FilterParams_ = _1.FilterParams_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStaticActorPoolInfo Clone()
	{
		return new ConfigDataStaticActorPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataStaticActorPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStaticActorPoolInfo _1)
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
		if (PoolType != _1.PoolType)
		{
			return false;
		}
		if (Param1 != _1.Param1)
		{
			return false;
		}
		if (FilterType != _1.FilterType)
		{
			return false;
		}
		if (!FilterParams_.Equals(_1.FilterParams_))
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
		if (PoolType != StaticActorPoolType.StaticActorPoolType_Player)
		{
			num ^= PoolType.GetHashCode();
		}
		if (Param1 != 0)
		{
			num ^= Param1.GetHashCode();
		}
		if (FilterType != StaticActorPoolFilterType.StaticActorPoolFilterType_Default)
		{
			num ^= FilterType.GetHashCode();
		}
		num ^= FilterParams_.GetHashCode();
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
		if (PoolType != StaticActorPoolType.StaticActorPoolType_Player)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)PoolType);
		}
		if (Param1 != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Param1);
		}
		if (FilterType != StaticActorPoolFilterType.StaticActorPoolFilterType_Default)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)FilterType);
		}
		FilterParams_.WriteTo(_1, _repeated_FilterParams_codec);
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
		if (PoolType != StaticActorPoolType.StaticActorPoolType_Player)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PoolType);
		}
		if (Param1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param1);
		}
		if (FilterType != StaticActorPoolFilterType.StaticActorPoolFilterType_Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FilterType);
		}
		num += FilterParams_.CalculateSize(_repeated_FilterParams_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataStaticActorPoolInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.PoolType != StaticActorPoolType.StaticActorPoolType_Player)
		{
			PoolType = _1.PoolType;
		}
		if (_1.Param1 != 0)
		{
			Param1 = _1.Param1;
		}
		if (_1.FilterType != StaticActorPoolFilterType.StaticActorPoolFilterType_Default)
		{
			FilterType = _1.FilterType;
		}
		if (FilterParams_ == CommonFields.DefaultInts)
		{
			FilterParams_ = CommonFields.TempInts;
			FilterParams_.Add(_1.FilterParams_);
			if (FilterParams_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FilterParams_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FilterParams_.Add(_1.FilterParams_);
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
				PoolType_ = (StaticActorPoolType)_1.ReadEnum();
				break;
			case 32u:
				Param1 = _1.ReadInt32();
				break;
			case 40u:
				FilterType_ = (StaticActorPoolFilterType)_1.ReadEnum();
				break;
			case 48u:
			case 50u:
				if (FilterParams_ == CommonFields.DefaultInts)
				{
					FilterParams_ = CommonFields.TempInts;
					FilterParams_.AddEntriesFrom(_1, _repeated_FilterParams_codec);
					if (FilterParams_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FilterParams_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FilterParams_.AddEntriesFrom(_1, _repeated_FilterParams_codec);
				}
				break;
			}
		}
	}
}
