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

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataAccumulateSelectCardActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAccumulateSelectCardActivityInfo(ConfigDataAccumulateSelectCardActivityInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		StartPhaseId_ = p1.StartPhaseId_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAccumulateSelectCardActivityInfo Clone()
	{
		return new ConfigDataAccumulateSelectCardActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataAccumulateSelectCardActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAccumulateSelectCardActivityInfo p1)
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
		if (StartPhaseId != p1.StartPhaseId)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (StartPhaseId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(StartPhaseId);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(DescStrKey);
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
	public void MergeFrom(ConfigDataAccumulateSelectCardActivityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.StartPhaseId != 0)
			{
				StartPhaseId = p1.StartPhaseId;
			}
			if (p1.DescStrKey.Length != 0)
			{
				DescStrKey = p1.DescStrKey;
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
				StartPhaseId = p1.ReadInt32();
				break;
			case 34u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
