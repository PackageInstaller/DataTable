using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateRandomStoreGroupInfo : IMessage<ConfigDataTearlessGateRandomStoreGroupInfo>, IMessage, IEquatable<ConfigDataTearlessGateRandomStoreGroupInfo>, IDeepCloneable<ConfigDataTearlessGateRandomStoreGroupInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateRandomStoreGroupInfo> _parser = new MessageParser<ConfigDataTearlessGateRandomStoreGroupInfo>(() => new ConfigDataTearlessGateRandomStoreGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MinNumFieldNumber = 3;

	private int MinNum_;

	public const int MaxNumFieldNumber = 4;

	private int MaxNum_;

	public const int StoreItemsFieldNumber = 5;

	private static readonly FieldCodec<RuleInfo> _repeated_StoreItems_codec = FieldCodec.ForMessage(42u, RuleInfo.Parser);

	private RepeatedField<RuleInfo> StoreItems_ = CommonFields.DefaultRuleInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateRandomStoreGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateRandomStoreGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MinNum
	{
		get
		{
			return MinNum_;
		}
		set
		{
			MinNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxNum
	{
		get
		{
			return MaxNum_;
		}
		set
		{
			MaxNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<RuleInfo> StoreItems => StoreItems_;

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateRandomStoreGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateRandomStoreGroupInfo(ConfigDataTearlessGateRandomStoreGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MinNum_ = _1.MinNum_;
		MaxNum_ = _1.MaxNum_;
		StoreItems_ = _1.StoreItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateRandomStoreGroupInfo Clone()
	{
		return new ConfigDataTearlessGateRandomStoreGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateRandomStoreGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateRandomStoreGroupInfo _1)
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
		if (MinNum != _1.MinNum)
		{
			return false;
		}
		if (MaxNum != _1.MaxNum)
		{
			return false;
		}
		if (!StoreItems_.Equals(_1.StoreItems_))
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
		if (MinNum != 0)
		{
			num ^= MinNum.GetHashCode();
		}
		if (MaxNum != 0)
		{
			num ^= MaxNum.GetHashCode();
		}
		num ^= StoreItems_.GetHashCode();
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
		if (MinNum != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MinNum);
		}
		if (MaxNum != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MaxNum);
		}
		StoreItems_.WriteTo(_1, _repeated_StoreItems_codec);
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
		if (MinNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinNum);
		}
		if (MaxNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxNum);
		}
		num += StoreItems_.CalculateSize(_repeated_StoreItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateRandomStoreGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.MinNum != 0)
		{
			MinNum = _1.MinNum;
		}
		if (_1.MaxNum != 0)
		{
			MaxNum = _1.MaxNum;
		}
		if (StoreItems_ == CommonFields.DefaultRuleInfos)
		{
			StoreItems_ = CommonFields.TempRuleInfos;
			StoreItems_.Add(_1.StoreItems_);
			if (StoreItems_.Count != 0)
			{
				CommonFields.TempRuleInfos = new RepeatedField<RuleInfo>();
			}
			else
			{
				StoreItems_ = CommonFields.DefaultRuleInfos;
			}
		}
		else
		{
			StoreItems_.Add(_1.StoreItems_);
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
				MinNum = _1.ReadInt32();
				break;
			case 32u:
				MaxNum = _1.ReadInt32();
				break;
			case 42u:
				if (StoreItems_ == CommonFields.DefaultRuleInfos)
				{
					StoreItems_ = CommonFields.TempRuleInfos;
					StoreItems_.AddEntriesFrom(_1, _repeated_StoreItems_codec);
					if (StoreItems_.Count != 0)
					{
						CommonFields.TempRuleInfos = new RepeatedField<RuleInfo>();
					}
					else
					{
						StoreItems_ = CommonFields.DefaultRuleInfos;
					}
				}
				else
				{
					StoreItems_.AddEntriesFrom(_1, _repeated_StoreItems_codec);
				}
				break;
			}
		}
	}
}
