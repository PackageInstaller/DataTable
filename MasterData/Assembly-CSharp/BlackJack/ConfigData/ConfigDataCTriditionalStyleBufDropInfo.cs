using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCTriditionalStyleBufDropInfo : IMessage<ConfigDataCTriditionalStyleBufDropInfo>, IMessage, IEquatable<ConfigDataCTriditionalStyleBufDropInfo>, IDeepCloneable<ConfigDataCTriditionalStyleBufDropInfo>
{
	private static readonly MessageParser<ConfigDataCTriditionalStyleBufDropInfo> _parser = new MessageParser<ConfigDataCTriditionalStyleBufDropInfo>(() => new ConfigDataCTriditionalStyleBufDropInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BasicWeightFieldNumber = 3;

	private int BasicWeight_;

	public const int ExtraWeightFieldNumber = 4;

	private int ExtraWeight_;

	public const int HighLevelWeightFieldNumber = 5;

	private int HighLevelWeight_;

	public const int RelatedWeightFieldNumber = 6;

	private int RelatedWeight_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCTriditionalStyleBufDropInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCTriditionalStyleBufDropInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BasicWeight
	{
		get
		{
			return BasicWeight_;
		}
		set
		{
			BasicWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExtraWeight
	{
		get
		{
			return ExtraWeight_;
		}
		set
		{
			ExtraWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HighLevelWeight
	{
		get
		{
			return HighLevelWeight_;
		}
		set
		{
			HighLevelWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RelatedWeight
	{
		get
		{
			return RelatedWeight_;
		}
		set
		{
			RelatedWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleBufDropInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleBufDropInfo(ConfigDataCTriditionalStyleBufDropInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BasicWeight_ = p1.BasicWeight_;
		ExtraWeight_ = p1.ExtraWeight_;
		HighLevelWeight_ = p1.HighLevelWeight_;
		RelatedWeight_ = p1.RelatedWeight_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleBufDropInfo Clone()
	{
		return new ConfigDataCTriditionalStyleBufDropInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCTriditionalStyleBufDropInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCTriditionalStyleBufDropInfo p1)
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
		if (BasicWeight != p1.BasicWeight)
		{
			return false;
		}
		if (ExtraWeight != p1.ExtraWeight)
		{
			return false;
		}
		if (HighLevelWeight != p1.HighLevelWeight)
		{
			return false;
		}
		if (RelatedWeight != p1.RelatedWeight)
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
		if (BasicWeight != 0)
		{
			num ^= BasicWeight.GetHashCode();
		}
		if (ExtraWeight != 0)
		{
			num ^= ExtraWeight.GetHashCode();
		}
		if (HighLevelWeight != 0)
		{
			num ^= HighLevelWeight.GetHashCode();
		}
		if (RelatedWeight != 0)
		{
			num ^= RelatedWeight.GetHashCode();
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
		if (BasicWeight != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BasicWeight);
		}
		if (ExtraWeight != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ExtraWeight);
		}
		if (HighLevelWeight != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(HighLevelWeight);
		}
		if (RelatedWeight != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(RelatedWeight);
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
		if (BasicWeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BasicWeight);
		}
		if (ExtraWeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraWeight);
		}
		if (HighLevelWeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HighLevelWeight);
		}
		if (RelatedWeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RelatedWeight);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCTriditionalStyleBufDropInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BasicWeight != 0)
			{
				BasicWeight = p1.BasicWeight;
			}
			if (p1.ExtraWeight != 0)
			{
				ExtraWeight = p1.ExtraWeight;
			}
			if (p1.HighLevelWeight != 0)
			{
				HighLevelWeight = p1.HighLevelWeight;
			}
			if (p1.RelatedWeight != 0)
			{
				RelatedWeight = p1.RelatedWeight;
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
				BasicWeight = p1.ReadInt32();
				break;
			case 32u:
				ExtraWeight = p1.ReadInt32();
				break;
			case 40u:
				HighLevelWeight = p1.ReadInt32();
				break;
			case 48u:
				RelatedWeight = p1.ReadInt32();
				break;
			}
		}
	}
}
