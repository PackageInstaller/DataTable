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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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
	public ConfigDataMountainAssistCampInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainAssistCampInfo(ConfigDataMountainAssistCampInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		AssistId_ = p1.AssistId_;
		ToAttacker_ = p1.ToAttacker_;
		ToDefender_ = p1.ToDefender_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainAssistCampInfo Clone()
	{
		return new ConfigDataMountainAssistCampInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMountainAssistCampInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMountainAssistCampInfo p1)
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
		if (AssistId != p1.AssistId)
		{
			return false;
		}
		if (ToAttacker != p1.ToAttacker)
		{
			return false;
		}
		if (ToDefender != p1.ToDefender)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (AssistId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(AssistId);
		}
		if (ToAttacker)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(ToAttacker);
		}
		if (ToDefender)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(ToDefender);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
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
	public void MergeFrom(ConfigDataMountainAssistCampInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.AssistId != 0)
			{
				AssistId = p1.AssistId;
			}
			if (p1.ToAttacker)
			{
				ToAttacker = p1.ToAttacker;
			}
			if (p1.ToDefender)
			{
				ToDefender = p1.ToDefender;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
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
				AssistId = p1.ReadInt32();
				break;
			case 32u:
				ToAttacker = p1.ReadBool();
				break;
			case 40u:
				ToDefender = p1.ReadBool();
				break;
			case 50u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
