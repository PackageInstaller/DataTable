using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHuanShouSkillInfo : IMessage<ConfigDataHuanShouSkillInfo>, IMessage, IEquatable<ConfigDataHuanShouSkillInfo>, IDeepCloneable<ConfigDataHuanShouSkillInfo>
{
	private static readonly MessageParser<ConfigDataHuanShouSkillInfo> _parser = new MessageParser<ConfigDataHuanShouSkillInfo>(() => new ConfigDataHuanShouSkillInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SkillActionPointFieldNumber = 3;

	private int SkillActionPoint_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHuanShouSkillInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHuanShouSkillInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int SkillActionPoint
	{
		get
		{
			return SkillActionPoint_;
		}
		set
		{
			SkillActionPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataHuanShouSkillInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHuanShouSkillInfo(ConfigDataHuanShouSkillInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SkillActionPoint_ = p1.SkillActionPoint_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHuanShouSkillInfo Clone()
	{
		return new ConfigDataHuanShouSkillInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHuanShouSkillInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHuanShouSkillInfo p1)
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
		if (SkillActionPoint != p1.SkillActionPoint)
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
		if (SkillActionPoint != 0)
		{
			num ^= SkillActionPoint.GetHashCode();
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
		if (SkillActionPoint != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SkillActionPoint);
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
		if (SkillActionPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillActionPoint);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHuanShouSkillInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SkillActionPoint != 0)
			{
				SkillActionPoint = p1.SkillActionPoint;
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
				SkillActionPoint = p1.ReadInt32();
				break;
			}
		}
	}
}
