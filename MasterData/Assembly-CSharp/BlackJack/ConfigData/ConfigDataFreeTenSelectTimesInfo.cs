using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFreeTenSelectTimesInfo : IMessage<ConfigDataFreeTenSelectTimesInfo>, IMessage, IEquatable<ConfigDataFreeTenSelectTimesInfo>, IDeepCloneable<ConfigDataFreeTenSelectTimesInfo>
{
	private static readonly MessageParser<ConfigDataFreeTenSelectTimesInfo> _parser = new MessageParser<ConfigDataFreeTenSelectTimesInfo>(() => new ConfigDataFreeTenSelectTimesInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CardPoolIdFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CardPoolId_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> CardPoolId_ = CommonFields.DefaultInts;

	public const int TenSelectTimesFieldNumber = 4;

	private int TenSelectTimes_;

	public const int OperationalActivityFieldNumber = 5;

	private int OperationalActivity_;

	public const int SingleSelectTimesFieldNumber = 6;

	private int SingleSelectTimes_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFreeTenSelectTimesInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFreeTenSelectTimesInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> CardPoolId => CardPoolId_;

	[DebuggerNonUserCode]
	public int TenSelectTimes
	{
		get
		{
			return TenSelectTimes_;
		}
		set
		{
			TenSelectTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OperationalActivity
	{
		get
		{
			return OperationalActivity_;
		}
		set
		{
			OperationalActivity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SingleSelectTimes
	{
		get
		{
			return SingleSelectTimes_;
		}
		set
		{
			SingleSelectTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFreeTenSelectTimesInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFreeTenSelectTimesInfo(ConfigDataFreeTenSelectTimesInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CardPoolId_ = p1.CardPoolId_.Clone();
		TenSelectTimes_ = p1.TenSelectTimes_;
		OperationalActivity_ = p1.OperationalActivity_;
		SingleSelectTimes_ = p1.SingleSelectTimes_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFreeTenSelectTimesInfo Clone()
	{
		return new ConfigDataFreeTenSelectTimesInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFreeTenSelectTimesInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFreeTenSelectTimesInfo p1)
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
		if (!CardPoolId_.Equals(p1.CardPoolId_))
		{
			return false;
		}
		if (TenSelectTimes != p1.TenSelectTimes)
		{
			return false;
		}
		if (OperationalActivity != p1.OperationalActivity)
		{
			return false;
		}
		if (SingleSelectTimes != p1.SingleSelectTimes)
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
		num ^= CardPoolId_.GetHashCode();
		if (TenSelectTimes != 0)
		{
			num ^= TenSelectTimes.GetHashCode();
		}
		if (OperationalActivity != 0)
		{
			num ^= OperationalActivity.GetHashCode();
		}
		if (SingleSelectTimes != 0)
		{
			num ^= SingleSelectTimes.GetHashCode();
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
		CardPoolId_.WriteTo(p1, _repeated_CardPoolId_codec);
		if (TenSelectTimes != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TenSelectTimes);
		}
		if (OperationalActivity != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(OperationalActivity);
		}
		if (SingleSelectTimes != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SingleSelectTimes);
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
		num += CardPoolId_.CalculateSize(_repeated_CardPoolId_codec);
		if (TenSelectTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TenSelectTimes);
		}
		if (OperationalActivity != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OperationalActivity);
		}
		if (SingleSelectTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SingleSelectTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFreeTenSelectTimesInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (CardPoolId_ == CommonFields.DefaultInts)
		{
			CardPoolId_ = CommonFields.TempInts;
			CardPoolId_.Add(p1.CardPoolId_);
			if (CardPoolId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CardPoolId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CardPoolId_.Add(p1.CardPoolId_);
		}
		if (p1.TenSelectTimes != 0)
		{
			TenSelectTimes = p1.TenSelectTimes;
		}
		if (p1.OperationalActivity != 0)
		{
			OperationalActivity = p1.OperationalActivity;
		}
		if (p1.SingleSelectTimes != 0)
		{
			SingleSelectTimes = p1.SingleSelectTimes;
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
				if (CardPoolId_ == CommonFields.DefaultInts)
				{
					CardPoolId_ = CommonFields.TempInts;
					CardPoolId_.AddEntriesFrom(p1, _repeated_CardPoolId_codec);
					if (CardPoolId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CardPoolId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CardPoolId_.AddEntriesFrom(p1, _repeated_CardPoolId_codec);
				}
				break;
			case 32u:
				TenSelectTimes = p1.ReadInt32();
				break;
			case 40u:
				OperationalActivity = p1.ReadInt32();
				break;
			case 48u:
				SingleSelectTimes = p1.ReadInt32();
				break;
			}
		}
	}
}
