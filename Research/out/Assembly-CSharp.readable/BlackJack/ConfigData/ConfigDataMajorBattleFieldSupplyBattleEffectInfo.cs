using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMajorBattleFieldSupplyBattleEffectInfo : IMessage<ConfigDataMajorBattleFieldSupplyBattleEffectInfo>, IMessage, IEquatable<ConfigDataMajorBattleFieldSupplyBattleEffectInfo>, IDeepCloneable<ConfigDataMajorBattleFieldSupplyBattleEffectInfo>
{
	private static readonly MessageParser<ConfigDataMajorBattleFieldSupplyBattleEffectInfo> _parser = new MessageParser<ConfigDataMajorBattleFieldSupplyBattleEffectInfo>(() => new ConfigDataMajorBattleFieldSupplyBattleEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EffectSupplyFieldNumber = 3;

	private int EffectSupply_;

	public const int EffectIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_EffectIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> EffectIds_ = CommonFields.DefaultInts;

	public const int DescStrKeyFieldNumber = 5;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMajorBattleFieldSupplyBattleEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMajorBattleFieldSupplyBattleEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int EffectSupply
	{
		get
		{
			return EffectSupply_;
		}
		set
		{
			EffectSupply_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EffectIds => EffectIds_;

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldSupplyBattleEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldSupplyBattleEffectInfo(ConfigDataMajorBattleFieldSupplyBattleEffectInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EffectSupply_ = p1.EffectSupply_;
		EffectIds_ = p1.EffectIds_.Clone();
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldSupplyBattleEffectInfo Clone()
	{
		return new ConfigDataMajorBattleFieldSupplyBattleEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMajorBattleFieldSupplyBattleEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMajorBattleFieldSupplyBattleEffectInfo p1)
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
		if (EffectSupply != p1.EffectSupply)
		{
			return false;
		}
		if (!EffectIds_.Equals(p1.EffectIds_))
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		if (EffectSupply != 0)
		{
			num ^= EffectSupply.GetHashCode();
		}
		num ^= EffectIds_.GetHashCode();
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (EffectSupply != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EffectSupply);
		}
		EffectIds_.WriteTo(p1, _repeated_EffectIds_codec);
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(DescStrKey);
		}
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
		if (EffectSupply != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectSupply);
		}
		num += EffectIds_.CalculateSize(_repeated_EffectIds_codec);
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMajorBattleFieldSupplyBattleEffectInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.EffectSupply != 0)
		{
			EffectSupply = p1.EffectSupply;
		}
		if (EffectIds_ == CommonFields.DefaultInts)
		{
			EffectIds_ = CommonFields.TempInts;
			EffectIds_.Add(p1.EffectIds_);
			if (EffectIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EffectIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EffectIds_.Add(p1.EffectIds_);
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				EffectSupply = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (EffectIds_ == CommonFields.DefaultInts)
				{
					EffectIds_ = CommonFields.TempInts;
					EffectIds_.AddEntriesFrom(p1, _repeated_EffectIds_codec);
					if (EffectIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EffectIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EffectIds_.AddEntriesFrom(p1, _repeated_EffectIds_codec);
				}
				break;
			case 42u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
