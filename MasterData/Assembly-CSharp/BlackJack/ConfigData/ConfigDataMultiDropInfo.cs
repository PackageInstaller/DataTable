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
	public ConfigDataMultiDropInfo(ConfigDataMultiDropInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		DayOfWeek_ = _1.DayOfWeek_.Clone();
		DropRate_ = _1.DropRate_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMultiDropInfo Clone()
	{
		return new ConfigDataMultiDropInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMultiDropInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMultiDropInfo _1)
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
		if (!DayOfWeek_.Equals(_1.DayOfWeek_))
		{
			return false;
		}
		if (DropRate != _1.DropRate)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		DayOfWeek_.WriteTo(_1, _repeated_DayOfWeek_codec);
		if (DropRate != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DropRate);
		}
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
	public void MergeFrom(ConfigDataMultiDropInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (DayOfWeek_ == CommonFields.DefaultInts)
		{
			DayOfWeek_ = CommonFields.TempInts;
			DayOfWeek_.Add(_1.DayOfWeek_);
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
			DayOfWeek_.Add(_1.DayOfWeek_);
		}
		if (_1.DropRate != 0)
		{
			DropRate = _1.DropRate;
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
			case 26u:
				if (DayOfWeek_ == CommonFields.DefaultInts)
				{
					DayOfWeek_ = CommonFields.TempInts;
					DayOfWeek_.AddEntriesFrom(_1, _repeated_DayOfWeek_codec);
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
					DayOfWeek_.AddEntriesFrom(_1, _repeated_DayOfWeek_codec);
				}
				break;
			case 32u:
				DropRate = _1.ReadInt32();
				break;
			}
		}
	}
}
