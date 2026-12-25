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
	public ConfigDataTearlessGateRandomStoreGroupInfo(ConfigDataTearlessGateRandomStoreGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MinNum_ = p1.MinNum_;
		MaxNum_ = p1.MaxNum_;
		StoreItems_ = p1.StoreItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateRandomStoreGroupInfo Clone()
	{
		return new ConfigDataTearlessGateRandomStoreGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateRandomStoreGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateRandomStoreGroupInfo p1)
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
		if (MinNum != p1.MinNum)
		{
			return false;
		}
		if (MaxNum != p1.MaxNum)
		{
			return false;
		}
		if (!StoreItems_.Equals(p1.StoreItems_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (MinNum != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MinNum);
		}
		if (MaxNum != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MaxNum);
		}
		StoreItems_.WriteTo(p1, _repeated_StoreItems_codec);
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
	public void MergeFrom(ConfigDataTearlessGateRandomStoreGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.MinNum != 0)
		{
			MinNum = p1.MinNum;
		}
		if (p1.MaxNum != 0)
		{
			MaxNum = p1.MaxNum;
		}
		if (StoreItems_ == CommonFields.DefaultRuleInfos)
		{
			StoreItems_ = CommonFields.TempRuleInfos;
			StoreItems_.Add(p1.StoreItems_);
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
			StoreItems_.Add(p1.StoreItems_);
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
				MinNum = p1.ReadInt32();
				break;
			case 32u:
				MaxNum = p1.ReadInt32();
				break;
			case 42u:
				if (StoreItems_ == CommonFields.DefaultRuleInfos)
				{
					StoreItems_ = CommonFields.TempRuleInfos;
					StoreItems_.AddEntriesFrom(p1, _repeated_StoreItems_codec);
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
					StoreItems_.AddEntriesFrom(p1, _repeated_StoreItems_codec);
				}
				break;
			}
		}
	}
}
