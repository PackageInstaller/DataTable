using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCookingGameJammingRate : IMessage<ConfigDataCookingGameJammingRate>, IMessage, IEquatable<ConfigDataCookingGameJammingRate>, IDeepCloneable<ConfigDataCookingGameJammingRate>
{
	private static readonly MessageParser<ConfigDataCookingGameJammingRate> _parser = new MessageParser<ConfigDataCookingGameJammingRate>(() => new ConfigDataCookingGameJammingRate());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int JammingRateFieldNumber = 3;

	private int JammingRate_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCookingGameJammingRate> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCookingGameJammingRateReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int JammingRate
	{
		get
		{
			return JammingRate_;
		}
		set
		{
			JammingRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCookingGameJammingRate()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCookingGameJammingRate(ConfigDataCookingGameJammingRate _1)
		: this()
	{
		ID_ = _1.ID_;
		JammingRate_ = _1.JammingRate_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCookingGameJammingRate Clone()
	{
		return new ConfigDataCookingGameJammingRate(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCookingGameJammingRate);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCookingGameJammingRate _1)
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
		if (JammingRate != _1.JammingRate)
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
		if (JammingRate != 0)
		{
			num ^= JammingRate.GetHashCode();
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
		if (JammingRate != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(JammingRate);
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
		if (JammingRate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JammingRate);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCookingGameJammingRate _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.JammingRate != 0)
			{
				JammingRate = _1.JammingRate;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				JammingRate = _1.ReadInt32();
				break;
			}
		}
	}
}
