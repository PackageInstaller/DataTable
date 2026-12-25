using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoRuleInfo : IMessage<ConfigDataFaBaoRuleInfo>, IMessage, IEquatable<ConfigDataFaBaoRuleInfo>, IDeepCloneable<ConfigDataFaBaoRuleInfo>
{
	private static readonly MessageParser<ConfigDataFaBaoRuleInfo> _parser = new MessageParser<ConfigDataFaBaoRuleInfo>(() => new ConfigDataFaBaoRuleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EnergyRecoverRuleIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_EnergyRecoverRuleIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> EnergyRecoverRuleIds_ = CommonFields.DefaultInts;

	public const int FaBaoEnergyPoolMaxFieldNumber = 4;

	private int FaBaoEnergyPoolMax_;

	public const int FaBaoEnergyPoolInitFieldNumber = 5;

	private int FaBaoEnergyPoolInit_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoRuleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoRuleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> EnergyRecoverRuleIds => EnergyRecoverRuleIds_;

	[DebuggerNonUserCode]
	public int FaBaoEnergyPoolMax
	{
		get
		{
			return FaBaoEnergyPoolMax_;
		}
		set
		{
			FaBaoEnergyPoolMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FaBaoEnergyPoolInit
	{
		get
		{
			return FaBaoEnergyPoolInit_;
		}
		set
		{
			FaBaoEnergyPoolInit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoRuleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoRuleInfo(ConfigDataFaBaoRuleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EnergyRecoverRuleIds_ = p1.EnergyRecoverRuleIds_.Clone();
		FaBaoEnergyPoolMax_ = p1.FaBaoEnergyPoolMax_;
		FaBaoEnergyPoolInit_ = p1.FaBaoEnergyPoolInit_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoRuleInfo Clone()
	{
		return new ConfigDataFaBaoRuleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoRuleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoRuleInfo p1)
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
		if (!EnergyRecoverRuleIds_.Equals(p1.EnergyRecoverRuleIds_))
		{
			return false;
		}
		if (FaBaoEnergyPoolMax != p1.FaBaoEnergyPoolMax)
		{
			return false;
		}
		if (FaBaoEnergyPoolInit != p1.FaBaoEnergyPoolInit)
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
		num ^= EnergyRecoverRuleIds_.GetHashCode();
		if (FaBaoEnergyPoolMax != 0)
		{
			num ^= FaBaoEnergyPoolMax.GetHashCode();
		}
		if (FaBaoEnergyPoolInit != 0)
		{
			num ^= FaBaoEnergyPoolInit.GetHashCode();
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
		EnergyRecoverRuleIds_.WriteTo(p1, _repeated_EnergyRecoverRuleIds_codec);
		if (FaBaoEnergyPoolMax != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(FaBaoEnergyPoolMax);
		}
		if (FaBaoEnergyPoolInit != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FaBaoEnergyPoolInit);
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
		num += EnergyRecoverRuleIds_.CalculateSize(_repeated_EnergyRecoverRuleIds_codec);
		if (FaBaoEnergyPoolMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoEnergyPoolMax);
		}
		if (FaBaoEnergyPoolInit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoEnergyPoolInit);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoRuleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (EnergyRecoverRuleIds_ == CommonFields.DefaultInts)
		{
			EnergyRecoverRuleIds_ = CommonFields.TempInts;
			EnergyRecoverRuleIds_.Add(p1.EnergyRecoverRuleIds_);
			if (EnergyRecoverRuleIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EnergyRecoverRuleIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EnergyRecoverRuleIds_.Add(p1.EnergyRecoverRuleIds_);
		}
		if (p1.FaBaoEnergyPoolMax != 0)
		{
			FaBaoEnergyPoolMax = p1.FaBaoEnergyPoolMax;
		}
		if (p1.FaBaoEnergyPoolInit != 0)
		{
			FaBaoEnergyPoolInit = p1.FaBaoEnergyPoolInit;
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
			case 26u:
				if (EnergyRecoverRuleIds_ == CommonFields.DefaultInts)
				{
					EnergyRecoverRuleIds_ = CommonFields.TempInts;
					EnergyRecoverRuleIds_.AddEntriesFrom(p1, _repeated_EnergyRecoverRuleIds_codec);
					if (EnergyRecoverRuleIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EnergyRecoverRuleIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EnergyRecoverRuleIds_.AddEntriesFrom(p1, _repeated_EnergyRecoverRuleIds_codec);
				}
				break;
			case 32u:
				FaBaoEnergyPoolMax = p1.ReadInt32();
				break;
			case 40u:
				FaBaoEnergyPoolInit = p1.ReadInt32();
				break;
			}
		}
	}
}
