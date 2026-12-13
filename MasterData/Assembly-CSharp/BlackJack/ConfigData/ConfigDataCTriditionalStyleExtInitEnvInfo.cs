using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCTriditionalStyleExtInitEnvInfo : IMessage<ConfigDataCTriditionalStyleExtInitEnvInfo>, IMessage, IEquatable<ConfigDataCTriditionalStyleExtInitEnvInfo>, IDeepCloneable<ConfigDataCTriditionalStyleExtInitEnvInfo>
{
	private static readonly MessageParser<ConfigDataCTriditionalStyleExtInitEnvInfo> _parser = new MessageParser<ConfigDataCTriditionalStyleExtInitEnvInfo>(() => new ConfigDataCTriditionalStyleExtInitEnvInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AssistTargetFieldNumber = 3;

	private BattleAssistTargetType AssistTarget_;

	public const int AssistIdFieldNumber = 4;

	private int AssistId_;

	public const int TriggerIdFieldNumber = 5;

	private int TriggerId_;

	public const int IconFieldNumber = 6;

	private string Icon_ = "";

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 8;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCTriditionalStyleExtInitEnvInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCTriditionalStyleExtInitEnvInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BattleAssistTargetType AssistTarget
	{
		get
		{
			return AssistTarget_;
		}
		set
		{
			AssistTarget_ = value;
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
	public int TriggerId
	{
		get
		{
			return TriggerId_;
		}
		set
		{
			TriggerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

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
	public ConfigDataCTriditionalStyleExtInitEnvInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleExtInitEnvInfo(ConfigDataCTriditionalStyleExtInitEnvInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		AssistTarget_ = _1.AssistTarget_;
		AssistId_ = _1.AssistId_;
		TriggerId_ = _1.TriggerId_;
		Icon_ = _1.Icon_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleExtInitEnvInfo Clone()
	{
		return new ConfigDataCTriditionalStyleExtInitEnvInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCTriditionalStyleExtInitEnvInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCTriditionalStyleExtInitEnvInfo _1)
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
		if (AssistTarget != _1.AssistTarget)
		{
			return false;
		}
		if (AssistId != _1.AssistId)
		{
			return false;
		}
		if (TriggerId != _1.TriggerId)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (AssistTarget != BattleAssistTargetType.BattleAssistTargetType_Unknow)
		{
			num ^= AssistTarget.GetHashCode();
		}
		if (AssistId != 0)
		{
			num ^= AssistId.GetHashCode();
		}
		if (TriggerId != 0)
		{
			num ^= TriggerId.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (AssistTarget != BattleAssistTargetType.BattleAssistTargetType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)AssistTarget);
		}
		if (AssistId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(AssistId);
		}
		if (TriggerId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(TriggerId);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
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
		if (AssistTarget != BattleAssistTargetType.BattleAssistTargetType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AssistTarget);
		}
		if (AssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AssistId);
		}
		if (TriggerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TriggerId);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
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
	public void MergeFrom(ConfigDataCTriditionalStyleExtInitEnvInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.AssistTarget != BattleAssistTargetType.BattleAssistTargetType_Unknow)
			{
				AssistTarget = _1.AssistTarget;
			}
			if (_1.AssistId != 0)
			{
				AssistId = _1.AssistId;
			}
			if (_1.TriggerId != 0)
			{
				TriggerId = _1.TriggerId;
			}
			if (_1.Icon.Length != 0)
			{
				Icon = _1.Icon;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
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
				AssistTarget_ = (BattleAssistTargetType)_1.ReadEnum();
				break;
			case 32u:
				AssistId = _1.ReadInt32();
				break;
			case 40u:
				TriggerId = _1.ReadInt32();
				break;
			case 50u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
