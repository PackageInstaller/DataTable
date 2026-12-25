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
	public ConfigDataStaticActorPoolInfo(ConfigDataStaticActorPoolInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PoolType_ = p1.PoolType_;
		Param1_ = p1.Param1_;
		FilterType_ = p1.FilterType_;
		FilterParams_ = p1.FilterParams_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStaticActorPoolInfo Clone()
	{
		return new ConfigDataStaticActorPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataStaticActorPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStaticActorPoolInfo p1)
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
		if (PoolType != p1.PoolType)
		{
			return false;
		}
		if (Param1 != p1.Param1)
		{
			return false;
		}
		if (FilterType != p1.FilterType)
		{
			return false;
		}
		if (!FilterParams_.Equals(p1.FilterParams_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (PoolType != StaticActorPoolType.StaticActorPoolType_Player)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)PoolType);
		}
		if (Param1 != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Param1);
		}
		if (FilterType != StaticActorPoolFilterType.StaticActorPoolFilterType_Default)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)FilterType);
		}
		FilterParams_.WriteTo(p1, _repeated_FilterParams_codec);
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
	public void MergeFrom(ConfigDataStaticActorPoolInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.PoolType != StaticActorPoolType.StaticActorPoolType_Player)
		{
			PoolType = p1.PoolType;
		}
		if (p1.Param1 != 0)
		{
			Param1 = p1.Param1;
		}
		if (p1.FilterType != StaticActorPoolFilterType.StaticActorPoolFilterType_Default)
		{
			FilterType = p1.FilterType;
		}
		if (FilterParams_ == CommonFields.DefaultInts)
		{
			FilterParams_ = CommonFields.TempInts;
			FilterParams_.Add(p1.FilterParams_);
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
			FilterParams_.Add(p1.FilterParams_);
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
				PoolType_ = (StaticActorPoolType)p1.ReadEnum();
				break;
			case 32u:
				Param1 = p1.ReadInt32();
				break;
			case 40u:
				FilterType_ = (StaticActorPoolFilterType)p1.ReadEnum();
				break;
			case 48u:
			case 50u:
				if (FilterParams_ == CommonFields.DefaultInts)
				{
					FilterParams_ = CommonFields.TempInts;
					FilterParams_.AddEntriesFrom(p1, _repeated_FilterParams_codec);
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
					FilterParams_.AddEntriesFrom(p1, _repeated_FilterParams_codec);
				}
				break;
			}
		}
	}
}
