using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeTravelFoodCountInfo : IMessage<ConfigDataHomeTravelFoodCountInfo>, IMessage, IEquatable<ConfigDataHomeTravelFoodCountInfo>, IDeepCloneable<ConfigDataHomeTravelFoodCountInfo>
{
	private static readonly MessageParser<ConfigDataHomeTravelFoodCountInfo> _parser = new MessageParser<ConfigDataHomeTravelFoodCountInfo>(() => new ConfigDataHomeTravelFoodCountInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FoodCountFieldNumber = 3;

	private int FoodCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeTravelFoodCountInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeTravelFoodCountInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FoodCount
	{
		get
		{
			return FoodCount_;
		}
		set
		{
			FoodCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelFoodCountInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelFoodCountInfo(ConfigDataHomeTravelFoodCountInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FoodCount_ = _1.FoodCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelFoodCountInfo Clone()
	{
		return new ConfigDataHomeTravelFoodCountInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeTravelFoodCountInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelFoodCountInfo _1)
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
		if (FoodCount != _1.FoodCount)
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
		if (FoodCount != 0)
		{
			num ^= FoodCount.GetHashCode();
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
		if (FoodCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(FoodCount);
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
		if (FoodCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FoodCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeTravelFoodCountInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.FoodCount != 0)
			{
				FoodCount = _1.FoodCount;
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
				FoodCount = _1.ReadInt32();
				break;
			}
		}
	}
}
