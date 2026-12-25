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
	public ConfigDataHomeTravelFoodCountInfo(ConfigDataHomeTravelFoodCountInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FoodCount_ = p1.FoodCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelFoodCountInfo Clone()
	{
		return new ConfigDataHomeTravelFoodCountInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeTravelFoodCountInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelFoodCountInfo p1)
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
		if (FoodCount != p1.FoodCount)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (FoodCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FoodCount);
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
	public void MergeFrom(ConfigDataHomeTravelFoodCountInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.FoodCount != 0)
			{
				FoodCount = p1.FoodCount;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				FoodCount = p1.ReadInt32();
				break;
			}
		}
	}
}
