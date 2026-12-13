using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMountainAssistCampInfo : IMessage<ConfigDataMountainAssistCampInfo>, IMessage, IEquatable<ConfigDataMountainAssistCampInfo>, IDeepCloneable<ConfigDataMountainAssistCampInfo>
{
	private static readonly MessageParser<ConfigDataMountainAssistCampInfo> _parser = new MessageParser<ConfigDataMountainAssistCampInfo>(() => new ConfigDataMountainAssistCampInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AssistIdFieldNumber = 3;

	private int AssistId_;

	public const int ToAttackerFieldNumber = 4;

	private bool ToAttacker_;

	public const int ToDefenderFieldNumber = 5;

	private bool ToDefender_;

	public const int NameStrKeyFieldNumber = 6;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 7;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMountainAssistCampInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMountainAssistCampInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool ToAttacker
	{
		get
		{
			return ToAttacker_;
		}
		set
		{
			ToAttacker_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ToDefender
	{
		get
		{
			return ToDefender_;
		}
		set
		{
			ToDefender_ = value;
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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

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
	public ConfigDataMountainAssistCampInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainAssistCampInfo(ConfigDataMountainAssistCampInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		AssistId_ = _1.AssistId_;
		ToAttacker_ = _1.ToAttacker_;
		ToDefender_ = _1.ToDefender_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainAssistCampInfo Clone()
	{
		return new ConfigDataMountainAssistCampInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMountainAssistCampInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMountainAssistCampInfo _1)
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
		if (AssistId != _1.AssistId)
		{
			return false;
		}
		if (ToAttacker != _1.ToAttacker)
		{
			return false;
		}
		if (ToDefender != _1.ToDefender)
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
		if (AssistId != 0)
		{
			num ^= AssistId.GetHashCode();
		}
		if (ToAttacker)
		{
			num ^= ToAttacker.GetHashCode();
		}
		if (ToDefender)
		{
			num ^= ToDefender.GetHashCode();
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
		if (AssistId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(AssistId);
		}
		if (ToAttacker)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(ToAttacker);
		}
		if (ToDefender)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(ToDefender);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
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
		if (AssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AssistId);
		}
		if (ToAttacker)
		{
			num += 2;
		}
		if (ToDefender)
		{
			num += 2;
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
	public void MergeFrom(ConfigDataMountainAssistCampInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.AssistId != 0)
			{
				AssistId = _1.AssistId;
			}
			if (_1.ToAttacker)
			{
				ToAttacker = _1.ToAttacker;
			}
			if (_1.ToDefender)
			{
				ToDefender = _1.ToDefender;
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
				AssistId = _1.ReadInt32();
				break;
			case 32u:
				ToAttacker = _1.ReadBool();
				break;
			case 40u:
				ToDefender = _1.ReadBool();
				break;
			case 50u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
