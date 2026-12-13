using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGDTribulationFaBaoCharExtInfo : IMessage<ConfigDataGDTribulationFaBaoCharExtInfo>, IMessage, IEquatable<ConfigDataGDTribulationFaBaoCharExtInfo>, IDeepCloneable<ConfigDataGDTribulationFaBaoCharExtInfo>
{
	private static readonly MessageParser<ConfigDataGDTribulationFaBaoCharExtInfo> _parser = new MessageParser<ConfigDataGDTribulationFaBaoCharExtInfo>(() => new ConfigDataGDTribulationFaBaoCharExtInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StudyFaBaoNumFieldNumber = 3;

	private int StudyFaBaoNum_;

	public const int AssistIdFieldNumber = 4;

	private int AssistId_;

	public const int CarryIdFieldNumber = 5;

	private int CarryId_;

	public const int DescStrKeyFieldNumber = 6;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGDTribulationFaBaoCharExtInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGDTribulationFaBaoCharExtInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int StudyFaBaoNum
	{
		get
		{
			return StudyFaBaoNum_;
		}
		set
		{
			StudyFaBaoNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AssistId
	{
		get
		{
			return AssistId_;
		}
		set
		{
			AssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CarryId
	{
		get
		{
			return CarryId_;
		}
		set
		{
			CarryId_ = value;
		}
	}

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

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationFaBaoCharExtInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationFaBaoCharExtInfo(ConfigDataGDTribulationFaBaoCharExtInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		StudyFaBaoNum_ = _1.StudyFaBaoNum_;
		AssistId_ = _1.AssistId_;
		CarryId_ = _1.CarryId_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationFaBaoCharExtInfo Clone()
	{
		return new ConfigDataGDTribulationFaBaoCharExtInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGDTribulationFaBaoCharExtInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationFaBaoCharExtInfo _1)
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
		if (StudyFaBaoNum != _1.StudyFaBaoNum)
		{
			return false;
		}
		if (AssistId != _1.AssistId)
		{
			return false;
		}
		if (CarryId != _1.CarryId)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (StudyFaBaoNum != 0)
		{
			num ^= StudyFaBaoNum.GetHashCode();
		}
		if (AssistId != 0)
		{
			num ^= AssistId.GetHashCode();
		}
		if (CarryId != 0)
		{
			num ^= CarryId.GetHashCode();
		}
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (StudyFaBaoNum != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(StudyFaBaoNum);
		}
		if (AssistId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(AssistId);
		}
		if (CarryId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CarryId);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(DescStrKey);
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
		if (StudyFaBaoNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StudyFaBaoNum);
		}
		if (AssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AssistId);
		}
		if (CarryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CarryId);
		}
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
	public void MergeFrom(ConfigDataGDTribulationFaBaoCharExtInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.StudyFaBaoNum != 0)
			{
				StudyFaBaoNum = _1.StudyFaBaoNum;
			}
			if (_1.AssistId != 0)
			{
				AssistId = _1.AssistId;
			}
			if (_1.CarryId != 0)
			{
				CarryId = _1.CarryId;
			}
			if (_1.DescStrKey.Length != 0)
			{
				DescStrKey = _1.DescStrKey;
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
				StudyFaBaoNum = _1.ReadInt32();
				break;
			case 32u:
				AssistId = _1.ReadInt32();
				break;
			case 40u:
				CarryId = _1.ReadInt32();
				break;
			case 50u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
