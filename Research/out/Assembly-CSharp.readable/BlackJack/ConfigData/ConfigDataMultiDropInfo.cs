using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMultiDropInfo : IMessage<ConfigDataMultiDropInfo>, IMessage, IEquatable<ConfigDataMultiDropInfo>, IDeepCloneable<ConfigDataMultiDropInfo>
{
	private static readonly MessageParser<ConfigDataMultiDropInfo> _parser = new MessageParser<ConfigDataMultiDropInfo>(() => new ConfigDataMultiDropInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DayOfWeekFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_DayOfWeek_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> DayOfWeek_ = CommonFields.DefaultInts;

	public const int DropRateFieldNumber = 4;

	private int DropRate_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMultiDropInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMultiDropInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> DayOfWeek => DayOfWeek_;

	[DebuggerNonUserCode]
	public int DropRate
	{
		get
		{
			return DropRate_;
		}
		set
		{
			DropRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataMultiDropInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMultiDropInfo(ConfigDataMultiDropInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		DayOfWeek_ = p1.DayOfWeek_.Clone();
		DropRate_ = p1.DropRate_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMultiDropInfo Clone()
	{
		return new ConfigDataMultiDropInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMultiDropInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMultiDropInfo p1)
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
		if (!DayOfWeek_.Equals(p1.DayOfWeek_))
		{
			return false;
		}
		if (DropRate != p1.DropRate)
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
		num ^= DayOfWeek_.GetHashCode();
		if (DropRate != 0)
		{
			num ^= DropRate.GetHashCode();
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
		DayOfWeek_.WriteTo(p1, _repeated_DayOfWeek_codec);
		if (DropRate != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DropRate);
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
		num += DayOfWeek_.CalculateSize(_repeated_DayOfWeek_codec);
		if (DropRate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropRate);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMultiDropInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (DayOfWeek_ == CommonFields.DefaultInts)
		{
			DayOfWeek_ = CommonFields.TempInts;
			DayOfWeek_.Add(p1.DayOfWeek_);
			if (DayOfWeek_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DayOfWeek_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DayOfWeek_.Add(p1.DayOfWeek_);
		}
		if (p1.DropRate != 0)
		{
			DropRate = p1.DropRate;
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
				if (DayOfWeek_ == CommonFields.DefaultInts)
				{
					DayOfWeek_ = CommonFields.TempInts;
					DayOfWeek_.AddEntriesFrom(p1, _repeated_DayOfWeek_codec);
					if (DayOfWeek_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DayOfWeek_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DayOfWeek_.AddEntriesFrom(p1, _repeated_DayOfWeek_codec);
				}
				break;
			case 32u:
				DropRate = p1.ReadInt32();
				break;
			}
		}
	}
}
