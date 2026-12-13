using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAppointRelatedFunctionInfo : IMessage<ConfigDataAppointRelatedFunctionInfo>, IMessage, IEquatable<ConfigDataAppointRelatedFunctionInfo>, IDeepCloneable<ConfigDataAppointRelatedFunctionInfo>
{
	private static readonly MessageParser<ConfigDataAppointRelatedFunctionInfo> _parser = new MessageParser<ConfigDataAppointRelatedFunctionInfo>(() => new ConfigDataAppointRelatedFunctionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FunctionTypeFieldNumber = 3;

	private GameFunctionType FunctionType_;

	public const int CanUseDailyRewardTimesFieldNumber = 4;

	private bool CanUseDailyRewardTimes_;

	public const int UseDailyRewardTimesPriorityFieldNumber = 5;

	private int UseDailyRewardTimesPriority_;

	public const int DescriptionStrKeyFieldNumber = 6;

	private string DescriptionStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAppointRelatedFunctionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAppointRelatedFunctionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public GameFunctionType FunctionType
	{
		get
		{
			return FunctionType_;
		}
		set
		{
			FunctionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CanUseDailyRewardTimes
	{
		get
		{
			return CanUseDailyRewardTimes_;
		}
		set
		{
			CanUseDailyRewardTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UseDailyRewardTimesPriority
	{
		get
		{
			return UseDailyRewardTimesPriority_;
		}
		set
		{
			UseDailyRewardTimesPriority_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024kGb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataAppointRelatedFunctionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAppointRelatedFunctionInfo(ConfigDataAppointRelatedFunctionInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FunctionType_ = _1.FunctionType_;
		CanUseDailyRewardTimes_ = _1.CanUseDailyRewardTimes_;
		UseDailyRewardTimesPriority_ = _1.UseDailyRewardTimesPriority_;
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAppointRelatedFunctionInfo Clone()
	{
		return new ConfigDataAppointRelatedFunctionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAppointRelatedFunctionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAppointRelatedFunctionInfo _1)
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
		if (FunctionType != _1.FunctionType)
		{
			return false;
		}
		if (CanUseDailyRewardTimes != _1.CanUseDailyRewardTimes)
		{
			return false;
		}
		if (UseDailyRewardTimesPriority != _1.UseDailyRewardTimesPriority)
		{
			return false;
		}
		if (DescriptionStrKey != _1.DescriptionStrKey)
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
		if (FunctionType != GameFunctionType.GameFunctionType_None)
		{
			num ^= FunctionType.GetHashCode();
		}
		if (CanUseDailyRewardTimes)
		{
			num ^= CanUseDailyRewardTimes.GetHashCode();
		}
		if (UseDailyRewardTimesPriority != 0)
		{
			num ^= UseDailyRewardTimesPriority.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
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
		if (FunctionType != GameFunctionType.GameFunctionType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)FunctionType);
		}
		if (CanUseDailyRewardTimes)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(CanUseDailyRewardTimes);
		}
		if (UseDailyRewardTimesPriority != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(UseDailyRewardTimesPriority);
		}
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(DescriptionStrKey);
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
		if (FunctionType != GameFunctionType.GameFunctionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FunctionType);
		}
		if (CanUseDailyRewardTimes)
		{
			num += 2;
		}
		if (UseDailyRewardTimesPriority != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseDailyRewardTimesPriority);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAppointRelatedFunctionInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.FunctionType != GameFunctionType.GameFunctionType_None)
			{
				FunctionType = _1.FunctionType;
			}
			if (_1.CanUseDailyRewardTimes)
			{
				CanUseDailyRewardTimes = _1.CanUseDailyRewardTimes;
			}
			if (_1.UseDailyRewardTimesPriority != 0)
			{
				UseDailyRewardTimesPriority = _1.UseDailyRewardTimesPriority;
			}
			if (_1.DescriptionStrKey.Length != 0)
			{
				DescriptionStrKey = _1.DescriptionStrKey;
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
				FunctionType_ = (GameFunctionType)_1.ReadEnum();
				break;
			case 32u:
				CanUseDailyRewardTimes = _1.ReadBool();
				break;
			case 40u:
				UseDailyRewardTimesPriority = _1.ReadInt32();
				break;
			case 50u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
