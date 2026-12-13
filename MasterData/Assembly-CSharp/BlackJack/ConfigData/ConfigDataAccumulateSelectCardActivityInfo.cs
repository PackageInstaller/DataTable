using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAccumulateSelectCardActivityInfo : IMessage<ConfigDataAccumulateSelectCardActivityInfo>, IMessage, IEquatable<ConfigDataAccumulateSelectCardActivityInfo>, IDeepCloneable<ConfigDataAccumulateSelectCardActivityInfo>
{
	private static readonly MessageParser<ConfigDataAccumulateSelectCardActivityInfo> _parser = new MessageParser<ConfigDataAccumulateSelectCardActivityInfo>(() => new ConfigDataAccumulateSelectCardActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StartPhaseIdFieldNumber = 3;

	private int StartPhaseId_;

	public const int DescStrKeyFieldNumber = 4;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAccumulateSelectCardActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAccumulateSelectCardActivityInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int StartPhaseId
	{
		get
		{
			return StartPhaseId_;
		}
		set
		{
			StartPhaseId_ = value;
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

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataAccumulateSelectCardActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAccumulateSelectCardActivityInfo(ConfigDataAccumulateSelectCardActivityInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		StartPhaseId_ = _1.StartPhaseId_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAccumulateSelectCardActivityInfo Clone()
	{
		return new ConfigDataAccumulateSelectCardActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAccumulateSelectCardActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAccumulateSelectCardActivityInfo _1)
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
		if (StartPhaseId != _1.StartPhaseId)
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
		if (StartPhaseId != 0)
		{
			num ^= StartPhaseId.GetHashCode();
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
		if (StartPhaseId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(StartPhaseId);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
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
		if (StartPhaseId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartPhaseId);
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
	public void MergeFrom(ConfigDataAccumulateSelectCardActivityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.StartPhaseId != 0)
			{
				StartPhaseId = _1.StartPhaseId;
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
				StartPhaseId = _1.ReadInt32();
				break;
			case 34u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
